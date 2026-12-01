using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BellTower.Tray.Shell;
using Xunit;
using static BellTower.Tests.Tray.Shell.ShellFixtures;

namespace BellTower.Tests.Tray.Shell;

public sealed class AppWindowSmokeTests
{
    // One smoke check that the compiled XAML loads and renders on an STA thread without a WPF Application object.
    [Fact]
    public void TheWindowLoadsWithItsPagesAndTheFluentTheme()
    {
        using var workspace = new BellTower.Tests.Testing.TestWorkspace();
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var shell = NewShell(workspace);
                shell.Sessions.Apply([Card("claude", "one", Kind.Question), Card("codex", "two", Kind.Idle)], Now);
                var window = new AppWindow(shell, "Bell Tower test")
                {
                    ShowActivated = false,
                    WindowStartupLocation = WindowStartupLocation.Manual,
                    Left = -20000,
                    Top = -20000
                };
                window.Show();
                window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
                Assert.Null(System.Windows.Application.Current);
                Assert.IsType<System.Windows.Media.SolidColorBrush>(window.FindResource("TextFillColorSecondaryBrush"));
                var list = (System.Windows.Controls.ListBox)((Grid)window.Content).Children[0];
                Assert.Equal(6, list.Items.Count);
                foreach (var page in shell.Pages)
                {
                    shell.Select(page.Page);
                    window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
                }
                shell.Select(AppPage.Sessions);
                shell.Sessions.OpenDetail("claude:one");
                window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
                window.Exit();
            }
            catch (Exception error)
            { failure = error; }
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "Window check timed out.");
        if (failure is not null)
        { ExceptionDispatchInfo.Capture(failure).Throw(); }
    }
}
