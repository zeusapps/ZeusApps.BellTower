using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class StripFitTests
{
    // Three chips of 100 / 60 / 30 along the axis, a 20 handle and a 25 overflow element.
    private static readonly ChipLengths[] Chips = [new(100, 60, 30), new(100, 60, 30), new(100, 60, 30)];

    [Theory]
    [InlineData(320, StripDensity.Full, 3)]
    [InlineData(319, StripDensity.Compact, 3)]
    [InlineData(200, StripDensity.Compact, 3)]
    [InlineData(199, StripDensity.Minimal, 3)]
    [InlineData(110, StripDensity.Minimal, 3)]
    [InlineData(109, StripDensity.Minimal, 2)]
    [InlineData(80, StripDensity.Minimal, 1)]
    [InlineData(74, StripDensity.Minimal, 0)]
    [InlineData(2000, StripDensity.Full, 3)]
    public void ChipsUseTheLeastDenseLevelThatFitsAndOverflowOnlyAtMinimal(double available, StripDensity density, int visible) =>
        Assert.Equal(new StripFitResult(density, visible), StripFit.Fit(Chips, 20, 25, available));
}
