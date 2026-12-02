namespace BellTower.Core;

public static class NativeNamePolicy
{
    public const int RecentLimit = 4;
    public const string ClaudePendingStatus = "pending: applies at the next prompt";

    // A name Bell Tower wrote, has recorded as about to write, or published recently is never a user override.
    public static bool Ours(SessionIdentity identity, string? name) =>
        name is not null && (name == identity.NativeLastName || name == identity.NativePendingName || identity.NativeRecentNames.Contains(name));

    private static bool Published(SessionIdentity identity) =>
        identity.NativeLastName is not null || identity.NativePendingName is not null || identity.NativeRecentNames.Count > 0;

    public static bool Conflict(SessionIdentity identity, string? current) => !identity.NativeSyncTakeOwnership && !Released(identity, current) &&
        (!Published(identity) ? !string.IsNullOrWhiteSpace(current) : !Ours(identity, current));

    public const string StartOpen = "open";
    public const string StartClosed = "closed";

    // A conversation started with the "clear" source: the native name it already has at its start was carried over from the
    // cleared conversation. That name is released (never a user title, never a pause) and the start window closes.
    public static bool MarkClearedStart(SessionIdentity identity)
    {
        if (identity.ClearedStart is not null)
        { return false; }
        identity.ClearedStart = StartOpen;
        return true;
    }

    public static bool CloseStart(SessionIdentity identity)
    {
        if (identity.ClearedStart != StartOpen)
        { return false; }
        identity.ClearedStart = StartClosed;
        return true;
    }

    public static bool Inherit(SessionIdentity identity, string? name)
    {
        var carried = IdentityText.Optional(name);
        if (identity.ClearedStart != StartOpen || carried is null || Ours(identity, carried))
        { return false; }
        identity.NativeTitleReleased = carried;
        identity.ClearedStart = StartClosed;
        return true;
    }

    // The carried-over name of a cleared conversation: not a user rename for as long as it stays unchanged.
    public static bool Released(SessionIdentity identity, string? name) =>
        identity.NativeTitleReleased is not null && IdentityText.Optional(name) == identity.NativeTitleReleased;

    // A cleared conversation whose carried-over name was released and that has published nothing yet may replace it once
    // with a fallback name; a name Bell Tower already published stays writable so the pending name keeps being delivered.
    public static bool FallbackWriteAllowed(SessionIdentity identity, string name) =>
        identity.ClearedStart is not null && identity.NativeTitleReleased is not null && (!Published(identity) || Ours(identity, name));

    private static bool Remember(SessionIdentity identity, string name)
    {
        var recent = identity.NativeRecentNames;
        if (recent.Count > 0 && recent[^1] == name)
        { return false; }
        recent.Remove(name);
        recent.Add(name);
        if (recent.Count > RecentLimit)
        { recent.RemoveRange(0, recent.Count - RecentLimit); }
        return true;
    }

    // Recorded before the provider write (Codex) or before the tray publishes the name to the hook (Claude), so every
    // other reader already recognizes the name as ours.
    public static bool RecordIntent(SessionIdentity identity, string desired)
    {
        var remembered = Remember(identity, desired);
        if (identity.NativePendingName == desired)
        { return remembered; }
        identity.NativePendingName = desired;
        return true;
    }

    // A paused or disabled session keeps its status: a name read back or written late confirms nothing.
    public static bool Confirm(SessionIdentity identity, string desired)
    {
        if (!identity.NativeSyncEnabled)
        { return false; }
        var changed = Remember(identity, desired) || identity.NativeLastName != desired || identity.NativePendingName is not null ||
            identity.NativeSyncTakeOwnership || identity.NativeSyncStatus != "synchronized";
        identity.NativeLastName = desired;
        identity.NativePendingName = null;
        identity.NativeSyncTakeOwnership = false;
        identity.NativeSyncStatus = "synchronized";
        return changed;
    }

    // Claude: the tray's publication is confirmed when the provider's own record reads the name back. A recent name that
    // is not the outstanding one only proves an earlier publication landed; the outstanding one is still pending.
    public static bool ConfirmRead(SessionIdentity identity, string title) =>
        identity.NativePendingName is null || identity.NativePendingName == title ? Confirm(identity, title) : false;

    // A name set outside Bell Tower pauses writes and is never overwritten. For Codex it is not promoted to NativeTitle,
    // because whether a thread name was typed by the user (and not generated) is not verified from a primary source;
    // the name stays the provider's own until the user takes ownership. A Claude custom-title is promoted by the history reader.
    public static void Pause(SessionIdentity identity, string? current)
    {
        identity.NativeSyncEnabled = false;
        identity.NativeSyncTakeOwnership = false;
        identity.NativeSyncStatus = "paused: native chat name was set outside Bell Tower";
        identity.NativePendingName = null;
    }

    // Native-name status as presented by every surface; both clients keep the same stored status.
    public static string StatusFor(string provider, SessionIdentity identity) => identity.NativeSyncStatus;

    // "Use Bell Tower name": returns from a native user title to the automatic or Bell Tower name. The title and its
    // offset are remembered so the same title is not applied again; only a newer, different title takes effect.
    public static bool UseBellTowerName(SessionIdentity identity)
    {
        if (identity.NativeTitle is null)
        { return false; }
        identity.NativeTitleReleased = identity.NativeTitle;
        identity.NativeTitle = null;
        identity.NativeTitleSource = null;
        return true;
    }
}
