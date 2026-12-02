using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class StripOrientationConfigTests
{
    [Fact]
    public void OrientationRoundTripsAsAWordAndAnAbsentKeyReadsAsHorizontal()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        File.WriteAllText(workspace.Paths.Config, "{\"voice\":false}");
        Assert.Equal(StripOrientation.Horizontal, store.Read().StripOrientation);
        store.Update(config => config.StripOrientation = StripOrientation.Vertical);
        Assert.Contains("\"stripOrientation\": \"vertical\"", File.ReadAllText(workspace.Paths.Config), StringComparison.Ordinal);
        var reread = new ConfigStore(workspace.Paths).Read();
        Assert.Equal(StripOrientation.Vertical, reread.StripOrientation);
        Assert.False(reread.Voice);
    }
}
