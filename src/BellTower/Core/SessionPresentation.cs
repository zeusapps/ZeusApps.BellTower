namespace BellTower.Core;

public static class SessionPresentation
{
    private const int NameLimit = 100;
    private const int ContextLimit = 40;
    private const int SuffixLimit = 80;

    // The context never takes more than SuffixLimit, so the name keeps room. Codex's native branch field describes the process folder, so the name carries the working branch only when it differs.
    public static string CodexName(string name, GitContext working, GitContext process)
    {
        var clean = IdentityText.Clean(name);
        var worktree = IdentityText.Optional(working.Worktree);
        var branch = IdentityText.Optional(working.Branch);
        var suffix = worktree is null ? "" : " | worktree: " + worktree[..Math.Min(worktree.Length, ContextLimit)];
        if (branch is not null && branch != IdentityText.Optional(process.Branch))
        {
            suffix += " | branch: " + branch[..Math.Min(branch.Length, ContextLimit)];
        }
        suffix = suffix[..Math.Min(suffix.Length, SuffixLimit)];
        return clean[..Math.Min(clean.Length, NameLimit - suffix.Length)].TrimEnd() + suffix;
    }

    public static string Title(string name, GitContext git)
    {
        var parts = new[] { IdentityText.Clean(name),
            git.Worktree is null ? null : "worktree: " + IdentityText.Clean(git.Worktree), IdentityText.Optional(git.Branch) };
        return string.Join(" | ", parts.Where(part => !string.IsNullOrEmpty(part)));
    }
}
