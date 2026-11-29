namespace BellTower.Core;

public sealed record GitContext(string? Branch = null, string? Worktree = null)
{
    public override string ToString() => string.Join("  ", new[]
    {
        Worktree is null ? null : "worktree: " + Worktree,
        Branch is null ? null : "branch: " + Branch
    }.OfType<string>());
}
