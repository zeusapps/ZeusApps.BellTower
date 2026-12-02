using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace BellTower.Tray;

/// <summary>
/// The base of the strip, the detail card and the notice: a transparent borderless WPF window that is topmost from creation and never
/// takes the keyboard. Topmost comes from the extended style, not from the WPF <c>Topmost</c> property: that property re-positions
/// without SWP_NOACTIVATE and can activate the window, taking the keyboard from the terminal the user just focused. Position goes
/// through <see cref="MoveTo"/> in device pixels. Controls inside must not take focus (Focusable false).
/// </summary>
public class NonActivatingWindow : Window
{
    public const int WsExTopmost = 0x00000008;
    public const int WsExToolWindow = 0x00000080;
    public const int WsExNoActivate = 0x08000000;
    private const int GwlExStyle = -20;
    private const int WmMouseActivate = 0x0021;
    private const int MaNoActivate = 3;
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoActivate = 0x0010;
    private static readonly IntPtr HwndTopmost = new(-1);

    public NonActivatingWindow()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        ResizeMode = ResizeMode.NoResize;
        Focusable = false;
        SourceInitialized += (_, _) => Initialize();
    }

    /// <summary>The window's extended style bits as created.</summary>
    public int ExtendedStyle => GetWindowLong(Handle, GwlExStyle);

    public IntPtr Handle => new WindowInteropHelper(this).EnsureHandle();

    /// <summary>The scale from device-independent units to device pixels at the window's current DPI.</summary>
    public double PixelScale => System.Windows.Media.VisualTreeHelper.GetDpi(this).DpiScaleX;

    /// <summary>Moves the window's top-left corner to a screen pixel without activating or resizing it, keeping it topmost.</summary>
    public void MoveTo(int x, int y)
    {
        if (!IsVisible)
        {
            // Showing a window places it from Left and Top, so a window moved before it is shown must say so there too.
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = x / PixelScale;
            Top = y / PixelScale;
        }

        SetWindowPos(Handle, HwndTopmost, x, y, 0, 0, SwpNoSize | SwpNoActivate);
    }

    /// <summary>The window's bounds in screen pixels (WinForms coordinates).</summary>
    public System.Drawing.Rectangle PixelBounds() =>
        GetWindowRect(Handle, out var rect) ? System.Drawing.Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom) : System.Drawing.Rectangle.Empty;

    /// <summary>The window's size in pixels for its current content, measured before it is shown.</summary>
    public System.Drawing.Size DesiredPixelSize()
    {
        _ = Handle;
        if (Content is UIElement content)
        {
            content.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
            var scale = PixelScale;
            return new((int)Math.Ceiling(content.DesiredSize.Width * scale), (int)Math.Ceiling(content.DesiredSize.Height * scale));
        }

        return System.Drawing.Size.Empty;
    }

    /// <summary>Shows the window without activating it, once its position is set.</summary>
    public void Present()
    {
        if (!IsVisible)
        {
            var bounds = PixelBounds();
            Show();
            // The first layout may have changed the size; the caller's SizeChanged handling re-places it.
            MoveTo(bounds.X, bounds.Y);
        }
    }

    private void Initialize()
    {
        var handle = new WindowInteropHelper(this).Handle;
        SetWindowLong(handle, GwlExStyle, GetWindowLong(handle, GwlExStyle) | WsExNoActivate | WsExToolWindow | WsExTopmost);
        // The topmost bit is owned by the window manager: only a topmost Z-order request keeps it.
        SetWindowPos(handle, HwndTopmost, 0, 0, 0, 0, SwpNoSize | SwpNoMove | SwpNoActivate);
        HwndSource.FromHwnd(handle)?.AddHook(WindowProc);
    }

    protected virtual IntPtr OnMessage(int message, IntPtr wParam, IntPtr lParam, ref bool handled) => IntPtr.Zero;

    private IntPtr WindowProc(IntPtr window, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == WmMouseActivate)
        {
            handled = true;
            return new IntPtr(MaNoActivate);
        }

        return OnMessage(message, wParam, lParam, ref handled);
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

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr window, int index, int value);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
}
