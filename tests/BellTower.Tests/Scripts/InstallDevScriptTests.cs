using System.Diagnostics;
using Xunit;

namespace BellTower.Tests.Scripts;

// The one behavior the wrapper owns: it refuses a package that was not built from HEAD before it runs any bell-tower command.
public sealed class InstallDevScriptTests : IDisposable
{
    private readonly string root = ProjectRoot();
    private readonly string work;

    public InstallDevScriptTests()
    {
        work = Path.Combine(root, "artifacts", "unit-tests", "install-dev-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
    }

    public void Dispose() => Directory.Delete(work, true);

    [Fact]
    public async Task SwitchRefusesAPackageBuiltFromAnotherCommit()
    {
        var package = Path.Combine(work, "bell-tower-0.1.9001-win-x64.zip");
        File.WriteAllText(package, "package");
        File.WriteAllText(Path.Combine(work, "bell-tower-0.1.9001-win-x64.release.json"), """{"contract":{"version":"0.1.9001","build":{"channel":"dev","commit":"0000000"}}}""");
        var installation = Path.Combine(work, "install");
        Directory.CreateDirectory(installation);
        File.WriteAllText(Path.Combine(installation, "bell-tower.exe"), "launcher that must never run");

        var shell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PowerShell", "7", "pwsh.exe");
        var start = new ProcessStartInfo(File.Exists(shell) ? shell : "pwsh") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true, WorkingDirectory = root };
        foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", Path.Combine(root, "scripts", "install-dev.ps1"), "-Action", "Switch", "-Package", package, "-InstallationRoot", installation })
        {
            start.ArgumentList.Add(argument);
        }
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains("Stale build", await output + await error);
    }

    private static string ProjectRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ZeusApps.BellTower.slnx")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new InvalidOperationException("Project root missing.");
    }
}
