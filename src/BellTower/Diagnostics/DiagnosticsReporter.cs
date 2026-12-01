using BellTower.IO;
using BellTower.Tray;

namespace BellTower.Diagnostics;

public sealed class DiagnosticsReporter(DataPaths paths, IMicrophoneActivitySource? microphoneSource = null, Func<(float Master, bool Muted)>? endpointVolume = null)
{
    private readonly IMicrophoneActivitySource microphone = microphoneSource ?? new WindowsMicrophoneActivitySource();
    private readonly IUserIdleSource userIdle = new WindowsUserIdleSource();
    public object Report(string? transcript = null, string transcriptProvider = "claude")
    {
        var microphoneSnapshot = microphone.GetSnapshot();
        var trayRunning = new TrayController(paths).IsRunning();
        return new
        {
            Version = BellTower.Cli.ApplicationInfo.Display,
            DataDirectory = paths.Root,
            TrayRunning = trayRunning,
            State = new StateReporter(paths).Report(trayRunning),
            Capture = new CaptureHealthReporter(paths).Report(),
            HookStart = new HookStartReporter(paths).Report(),
            HookDelivery = new HookDeliveryReporter(paths).Report(),
            TranscriptTimeouts = transcript is null ? null : new TranscriptTimeoutReader().Read(transcriptProvider, transcript),
            Claude = new
            {
                HookStatus = Observed("claude") ? "observed; see timestamp" : "not observed; check setup/trust",
                Footer = "bundled ANSI status line; a missing tray snapshot falls back to Git metadata files",
                NameSynchronization = "hook sessionTitle at session start, resume and each prompt; a name lands at the next of those events",
                Background = "managed desktop sessions apply the stored dark palette; -NoBackground disables it",
                TrustStatus = "not independently verified; review /hooks"
            },
            Codex = new
            {
                HookStatus = Observed("codex") ? "observed; see timestamp" : "not observed; review /hooks",
                Footer = "native thread-name/git-branch fields; setup --status-line or --desktop configures them reversibly; native styling",
                ApprovalResolution = "PermissionRequest is provisional until the owning runtime or shared backend reports waitingOnApproval; without a verified signal it shows only an unverified chip",
                Questions = "request_user_input waits from PreToolUse; the owning runtime status is confirmation evidence only",
                TrustStatus = "not independently verified; review /hooks"
            },
            WindowsTerminal = new
            {
                Navigation = "live marked-console tab selection through UI Automation, with verified-window fallback; exact split-pane focus unavailable",
                Note = "no saved tab index, display-name matching, keyboard input, or terminal creation"
            },
            VsCode = new VsCodeBridgeReporter(paths).Report(),
            Desktop = new
            {
                ShellModule = File.Exists(Path.Combine(paths.Root, "shell", "BellTower.psm1")) ? "installed; open a new terminal tab" : "not installed; use setup --desktop",
                Titles = "shared change-driven isolated title writes with a tray-owned checkout cache",
                Background = "new local managed launches apply colors before agent startup; resets configured colors on exit; -NoBackground opts out",
                Naming = "shared: Bell Tower title > native user title > pinned change / active work / branch change / ticket / branch / directory",
                IdentityControls = "rename --name/--change/--checkout/--color/--reset; Sessions offers equivalent controls for both providers",
                History = "bounded read-only history with separate backward and tail cursors",
                Tone = new ConfigStore(paths).Read().ToneName ?? "bundled event tones"
            },
            MicrophoneAwareVoice = new
            {
                Enabled = new ConfigStore(paths).Read().MicrophoneAwareVoice,
                State = microphoneSnapshot.State.ToString().ToLowerInvariant(),
                ObservedAt = microphoneSnapshot.ObservedAt,
                Reason = microphoneSnapshot.Reason,
                Scope = "Current interactive Windows user's shared-mode capture endpoints; exclusive-mode capture may be missed and failures report unknown."
            },
            NotificationVolume = NotificationVolumeReport(),
            AttentionReminders = new
            {
                Settings = new ConfigStore(paths).Read().Reminders,
                Idle = userIdle.GetSnapshot(),
                EscalationCandidates = (int?)null,
                EscalationCandidateStatus = "Not evaluated: only a fresh tray-owned eligibility check can expose candidates.",
                Scope = "Current connected Windows interactive session; unavailable or disconnected state disables reminders and ambiguous idle readings are unknown."
            },
            ConfirmationCoverage = new ConfirmationCoverageReporter(paths).Report(),
            NativeSessions = NativeSessionsReport(),
            CapabilityMatrix = new { Claude = CapabilityMatrix.ClaudeVersion, Codex = CapabilityMatrix.CodexVersion, Rows = CapabilityMatrix.Rows },
            IdentityDocumentation = "docs/session-identity.md",
            CapabilitiesFile = "docs/compatibility.md"
        };
    }
    private object NotificationVolumeReport()
    {
        var target = BellTower.Core.NotificationVolume.Normalize(new ConfigStore(paths).Read().NotificationVolume);
        const string scope = "Shared by Claude Code and Codex alerts. Bell Tower never exceeds or changes the master volume; a master change during a playing alert applies from the next alert; tone files may differ in loudness; the level is matched to the measured Windows volume curve and approximate on devices whose curve differs.";
        if (target is not { } level)
        {
            return new { Setting = "off", Effect = "Bell Tower leaves its volume unchanged; a switch to Off made while the tray is not running, or across a tray restart, keeps the last applied per-app volume until Bell Tower's Volume Mixer slider is reset", Scope = scope };
        }

        try
        {
            var (master, muted) = endpointVolume is null ? ReadEndpoint() : endpointVolume();
            var session = BellTower.Core.NotificationVolume.SessionLevel(level, master, muted);
            return new
            {
                Setting = level + "%",
                MasterVolume = Math.Round(master * 100) + "%",
                Muted = muted,
                NextSessionVolume = session is { } value ? Math.Round(value * 100) + "%" : "not applied (device muted or master volume unusable)",
                Scope = scope
            };
        }
        catch (Exception exception) when (exception is not (OutOfMemoryException or StackOverflowException))
        {
            return new { Setting = level + "%", NextSessionVolume = "not applied: the default output device's volume could not be read (" + exception.Message + ")", Scope = scope };
        }
    }

    private static (float Master, bool Muted) ReadEndpoint()
    {
        return WindowsVolume.TryReadEndpoint(out var endpoint, out var reason)
            ? (endpoint.Master, endpoint.Muted)
            : throw new InvalidOperationException(reason);
    }

    private bool Observed(string provider) => File.Exists(Path.Combine(paths.Root, provider + "-observed.json"));

    // Per provider state of the adopted direct sessions' navigation, title and color, and of plain default Codex. The setting is read
    // from the selected data directory's configuration; the texts are the matrix rows' account in short form.
    private object NativeSessionsReport()
    {
        var enabled = new ConfigStore(paths).Read().NativePresentation;
        var titles = new ProviderTitleState(paths);
        var claudeTitle = titles.Report("claude");
        var codexTitle = titles.Report("codex");
        // Per session: the provider's disabling setting is in its actual settings file (set by the step or by the user) and the session
        // started after it took effect. Doctor states the setting and the time; the session test is the same call the writer makes.
        string Title((bool Present, DateTimeOffset? Since, string File) state) => state.Present
            ? "Bell Tower title for sessions started after " + state.Since!.Value.ToString("O") + "; earlier sessions keep the provider's title"
            : "provider-owned (Bell Tower writes color only; setup --provider-titles lets it write a title in new sessions)";
        string Now((bool Present, DateTimeOffset? Since, string File) state) => !enabled ? "window only (Windows Terminal)" : state.Present ? "tab (Windows Terminal) for sessions started after the setting took effect" : "window only (Windows Terminal), the provider owns the tab title";
        const string navigation = "Windows Terminal: window only unless the setting is on and the provider's title is disabled for the session, then the tab; VS Code: the registered terminal";
        const string presentation = "behind the setting (on by default): palette color from the first accepted hook, title only while the provider title is disabled; see docs/compatibility.md";
        return new
        {
            Setting = enabled ? "on" : "off",
            SettingName = "Title and color native sessions (Terminals page of the Bell Tower window)",
            ClaudeDirect = new { Navigation = navigation, NavigationNow = Now(claudeTitle), Title = Title(claudeTitle), TitleAndColor = presentation },
            CodexNoDaemon = new { Navigation = navigation, NavigationNow = Now(codexTitle), Title = Title(codexTitle), TitleAndColor = presentation },
            CodexPlainDefault = new
            {
                Routes = "the Codex profile (Start-Codex) or codex --no-daemon"
            },
            ClaudeModeCrossCheck = "not applicable: Claude Code has no shared backend, so its mode keeps the command-line classification"
        };
    }
}
