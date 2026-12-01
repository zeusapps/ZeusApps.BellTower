using BellTower.Core;
using BellTower.IO;

namespace BellTower.Sessions;

// User control over native chat-name updates, shared by both clients: Codex writes through its runtime thread-name service,
// Claude through the hook session title the tray publishes. Resume and pause only flip the shared policy flags.
public static class NativeNameControl
{
    public static void SetEnabled(DataPaths paths, SessionState session, bool enabled)
    {
        if (session.Provider is not ("codex" or "claude"))
        {
            throw new ArgumentException("Unsupported provider.");
        }
        using var gate = new DataLock(paths, "native-name-" + ContentHash.Compute(session.Key));
        new IdentityStore(paths).Update(session.Key, session.Directory, value =>
        {
            value.NativeSyncEnabled = enabled;
            value.NativeSyncTakeOwnership = enabled;
            value.NativeSyncStatus = enabled ? "pending" : "disabled";
            if (enabled)
            { NativeNamePolicy.UseBellTowerName(value); }
            return true;
        });
    }

    // Both clients: drop the native user title in favor of the automatic or Bell Tower name and take ownership, so the Bell
    // Tower name replaces the provider's name on the next synchronization.
    public static void UseBellTowerName(DataPaths paths, SessionState session) => SetEnabled(paths, session, true);
}
