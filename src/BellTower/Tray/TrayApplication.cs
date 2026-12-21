using System.Runtime.CompilerServices;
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
    private readonly StripViewModel stripModel;
    // The strip, its card and the notice are WPF windows, created when the first chip needs them: an idle tray never loads WPF.
    private StripWindow? strip;
    private ChipCardWindow? card;
    // Tested instead of the window fields: the JIT loads WPF to compile a null test of a WPF-typed field.
    private volatile bool windowsCreated;
    private readonly ShellViewModel shell;
    private AppWindow? window;
    private NoticeWindow? notice;
    private string? updateFailure;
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
    private readonly IWindowInspector windowInspector = new NativeWindowInspector();
    private readonly string reminderRunId = Guid.NewGuid().ToString("N");
    private UserIdleSnapshot idleSnapshot = UserIdleSnapshot.Unknown("No input inactivity observation yet.", DateTimeOffset.UtcNow);
    // Isolated for deterministic reminder playback checks; production keeps UTC wall-clock behavior.
    internal Func<DateTimeOffset> ReminderValidityUtcNow { get; set; } = static () => DateTimeOffset.UtcNow;
    private readonly object idleGate = new();
    private AppState state = new();
    private AppConfig config = new();
    private DateTimeOffset nextOverview;
    private HashSet<string> liveKeys = [];
    private bool refreshing;
    private readonly RefreshHealth refreshHealth;
    private bool disposed;
    private readonly Dictionary<string, GitContext> contexts = [];
    private readonly Dictionary<string, ChangeProgress> progress = [];
    private readonly ChangeProgressReader progressReader = new();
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
            new RemindersViewModel(configuration, ConfigurationChanged), new StripPageViewModel(configuration, ConfigurationChanged),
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
        // A chip click and a card's Go to session are the same navigation; Dismiss is the same acknowledgment as a right-click.
        stripModel = new(key => Navigate(key, NavigationSource.Chip), Acknowledge, shell.OpenSession);
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += DisplayChanged;
        timer.Tick += (_, _) => Tick();
        timer.Start();
    }

    // The WPF-touching steps are separate methods: the JIT resolves the types a method uses when it compiles that method, so the tick
    // itself must not mention them.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private void UpdateStrip(IReadOnlyList<ChipView> chips, (string Key, string Episode)[] reminders)
    {
        EnsureStrip();
        var motion = System.Windows.SystemParameters.ClientAreaAnimation && !System.Windows.SystemParameters.IsRemoteSession;
        stripModel.Update(chips, reminders, config.StripOrientation, motion);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void CloseWindows()
    {
        card?.Close();
        notice?.Close();
        strip?.Close();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void ShowNotice(string message, System.Drawing.Rectangle anchor)
    {
        windowsCreated = true;
        card?.CloseNow();
        (notice ??= new()).ShowNotice(message, anchor);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void ClampStrip()
    {
        var current = strip;
        current?.Dispatcher.BeginInvoke(new Action(current.Clamp));
    }

    private StripWindow EnsureStrip()
    {
        if (strip is not null)
        { return strip; }
        windowsCreated = true;
        var created = new StripWindow(stripModel);
        var cardWindow = card = new();
        created.PositionChanged += position => AtomicFile.Write(paths.Position, Json.Encode(position));
        created.ChipHovered += cardWindow.Hover;
        created.ListHovered += cardWindow.Hover;
        created.HoverEnded += cardWindow.Unhover;
        stripModel.LayoutInvalidated += cardWindow.Refresh;
        created.Restore(AtomicFile.Read<StripPosition>(paths.Position));
        return strip = created;
    }

    private void Acknowledge(string key)
    {
        store.Acknowledge(key);
        if (state.Sessions.TryGetValue(key, out var acknowledged))
        {
            acknowledged.AcknowledgedEpisode = acknowledged.Episode;
        }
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

            if (Interlocked.Exchange(ref updateFailure, null) is { } failure)
            { shell.Show(AppPage.Updates, "Automatic update check failed: " + failure, raise: true); }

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
            // A newly seen session is presented now, not up to one overview interval later: a cleared Claude start waits about a second
            // for its name in the hook, so its first snapshot must not queue behind the 2 s cadence.
            if (live.Any(s => !liveKeys.Contains(s.Key)))
            { nextOverview = now; }
            liveKeys = live.Select(s => s.Key).ToHashSet(StringComparer.Ordinal);
            permissions.Update(live);
            permissions.Apply(live, now);
            declines.Update(live);
            ClaudeConfirmationSignal.Apply(live);
            // Alerts are decided before reminders: reminders skip the episodes that are held back, and an announced episode gets its receipt on this tick.
            var effects = AlertEffects.From(policy.Evaluate(live, now, config.Muted, InPlaceFactsNow(), alertSilence.Episodes(), config.InPlace));
            foreach (var (code, reason) in effects.Logs)
            { new LocalLog(paths).Write(code, reason); }
            // Reminders are issued before the strip updates, so a reminder pulses its chip on the tick that issues it.
            var issued = store.AdvanceReminders(live, now, idleSnapshot.IdleFor, config.Reminders, reminderRunId, policy.PendingHeldBack);
            var chips = views.Chips(live, now, contexts, state.ReminderReceipts, progress);
            if (windowsCreated || chips.Count > 0)
            {
                UpdateStrip(chips, issued.Select(reminder => (reminder.Key, reminder.Episode)).Concat(effects.Pulses).ToArray());
            }
            foreach (var s in effects.Audio)
            {
                var identity = identities.Get(s.Key, s.Directory);
                audio.Enqueue(new(s.Key, s.Episode!, AlertPolicy.Phrase(s, identity), Reason: s.Reason!.Value));
            }

            foreach (var reminder in issued)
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
                // The refresh's continuations must not post to the WinForms context after the message loop ended.
                var previous = SynchronizationContext.Current;
                SynchronizationContext.SetSynchronizationContext(new ExitSafeContext(previous));
                try
                { RefreshOverview(live); }
                finally
                { SynchronizationContext.SetSynchronizationContext(previous); }
            }
            refreshHealth.Succeeded();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            refreshHealth.Failed(e);
            shell.Show(AppPage.Sessions, "Local state could not be refreshed. Check diagnostics.");
        }
    }

    /// <summary>The host facts of this tick. A failed or stale read is unknown, so the session is not in place and alerts as before.</summary>
    private InPlaceFacts InPlaceFactsNow()
    {
        long? foreground = null;
        try
        { foreground = windowInspector.Foreground()?.Handle; }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        { }
        TimeSpan? idle;
        lock (idleGate)
        { idle = idleSnapshot.IsFresh(DateTimeOffset.UtcNow, TimeSpan.FromMilliseconds(500)) ? idleSnapshot.IdleFor : null; }
        return new(s => OwningWindowOf(s), foreground, idle);
    }

    private long? OwningWindowOf(SessionState session)
    {
        try
        { return navigation.OwningWindow(attachments.Get(session.AttachmentId)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        { return null; }
    }

    private void RaiseWindow()
    {
        window ??= new AppWindow(shell, AboutViewModel.WindowTitle(ApplicationInfo.Display));
        window.Raise();
    }

    // Called on a pool thread by the automatic check loop; the next tick shows the failure on the Updates page and raises the window.
    private void UpdateCheckFailed(string message) => Volatile.Write(ref updateFailure, message);

    // Drops a post to a marshaling control that is already disposed: the continuation it carried has nothing left to do.
    private sealed class ExitSafeContext(SynchronizationContext? inner) : SynchronizationContext
    {
        private readonly SynchronizationContext target = inner ?? new();

        public override void Post(SendOrPostCallback d, object? state)
        {
            try
            {
                // The continuation runs under this context again, so every later await of the refresh posts through the guard too.
                target.Post(_ =>
                {
                    var previous = Current;
                    SetSynchronizationContext(this);
                    try
                    { d(state); }
                    finally
                    { SetSynchronizationContext(previous); }
                }, null);
            }
            catch (Exception e) when (e is InvalidOperationException or ObjectDisposedException) { }
        }

        public override void Send(SendOrPostCallback d, object? state) => target.Send(d, state);

        public override SynchronizationContext CreateCopy() => new ExitSafeContext(target);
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
            var details = new List<(string Key, GitContext Git, ChangeProgress Progress)>();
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
                // After the resolver has refreshed the working checkout, so the change is looked up where the work happens.
                details.Add((session.Key, git, await Task.Run(() => progressReader.Read(identity, session.Directory), updateCancellation.Token)));
            }
            if (disposed)
            {
                return;
            }

            foreach (var entry in details)
            {
                contexts[entry.Key] = entry.Git;
                progress[entry.Key] = entry.Progress;
            }

            shell.Sessions.Apply(views.Cards(live, contexts, progress), DateTimeOffset.UtcNow);
        }
        catch (OperationCanceledException) when (updateCancellation.IsCancellationRequested) { }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            new LocalLog(paths).Write("overview-refresh-failed");
        }
        finally
        {
            refreshing = false;
        }
    }

    private readonly AlertSilence alertSilence = new();

    private bool IsCurrentAlert(AudioItem item)
    {
        if (alertSilence.IsSilenced(item))
        {
            return false;
        }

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
        // Where the notice goes if the click needs one: the chip that was clicked, taken before the wait for navigation.
        var chipAnchor = source == NavigationSource.Chip && strip is { IsVisible: true } ? strip.AnchorFor(key) : (System.Drawing.Rectangle?)null;
        if (!state.Sessions.TryGetValue(key, out var s))
        {
            (result, logCode) = NavigationNotice.Missing();
        }
        else
        {
            episode = s.Episode;
            // A click shows attention: silence this wait's sound and speech now, whatever the navigation result.
            alertSilence.Silence(key, episode);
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
            var anchor = chipAnchor ?? (window is { IsVisible: true } ? window.PixelBounds() :
                strip is { IsVisible: true } ? strip.PixelBounds() : Screen.PrimaryScreen!.WorkingArea with { Height = 0 });
            ShowNotice(result.Message, anchor);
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
        if (!disposed)
        {
            if (windowsCreated)
            { ClampStrip(); }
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
        if (windowsCreated)
        { CloseWindows(); }
        window?.Exit();
        appIcon.Dispose();
        timer.Dispose();
        base.ExitThreadCore();
    }
}
