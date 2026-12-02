using BellTower.IO;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class StripAnchorTests
{
    private static readonly Rectangle Area = new(0, 0, 1000, 700);

    [Theory]
    [InlineData(10, 10, StripCorner.TopLeft)]
    [InlineData(800, 10, StripCorner.TopRight)]
    [InlineData(10, 600, StripCorner.BottomLeft)]
    [InlineData(800, 600, StripCorner.BottomRight)]
    [InlineData(450, 300, StripCorner.TopLeft)]
    [InlineData(500, 350, StripCorner.BottomRight)]
    public void TheNearestCornerIsChosenByWhichHalfHoldsTheCenter(int x, int y, StripCorner expected) =>
        Assert.Equal(expected, StripAnchor.Nearest(new(x, y, 100, 50), Area));

    [Theory]
    [InlineData(StripCorner.TopLeft, 100, 100)]
    [InlineData(StripCorner.TopRight, 400, 100)]
    [InlineData(StripCorner.BottomLeft, 100, 50)]
    [InlineData(StripCorner.BottomRight, 400, 50)]
    public void GrowingKeepsTheAnchoredCornerFixed(StripCorner corner, int x, int y)
    {
        var before = new Rectangle(x, y, 300, 50);
        var anchor = StripAnchor.PointOf(before, corner);
        var after = new Rectangle(StripAnchor.Place(anchor, corner, new(500, 80)), new(500, 80));
        Assert.Equal(anchor, StripAnchor.PointOf(after, corner));
    }

    [Fact]
    public void PositionIsClampedIntoResizedDisplay() =>
        Assert.Equal(new Point(500, 650), StripAnchor.Clamp(new(4000, 2000), new(500, 50), Area));

    [Fact]
    public void ASavedPositionWithOnlyXAndYReadsAsTopLeftAndExpanded()
    {
        var legacy = Json.Decode<StripPosition>("{\"x\":30,\"y\":40}");
        Assert.Equal(new StripPosition(30, 40, StripCorner.TopLeft, false), legacy);
        var saved = new StripPosition(900, 600, StripCorner.BottomRight, true);
        Assert.Equal(saved, Json.Decode<StripPosition>(Json.Encode(saved)));
    }

    [Theory]
    [InlineData(StripCorner.TopLeft, 100, 100)]
    [InlineData(StripCorner.TopRight, 399, 100)]
    [InlineData(StripCorner.BottomLeft, 100, 149)]
    [InlineData(StripCorner.BottomRight, 399, 149)]
    public void TheDisplayLookupPointIsInsideTheStrip(StripCorner corner, int x, int y)
    {
        var strip = new Rectangle(100, 100, 300, 50);
        Assert.True(strip.Contains(StripAnchor.Inside(StripAnchor.PointOf(strip, corner), corner)));
        Assert.Equal(new Point(x, y), StripAnchor.Inside(StripAnchor.PointOf(strip, corner), corner));
    }
}
