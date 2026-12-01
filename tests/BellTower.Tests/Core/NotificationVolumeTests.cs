using BellTower.Core;
using Xunit;

namespace BellTower.Tests.Core;

public sealed class NotificationVolumeTests
{
    [Theory]
    [InlineData(null, 0.8f, false, null)]
    [InlineData(55, 0.8f, false, null)]
    [InlineData(0, 0.8f, false, null)]
    [InlineData(50, 1.0f, false, 0.2973f)]
    [InlineData(50, 0.76f, false, 0.4806f)]
    [InlineData(50, 0.5f, false, 1.0f)]
    [InlineData(50, 0.35f, false, 1.0f)]
    [InlineData(50, 0.8f, true, null)]
    [InlineData(50, 0.0f, false, null)]
    public void SessionLevelFollowsTheSmallerOfTargetAndMaster(int? target, float master, bool muted, float? expected)
    {
        var level = NotificationVolume.SessionLevel(target, master, muted);
        Assert.Equal(expected is null, level is null);
        if (expected is { } value)
        {
            Assert.Equal(value, level!.Value, 4);
        }
    }
}
