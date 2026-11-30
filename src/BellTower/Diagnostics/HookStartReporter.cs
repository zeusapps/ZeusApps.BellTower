using BellTower.IO;
using BellTower.Protocol;

namespace BellTower.Diagnostics;

/// <summary>Doctor's view of whether a hook can start a stopped tray, the latest attempt and any user stop.</summary>
public sealed class HookStartReporter(DataPaths paths, Func<string?>? selectedIngressHash = null, string? claudeConfigDirectory = null, string? codexHome = null)
{
    public object Report()
    {
        var launcher = HookTrayStart.ValidLauncher(paths.Root, out var reason);
        var attempt = HookTrayStart.LastAttempt(paths.Root);
        var stopRecorded = File.Exists(HookTrayStart.UserStopRecord(paths.Root));
        var suppressed = HookTrayStart.UserStopActive(paths.Root);
        var shellProblem = HookTrayStart.ShellProblem();
        var image = new HookIngressImageReporter(paths, selectedIngressHash, claudeConfigDirectory, codexHome);
        var claudeImage = image.Provider("claude");
        var codexImage = image.Provider("codex");
        var advice = new[] { claudeImage, codexImage }.Select(provider => provider.Advice).FirstOrDefault(text => text is not null);
        return new
        {
            Available = launcher is not null,
            // Per-hash hooks still name an old image (it may lack the hook-start behavior); a mismatch means the stable file is not the selected version's ingress.
            Availability = launcher is null ? "unavailable: " + reason : advice is not null ? "needs attention: " + advice : "available",
            IngressImage = new { Claude = claudeImage, Codex = codexImage },
            Launcher = launcher,
            LauncherProblem = launcher is null ? reason : null,
            LatestAttempt = attempt is null ? null : new { At = attempt.Value.At.ToString("O"), Result = attempt.Value.Outcome, Detail = attempt.Value.Detail },
            ShellStart = shellProblem is null ? "available" : "unavailable: " + shellProblem,
            UserStopSuppressesInThisSignIn = suppressed,
            UserStopRecord = !stopRecorded ? "none" : suppressed ? "this sign-in" : "from another sign-in (stale, ignored)",
            UpdateOrSwitchPending = HookTrayStart.UpdatePending(paths.Root),
            MinimumSecondsBetweenAttempts = (int)HookTrayStart.AttemptInterval.TotalSeconds,
            Scope = "a hook starts a stopped tray once per interval from the recorded launcher as a child of the desktop shell, for both providers; Exit keeps it stopped until start or the next sign-in"
        };
    }
}
