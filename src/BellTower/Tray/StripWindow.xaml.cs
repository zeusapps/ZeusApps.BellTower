using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BellTower.Core;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Point = System.Windows.Point;

namespace BellTower.Tray;

/// <summary>Where a card opens from: the hovered element's screen rectangle and how the strip sits, so the card can open away from the anchored edge.</summary>
public sealed record CardAnchor(System.Drawing.Rectangle Source, StripCorner Corner, StripOrientation Orientation);

/// <summary>The strip's measured lengths along its axis, including spacing, and the fixed length of its surface and margins.</summary>
public sealed record StripLengths(IReadOnlyList<ChipLengths> Chips, double Handle, double Overflow, double Chrome);

public sealed class AxisConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is StripOrientation.Vertical ? System.Windows.Controls.Orientation.Vertical : System.Windows.Controls.Orientation.Horizontal;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}

/// <summary>
/// The attention strip: a bell handle, the chips on one line and a +N element, over a view model that owns everything it shows. The
/// window measures each chip at the three densities only when chips or text change, asks the view model to fit them, keeps its anchored
/// corner fixed as it resizes and reports hover so a detail card can open.
/// </summary>
public partial class StripWindow : NonActivatingWindow
{
    private const double ScreenMargin = 20;
    private readonly StripViewModel model;
    private readonly HashSet<ChipViewModel> watched = [];
    private System.Drawing.Point anchor = new(30, 30);
    private StripCorner corner;
    private bool placed;
    private bool restoring;
    private bool bellPressed;
    private bool relayout;
    private Point pressStart;
    private Dictionary<ChipViewModel, double>? slideFrom;

    public StripWindow(StripViewModel model)
    {
        this.model = model;
        InitializeComponent();
        DataContext = model;
        model.PropertyChanged += ModelChanged;
        model.LayoutInvalidated += Relayout;
        model.Chips.CollectionChanged += ChipsChanged;
        SizeChanged += (_, _) => Reposition();
        Relayout();
        SyncState();
    }

    /// <summary>Raised when the position, anchored corner or collapsed state changed and should be saved.</summary>
    public event Action<StripPosition>? PositionChanged;

    /// <summary>The pointer is over a chip: the card for it should open (after its delay).</summary>
    public event Action<ChipViewModel, CardAnchor>? ChipHovered;

    /// <summary>The pointer is over the +N element or the collapsed bell: a card listing the chips from the callback should open.</summary>
    public event Action<Func<IReadOnlyList<ChipViewModel>>, CardAnchor>? ListHovered;

    /// <summary>The pointer left the chip, the bell or the +N element.</summary>
    public event Action? HoverEnded;

    /// <summary>True from the start of a drag until the window has been moved: no card opens meanwhile.</summary>
    public bool Dragging { get; private set; }

    public StripCorner Corner => corner;

    /// <summary>Tests and the preview set this to force a fitting length (in units along the axis, including the chrome) instead of the screen's.</summary>
    public double? AvailableLength { get; set; }

    /// <summary>False keeps the window where it was put even off-screen; tests and the preview use it.</summary>
    public bool ClampToScreen { get; set; } = true;

    private bool Horizontal => model.Orientation == StripOrientation.Horizontal;

    /// <summary>Sets the saved place before the first chip shows. The point is the anchored corner's screen pixel.</summary>
    public void Restore(StripPosition? saved)
    {
        restoring = true;
        anchor = saved is null ? new(30, 30) : new(saved.X, saved.Y);
        corner = saved?.Corner ?? StripCorner.TopLeft;
        model.Collapsed = saved?.Collapsed ?? false;
        restoring = false;
        placed = true;
        ApplyCollapsed(animate: false);
        Reposition();
    }

    /// <summary>Keeps the strip reachable after the display bounds changed.</summary>
    public void Clamp()
    {
        Relayout();
        Reposition();
    }

    /// <summary>The screen rectangle of a chip's element, else of the +N element or the bell when it is hidden or collapsed, else the strip.</summary>
    public System.Drawing.Rectangle AnchorFor(string key)
    {
        var chip = model.Chips.FirstOrDefault(value => value.Key == key);
        var element = chip is null ? null : ElementFor(chip);
        if (element is { IsVisible: true } && !model.Collapsed)
        {
            return ScreenRect(element);
        }

        if (OverflowPill.IsVisible)
        {
            return ScreenRect(OverflowPill);
        }

        return IsVisible ? ScreenRect(Bell) : PixelBounds();
    }

    /// <summary>The lengths the view model fits: each active chip at the three densities, the bell and the +N element.</summary>
    public StripLengths MeasureLengths()
    {
        var chips = model.Active.Select(chip => new ChipLengths(Length(chip, StripDensity.Full), Length(chip, StripDensity.Compact), Length(chip, StripDensity.Minimal))).ToArray();
        var surface = Surface.Padding.Left + Surface.Padding.Right + Surface.BorderThickness.Left + Surface.BorderThickness.Right;
        var surfaceCross = Surface.Padding.Top + Surface.Padding.Bottom + Surface.BorderThickness.Top + Surface.BorderThickness.Bottom;
        var margin = Horizontal ? Frame.Margin.Left * 2 : Frame.Margin.Top * 2;
        var handle = Axis(Measure(Bell));
        var overflow = Axis(Measure(OverflowPill));
        return new(chips, handle, overflow, (Horizontal ? surface : surfaceCross) + margin);
    }

    private double Length(ChipViewModel chip, StripDensity density) => Axis(Measure(ChipElement.ForMeasure(chip, density)));

    private double Axis(System.Windows.Size size) => Horizontal ? size.Width : size.Height;

    private System.Windows.Size Measure(FrameworkElement element)
    {
        if (element.Parent is not null)
        {
            // A real element that may be collapsed (the +N element when nothing overflows): measure it as if shown.
            var visibility = element.Visibility;
            element.Visibility = Visibility.Hidden;
            element.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
            var size = element.DesiredSize;
            element.Visibility = visibility;
            return size;
        }

        Scratch.Children.Add(element);
        element.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
        var measured = element.DesiredSize;
        Scratch.Children.Remove(element);
        return measured;
    }

    private void Relayout()
    {
        if (relayout)
        {
            return;
        }

        relayout = true;
        try
        {
            ApplyOrientation();
            var lengths = MeasureLengths();
            model.Fit(lengths.Chips, lengths.Handle, lengths.Overflow, (AvailableLength ?? WorkingLength()) - lengths.Chrome);
            OverflowText.Text = "+" + model.OverflowCount;
            SyncState();
        }
        finally
        {
            relayout = false;
        }
    }

    private double WorkingLength()
    {
        var area = System.Windows.Forms.Screen.FromPoint(StripAnchor.Inside(anchor, corner)).WorkingArea;
        var scale = PixelScale;
        return ((Horizontal ? area.Width : area.Height) - ScreenMargin) / scale;
    }

    private void ApplyOrientation() => Layout.Orientation = Horizontal ? System.Windows.Controls.Orientation.Horizontal : System.Windows.Controls.Orientation.Vertical;

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(StripViewModel.Collapsed):
                ApplyCollapsed(animate: true);
                if (!restoring)
                {
                    RaisePosition();
                }
                break;
            case nameof(StripViewModel.BellPulseToken):
                ChipElement.PulseRing.Play(BellRing, BellRingScale, model.MotionEnabled);
                break;
            case nameof(StripViewModel.Count):
            case nameof(StripViewModel.OverflowCount):
            case nameof(StripViewModel.MostUrgentReason):
                SyncState();
                break;
        }
    }

    private void SyncState()
    {
        BellCount.Text = model.Count.ToString(CultureInfo.InvariantCulture);
        OverflowText.Text = "+" + model.OverflowCount;
        OverflowPill.Visibility = model.OverflowCount > 0 && !model.Collapsed ? Visibility.Visible : Visibility.Collapsed;
        if (model.Collapsed)
        {
            BellPaint(new SolidColorBrush(ChipElement.Parse(StripText.ReasonColor(model.MostUrgentReason))), System.Windows.Media.Brushes.White);
        }
        else
        {
            Bell.SetResourceReference(Border.BackgroundProperty, "ControlFillColorDefaultBrush");
            BellGlyph.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            BellCount.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            OverflowText.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
        }

        if (model.Chips.Count == 0)
        {
            if (IsVisible)
            {
                Hide();
            }

            HoverEnded?.Invoke();
        }
        else if (!IsVisible && model.Count > 0)
        {
            if (!placed)
            {
                Restore(null);
            }

            Reposition();
            Present();
        }
    }

    private void BellPaint(System.Windows.Media.Brush background, System.Windows.Media.Brush foreground)
    {
        Bell.Background = background;
        BellGlyph.Foreground = BellCount.Foreground = foreground;
    }

    private void ApplyCollapsed(bool animate)
    {
        var collapsed = model.Collapsed;
        ChipList.BeginAnimation(OpacityProperty, null);
        if (animate && IsVisible && model.MotionEnabled)
        {
            if (collapsed)
            {
                var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
                fade.Completed += (_, _) =>
                {
                    if (model.Collapsed)
                    {
                        ChipList.Visibility = Visibility.Collapsed;
                        ChipList.BeginAnimation(OpacityProperty, null);
                        ChipList.Opacity = 1;
                    }
                };
                ChipList.BeginAnimation(OpacityProperty, fade);
            }
            else
            {
                ChipList.Visibility = Visibility.Visible;
                ChipList.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
            }
        }
        else
        {
            ChipList.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
            ChipList.Opacity = 1;
        }

        SyncState();
        HoverEnded?.Invoke();
    }

    // Keeps the anchored corner fixed: the window is placed so that corner sits at the saved point, then kept on the display.
    private void Reposition()
    {
        if (!placed || Dragging)
        {
            return;
        }

        var size = DesiredPixelSize();
        if (size.IsEmpty)
        {
            return;
        }

        var location = StripAnchor.Place(anchor, corner, size);
        if (ClampToScreen)
        {
            var area = System.Windows.Forms.Screen.FromPoint(StripAnchor.Inside(anchor, corner)).WorkingArea;
            location = StripAnchor.Clamp(location, size, area);
            anchor = StripAnchor.PointOf(new System.Drawing.Rectangle(location, size), corner);
        }

        MoveTo(location.X, location.Y);
    }

    private void RaisePosition() => PositionChanged?.Invoke(new StripPosition(anchor.X, anchor.Y, corner, model.Collapsed));

    // Recomputed when a drag ends: the corner nearest the matching corner of the display the strip now sits on.
    private void AnchorHere()
    {
        var bounds = PixelBounds();
        corner = StripAnchor.Nearest(bounds, System.Windows.Forms.Screen.FromRectangle(bounds).WorkingArea);
        anchor = StripAnchor.PointOf(bounds, corner);
        Relayout();
    }

    private void SurfaceDown(object sender, MouseButtonEventArgs e)
    {
        if (!e.Handled && e.ChangedButton == MouseButton.Left)
        {
            BeginNativeDrag();
        }
    }

    private void BeginNativeDrag()
    {
        Dragging = true;
        HoverEnded?.Invoke();
        ReleaseCapture();
        // The same native move loop as a title bar, so the window never takes focus.
        SendMessage(Handle, 0xA1, new IntPtr(2), IntPtr.Zero);
        Dragging = false;
        AnchorHere();
        RaisePosition();
    }

    private void BellDown(object sender, MouseButtonEventArgs e)
    {
        bellPressed = true;
        pressStart = e.GetPosition(this);
        Bell.CaptureMouse();
        e.Handled = true;
    }

    private void BellMove(object sender, MouseEventArgs e)
    {
        if (!bellPressed || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        var position = e.GetPosition(this);
        if (Math.Abs(position.X - pressStart.X) >= SystemParameters.MinimumHorizontalDragDistance ||
            Math.Abs(position.Y - pressStart.Y) >= SystemParameters.MinimumVerticalDragDistance)
        {
            bellPressed = false;
            Bell.ReleaseMouseCapture();
            BeginNativeDrag();
        }
    }

    private void BellUp(object sender, MouseButtonEventArgs e)
    {
        if (!bellPressed)
        {
            return;
        }

        bellPressed = false;
        Bell.ReleaseMouseCapture();
        model.Collapsed = !model.Collapsed;
        e.Handled = true;
    }

    private void PillDown(object sender, MouseButtonEventArgs e) => e.Handled = true;

    private void BellEnter(object sender, MouseEventArgs e)
    {
        if (model.Collapsed && !Dragging)
        {
            ListHovered?.Invoke(() => model.Active, Anchor(Bell));
        }
    }

    private void PillEnter(object sender, MouseEventArgs e)
    {
        if (!Dragging)
        {
            ListHovered?.Invoke(() => model.Overflow, Anchor(OverflowPill));
        }
    }

    private void PointerLeft(object sender, MouseEventArgs e) => HoverEnded?.Invoke();

    internal void ChipEntered(ChipElement element)
    {
        if (!Dragging && element.Chip is { } chip)
        {
            ChipHovered?.Invoke(chip, Anchor(element));
        }
    }

    internal void ChipLeft() => HoverEnded?.Invoke();

    private CardAnchor Anchor(FrameworkElement element) => new(ScreenRect(element), corner, model.Orientation);

    private System.Drawing.Rectangle ScreenRect(FrameworkElement element)
    {
        var origin = element.PointToScreen(new Point(0, 0));
        var scale = PixelScale;
        return new((int)Math.Round(origin.X), (int)Math.Round(origin.Y), (int)Math.Round(element.ActualWidth * scale), (int)Math.Round(element.ActualHeight * scale));
    }

    // Length motion needs the near edge to stay put; at the far edges the window would be re-placed on every frame, so only fade and scale there.
    private bool LengthAnimates => Horizontal ? corner is StripCorner.TopLeft or StripCorner.BottomLeft : corner is StripCorner.TopLeft or StripCorner.TopRight;

    internal void ChipLoaded(ChipElement element)
    {
        if (model.MotionEnabled && IsVisible)
        {
            element.PlayEnter(Horizontal, LengthAnimates);
        }
    }

    private IEnumerable<ChipElement> Elements()
    {
        foreach (var chip in model.Chips)
        {
            if (ElementFor(chip) is { } element)
            {
                yield return element;
            }
        }
    }

    private ChipElement? ElementFor(ChipViewModel chip) =>
        ChipList.ItemContainerGenerator.ContainerFromItem(chip) is ContentPresenter { } presenter && VisualTreeHelper.GetChildrenCount(presenter) > 0
            ? VisualTreeHelper.GetChild(presenter, 0) as ChipElement : null;

    private void ChipsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        foreach (var chip in e.NewItems?.OfType<ChipViewModel>() ?? [])
        {
            if (watched.Add(chip))
            {
                chip.PropertyChanged += ChipChanged;
            }
        }

        foreach (var chip in e.OldItems?.OfType<ChipViewModel>() ?? [])
        {
            if (watched.Remove(chip))
            {
                chip.PropertyChanged -= ChipChanged;
            }
        }

        if (e.Action == NotifyCollectionChangedAction.Move && model.MotionEnabled && IsVisible && slideFrom is null)
        {
            slideFrom = Elements().Where(element => element.Chip is not null).ToDictionary(element => element.Chip!, element => Offset(element));
            LayoutUpdated += SlideAfterLayout;
        }

        SyncState();
    }

    private double Offset(ChipElement element)
    {
        var point = element.TranslatePoint(new Point(0, 0), Layout);
        return Horizontal ? point.X : point.Y;
    }

    private void SlideAfterLayout(object? sender, EventArgs e)
    {
        LayoutUpdated -= SlideAfterLayout;
        var before = slideFrom;
        slideFrom = null;
        if (before is null)
        {
            return;
        }

        foreach (var element in Elements())
        {
            if (element.Chip is { } chip && before.TryGetValue(chip, out var old) && Math.Abs(old - Offset(element)) > 1)
            {
                element.PlaySlide(Horizontal, old - Offset(element));
            }
        }
    }

    private void ChipChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ChipViewModel.IsLeaving) || sender is not ChipViewModel chip)
        {
            return;
        }

        var element = ElementFor(chip);
        if (!chip.IsLeaving)
        {
            element?.CancelLeave();
        }
        else if (element is { IsVisible: true } && IsVisible)
        {
            element.PlayLeave(Horizontal, LengthAnimates, () => model.CompleteLeaving(chip));
        }
        else
        {
            model.CompleteLeaving(chip);
        }
    }

    protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        Relayout();
        Reposition();
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
}
