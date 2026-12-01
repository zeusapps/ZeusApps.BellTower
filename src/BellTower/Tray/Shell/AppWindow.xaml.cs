using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using BellTower.Hosts;

namespace BellTower.Tray.Shell;

// The one application window. It lives on the tray's WinForms STA thread; closing hides it so monitoring and the tray keep running.
public partial class AppWindow : Window
{
    private bool exiting;
    private readonly WindowActivator activator = new(new NativeWindowActivationApi());

    public AppWindow(ShellViewModel shell, string title)
    {
        InitializeComponent();
        DataContext = shell;
        Title = title;
        // Typing and Tab need WPF's keyboard messages routed through the WinForms message loop that runs this thread.
        System.Windows.Forms.Integration.ElementHost.EnableModelessKeyboardInterop(this);
    }

    public void Raise()
    {
        var handle = new WindowInteropHelper(this).EnsureHandle();
        if (!IsVisible)
        { Show(); }
        else if (WindowState == WindowState.Minimized)
        { WindowState = WindowState.Normal; }
        // A plain Show and Activate leave the window behind when Windows declines the foreground request, so the shared helper
        // lifts it above other windows as the fallback.
        activator.Raise(handle, () =>
        {
            Topmost = true;
            Topmost = false;
        });
    }

    // Window bounds in screen pixels (WinForms coordinates), used to place notices next to this window.
    public System.Drawing.Rectangle PixelBounds()
    {
        var handle = new WindowInteropHelper(this).Handle;
        return handle != IntPtr.Zero && GetWindowRect(handle, out var rect)
            ? System.Drawing.Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom) : System.Drawing.Rectangle.Empty;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (exiting)
        { return; }
        e.Cancel = true;
        Hide();
    }

    // The tray is exiting: really close the window.
    public void Exit()
    {
        exiting = true;
        Close();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr window, out NativeRect rect);
}
