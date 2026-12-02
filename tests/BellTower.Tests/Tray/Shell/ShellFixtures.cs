using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using BellTower.Tray;
using BellTower.Tray.Shell;

namespace BellTower.Tests.Tray.Shell;

internal static class ShellFixtures
{
    public static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public static ShellViewModel NewShell(TestWorkspace workspace, ISessionActions? actions = null, IUpdateActions? updates = null)
    {
        var store = new ConfigStore(workspace.Paths);
        return new ShellViewModel(new SessionsViewModel(actions ?? new RecordingActions()),
            new SoundViewModel(store, new ToneLibrary(workspace.Paths), () => { }, () => { }, () => null, () => "microphone unknown"),
            new RemindersViewModel(store, () => { }), new StripPageViewModel(store, () => { }), new TerminalsViewModel(store, () => { }),
            new UpdatesViewModel(store, () => { }, updates ?? new FakeUpdates()), new AboutViewModel("0.1.11", workspace.Paths.Root));
    }

    public sealed class FakeUpdates : IUpdateActions
    {
        public string RunningVersion => "0.1.11";
        public string SelectedVersion => "0.1.11";
        public string? Offer { get; set; }
        public string CheckMessage { get; set; } = "No newer compatible stable release available.";
        public Exception? InstallFails { get; set; }
        public string? OfferedVersion() => Offer;
        public Task<string> CheckAsync() => Task.FromResult(CheckMessage);

        public Task<string> InstallAsync() => InstallFails is null ? Task.FromResult("staged: " + Offer) : Task.FromException<string>(InstallFails);
    }

    public enum Kind
    {
        Question,
        Unverified,
        Working,
        Background,
        Idle,
        Unavailable
    }

    public static SessionCard Card(string provider, string id, Kind kind, int waitingSeconds = 60, string navigation = "exact tab")
    {
        var state = new SessionState { Key = provider + ":" + id, Provider = provider, SessionId = id, AttachmentId = "attachment-" + id, Directory = @"C:\Code\Project" };
        var since = Now.AddSeconds(-waitingSeconds);
        switch (kind)
        {
            case Kind.Question:
                state.Episode = "episode-" + id;
                state.Waits.Add(new WaitState(AttentionReason.Question, since, null, null, state.Episode));
                break;
            case Kind.Unverified:
                state.Episode = "episode-" + id;
                state.ConfirmationSignalUnavailable = true;
                state.Waits.Add(new WaitState(AttentionReason.Permission, since, null, null, state.Episode, Confirmation: HumanConfirmation.Provisional));
                break;
            case Kind.Background:
                state.Background.Add(new BackgroundTask("task", "build"));
                break;
            case Kind.Idle:
                state.ForegroundStopped = true;
                break;
            case Kind.Unavailable:
                state.AttachmentHealth = "unavailable";
                break;
        }
        var identity = new SessionIdentity { Key = state.Key, DefaultName = "Project " + id, Palette = Palette.Series[1], WorkingCheckout = @"C:\Code\Project-worktrees\DEP-1" };
        return new SessionCard(state.Key, state, identity, new GitContext("feature/login", "DEP-1"), navigation);
    }

    public sealed class RecordingActions : ISessionActions
    {
        public List<string> Calls { get; } = [];
        public Exception? ConfigureFails { get; set; }
        public Exception? RenameFails { get; set; }
        public void Navigate(string key) => Calls.Add("navigate " + key);

        public void Configure(string key, string? checkout, string? color, bool reset)
        {
            if (ConfigureFails is not null)
            { throw ConfigureFails; }
            Calls.Add($"configure {key} {checkout ?? "-"} {color ?? "-"} {reset}");
        }

        public void Rename(string key, string? name, string? change)
        {
            if (RenameFails is not null)
            { throw RenameFails; }
            Calls.Add($"rename {key} {name ?? "-"} {change ?? "-"}");
        }

        public void SetNativeSync(string key, bool enabled) => Calls.Add($"native {key} {enabled}");
        public void UseBellTowerName(string key) => Calls.Add("release " + key);
    }
}
