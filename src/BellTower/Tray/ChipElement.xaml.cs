using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Color = System.Windows.Media.Color;

namespace BellTower.Tray;

/// <summary>
/// One chip at one density. The strip hosts one per item and measures throwaway copies at each density to fit the line. It renders its
/// chip's session accent, reason glyph and texts, and plays the enter, leave, density, viewed and pulse motion.
/// </summary>
public partial class ChipElement : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty DensityProperty = DependencyProperty.Register(nameof(Density), typeof(StripDensity), typeof(ChipElement),
        new PropertyMetadata(StripDensity.Full, (element, _) => ((ChipElement)element).DensityChanged()));
    public static readonly DependencyProperty MotionProperty = DependencyProperty.Register(nameof(Motion), typeof(bool), typeof(ChipElement), new PropertyMetadata(true));
    private static readonly TimeSpan PulseLength = TimeSpan.FromMilliseconds(600);
    private ChipViewModel? chip;
    private int pulseToken;
    private bool measureOnly;
    private bool densityReady;

    public ChipElement()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Attach();
        Loaded += (_, _) => FirstShown();
        MouseLeftButtonDown += (_, e) => e.Handled = true;
        MouseLeftButtonUp += (_, e) => Run(chip?.NavigateCommand, e);
        MouseRightButtonUp += (_, e) => Run(chip?.DismissCommand, e);
        MouseEnter += (_, _) => Strip?.ChipEntered(this);
        MouseLeave += (_, _) => Strip?.ChipLeft();
    }

    public StripDensity Density
    {
        get => (StripDensity)GetValue(DensityProperty);
        set => SetValue(DensityProperty, value);
    }

    /// <summary>Whether motion plays; false applies every change at once and shows pulses as a static highlight.</summary>
    public bool Motion
    {
        get => (bool)GetValue(MotionProperty);
        set => SetValue(MotionProperty, value);
    }

    public ChipViewModel? Chip => chip;
    private StripWindow? Strip => Window.GetWindow(this) as StripWindow;

    /// <summary>A copy for measuring: it never listens to its chip and its timer shows 8 for every digit.</summary>
    public static ChipElement ForMeasure(ChipViewModel chip, StripDensity density)
    {
        var element = new ChipElement { measureOnly = true, Density = density };
        element.DataContext = chip;
        return element;
    }

    private void Attach()
    {
        if (chip is not null && !measureOnly)
        {
            chip.PropertyChanged -= ChipChanged;
        }

        chip = DataContext as ChipViewModel;
        if (chip is null)
        {
            return;
        }

        if (!measureOnly)
        {
            chip.PropertyChanged += ChipChanged;
        }

        pulseToken = chip.PulseToken;
        Refresh();
    }

    private void ChipChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ChipViewModel.PulseToken):
                if (chip is not null && chip.PulseToken != pulseToken)
                {
                    pulseToken = chip.PulseToken;
                    PlayPulse();
                }
                break;
            case nameof(ChipViewModel.Viewed):
                Refresh();
                if (chip is { Viewed: true } && Motion)
                {
                    Fade(ViewedMark, 0, 1, 200);
                }
                break;
            default:
                Refresh();
                break;
        }
    }

    private void FirstShown()
    {
        if (measureOnly)
        {
            return;
        }

        Strip?.ChipLoaded(this);
        if (chip is { PulseToken: > 0 })
        {
            PlayPulse();
        }
    }

    private void Run(System.Windows.Input.ICommand? command, System.Windows.Input.MouseButtonEventArgs e)
    {
        e.Handled = true;
        if (command?.CanExecute(null) == true)
        {
            command.Execute(null);
        }
    }

    private void Refresh()
    {
        if (chip is null)
        {
            return;
        }

        var accent = Parse(chip.Palette.Accent);
        var foreground = new SolidColorBrush(Parse(chip.Palette.Foreground));
        foreground.Freeze();
        // An unverified chip is the same accent washed toward gray, outlined with a dash, and never animates.
        var fill = chip.Unverified ? Mix(accent, Color.FromRgb(0x80, 0x80, 0x80), .55) : accent;
        Surface.Background = new SolidColorBrush(fill);
        Dash.Visibility = chip.Unverified ? Visibility.Visible : Visibility.Collapsed;
        Dash.Stroke = foreground;
        Ring.BorderBrush = new SolidColorBrush(Mix(accent, Colors.White, .35));
        foreach (var text in new[] { Icon, NameText, ReasonSeparator, ReasonText, TimeSeparator, TimeText, ViewedMark })
        {
            text.Foreground = foreground;
        }

        Icon.Text = StripText.Glyph(chip.Reason);
        NameText.Text = Density == StripDensity.Minimal ? chip.ShortName : chip.Name;
        ReasonText.Text = chip.ReasonText;
        var timer = Density == StripDensity.Compact ? StripText.ShortElapsed(chip.Elapsed) : chip.Elapsed;
        TimeText.Text = measureOnly ? StripText.Tabular(timer) : timer;
        System.Windows.Automation.AutomationProperties.SetName(this, string.Join(", ", new[] { chip.Name, chip.ReasonText, chip.Viewed ? "viewed" : chip.Elapsed, chip.Details }.Where(value => value.Length > 0)));
        ApplyDensity();
    }

    private void DensityChanged()
    {
        if (chip is null)
        {
            return;
        }

        NameText.Text = Density == StripDensity.Minimal ? chip.ShortName : chip.Name;
        var timer = Density == StripDensity.Compact ? StripText.ShortElapsed(chip.Elapsed) : chip.Elapsed;
        TimeText.Text = measureOnly ? StripText.Tabular(timer) : timer;
        ApplyDensity();
        if (densityReady && !measureOnly && Motion)
        {
            Fade(Line, .2, 1, 180);
        }
    }

    private void ApplyDensity()
    {
        var full = Density == StripDensity.Full;
        var minimal = Density == StripDensity.Minimal;
        var viewed = chip?.Viewed == true;
        ReasonSeparator.Visibility = ReasonText.Visibility = full ? Visibility.Visible : Visibility.Collapsed;
        TimeText.Visibility = minimal || viewed ? Visibility.Collapsed : Visibility.Visible;
        // Compact has no separators: the name and the timer sit apart by their own margin.
        TimeText.Margin = new Thickness(Density == StripDensity.Compact ? 8 : 0, 0, 0, 0);
        ViewedMark.Visibility = viewed && !minimal ? Visibility.Visible : Visibility.Collapsed;
        ViewedMark.Margin = new Thickness(Density == StripDensity.Compact ? 8 : 0, 1, 0, 0);
        TimeSeparator.Visibility = full ? Visibility.Visible : Visibility.Collapsed;

        densityReady = true;
    }

    /// <summary>The enter motion: the chip fades in and grows along the strip's axis (or only fades when the length cannot animate).</summary>
    public void PlayEnter(bool horizontal, bool lengthAnimates)
    {
        Root.Opacity = 0;
        Root.BeginAnimation(OpacityProperty, Timing(0, 1, 180));
        if (lengthAnimates)
        {
            AnimateLength(horizontal, 0.01, 1, 180, null);
        }
        else
        {
            EnterScale.ScaleX = EnterScale.ScaleY = .85;
            EnterScale.BeginAnimation(ScaleTransform.ScaleXProperty, Timing(.85, 1, 180));
            EnterScale.BeginAnimation(ScaleTransform.ScaleYProperty, Timing(.85, 1, 180));
        }
    }

    /// <summary>The exit motion; <paramref name="completed"/> runs once the chip is gone from view.</summary>
    public void PlayLeave(bool horizontal, bool lengthAnimates, Action completed)
    {
        IsHitTestVisible = false;
        var fade = Timing(Root.Opacity, 0, 160);
        if (lengthAnimates)
        {
            Root.BeginAnimation(OpacityProperty, fade);
            AnimateLength(horizontal, 1, 0.01, 160, completed);
            return;
        }

        fade.Completed += (_, _) => completed();
        Root.BeginAnimation(OpacityProperty, fade);
    }

    /// <summary>Puts the chip back at rest after an interrupted exit.</summary>
    public void CancelLeave()
    {
        IsHitTestVisible = true;
        Root.BeginAnimation(OpacityProperty, null);
        Root.Opacity = 1;
        LengthScale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
        LengthScale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
        LengthScale.ScaleX = LengthScale.ScaleY = 1;
    }

    /// <summary>The reorder motion: the chip starts at its old offset along the axis and slides to its new place.</summary>
    public void PlaySlide(bool horizontal, double offset)
    {
        var animation = Timing(offset, 0, 200);
        Slide.BeginAnimation(horizontal ? TranslateTransform.XProperty : TranslateTransform.YProperty, animation);
    }

    private void AnimateLength(bool horizontal, double from, double to, int milliseconds, Action? completed)
    {
        var property = horizontal ? ScaleTransform.ScaleXProperty : ScaleTransform.ScaleYProperty;
        var animation = Timing(from, to, milliseconds);
        if (completed is not null)
        {
            animation.Completed += (_, _) => completed();
        }

        LengthScale.BeginAnimation(property, animation);
    }

    /// <summary>One expanding ring about 600 ms; with motion off a static ring is held for about 2 s.</summary>
    public void PlayPulse()
    {
        if (chip is null || chip.Unverified)
        {
            return;
        }

        PulseRing.Play(Ring, RingScale, Motion);
    }

    private static DoubleAnimation Timing(double from, double to, int milliseconds) =>
        new(from, to, TimeSpan.FromMilliseconds(milliseconds)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };

    private static void Fade(UIElement element, double from, double to, int milliseconds) => element.BeginAnimation(OpacityProperty, Timing(from, to, milliseconds));

    internal static Color Parse(string hex) => (Color)System.Windows.Media.ColorConverter.ConvertFromString(hex);

    internal static Color Mix(Color a, Color b, double amount) => Color.FromRgb((byte)(a.R + (b.R - a.R) * amount), (byte)(a.G + (b.G - a.G) * amount), (byte)(a.B + (b.B - a.B) * amount));

    /// <summary>The pulse ring shared by chips and the bell.</summary>
    internal static class PulseRing
    {
        public static void Play(Border ring, ScaleTransform scale, bool motion)
        {
            ring.BeginAnimation(OpacityProperty, null);
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
            if (motion)
            {
                var grow = Timing(1, 1.12, 600);
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, grow);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, grow);
                ring.BeginAnimation(OpacityProperty, new DoubleAnimation(.95, 0, PulseLength) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn } });
                return;
            }

            scale.ScaleX = scale.ScaleY = 1;
            var hold = new DoubleAnimationUsingKeyFrames();
            hold.KeyFrames.Add(new DiscreteDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            hold.KeyFrames.Add(new DiscreteDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2))));
            hold.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2.01))));
            ring.BeginAnimation(OpacityProperty, hold);
        }
    }
}
