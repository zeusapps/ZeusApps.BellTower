using BellTower.Core;

namespace BellTower.Tray;

/// <summary>One waiting session as the strip shows it. Reason is null for an unverified chip; Elapsed always carries the timer and Viewed says whether to hide it.</summary>
public sealed record ChipView(string Key, string Episode, string Name, Palette Palette, string ReasonText, string Elapsed, string Details,
    string NavigationText = "", bool Unverified = false, AttentionReason? Reason = null, string Client = "Claude Code", bool Viewed = false,
    int Reminders = 0, string Branch = "", string Worktree = "", ChangeProgress? Progress = null);
