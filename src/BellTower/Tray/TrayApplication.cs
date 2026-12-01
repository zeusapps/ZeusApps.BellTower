using BellTower.Cli;
using BellTower.Core;
using BellTower.Distribution;
using BellTower.Hosts;
using BellTower.IO;
using BellTower.Providers;
using BellTower.Sessions;
using BellTower.Tray.Shell;
using BellTower.Updates;

namespace BellTower.Tray;

public sealed class TrayApplication : ApplicationContext
{
    private readonly DataPaths paths;
    private readonly StripForm strip = new();
    private readonly ShellViewModel shell;
    // Created on first use: a tray whose window is never opened never loads WPF, and exits as fast as before.
    private AppWindow? window;
    private readonly NoticeForm notice = new();
    private readonly NotifyIcon tray;
    private readonly Icon appIcon = AppIcon.Load();
    private readonly System.Windows.Forms.Timer timer = new()
    {
        Interval = 250
    };
    private readonly StateStore store;
    private readonly AttachmentStore attachments;
    private readonly IdentityStore identities;
    private readonly ConfigStore configuration;
    private readonly CheckoutCache checkout = new();
    private readonly Navigator navigation;
    private readonly SessionViewFactory views;
    private readonly IdentityResolver identityResolver;
    private readonly IdentityHistoryReader history;
    private readonly TerminalTitlePump titles;
    private readonly NativeNamePump nativeNames;
    private readonly ClaudeNameService claudeNames;
    private readonly CodexPermissionPump permissions;
    private readonly ClaudeDeclineWatcher declines;
    private readonly AlertPolicy policy = new(DateTimeOffset.UtcNow);
    private readonly AudioQueue audio;
    private readonly IMicrophoneActivitySource microphone = new WindowsMicrophoneActivitySource();
    private readonly IUserIdleSource userIdle;
    private readonly string reminderRunId = Guid.NewGuid().ToString("N");
    private UserIdleSnapshot idleSnapshot = UserIdleSnapshot.Unknown("No input inactivity observation yet.", DateTimeOffset.UtcNow);
    // Isolated for deterministic reminder playback checks; production keeps UTC wall-clock behavior.
    internal Func<DateTimeOffset> ReminderValidityUtcNow { get; set; } = static () => DateTimeOffset.UtcNow;
    private readonly object idleGate = new();
    private AppState state = new();
    private AppConfig config = new();
    private DateTimeOffset nextOverview;
    private bool refreshing;
    private readonly RefreshHealth refreshHealth;
    private bool disposed;
    private readonly Dictionary<string, GitContext> contexts = [];
    private readonly CancellationTokenSource updateCancellation = new();
    private readonly HttpClient updateHttp = ReleaseClient.CreateClient();
    private readonly UpdateDiscovery updates;
    private bool ready;
    public TrayApplication(DataPaths paths, bool silent, IUserIdleSource? userIdle = null)
    {
        this.paths = paths;
        LeftoverFiles.Remove(paths);
        refreshHealth = new(paths);
        this.userIdle = userIdle ?? new WindowsUserIdleSource();
        store = new(paths);
        attachments = new(paths);
        identities = new(paths);
        configuration = new(paths);
        navigation = new(paths);
        views = new(identities, attachments, navigation);
        identityResolver = new(paths, checkout);
        history = new(paths);
        titles = new(paths, checkout);
        // One runtime opener: both services use the same access selection and share the shared-backend backoff.
        var codexRuntime = new CodexRuntimeOpener(paths);
        nativeNames = new(paths, checkout, opener: codexRuntime);
        claudeNames = new(paths);
        permissions = new(paths, opener: codexRuntime);
        declines = new(paths);
        config = configuration.Read();
        updates = new(paths, new ReleaseClient(updateHttp));
        if (Installation.ForPayload(Environment.ProcessPath!) is not null)
        { _ = Task.Run(() => updates.RunAsync(updateCancellation.Token, UpdateCheckFailed)); }
        void ConfigurationChanged() => config = configuration.Read();
        shell = new(new SessionsViewModel(new TraySessionActions(paths, key => state.Sessions.GetValueOrDefault(key), key => Navigate(key, NavigationSource.Window))),
            new SoundViewModel(configuration, new ToneLibrary(paths), ConfigurationChanged, TestSound, ChooseTone, () => microphone.GetSnapshot().Reason,
                message => shell!.Show(AppPage.Sound, message, raise: true)),
            new RemindersViewModel(configuration, ConfigurationChanged),
            new TerminalsViewModel(configuration, ConfigurationChanged),
            new UpdatesViewModel(configuration, ConfigurationChanged, new TrayUpdateActions(paths, updates, updateCancellation.Token),
                message => shell!.Show(AppPage.Updates, message, raise: !disposed)),
            new AboutViewModel(ApplicationInfo.Display, paths.Root));
        shell.RaiseRequested += RaiseWindow;
        audio = new(silent ? new SilentAudioSink() : new WindowsAudioSink(new ToneLibrary(paths), () => config, new LocalLog(paths)), IsCurrentAlert, () => config, microphone);
        var menu = new TrayMenu(() => shell.Open(), () => shell.Open(AppPage.Updates), () => updates.Hint()?.Version, () => config.Muted, muted =>
        {
            configuration.Update(c => c.Muted = muted);
            config = configuration.Read();
            // The Sound page shows the same Mute value.
            shell.PageOf(AppPage.Sound).OnShown();
        }, TestSound, CreateExitMenuItem(paths, ExitThread));
        tray = new NotifyIcon
        {
            Icon = appIcon,
            Text = ApplicationInfo.TrayText,
            Visible = true,
            ContextMenuStrip = menu.Menu
        };
        tray.DoubleClick += (_, _) => shell.Open();
        strip.Acknowledge += key =>
        {
            store.Acknowledge(key);
            if (state.Sessions.TryGetValue(key, out var acknowledged))
            {
                acknowledged.AcknowledgedEpisode = acknowledged.Episode;
            }
        };
        strip.Navigate += key => Navigate(key, NavigationSource.Chip);
        var position = AtomicFile.Read<StripPosition>(paths.Position);
        strip.Location = position is null ? new Point(30, 30) : new Point(position.X, position.Y);
        strip.PositionChanged += p => AtomicFile.Write(paths.Position, Json.Encode(p));
        _ = strip.Handle;
        strip.Clamp();
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += DisplayChanged;
        timer.Tick += (_, _) => Tick();
        timer.Start();
    }

    internal static ToolStripMenuItem CreateExitMenuItem(DataPaths paths, Action exitThread)
    {
        var item = new ToolStripMenuItem("Exit");
        item.Click += (_, _) =>
        {
            // The user's own stop: hooks leave the tray stopped until it is started by hand or the user signs in again.
            BellTower.Protocol.HookTrayStart.RecordUserStop(paths.Root);
            exitThread();
        };
        return item;
    }

    private void Tick()
    {
        try
        {
            if (File.Exists(Path.Combine(paths.Root, "exit.request")))
            {
                File.Delete(Path.Combine(paths.Root, "exit.request"));
                ExitThread();
                return;
            }

            if (File.Exists(Path.Combine(paths.Root, "sound.request")))
            {
                File.Delete(Path.Combine(paths.Root, "sound.request"));
                TestSound();
            }

            config = configuration.Read();
            state = store.Drain();
            if (!ready)
            {
                DistributionJson.Write(UpdateTransaction.Presence(paths), new TrayPresence(ProcessProbe.Identify(Environment.ProcessId)!, ApplicationInfo.Version,
                    paths.Root, Environment.GetEnvironmentVariable("BELLTOWER_UPDATE_ACTIVATION"), Capture: 1));
                ready = true;
            }
            var now = DateTimeOffset.UtcNow;
            lock (idleGate)
            {
                idleSnapshot = userIdle.GetSnapshot();
            }
            var live = state.Sessions.Values.Where(s => !s.Ended).ToArray();
            permissions.Update(live);
            permissions.Apply(live, now);
            declines.Update(live);
            ClaudeConfirmationSignal.Apply(live);
            strip.UpdateChips(views.Chips(live, now, contexts));
            foreach (var s in policy.Collect(live, now, config.Muted))
            {
                var identity = identities.Get(s.Key, s.Directory);
                audio.Enqueue(new(s.Key, s.Episode!, AlertPolicy.Phrase(s, identity), Reason: s.Reason!.Value));
            }

            foreach (var reminder in store.AdvanceReminders(live, now, idleSnapshot.IdleFor, config.Reminders, reminderRunId))
            {
                var session = live.First(value => value.Key == reminder.Key && value.Episode == reminder.Episode);
                var identity = identities.Get(session.Key, session.Directory);
                audio.Enqueue(new(session.Key, reminder.Episode, "Still waiting: " + AlertPolicy.Phrase(session, identity),
                    Reason: reminder.Reason, Kind: AudioNotificationKind.Reminder, ReminderOrdinal: reminder.Ordinal));
            }

            if (now >= nextOverview && !refreshing)
            {
                nextOverview = now.AddSeconds(2);
                // Both providers' settings files are looked at on the tick, so a removed disabling setting is seen while the tray runs.
                new ProviderTitleState(paths).ObserveBoth();
                titles.Update(live);
                nativeNames.Update(live);
                RefreshOverview(live);
            }
            refreshHealth.Succeeded();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            refreshHealth.Failed(e);
            shell.Show(AppPage.Sessions, "Local state could not be refreshed. Check diagnostics.");
        }
    }

    private void RaiseWindow()
    {
        window ??= new AppWindow(shell, AboutViewModel.WindowTitle(ApplicationInfo.Display));
        window.Raise();
    }

    // Called on a pool thread by the automatic check loop; the failure reaches the Updates page and raises the window.
    private void UpdateCheckFailed(string message)
    {
        if (disposed || !strip.IsHandleCreated)
        { return; }
        try
        {
            strip.BeginInvoke(() =>
            {
                if (!disposed)
                { shell.Show(AppPage.Updates, "Automatic update check failed: " + message, raise: true); }
            });
        }
        catch (InvalidOperationException) { }
    }

    private void TestSound() => audio.Enqueue(new("test", Guid.NewGuid().ToString("N"), "Bell Tower, test sound", true));

    private static string? ChooseTone()
    {
        var picker = new Microsoft.Win32.OpenFileDialog { Title = "Choose notification tone", Filter = "WAV tones (*.wav)|*.wav", CheckFileExists = true };
        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "tones");
        if (Directory.Exists(downloads))
        {
            picker.InitialDirectory = downloads;
        }
        return picker.ShowDialog() == true ? picker.FileName : null;
    }

    private async void RefreshOverview(SessionState[] live)
    {
        refreshing = true;
        try
        {
            var details = new List<(string Key, GitContext Git)>();
            foreach (var session in live)
            {
                await Task.Run(() => history.Refresh(session), updateCancellation.Token);
                var git = await identityResolver.RefreshAsync(session, updateCancellation.Token);
                var identity = identities.Get(session.Key, session.Directory);
                string? nativeName = null;
                if (session.Provider == "claude")
                {
                    // Intent is recorded before the snapshot carries the name, so the history reader recognizes it as ours.
                    var process = await checkout.ReadAsync(session.Directory);
                    nativeName = claudeNames.Prepare(session, git, process);
                    identity = identities.Get(session.Key, session.Directory);
                }
                new IdentityPresentationStore(paths).Save(identity, git, nativeName: nativeName);
                details.Add((session.Key, git));
            }
            if (disposed)
            {
                return;
            }

            foreach (var entry in details)
            {
                contexts[entry.Key] = entry.Git;
            }

            shell.Sessions.Apply(views.Cards(live, contexts), DateTimeOffset.UtcNow);
        }
        catch (OperationCanceledException) when (updateCancellation.IsCancellationRequested) { }
        catch (Exception e) when (e is IOException or InvalidOperationException)
        {
            new LocalLog(paths).Write("overview-refresh-failed");
        }
        finally
        {
            refreshing = false;
        }
    }

    private bool IsCurrentAlert(AudioItem item)
    {
        var now = item.Kind == AudioNotificationKind.Alert ? DateTimeOffset.UtcNow : ReminderValidityUtcNow();
        if (!state.Sessions.TryGetValue(item.Key, out var session))
        {
            return false;
        }

        if (item.Kind == AudioNotificationKind.Alert)
        {
            return session.Episode == item.Episode && session.RequiresAttention(now) && session.NotificationDue <= now;
        }

        var idle = CurrentIdle();
        // The bounded fresh probe may complete after the initial session check timestamp.
        now = ReminderValidityUtcNow();
        if (!config.Reminders.Enabled || item.ReminderOrdinal > config.Reminders.MaxPerEpisode || !idle.IsFresh(now, TimeSpan.FromMilliseconds(500)) || idle.IdleFor is not { } idleFor ||
            idleFor < TimeSpan.FromMinutes(config.Reminders.IdleThresholdMinutes) || session.AttachmentHealth != "verified-live" ||
            session.Episode != item.Episode || session.Reason != item.Reason || !session.RequiresAttention(now))
        {
            return false;
        }

        return session.AcknowledgedEpisode != item.Episode;
    }

    private UserIdleSnapshot CurrentIdle()
    {
        lock (idleGate)
        {
            // A positive sample must come from a bounded probe started for this playback check;
            // neither the tray cache nor an older background poll can authorize queued work.
            idleSnapshot = userIdle.GetFreshSnapshot();
            return idleSnapshot;
        }
    }

    private async void Navigate(string key, NavigationSource source)
    {
        FocusResult result;
        string logCode;
        string? episode = null;
        if (!state.Sessions.TryGetValue(key, out var s))
        {
            (result, logCode) = NavigationNotice.Missing();
        }
        else
        {
            episode = s.Episode;
            (result, logCode) = await NavigationNotice.RunAsync(() => navigation.FocusAsync(attachments.Get(s.AttachmentId)));
        }
        if (disposed)
        {
            return;
        }

        shell.Show(AppPage.Sessions, result.Message);
        // A success hides the timer at once. A stated permanent limit hides it only after its reason was shown in Bell Tower's own notice,
        // so a failure to show the reason leaves the timer visible.
        if (result.Success)
        {
            MarkViewed(key, episode, result, source);
        }
        // Every click is accounted for in one local log line (no paths, names or messages), so a click that showed nothing is diagnosable.
        new LocalLog(paths).Write(logCode);
        if (NavigationNotice.ShowsNotice(result))
        {
            // Windows may hide a balloon without telling the application, so the reason is always shown in Bell Tower's own notice,
            // next to the window the click came from.
            var anchor = source == NavigationSource.Chip && strip.Visible ? strip.Bounds : window is { IsVisible: true } ? window.PixelBounds() :
                strip.Visible ? strip.Bounds : Screen.PrimaryScreen!.WorkingArea with { Height = 0 };
            notice.ShowNotice(result.Message, anchor);
        }
        if (!result.Success)
        {
            MarkViewed(key, episode, result, source);
        }
    }

    private void MarkViewed(string key, string? episode, FocusResult result, NavigationSource source)
    {
        try
        {
            // NavigationOutcome is the single decision point: only a chip or window success or a stated permanent limit marks the wait viewed.
            if (NavigationOutcome.ApplyViewed(store, key, episode, result, source))
            {
                Tick();
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            new LocalLog(paths).Write("viewed-wait-save-failed");
            shell.Show(AppPage.Sessions, NavigationOutcome.SaveFailedStatus(result));
        }
    }

    private void DisplayChanged(object? sender, EventArgs e)
    {
        if (!disposed && strip.IsHandleCreated)
        {
            strip.BeginInvoke(() => strip.Clamp());
        }
    }

    protected override void ExitThreadCore()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        updateCancellation.Cancel();
        updateHttp.Dispose();
        timer.Stop();
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= DisplayChanged;
        audio.Dispose();
        titles.Dispose();
        nativeNames.Dispose();
        permissions.Dispose();
        declines.Dispose();
        tray.Visible = false;
        tray.Dispose();
        strip.Dispose();
        notice.Dispose();
        window?.Exit();
        appIcon.Dispose();
        timer.Dispose();
        base.ExitThreadCore();
    }
}
