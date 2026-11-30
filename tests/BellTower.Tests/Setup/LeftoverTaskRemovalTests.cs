using BellTower.Protocol;
using BellTower.Setup;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Setup;

// Setup no longer creates a tray start task; it only removes one that an earlier version left. The setup removal runs a stand-in executable in place of PowerShell;
// the unregister-script test runs the real script against a stubbed Get-ScheduledTask, and its final Schedule.Service folder step runs inside a try, naming only its own test folder.
public sealed class LeftoverTaskRemovalTests
{
    private const string Folder = "BellTowerTest-DEV060";
    private const string IngressPath = "C:/Programs/Bell Tower/bell-tower-ingress.exe";

    // A stand-in for PowerShell that ignores its arguments and exits with the given code, so the production action (record clearing included) runs.
    private static string Exit(TestWorkspace workspace, int exitCode)
    {
        var file = Path.Combine(workspace.Root, "exit-" + exitCode.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".cmd");
        File.WriteAllText(file, "@exit /b " + exitCode.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return file;
    }

    private static void Leave(TestWorkspace workspace)
    {
        Directory.CreateDirectory(HookTrayStart.StateDirectory(workspace.Paths.Root));
        File.WriteAllText(HookStartTaskSetup.RecordPath(workspace.Paths.Root), HookStartTaskSetup.TaskPath(workspace.Paths.Root, Folder));
    }

    private static IntegrationSetup Setup(TestWorkspace workspace, string? executable = null) =>
        new(workspace.Paths, "C:/Bell Tower/bell-tower.exe", Path.Combine(workspace.Root, "home")) { HookIngress = IngressPath, RemoveTaskExecutable = executable };

    [Theory]
    [InlineData("claude", false)]
    [InlineData("claude", true)]
    [InlineData("codex", false)]
    [InlineData("codex", true)]
    public void SetupApplyAndRemoveRemoveALeftoverTaskAndPlanNothingWithoutOne(string clients, bool remove)
    {
        using var workspace = new TestWorkspace();
        var none = Setup(workspace).Plan(clients, remove: remove);
        Assert.DoesNotContain(none.Actions, action => action.Description.Contains("tray start task", StringComparison.Ordinal));

        Leave(workspace);
        var plan = Setup(workspace).Plan(clients, remove: remove);
        Assert.Contains(plan.Actions, action => action.Description.Contains("tray start task left by an earlier version", StringComparison.Ordinal));
    }

    [Fact]
    public void AFailedRemovalKeepsTheRecordAndAnyRetrySucceeds()
    {
        using var workspace = new TestWorkspace();
        Leave(workspace);
        var plan = Setup(workspace, Exit(workspace, 3)).Plan("both", remove: true);
        var error = Assert.Throws<IOException>(() => plan.Apply(workspace.Paths));
        Assert.Contains("could not be removed", error.Message);
        Assert.True(File.Exists(HookStartTaskSetup.RecordPath(workspace.Paths.Root)));

        Setup(workspace, Exit(workspace, 0)).Plan("both", remove: true).Apply(workspace.Paths);
        Assert.False(File.Exists(HookStartTaskSetup.RecordPath(workspace.Paths.Root)));
    }

    // Runs the real unregister script with Get-ScheduledTask replaced by a function that fails the way the test says.
    private static int RunUnregister(TestWorkspace workspace, string lookup)
    {
        var script = lookup + "\n" + HookStartTaskSetup.UnregisterScript(HookStartTaskSetup.TaskPath(workspace.Paths.Root, Folder));
        var file = Path.Combine(workspace.Root, "unregister-" + Guid.NewGuid().ToString("N") + ".ps1");
        File.WriteAllText(file, script);
        var start = new System.Diagnostics.ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", file })
        {
            start.ArgumentList.Add(argument);
        }
        using var process = System.Diagnostics.Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        Assert.True(process.WaitForExit(60000));
        return process.ExitCode;
    }

    [Fact]
    public void OnlyAGenuineNotFoundCountsAsRemovedAndAnyOtherLookupFailureExitsNonZero()
    {
        using var workspace = new TestWorkspace();
        var notFound = "function Get-ScheduledTask { [CmdletBinding()] param($TaskName, $TaskPath) if (-not $TaskName) { return } $PSCmdlet.ThrowTerminatingError([System.Management.Automation.ErrorRecord]::new([Exception]::new('none'), 'NotFound', [System.Management.Automation.ErrorCategory]::ObjectNotFound, $TaskName)) }";
        Assert.Equal(0, RunUnregister(workspace, notFound));

        // A scheduler that is not available is not a missing task, so the script must not claim it is gone.
        var broken = "function Get-ScheduledTask { [CmdletBinding()] param($TaskName, $TaskPath) if (-not $TaskName) { return } throw 'the scheduler is not available' }";
        Assert.NotEqual(0, RunUnregister(workspace, broken));
    }
}
