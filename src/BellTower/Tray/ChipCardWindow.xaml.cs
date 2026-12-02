using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;

namespace BellTower.Tray;

/// <summary>The chips a card lists (the +N element or the collapsed bell).</summary>
public sealed record CardList(IReadOnlyList<ChipViewModel> Items);

/// <summary>
/// The one reused detail card, a non-activating window. It opens after a short hover delay for a chip, or for a list of chips, and
/// closes shortly after the pointer has left both the source and the card. Its buttons act on the chip and close it.
/// </summary>
public partial class ChipCardWindow : NonActivatingWindow
{
    public static readonly TimeSpan OpenDelay = TimeSpan.FromMilliseconds(300);
    public static readonly TimeSpan CloseGrace = TimeSpan.FromMilliseconds(400);
    private readonly DispatcherTimer open = new() { Interval = OpenDelay };
    private readonly DispatcherTimer close = new() { Interval = CloseGrace };
    private Action? pending;
    private ChipViewModel? single;
    private Func<IReadOnlyList<ChipViewModel>>? list;
    private CardAnchor? anchor;

    public ChipCardWindow()
    {
        InitializeComponent();
        open.Tick += (_, _) =>
        {
            open.Stop();
            var show = pending;
            pending = null;
            show?.Invoke();
        };
        close.Tick += (_, _) => CloseNow();
    }

    /// <summary>The pointer entered a chip: show its card after the delay, or at once when a card is already open.</summary>
    public void Hover(ChipViewModel chip, CardAnchor source) => Request(() => ShowChip(chip, source));

    /// <summary>The pointer entered the +N element or the collapsed bell: show a card listing the chips the callback returns.</summary>
    public void Hover(Func<IReadOnlyList<ChipViewModel>> chips, CardAnchor source) => Request(() => ShowList(chips, source));

    /// <summary>The pointer left the source: close after the grace unless it enters the card.</summary>
    public void Unhover()
    {
        open.Stop();
        pending = null;
        if (IsVisible)
        {
            close.Stop();
            close.Start();
        }
    }

    /// <summary>Re-reads the listed chips after the strip changed; closes when the chip is gone or the list is empty.</summary>
    public void Refresh()
    {
        if (!IsVisible || anchor is null)
        {
            return;
        }

        if (list is not null)
        {
            var items = list();
            if (items.Count == 0)
            {
                CloseNow();
                return;
            }

            Body.Content = new CardList(items);
            Place(anchor);
        }
    }

    public void CloseNow()
    {
        open.Stop();
        close.Stop();
        pending = null;
        Detach();
        Body.Content = null;
        if (IsVisible)
        {
            Hide();
        }
    }

    /// <summary>The pure placement of a card of the given size.</summary>
    public static System.Drawing.Point Locate(CardAnchor source, System.Drawing.Size size, System.Drawing.Rectangle area) =>
        CardPlacement.Place(source.Source, size, area, source.Corner, source.Orientation);

    private void Request(Action show)
    {
        close.Stop();
        if (IsVisible)
        {
            open.Stop();
            pending = null;
            show();
            return;
        }

        pending = show;
        open.Stop();
        open.Start();
    }

    /// <summary>Tests and the preview put the card out of sight instead of next to its source.</summary>
    public bool Offscreen { get; set; }

    /// <summary>Shows the card for a chip at once.</summary>
    public void ShowChip(ChipViewModel chip, CardAnchor source)
    {
        Detach();
        single = chip;
        list = null;
        chip.PropertyChanged += ChipChanged;
        Body.Content = chip;
        Place(source);
    }

    /// <summary>Shows a card listing chips at once.</summary>
    public void ShowList(Func<IReadOnlyList<ChipViewModel>> chips, CardAnchor source)
    {
        Detach();
        var items = chips();
        if (items.Count == 0)
        {
            return;
        }

        list = chips;
        Body.Content = new CardList(items);
        Place(source);
    }

    private void Place(CardAnchor source)
    {
        anchor = source;
        var size = DesiredPixelSize();
        var area = System.Windows.Forms.Screen.FromRectangle(source.Source).WorkingArea;
        var location = Offscreen ? new System.Drawing.Point(-20000, -20000) : Locate(source, size, area);
        MoveTo(location.X, location.Y);
        Present();
    }

    private void Detach()
    {
        if (single is not null)
        {
            single.PropertyChanged -= ChipChanged;
        }

        single = null;
        list = null;
    }

    private void ChipChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ChipViewModel.IsLeaving) && single is { IsLeaving: true })
        {
            CloseNow();
        }
    }

    private void CardEnter(object sender, System.Windows.Input.MouseEventArgs e) => close.Stop();

    private void CardLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        close.Stop();
        close.Start();
    }

    // The command runs from the click; closing afterwards keeps its binding alive until then.
    private void ActionClicked(object sender, RoutedEventArgs e) => Dispatcher.BeginInvoke(CloseNow, DispatcherPriority.Background);
}
