using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using BellTower.Distribution;
using BellTower.IO;
using BellTower.Setup;
using BellTower.Tests.Testing;
using BellTower.Tray;
using BellTower.Updates;
using Xunit;

namespace BellTower.Tests.Updates;

// Activation of the switching transaction with the real launcher, payloads and coordinator, on disposable installation and data. Both payloads are copies of this
// build (the CLI of the selected one stages the switch, the coordinator of the target runs it); only their ingress files differ, so the stable ingress shows which
// version a switch selected.
public sealed class SwitchProcessTests : IDisposable
{
    private const string Old = "0.0.1";
    private static readonly string Newer = BellTower.Cli.ApplicationInfo.Version;
    private readonly TestWorkspace workspace = new();
    private readonly string install;
    private readonly string codexHome;

    public SwitchProcessTests()
    {
        install = Path.Combine(workspace.Root, "install");
        codexHome = Directory.CreateDirectory(Path.Combine(workspace.Root, "codex-home")).FullName;
        // Silent and offline: nothing here may play audio or reach the network.
        new ConfigStore(workspace.Paths).Update(config => { config.Muted = true; config.Updates.Enabled = false; });
    }

    public void Dispose()
    {
        if (new TrayController(workspace.Paths).IsRunning())
        {
            Run(Path.Combine(install, "bell-tower.exe"), "exit");
            WaitFor(() => !new TrayController(workspace.Paths).IsRunning());
        }
        StandIns.KillUnder(install);
        workspace.Dispose();
    }

    // The commands wait for the whole transaction and exit non-zero unless the version is active.
    [Fact]
    public void UpdateFromInstallsSelectsAndSwapsTheStableIngress()
    {
        var installation = CreateInstallation(Old);
        PlaceStableIngress(Old);
        var package = BuildPackage(Newer);

        Assert.Equal(0, Run(Path.Combine(installation.Payload(Old), "bell-tower.exe"), "update", "--from", package));

        Assert.Equal("activated", Outcome(installation).State);
        Assert.Equal((Newer, Old), (installation.Selection().Version, installation.Selection().Previous));
        Assert.Equal(IngressBytes(Newer), File.ReadAllBytes(StableIngress.PathIn(workspace.Paths.Root)));
    }

    [Fact]
    public void UseSelectsAnOlderInstalledVersionAndSwapsTheStableIngressBack()
    {
        var installation = CreateInstallation(Old, Newer);
        DistributionJson.Write(installation.SelectionPath, new VersionSelection(Newer));
        PlaceStableIngress(Newer);

        Assert.Equal(0, Run(Path.Combine(installation.Payload(Newer), "bell-tower.exe"), "use", Old));

        Assert.Equal("activated", Outcome(installation).State);
        Assert.Equal((Old, Newer), (installation.Selection().Version, installation.Selection().Previous));
        Assert.Equal(IngressBytes(Old), File.ReadAllBytes(StableIngress.PathIn(workspace.Paths.Root)));
        Assert.True(Directory.Exists(installation.Payload(Newer)));
    }

    // The swap is made to fail by holding the stable file open without delete sharing. A failed activation is handled like a tray that never becomes ready.
    // The selected version is the one whose compiled version a restarted tray reports, so its readiness check can pass. The target is the newest stable
    // release, which the tray's own cleanup keeps.
    [Fact]
    public void AFailedSwitchSelectsThePreviousVersionAgainAndRestartsItsTray()
    {
        var installation = CreateInstallation(Newer, "9.9.9");
        var stable = PlaceStableIngress(Newer);
        using var tray = StartTray(installation);
        WaitFor(new TrayController(workspace.Paths).IsRunning);
        using var hold = new FileStream(stable, FileMode.Open, FileAccess.Read, FileShare.Read);

        Assert.NotEqual(0, Run(Path.Combine(installation.Payload(Newer), "bell-tower.exe"), "use", "9.9.9"));

        Assert.Equal("rolled-back", Outcome(installation).State);
        Assert.Equal(Newer, installation.Selection().Version);
        Assert.Equal(IngressBytes(Newer), File.ReadAllBytes(stable));
        WaitFor(new TrayController(workspace.Paths).IsRunning);
    }

    private Installation CreateInstallation(params string[] versions)
    {
        Directory.CreateDirectory(install);
        var output = new DirectoryInfo(AppContext.BaseDirectory);
        var launcher = Path.Combine(Repository(), "src", "BellTower.Launcher", "bin", output.Parent!.Name, output.Name);
        CopyDirectory(launcher, install);
        DistributionJson.Write(Path.Combine(install, "installation.json"), new InstallationManifest());
        foreach (var version in versions)
        {
            AddPayload(Path.Combine(install, "versions", version), version);
        }
        DistributionJson.Write(Path.Combine(install, "current.json"), new VersionSelection(versions[0]));
        return new Installation(install);
    }

    // The copies are never opened by the test: their hashes are those of the immutable build output, so nothing that scans or locks a fresh copy can fail it.
    private static readonly Lazy<Dictionary<string, string>> BuildHashes = new(() =>
    {
        var source = Path.GetDirectoryName(BuiltApplication.Executable)!;
        return Directory.GetFiles(source, "*", SearchOption.AllDirectories).ToDictionary(path => Path.GetRelativePath(source, path).Replace('\\', '/'), Installation.Hash, StringComparer.Ordinal);
    });

    private static void AddPayload(string payload, string version)
    {
        CopyDirectory(Path.GetDirectoryName(BuiltApplication.Executable)!, payload);
        var vsix = Encoding.UTF8.GetBytes("fixture");
        File.WriteAllBytes(Path.Combine(payload, "bell-tower-ingress.exe"), IngressBytes(version));
        File.WriteAllBytes(Path.Combine(payload, $"bell-tower-focus-{version}.vsix"), vsix);
        var files = new Dictionary<string, string>(BuildHashes.Value, StringComparer.Ordinal)
        {
            ["bell-tower-ingress.exe"] = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(IngressBytes(version))),
            [$"bell-tower-focus-{version}.vsix"] = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(vsix))
        };
        DistributionJson.Write(Path.Combine(payload, "release.json"), new ReleaseContract(version, Capture: 1, AttachmentHealth: 1, Files: files));
    }

    // A local package as scripts/package.ps1 lays it out: the stable launcher, installation.json, current.json and versions/<version>, with its sidecars.
    private string BuildPackage(string version)
    {
        var stage = Path.Combine(workspace.Root, "package-source");
        Directory.CreateDirectory(stage);
        File.WriteAllText(Path.Combine(stage, "bell-tower.exe"), "launcher");
        DistributionJson.Write(Path.Combine(stage, "installation.json"), new InstallationManifest());
        DistributionJson.Write(Path.Combine(stage, "current.json"), new VersionSelection(version));
        AddPayload(Path.Combine(stage, "versions", version), version);
        var contract = DistributionJson.Read<ReleaseContract>(Path.Combine(stage, "versions", version, "release.json"));
        var archive = Path.Combine(workspace.Root, contract.PackageName);
        ZipFile.CreateFromDirectory(stage, archive, CompressionLevel.NoCompression, false);
        var hash = Installation.Hash(archive);
        File.WriteAllText(archive + ".sha256", hash + "  " + contract.PackageName);
        DistributionJson.Write(archive[..^4] + ".release.json", new ReleaseOffer(contract, hash));
        return archive;
    }

    private static byte[] IngressBytes(string version) => Encoding.UTF8.GetBytes("ingress of " + version);

    private string PlaceStableIngress(string version)
    {
        var path = StableIngress.PathIn(workspace.Paths.Root);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, IngressBytes(version));
        return path;
    }

    private Process StartTray(Installation installation)
    {
        var start = new ProcessStartInfo(Path.Combine(installation.Payload(installation.Selection().Version), "bell-tower.exe")) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        StandIns.ScrubEnvironment(start, workspace);
        start.Environment["CODEX_HOME"] = codexHome;
        foreach (var argument in new[] { "tray", "--silent", "--data-dir", workspace.Paths.Root })
        {
            start.ArgumentList.Add(argument);
        }
        var process = Process.Start(start)!;
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        return process;
    }

    // Not redirected: the coordinator and the tray it restarts inherit the command's handles and would hold a pipe open until they exit.
    private int Run(string executable, params string[] arguments)
    {
        var start = new ProcessStartInfo(executable) { UseShellExecute = false, CreateNoWindow = true };
        StandIns.ScrubEnvironment(start, workspace);
        start.Environment["CODEX_HOME"] = codexHome;
        foreach (var argument in new[] { "--data-dir", workspace.Paths.Root }.Concat(arguments))
        {
            start.ArgumentList.Add(argument);
        }
        using var process = Process.Start(start)!;
        Assert.True(process.WaitForExit((int)StandIns.Deadline.TotalMilliseconds * 4), "bell-tower did not finish.");
        return process.ExitCode;
    }

    private static UpdateOutcome Outcome(Installation installation) => DistributionJson.Read<UpdateOutcome>(UpdateTransaction.OutcomePath(installation));

    private static void WaitFor(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + StandIns.Deadline * 2;
        while (!condition() && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(50);
        }
        Assert.True(condition(), "The expected state was not reached.");
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var file in Directory.GetFiles(source))
        {
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
        }
        foreach (var directory in Directory.GetDirectories(source))
        {
            CopyDirectory(directory, Path.Combine(destination, Path.GetFileName(directory)));
        }
    }

    private static string Repository()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ZeusApps.BellTower.slnx")))
        {
            directory = directory.Parent;
        }
        return directory!.FullName;
    }
}
