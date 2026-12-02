namespace BellTower.Tray;

/// <summary>Where the detail card opens: on the side of the source away from the strip's anchored edge, kept inside the working area.</summary>
public static class CardPlacement
{
    public const int Gap = 10;

    /// <summary>
    /// Below a top-anchored horizontal strip, above a bottom-anchored one, to the right of a left-anchored vertical strip and to the left
    /// of a right-anchored one, aligned with the source's start edge and clamped to the area.
    /// </summary>
    public static Point Place(Rectangle source, Size card, Rectangle area, StripCorner corner, Core.StripOrientation orientation)
    {
        var bottom = corner is StripCorner.BottomLeft or StripCorner.BottomRight;
        var right = corner is StripCorner.TopRight or StripCorner.BottomRight;
        var location = orientation == Core.StripOrientation.Horizontal
            ? new Point(source.Left, bottom ? source.Top - Gap - card.Height : source.Bottom + Gap)
            : new Point(right ? source.Left - Gap - card.Width : source.Right + Gap, source.Top);
        return StripAnchor.Clamp(location, card, area);
    }
}
