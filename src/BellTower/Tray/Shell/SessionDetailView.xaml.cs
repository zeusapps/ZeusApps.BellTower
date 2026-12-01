using System.Windows;
using System.Windows.Input;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using UserControl = System.Windows.Controls.UserControl;

namespace BellTower.Tray.Shell;

public partial class SessionDetailView : UserControl
{
    public SessionDetailView() => InitializeComponent();

    public event Action? BackRequested;

    private void Back_Click(object sender, RoutedEventArgs e) => BackRequested?.Invoke();

    private void View_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && !e.Handled)
        {
            e.Handled = true;
            BackRequested?.Invoke();
        }
    }
}
