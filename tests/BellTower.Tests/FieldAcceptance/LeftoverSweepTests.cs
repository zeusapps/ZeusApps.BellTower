using BellTower.FieldAcceptance.Isolation;
using Xunit;

namespace BellTower.Tests.FieldAcceptance;

/// <summary>The preflight sweep selects only what the harness owns. These tests use invented paths and start nothing.</summary>
public sealed class LeftoverSweepTests
{
    private const string Base = @"D:\repo\artifacts\field-acceptance";

    [Fact]
    public void OnlyProcessesUnderTheHarnessRunsAreSelected()
    {
        var runs = Base + @"\runs";
        Assert.True(LeftoverSweep.IsHarnessImage(Base + @"\runs\1\sandbox\upgrade\install\bell-tower.exe", runs));
        Assert.True(LeftoverSweep.IsHarnessImage(Base + @"\runs\1\sandbox\upgrade\fake-bin\codex.exe", runs));
        Assert.False(LeftoverSweep.IsHarnessImage(@"C:\Users\someone\AppData\Local\Programs\ZeusApps.BellTower\bell-tower.exe", runs));
        Assert.False(LeftoverSweep.IsHarnessImage(Base + @"\baseline\bell-tower.exe", runs));
        Assert.False(LeftoverSweep.IsHarnessImage(@"D:\repo\tools\BellTower.FieldAcceptance\bin\Release\net10.0-windows\BellTower.FieldAcceptance.exe", runs));
        Assert.False(LeftoverSweep.IsHarnessImage("", runs));
    }
}
