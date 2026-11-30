using BellTower.IO;
using BellTower.Tests.Testing;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class AutomaticUpdateSettingTests
{
    [Fact]
    public void TheTrayCheckboxFlipsUpdatesEnabledAndKeepsOtherConfiguration()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        Directory.CreateDirectory(Path.GetDirectoryName(workspace.Paths.Config)!);
        File.WriteAllText(workspace.Paths.Config, """{"muted":true,"future":{"kept":1},"updates":{"enabled":true,"later":2}}""");
        TrayApplication.SetAutomaticUpdates(store, false);
        var off = File.ReadAllText(workspace.Paths.Config);
        Assert.False(store.Read().Updates.Enabled);
        Assert.True(store.Read().Muted);
        Assert.Contains("\"future\"", off);
        Assert.Contains("\"later\"", off);
        TrayApplication.SetAutomaticUpdates(store, true);
        Assert.True(new ConfigStore(workspace.Paths).Read().Updates.Enabled);
    }
}
