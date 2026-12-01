using BellTower.Core;

namespace BellTower.Tray;

public sealed record ChipView(string Key, string Episode, string Name, Palette Palette, string Reason, string Elapsed, string Details,
    string Navigation = "unavailable", bool Unverified = false)
{
    public string ToolTip => Name + "\n" + Details + "\n" + (Unverified
        ? "Unverified: no supported signal confirms that approval is needed from you, so this chip is silent and plays no sound or reminder.\n" : "")
        + SessionPresentation.ChipNavigation(Navigation) + "\nTime: elapsed waiting for the displayed reason, including the 20-second completion grace."
        + "\nSuccessful chip navigation hides the timer for this wait; the chip stays visible."
        + "\nRight-click to dismiss this wait.";
}
