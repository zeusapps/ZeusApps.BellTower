namespace BellTower.Core;

public enum SessionGroup
{
    NeedsYou,
    Working,
    Idle
}

public static class SessionPresentation
{
    private const int NameLimit = 100;
    private const int ContextLimit = 40;
    private const int SuffixLimit = 80;

    // The one name both clients write natively: null when the name is a directory, branch or ticket fallback or a native user
    // title (neither is written), or when synchronization is off for the session. The one exception is the single fallback name
    // that replaces the name a cleared conversation carried over (NativeNamePolicy.FallbackWriteAllowed).
    public static string? NativeName(SessionIdentity identity, GitContext working, GitContext process)
    {
        if (!identity.NativeSyncEnabled || identity.Provenance == "native-user")
        { return null; }
        var name = Compose(identity.Name, working, process);
        return identity.Provenance == "fallback" && !NativeNamePolicy.FallbackWriteAllowed(identity, name) ? null : name;
    }

    // The context never takes more than SuffixLimit, so the name keeps room. The native branch field describes the process folder, so the name carries the working branch only when it differs.
    public static string Compose(string name, GitContext working, GitContext process)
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
    // One wording for every surface that shows change progress (chip card, +N list, session card, detail view).
    public static string ProgressText(ChangeProgress progress) => progress.State switch
    {
        ProgressState.InProgress => $"{progress.Checked} of {progress.Total} tasks",
        ProgressState.Planning => "Planning",
        ProgressState.AllChecked => "All tasks checked",
        ProgressState.Archived => "Archived",
        _ => ""
    };

    // The compact "13/20" count; only a change with open tasks has one.
    public static string ProgressShort(ChangeProgress progress) => progress.State == ProgressState.InProgress ? $"{progress.Checked}/{progress.Total}" : "";

    // 0..1 for the progress bar.
    public static double ProgressFraction(ChangeProgress progress) => progress.State switch
    {
        ProgressState.InProgress => (double)progress.Checked / progress.Total,
        ProgressState.AllChecked => 1,
        _ => 0
    };

    public static string ProviderLabel(string provider) => provider == "codex" ? "Codex" : "Claude Code";

    public static string GroupTitle(SessionGroup group) => group switch
    {
        SessionGroup.NeedsYou => "Needs you",
        SessionGroup.Working => "Working",
        _ => "Idle"
    };

    // Needs you: a confirmed wait or an unverified possible wait that is not viewed. Idle: idle sessions, viewed waits and sessions whose terminal connection is unavailable.
    public static SessionGroup GroupOf(SessionState session, DateTimeOffset now)
    {
        if (IsWaiting(session, now))
        { return session.IsViewed ? SessionGroup.Idle : SessionGroup.NeedsYou; }
        return session.Activity is "working" or "background work" ? SessionGroup.Working : SessionGroup.Idle;
    }

    private static bool IsWaiting(SessionState session, DateTimeOffset now) => session.RequiresAttention(now) || session.PossiblyWaiting(now);

    // When the wait began; cards in Needs you are ordered by it, longest wait first. A viewed wait has no timer.
    public static DateTimeOffset? WaitingSince(SessionState session, DateTimeOffset now) =>
        session.IsViewed ? null : session.RequiresAttention(now) ? session.Since : session.PossiblyWaiting(now) ? session.UnverifiedSince : null;

    public const string UnverifiedWaitText = "Possibly waiting for approval. Unverified: no supported signal confirms it, so it is silent.";

    // The attention reason with its elapsed wait, or the activity, in plain words.
    public static string Headline(SessionState session, DateTimeOffset now)
    {
        if (WaitingSince(session, now) is { } since)
        {
            var elapsed = AlertPolicy.Elapsed(since, now);
            return session.RequiresAttention(now)
                ? Capitalize(AlertPolicy.ReasonText(session.Reason)) + ", waiting " + elapsed
                : UnverifiedWaitText + " Waiting " + elapsed;
        }
        if (session.IsViewed && IsWaiting(session, now))
        {
            return session.RequiresAttention(now) ? Capitalize(AlertPolicy.ReasonText(session.Reason)) : UnverifiedWaitText;
        }
        return session.Activity switch
        {
            "working" => "Working",
            "background work" => "Working in the background",
            "idle" => "Idle",
            "unavailable" => "Terminal connection unavailable",
            _ => "Ended"
        };
    }

    public static string HealthText(string health) => health switch
    {
        "verified-live" => "Terminal connection verified",
        "unverified" => "Terminal connection not verified yet",
        "unavailable" => "Terminal connection unavailable",
        "confirmed-ended" => "Session ended",
        _ => health
    };

    // Branch, worktree and folder; the git part is the same text the detail card shows.
    public static string GitLine(GitContext git) => git.ToString();

    // What Go to session does, for cards and the detail view.
    public static string CardNavigation(string precision) => precision switch
    {
        "window only" => "Go to session opens the window only; select the session's tab or pane yourself.",
        "exact terminal" => "Go to session focuses this terminal.",
        "terminal only" => "Go to session selects this terminal. Its VS Code window is not yet verified, so it cannot be brought forward. Focus the window once; if it stays unverified (for example after a floating editor window was used) or the extension was just updated, run Developer: Reload Window.",
        "tab or window" => "Go to session looks for the session's tab and falls back to the window if it cannot be identified.",
        "exact tab" => "Go to session selects this tab. Split-pane focus is unchanged.",
        _ => "Terminal navigation is unavailable."
    };

    // Where the working checkout comes from, in words.
    public static string CheckoutSourceText(SessionIdentity identity) => (identity.CheckoutPin is null ? identity.CheckoutSource : CheckoutPolicy.User) switch
    {
        CheckoutPolicy.User => "set by you",
        CheckoutPolicy.Provider => "reported by the client",
        CheckoutPolicy.UniqueWork => "the one worktree that holds this work",
        CheckoutPolicy.Launch => "the folder the session was started in",
        var other => other
    };

    private static string Capitalize(string text) => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
}
