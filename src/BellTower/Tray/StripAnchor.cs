namespace BellTower.Tray;

public enum StripCorner
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}

/// <summary>Corner anchoring for the strip: the corner nearest the matching corner of the display stays fixed when the size changes.</summary>
public static class StripAnchor
{
    /// <summary>The corner of the strip nearest the matching corner of the working area, by which half holds the strip's center.</summary>
    public static StripCorner Nearest(Rectangle strip, Rectangle area)
    {
        var right = strip.Left + strip.Width / 2.0 > area.Left + area.Width / 2.0;
        var bottom = strip.Top + strip.Height / 2.0 > area.Top + area.Height / 2.0;
        return (right, bottom) switch
        {
            (false, false) => StripCorner.TopLeft,
            (true, false) => StripCorner.TopRight,
            (false, true) => StripCorner.BottomLeft,
            _ => StripCorner.BottomRight
        };
    }

    /// <summary>The point of the given corner; right and bottom use the exclusive edge.</summary>
    public static Point PointOf(Rectangle strip, StripCorner corner) => new(
        corner is StripCorner.TopRight or StripCorner.BottomRight ? strip.Right : strip.Left,
        corner is StripCorner.BottomLeft or StripCorner.BottomRight ? strip.Bottom : strip.Top);

    /// <summary>The anchor moved one pixel into the strip, so a display lookup does not resolve to the neighbour across an exclusive edge.</summary>
    public static Point Inside(Point anchor, StripCorner corner) => new(
        corner is StripCorner.TopRight or StripCorner.BottomRight ? anchor.X - 1 : anchor.X,
        corner is StripCorner.BottomLeft or StripCorner.BottomRight ? anchor.Y - 1 : anchor.Y);

    /// <summary>The top-left location of a strip of the given size whose anchored corner sits at the point.</summary>
    public static Point Place(Point anchor, StripCorner corner, Size size) => new(
        corner is StripCorner.TopRight or StripCorner.BottomRight ? anchor.X - size.Width : anchor.X,
        corner is StripCorner.BottomLeft or StripCorner.BottomRight ? anchor.Y - size.Height : anchor.Y);

    public static Point Clamp(Point position, Size size, Rectangle area) => new(
        Math.Clamp(position.X, area.Left, Math.Max(area.Left, area.Right - size.Width)),
        Math.Clamp(position.Y, area.Top, Math.Max(area.Top, area.Bottom - size.Height)));
}
