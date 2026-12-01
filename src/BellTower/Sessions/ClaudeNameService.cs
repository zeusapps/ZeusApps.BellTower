using BellTower.Core;
using BellTower.IO;

namespace BellTower.Sessions;

/// <summary>
/// Claude Code native-title adapter. Claude has no runtime write: the tray decides the name under the shared policy and
/// publishes it in the presentation snapshot, and the hook ingress hands it to the client as <c>sessionTitle</c>.
/// </summary>
public sealed class ClaudeNameService(DataPaths paths)
{
    /// <summary>
    /// The name to publish for the session, or null when none applies. Records the intent first, so the history reader already
    /// recognizes the name as Bell Tower's own before any hook can apply it, and pauses on a native title set outside Bell Tower.
    /// </summary>
    public string? Prepare(SessionState session, GitContext working, GitContext process)
    {
        if (session.Provider != "claude" || session.Ended)
        { return null; }
        using var gate = new DataLock(paths, "native-name-" + ContentHash.Compute(session.Key));
        var identities = new IdentityStore(paths);
        var identity = identities.Get(session.Key, session.Directory);
        if (!identity.NativeSyncEnabled)
        { return null; }
        if (identity.NativeTitle is { } current && NativeNamePolicy.Conflict(identity, current))
        {
            identities.Update(session.Key, session.Directory, value => value.NativeSyncEnabled && Pause(value, current));
            return null;
        }
        if (SessionPresentation.NativeName(identity, working, process) is not { } desired)
        { return null; }
        // Already applied and nothing newer outstanding: publish again without changing the status.
        if (identity.NativeLastName == desired && identity.NativePendingName is null && identity.NativeSyncStatus == "synchronized")
        { return desired; }
        identities.Update(session.Key, session.Directory, value =>
        {
            if (!value.NativeSyncEnabled)
            { return false; }
            var changed = NativeNamePolicy.RecordIntent(value, desired);
            if (value.NativeSyncStatus != NativeNamePolicy.ClaudePendingStatus)
            {
                value.NativeSyncStatus = NativeNamePolicy.ClaudePendingStatus;
                changed = true;
            }
            return changed;
        });
        return desired;
    }

    private static bool Pause(SessionIdentity value, string current)
    {
        NativeNamePolicy.Pause(value, current);
        return true;
    }
}
