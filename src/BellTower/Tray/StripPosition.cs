namespace BellTower.Tray;

/// <summary>The strip's saved place. (X, Y) is the anchored corner's point, so a file with only X and Y reads as a top-left position.</summary>
public sealed record StripPosition(int X, int Y, StripCorner Corner = StripCorner.TopLeft, bool Collapsed = false);
