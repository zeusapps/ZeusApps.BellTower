using System.Text.Json;
using System.Text.Json.Serialization;

namespace BellTower.Core;

/// <summary>Settings of attention in place: how recent the last input must be, and how long a held-back first sound waits.</summary>
public sealed class InPlaceSettings
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
    public int RecentInputMinutes { get; set; } = 2;
    public int HeldBackDelayMinutes { get; set; } = 5;

    public TimeSpan RecentInput => TimeSpan.FromMinutes(RecentInputMinutes);
    public TimeSpan HeldBackDelay => TimeSpan.FromMinutes(HeldBackDelayMinutes);

    public void Validate()
    {
        if (RecentInputMinutes is < 1 or > 60 || HeldBackDelayMinutes is < 1 or > 1440)
        {
            throw new ArgumentOutOfRangeException(nameof(InPlaceSettings), "In-place values are outside their supported bounds.");
        }
    }
}
