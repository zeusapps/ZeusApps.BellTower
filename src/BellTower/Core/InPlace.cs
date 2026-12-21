namespace BellTower.Core;

/// <summary>The host facts of one tick: the owning window of a session, the foreground window and the input idle time. Unknown is null.</summary>
public sealed record InPlaceFacts(Func<SessionState, long?> OwningWindow, long? ForegroundWindow, TimeSpan? Idle);

public static class InPlace
{
    /// <summary>True only when both windows are known and equal and the idle time is known and below the recent-input window.</summary>
    public static bool Decide(long? owningWindow, long? foregroundWindow, TimeSpan? idle, TimeSpan recentInput) =>
        owningWindow is { } owning && foregroundWindow is { } foreground && owning == foreground && idle is { } time && time < recentInput;
}
