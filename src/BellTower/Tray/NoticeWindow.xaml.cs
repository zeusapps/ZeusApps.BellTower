using System.Windows.Threading;

namespace BellTower.Tray;

/// <summary>
/// A short message that never takes focus, shown next to the clicked chip (or the application window or strip) for every click that
/// needs a reason. Clicking it or waiting a few seconds hides it.
/// </summary>
public partial class NoticeWindow : NonActivatingWindow
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(8);
    private readonly DispatcherTimer hide = new() { Interval = Lifetime };

    public NoticeWindow()
    {
        InitializeComponent();
        hide.Tick += (_, _) => Dismiss();
    }

    public string MessageText => Message.Text;

    /// <summary>The lifetime timer is running while the notice is meant to be visible.</summary>
    public bool Expiring => hide.IsEnabled;

    /// <summary>Hides the notice and stops its timer; used by a click and by the lifetime timer.</summary>
    public void Dismiss()
    {
        hide.Stop();
        Hide();
    }

    /// <summary>Shows the text below the anchor, or above it when there is no room below, inside the anchor's screen.</summary>
    public void ShowNotice(string text, System.Drawing.Rectangle anchor)
    {
        Message.Text = text;
        var area = System.Windows.Forms.Screen.FromRectangle(anchor).WorkingArea;
        var location = Place(anchor, DesiredPixelSize(), area);
        MoveTo(location.X, location.Y);
        Present();
        hide.Stop();
        hide.Start();
    }

    public static System.Drawing.Point Place(System.Drawing.Rectangle anchor, System.Drawing.Size size, System.Drawing.Rectangle area)
    {
        var below = anchor.Bottom + 6;
        var top = below + size.Height <= area.Bottom ? below : Math.Max(area.Top, anchor.Top - size.Height - 6);
        var left = Math.Clamp(anchor.Left, area.Left, Math.Max(area.Left, area.Right - size.Width));
        return new System.Drawing.Point(left, top);
    }

    private void Clicked(object sender, System.Windows.Input.MouseButtonEventArgs e) => Dismiss();
}
