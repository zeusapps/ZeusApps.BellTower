using BellTower.Tests.Testing;
using BellTower.Tray.Shell;
using Xunit;
using static BellTower.Tests.Tray.Shell.ShellFixtures;

namespace BellTower.Tests.Tray.Shell;

public sealed class ShellViewModelTests
{
    [Fact]
    public void AMessageForOnePageDoesNotChangeAnotherPage()
    {
        using var workspace = new TestWorkspace();
        var shell = NewShell(workspace);
        var raised = 0;
        shell.RaiseRequested += () => raised++;
        shell.Show(AppPage.Sessions, "Navigated");
        shell.Show(AppPage.Updates, "Update failed", raise: true);
        Assert.Equal("Navigated", shell.PageOf(AppPage.Sessions).Status);
        Assert.Equal("Update failed", shell.PageOf(AppPage.Updates).Status);
        Assert.Equal("", shell.PageOf(AppPage.Sound).Status);
        Assert.Equal(AppPage.Updates, shell.Current.Page);
        Assert.Equal(1, raised);
        Assert.Equal(["Sessions", "Sound", "Reminders", "Strip", "Terminals", "Updates", "About"], shell.Pages.Select(page => page.Title));
        Assert.Equal(["", "", "", "", "", "", ""], shell.Pages.Select(page => page.Glyph));
    }

    [Fact]
    public void OpenInWindowShowsTheSessionDetailOnTheSessionsPageAndRaisesTheWindow()
    {
        using var workspace = new TestWorkspace();
        var shell = NewShell(workspace);
        shell.Sessions.Apply([Card("claude", "one", Kind.Question), Card("codex", "two", Kind.Question)], Now);
        shell.Select(AppPage.Strip);
        var raised = 0;
        shell.RaiseRequested += () => raised++;
        shell.OpenSession("codex:two");
        Assert.Equal(AppPage.Sessions, shell.Current.Page);
        Assert.Equal("codex:two", shell.Sessions.Detail?.Key);
        Assert.Equal(1, raised);
    }
}
