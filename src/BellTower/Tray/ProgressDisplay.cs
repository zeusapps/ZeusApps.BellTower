using BellTower.Core;

namespace BellTower.Tray;

/// <summary>Change progress as the views bind it. Empty Text means no progress: the row collapses.</summary>
public sealed record ProgressDisplay(string Text, string Short, double Fraction, bool ShowsBar, string Section)
{
    public static readonly ProgressDisplay None = new("", "", 0, false, "");

    public static ProgressDisplay From(ChangeProgress? progress) => progress is null || progress.State == ProgressState.None ? None
        : new(SessionPresentation.ProgressText(progress), SessionPresentation.ProgressShort(progress), SessionPresentation.ProgressFraction(progress),
            progress.State is ProgressState.InProgress or ProgressState.AllChecked, progress.State == ProgressState.InProgress ? progress.Section : "");
}
