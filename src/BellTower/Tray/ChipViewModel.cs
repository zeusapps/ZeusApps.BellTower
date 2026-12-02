using System.Windows.Input;
using System.Windows.Media;
using BellTower.Core;
using BellTower.Tray.Shell;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;

namespace BellTower.Tray;

/// <summary>One chip. The instance stays for the life of its session's wait; <see cref="Update"/> changes only the properties that differ.</summary>
public sealed class ChipViewModel : ObservableObject
{
    private const int ShortNameLength = 12;
    private string episode = "";
    private string name = "";
    private Palette palette = new("", "", "");
    private string reasonText = "";
    private AttentionReason? reason;
    private string elapsed = "";
    private bool viewed;
    private bool unverified;
    private string client = "";
    private string details = "";
    private int reminders;
    private string navigationText = "";
    private string branch = "";
    private string worktree = "";
    private ProgressDisplay progress = ProgressDisplay.None;
    private Brush headerBrush = Brushes.Transparent;
    private Brush onHeaderBrush = Brushes.Black;
    private int pulseToken;
    private bool isLeaving;
    private bool isHidden;
    private bool brushesBuilt;

    public ChipViewModel(ChipView view, Action<string> navigate, Action<string> dismiss, Action<string> openInWindow)
    {
        Key = view.Key;
        Apply(view);
        NavigateCommand = new RelayCommand(() => Run(navigate));
        DismissCommand = new RelayCommand(() => Run(dismiss));
        OpenInWindowCommand = new RelayCommand(() => Run(openInWindow));
    }

    public string Key { get; }
    public string Episode { get => episode; private set => Set(ref episode, value); }
    public string Name { get => name; private set { if (Set(ref name, value)) { Raise(nameof(ShortName)); } } }
    public string ShortName => name.Length <= ShortNameLength ? name : name[..(ShortNameLength - 1)] + "…";
    public Palette Palette { get => palette; private set => Set(ref palette, value); }
    public string ReasonText { get => reasonText; private set { if (Set(ref reasonText, value)) { Raise(nameof(Headline)); } } }

    /// <summary>The confirmed reason, which picks the icon; null for an unverified chip.</summary>
    public AttentionReason? Reason { get => reason; private set { if (Set(ref reason, value)) { Raise(nameof(Glyph)); } } }
    public string Elapsed { get => elapsed; private set => Set(ref elapsed, value); }

    /// <summary>True once navigation succeeded for this episode: the view shows the viewed mark instead of <see cref="Elapsed"/>.</summary>
    public bool Viewed { get => viewed; private set => Set(ref viewed, value); }
    public bool Unverified { get => unverified; private set => Set(ref unverified, value); }
    public string Client { get => client; private set => Set(ref client, value); }
    public string Details { get => details; private set => Set(ref details, value); }
    public int Reminders { get => reminders; private set { if (Set(ref reminders, value)) { Raise(nameof(RemindersText)); } } }
    public string NavigationText { get => navigationText; private set => Set(ref navigationText, value); }

    public string Branch { get => branch; private set => Set(ref branch, value); }
    public string Worktree { get => worktree; private set => Set(ref worktree, value); }

    /// <summary>The associated change's progress. A progress-only change touches nothing else: no pulse, episode or order effect.</summary>
    public ProgressDisplay Progress { get => progress; private set => Set(ref progress, value); }

    /// <summary>The reason as the card headline: the same words with a capital first letter.</summary>
    public string Headline => reasonText.Length == 0 ? "" : char.ToUpperInvariant(reasonText[0]) + reasonText[1..];

    /// <summary>The reason glyph, shared with the chips.</summary>
    public string Glyph => StripText.Glyph(reason);

    /// <summary>"N reminders", or empty at 0 so the card hides the row.</summary>
    public string RemindersText => reminders switch { 0 => "", 1 => "1 reminder", _ => $"{reminders} reminders" };

    /// <summary>The session accent (washed toward gray when unverified) and the text color on it.</summary>
    public Brush HeaderBrush { get => headerBrush; private set => Set(ref headerBrush, value); }
    public Brush OnHeaderBrush { get => onHeaderBrush; private set => Set(ref onHeaderBrush, value); }

    /// <summary>Increments for each pulse; the view plays one pulse (or a static highlight without motion) per change.</summary>
    public int PulseToken { get => pulseToken; internal set => Set(ref pulseToken, value); }

    /// <summary>True while the exit motion plays. Commands do nothing then.</summary>
    public bool IsLeaving { get => isLeaving; internal set => Set(ref isLeaving, value); }

    /// <summary>True while the chip is behind the +N element.</summary>
    public bool IsHidden { get => isHidden; internal set => Set(ref isHidden, value); }

    public ICommand NavigateCommand { get; }
    public ICommand DismissCommand { get; }
    public ICommand OpenInWindowCommand { get; }

    /// <summary>Applies the new view; returns whether something that changes the chip's length changed (not the timer text).</summary>
    internal bool Update(ChipView view)
    {
        var length = view.Name != name || view.ReasonText != reasonText || view.Viewed != viewed || view.Unverified != unverified ||
            StripText.ShortElapsed(view.Elapsed).Length != StripText.ShortElapsed(elapsed).Length;
        Apply(view);
        return length;
    }

    private void Apply(ChipView view)
    {
        Episode = view.Episode;
        Name = view.Name;
        ReasonText = view.ReasonText;
        Reason = view.Reason;
        Elapsed = view.Elapsed;
        Viewed = view.Viewed;
        Client = view.Client;
        Details = view.Details;
        Reminders = view.Reminders;
        NavigationText = view.NavigationText;
        Branch = view.Branch;
        Worktree = view.Worktree;
        Progress = ProgressDisplay.From(view.Progress);
        var paletteChanged = !brushesBuilt || !view.Palette.Equals(palette) || view.Unverified != unverified;
        Palette = view.Palette;
        Unverified = view.Unverified;
        if (paletteChanged)
        {
            var accent = ChipElement.Parse(view.Palette.Accent);
            var header = new SolidColorBrush(view.Unverified ? ChipElement.Mix(accent, Color.FromRgb(0x80, 0x80, 0x80), .55) : accent);
            var on = new SolidColorBrush(ChipElement.Parse(view.Palette.Foreground));
            header.Freeze();
            on.Freeze();
            HeaderBrush = header;
            OnHeaderBrush = on;
            brushesBuilt = true;
        }
    }

    private void Run(Action<string> action)
    {
        if (!IsLeaving)
        {
            action(Key);
        }
    }
}
