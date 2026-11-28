using BellTower.Distribution;
using BellTower.IO;
using BellTower.Tests.Testing;
using BellTower.Updates;
using Xunit;

namespace BellTower.Tests.Updates;

// Automatic cleanup is the only payload removal.
public sealed class PayloadRetentionTests
{
    private static readonly ReleaseBuild Dev = new("dev", "b74a12b", false, new DateTimeOffset(2026, 10, 24, 21, 30, 0, TimeSpan.Zero), "0.1.11");

    [Fact]
    public void CleanupKeepsTheSelectedVersionTheNewestStableReleaseAndLeasedVersionsAndRemovesTheRest()
    {
        using var workspace = new TestWorkspace();
        var installation = Create(workspace, "0.1.9042", "0.1.9041", "0.1.10", "0.1.11", "0.1.9");
        using (installation.Lease("0.1.9"))
        {
            UpdateTransaction.Cleanup(installation);
        }

        Assert.Equal(["0.1.11", "0.1.9", "0.1.9042"], Versions(installation));
    }

    [Fact]
    public void CleanupKeepsTheOriginalAndTargetOfARunningTransaction()
    {
        using var workspace = new TestWorkspace();
        var installation = Create(workspace, "0.1.9042", "0.1.9041", "0.1.9040", "0.1.11");
        WritePending(installation, workspace, "0.1.9042", "0.1.9041");

        UpdateTransaction.Cleanup(installation);

        Assert.Equal(["0.1.11", "0.1.9041", "0.1.9042"], Versions(installation));
    }

    [Fact]
    public void CleanupRemovesUpdateFoldersExceptThePendingOne()
    {
        using var workspace = new TestWorkspace();
        var installation = Create(workspace, "0.1.11");
        var pending = WritePending(installation, workspace, "0.1.11", "0.1.11");
        var stale = Directory.CreateDirectory(Path.Combine(installation.Root, "updates", Guid.NewGuid().ToString("N"))).FullName;
        UpdateTransaction.Cleanup(installation);

        Assert.False(Directory.Exists(stale));
        Assert.True(Directory.Exists(Path.GetDirectoryName(UpdateTransaction.PlanPath(installation, pending.Id))));
    }

    private static string[] Versions(Installation installation) =>
        Directory.GetDirectories(Path.Combine(installation.Root, "versions")).Select(path => new DirectoryInfo(path).Name).Order().ToArray();

    private static Installation Create(TestWorkspace workspace, string selected, params string[] versions)
    {
        var root = Path.Combine(workspace.Root, "install");
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, "bell-tower.exe"), "launcher");
        DistributionJson.Write(Path.Combine(root, "installation.json"), new InstallationManifest());
        foreach (var version in new[] { selected }.Concat(versions).Distinct())
        {
            var directory = Path.Combine(root, "versions", version);
            Directory.CreateDirectory(directory);
            var files = new Dictionary<string, string>();
            foreach (var name in new[] { "bell-tower.exe", $"bell-tower-focus-{version}.vsix", "README.md", "bell-tower-ingress.exe" })
            {
                File.WriteAllText(Path.Combine(directory, name), name + version);
                files[name] = Installation.Hash(Path.Combine(directory, name));
            }
            DistributionJson.Write(Path.Combine(directory, "release.json"), new ReleaseContract(version, Files: files, Build: ReleaseContract.IsDevVersion(version) ? Dev : null));
        }
        DistributionJson.Write(Path.Combine(root, "current.json"), new VersionSelection(selected));
        return new Installation(root);
    }

    private static UpdatePlan WritePending(Installation installation, TestWorkspace workspace, string original, string target)
    {
        var plan = new UpdatePlan(Guid.NewGuid().ToString("N"), new string('a', 64), installation.Root, workspace.Paths.Root, original, target, "", DateTimeOffset.UtcNow,
            ProcessProbe.Identify(Environment.ProcessId)!, false);
        DistributionJson.Write(UpdateTransaction.PlanPath(installation, plan.Id), plan);
        DistributionJson.Write(Path.Combine(installation.Root, "updates", "pending.json"), plan);
        return plan;
    }
}
