using System.Collections.ObjectModel;
using System.Windows.Input;
using BellTower.Core;
using BellTower.Tray.Shell;

namespace BellTower.Tray;

/// <summary>
/// What the strip shows, with no window code: chips keyed by session in the order given, the shared density, the overflow, collapse,
/// orientation and which chip (or the collapsed bell) should pulse. The view measures chip lengths and calls <see cref="Fit"/>.
/// </summary>
public sealed class StripViewModel(Action<string> navigate, Action<string> dismiss, Action<string> openInWindow) : ObservableObject
{
    private readonly HashSet<(string Key, string Episode)> seen = [];
    private bool started;
    private StripDensity density = StripDensity.Full;
    private int visibleCount;
    private bool collapsed;
    private StripOrientation orientation;
    private bool motionEnabled = true;
    private int bellPulseToken;

    /// <summary>Every chip, including those leaving while their exit motion plays. Items keep their instance across updates.</summary>
    public ObservableCollection<ChipViewModel> Chips { get; } = [];

    /// <summary>The chips that are not leaving, in display order. The view's lengths for <see cref="Fit"/> follow this order.</summary>
    public IReadOnlyList<ChipViewModel> Active => Chips.Where(chip => !chip.IsLeaving).ToArray();

    /// <summary>The active chips hidden behind the +N element.</summary>
    public IReadOnlyList<ChipViewModel> Overflow => Active.Skip(visibleCount).ToArray();

    public int Count => Chips.Count(chip => !chip.IsLeaving);
    public int VisibleCount { get => visibleCount; private set { if (Set(ref visibleCount, value)) { Raise(nameof(OverflowCount)); } } }
    public int OverflowCount => Math.Max(0, Count - visibleCount);
    public StripDensity Density { get => density; private set => Set(ref density, value); }
    public bool Collapsed { get => collapsed; set => Set(ref collapsed, value); }
    public StripOrientation Orientation { get => orientation; private set => Set(ref orientation, value); }
    public bool MotionEnabled { get => motionEnabled; private set => Set(ref motionEnabled, value); }

    /// <summary>Increments when the collapsed bell should pulse.</summary>
    public int BellPulseToken { get => bellPulseToken; private set => Set(ref bellPulseToken, value); }

    /// <summary>The most urgent reason among the waiting chips; the collapsed bell takes its color. Null without a confirmed wait.</summary>
    public AttentionReason? MostUrgentReason => Chips.Where(chip => !chip.IsLeaving).Select(chip => chip.Reason).Max();

    /// <summary>The chip that carries the most urgent reason, else the first chip.</summary>
    public ChipViewModel? MostUrgentChip => Active is { Count: > 0 } active ? active.FirstOrDefault(chip => chip.Reason == MostUrgentReason && chip.Reason is not null) ?? active[0] : null;

    public ICommand ToggleCollapsedCommand => new RelayCommand(() => Collapsed = !Collapsed);

    /// <summary>Raised when something that changes chip lengths changed: membership, order, text, viewed marks or orientation. Not on timer ticks.</summary>
    public event Action? LayoutInvalidated;

    /// <summary>
    /// Applies one tick. Chips arrive in display order (longest wait first). The first call is silent; later, a (session, episode) not
    /// shown on the previous call pulses, as does one in <paramref name="reminders"/>. Unverified chips never pulse. While collapsed
    /// the pulse goes to the bell. Reminders issued on this tick must be passed on this call.
    /// </summary>
    public void Update(IReadOnlyList<ChipView> chips, IReadOnlyCollection<(string Key, string Episode)> reminders, StripOrientation orientation, bool motionEnabled)
    {
        var layoutChanged = Orientation != orientation;
        Orientation = orientation;
        MotionEnabled = motionEnabled;
        var byKey = Chips.ToDictionary(chip => chip.Key, StringComparer.Ordinal);
        var incoming = chips.Select(chip => chip.Key).ToHashSet(StringComparer.Ordinal);
        foreach (var chip in byKey.Values.Where(chip => !incoming.Contains(chip.Key)).ToArray())
        {
            if (MotionEnabled)
            {
                layoutChanged |= !chip.IsLeaving;
                chip.IsLeaving = true;
            }
            else
            {
                Chips.Remove(chip);
                layoutChanged = true;
            }
        }

        if (!MotionEnabled)
        {
            foreach (var chip in Chips.Where(chip => chip.IsLeaving).ToArray())
            {
                Chips.Remove(chip);
            }
        }

        var wanted = new List<ChipViewModel>(chips.Count);
        var pulses = new List<ChipViewModel>();
        var verified = new HashSet<(string, string)>();
        foreach (var view in chips)
        {
            if (!byKey.TryGetValue(view.Key, out var chip))
            {
                chip = new ChipViewModel(view, navigate, dismiss, openInWindow);
                layoutChanged = true;
            }
            else
            {
                layoutChanged |= chip.IsLeaving | chip.Update(view);
                chip.IsLeaving = false;
            }

            wanted.Add(chip);
            if (!view.Unverified)
            {
                verified.Add((view.Key, view.Episode));
                var isNew = started && !seen.Contains((view.Key, view.Episode));
                if (isNew || reminders.Contains((view.Key, view.Episode)))
                {
                    pulses.Add(chip);
                }
            }
        }

        seen.Clear();
        seen.UnionWith(verified);
        started = true;
        layoutChanged |= Reorder(wanted);
        if (pulses.Count > 0)
        {
            if (Collapsed)
            {
                BellPulseToken++;
            }
            else
            {
                foreach (var chip in pulses)
                {
                    chip.PulseToken++;
                }
            }
        }

        if (layoutChanged)
        {
            // Show everything until the view measures again, so a new chip is never hidden by an out-of-date fit.
            VisibleCount = Count;
        }

        Raise(nameof(Count));
        Raise(nameof(OverflowCount));
        Raise(nameof(MostUrgentReason));
        Raise(nameof(MostUrgentChip));
        if (layoutChanged)
        {
            LayoutInvalidated?.Invoke();
        }
    }

    /// <summary>The view's measurements, one per active chip in order, along the strip's axis. Sets density, visible and overflow counts.</summary>
    public void Fit(IReadOnlyList<ChipLengths> lengths, double handle, double overflow, double available)
    {
        var result = StripFit.Fit(lengths, handle, overflow, available);
        Density = result.Density;
        VisibleCount = result.Visible;
        var index = 0;
        foreach (var chip in Chips.Where(chip => !chip.IsLeaving))
        {
            chip.IsHidden = index++ >= result.Visible;
        }

        Raise(nameof(OverflowCount));
        Raise(nameof(Overflow));
    }

    /// <summary>Called by the view when a leaving chip's exit motion has finished.</summary>
    public void CompleteLeaving(ChipViewModel chip)
    {
        if (chip.IsLeaving && Chips.Remove(chip))
        {
            Raise(nameof(Count));
        }
    }

    private bool Reorder(List<ChipViewModel> wanted)
    {
        var changed = false;
        var slot = 0;
        foreach (var chip in wanted)
        {
            while (slot < Chips.Count && Chips[slot].IsLeaving)
            {
                slot++;
            }

            var current = Chips.IndexOf(chip);
            if (current < 0)
            {
                Chips.Insert(slot, chip);
                changed = true;
            }
            else if (current != slot)
            {
                Chips.Move(current, slot);
                changed = true;
            }

            slot++;
        }

        return changed;
    }
}
