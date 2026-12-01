namespace BellTower.Core;

/// <summary>Shared notification volume policy: Off (null) or 10..100 in steps of 10.</summary>
public static class NotificationVolume
{
    // Measured Windows endpoint curve: amplitude is about slider^1.745 across 10%..95% (openspec/changes/archive/2026-12-01-add-notification-volume-level/evidence/probe-002.md).
    private const double CurveExponent = 1.75;

    public static IReadOnlyList<int> Presets { get; } = [10, 20, 30, 40, 50, 60, 70, 80, 90, 100];

    /// <summary>The setting when valid, otherwise Off (null). Out-of-range stored values read as Off.</summary>
    public static int? Normalize(int? target) => target is { } value && Presets.Contains(value) ? value : null;

    /// <summary>
    /// The session volume that makes an alert sound as loud as the device would at min(target, master), or null when nothing
    /// should be applied (Off, muted device, unusable master). The endpoint slider is audio-tapered while the session
    /// volume is linear, so the ratio of slider positions is raised to <see cref="CurveExponent"/>; see docs/compatibility.md.
    /// </summary>
    public static float? SessionLevel(int? target, float master, bool muted)
    {
        if (Normalize(target) is not { } level || muted || !(master > 0f))
        {
            return null;
        }

        return (float)Math.Min(1.0, Math.Pow(level / 100.0 / Math.Min(1f, master), CurveExponent));
    }
}
