using System.Text;
using BellTower.Distribution;
using BellTower.Setup;
using BellTower.Tests.Testing;
using BellTower.Updates;
using Xunit;

namespace BellTower.Tests.Updates;

// The planning half of the one switching transaction (update --from, use) and the stable ingress file, without starting processes.
// The activation itself runs in SwitchProcessTests.
public sealed class SwitchTests
{
    [Fact]
    public void UpdateFromRefusesAVersionThatIsAlreadyInstalledAndNamesUse()
    {
        using var workspace = new TestWorkspace();
        var installation = DistributionTests.CreateInstallation(Path.Combine(workspace.Root, "install"), "0.1.9001");
        var offer = new ReleaseOffer(new ReleaseContract("0.1.9001"), new string('a', 64));

        var error = Assert.Throws<IOException>(() => UpdateTransaction.StageLocal(installation, workspace.Paths, "not-read.zip", offer));

        Assert.Contains("bell-tower use 0.1.9001", error.Message);
    }

    [Theory]
    [InlineData("0.1.7", "is not installed")]
    [InlineData("0.1.8", "is already selected")]
    public void UseRefusesAnUninstalledAndTheSelectedVersion(string version, string reason)
    {
        using var workspace = new TestWorkspace();
        var installation = DistributionTests.CreateInstallation(Path.Combine(workspace.Root, "install"), "0.1.8");

        var error = Assert.Throws<IOException>(() => UpdateTransaction.StageUse(installation, workspace.Paths, version));

        Assert.Contains(reason, error.Message);
        Assert.False(File.Exists(Path.Combine(installation.Root, "updates", "pending.json")));
    }

    [Fact]
    public void UseVerifiesTheInstalledPayloadBeforePlanning()
    {
        using var workspace = new TestWorkspace();
        var installation = DistributionTests.CreateInstallation(Path.Combine(workspace.Root, "install"), "0.1.8");
        DistributionTests.AddPayload(installation.Root, "0.1.7");
        var plan = UpdateTransaction.StageUse(installation, workspace.Paths, "0.1.7");
        Assert.Equal(("0.1.8", "0.1.7"), (plan.Original, plan.Target));
        File.Delete(Path.Combine(installation.Root, "updates", "pending.json"));

        File.WriteAllText(Path.Combine(installation.Payload("0.1.7"), "README.md"), "changed");

        Assert.Throws<InvalidDataException>(() => UpdateTransaction.StageUse(installation, workspace.Paths, "0.1.7"));
    }

    [Fact]
    public void TheStableIngressTakesTheSelectedVersionsBytesAndSwapsBack()
    {
        using var workspace = new TestWorkspace();
        var target = StableIngress.PathIn(workspace.Paths.Root);
        var older = Source(workspace, "older", "ingress of the older version");
        var newer = Source(workspace, "newer", "ingress of the newer version");

        StableIngress.Replace(target, newer);
        Assert.False(File.Exists(target)); // setup never created it

        StableIngress.Place(target, older);
        StableIngress.Replace(target, newer);
        Assert.Equal(File.ReadAllBytes(newer), File.ReadAllBytes(target));
        StableIngress.Replace(target, older);
        Assert.Equal(File.ReadAllBytes(older), File.ReadAllBytes(target));
        Assert.Equal([target], Directory.GetFiles(Path.GetDirectoryName(target)!));
    }

    private static string Source(TestWorkspace workspace, string name, string content)
    {
        var path = Path.Combine(workspace.Root, name + ".exe");
        File.WriteAllText(path, content, Encoding.UTF8);
        return path;
    }
}
