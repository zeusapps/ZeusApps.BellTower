using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray.Shell;

public sealed class TrayMenuTests
{
    [Fact]
    public void TheMenuListsOnlyTheShortItemsAndShowsTheUpdateItemWhileAnOfferExists()
    {
        string? offer = null;
        var muted = false;
        var calls = new List<string>();
        using var exit = new ToolStripMenuItem("Exit");
        var menu = new TrayMenu(() => calls.Add("open"), () => calls.Add("updates"), () => offer, () => muted, value => calls.Add("mute " + value), () => calls.Add("test"), exit);
        menu.Refresh();
        var visible = () => menu.Menu.Items.OfType<ToolStripMenuItem>().Where(item => item.Available).Select(item => item.Text).ToArray();
        Assert.Equal(["Open Bell Tower", "Mute", "Test sound", "Exit"], visible());
        Assert.True(menu.Menu.Items[0].Font.Bold);
        offer = "0.2.0";
        muted = true;
        menu.Refresh();
        Assert.Equal(["Open Bell Tower", "Update 0.2.0 available", "Mute", "Test sound", "Exit"], visible());
        Assert.True(((ToolStripMenuItem)menu.Menu.Items[3]).Checked);
        menu.Menu.Items[1].PerformClick();
        menu.Menu.Items[0].PerformClick();
        Assert.Equal(["updates", "open"], calls);
    }
}
