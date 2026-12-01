using System.Windows;
using System.Windows.Input;
using Button = System.Windows.Controls.Button;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;
using UserControl = System.Windows.Controls.UserControl;

namespace BellTower.Tray.Shell;

public partial class SessionsPage : UserControl
{
    public SessionsPage()
    {
        InitializeComponent();
        DetailView.BackRequested += () =>
        {
            if (DataContext is SessionsViewModel page)
            { page.TryCloseDetail(ConfirmDiscard); }
        };
    }

    private bool ConfirmDiscard() => MessageBox.Show(Window.GetWindow(this), "You have unsaved changes. Discard them?", "Bell Tower",
        MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    // Enter on a focused card goes to its session; Enter on a button inside the card is handled by the button first.
    private void Card_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && !e.Handled && sender is FrameworkElement { DataContext: SessionCardViewModel card })
        {
            e.Handled = true;
            card.GoCommand.Execute(null);
        }
    }

    // A click focuses the card so Enter works; a double-click goes to the session.
    private void Card_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: SessionCardViewModel card } element)
        { return; }
        if (!InsideButton(e.OriginalSource as DependencyObject))
        {
            element.Focus();
            if (e.ClickCount == 2)
            { card.GoCommand.Execute(null); }
        }
    }

    private static bool InsideButton(DependencyObject? source)
    {
        while (source is System.Windows.Media.Visual or System.Windows.Media.Media3D.Visual3D)
        {
            if (source is Button)
            { return true; }
            source = System.Windows.Media.VisualTreeHelper.GetParent(source);
        }
        return false;
    }
}
