using BellTower.Core;

namespace BellTower.IO;

public sealed class IdentityPresentationStore(DataPaths paths)
{
    // The tray refreshes every ~2 s but rewrites unchanged content only on this heartbeat. Readers reject snapshots
    // older than Staleness, which is two full heartbeats: one missed write never makes a healthy tray look stale,
    // while a stopped or wedged tray is noticed within 30 s and readers use the process-free Git fallback.
    public static readonly TimeSpan Heartbeat = TimeSpan.FromSeconds(15);
    public static readonly TimeSpan Staleness = BellTower.Protocol.HookOutput.SnapshotStaleness;

    private string FilePath(string key) => Path.Combine(paths.Root, "presentations", ContentHash.Compute(key) + ".json");

    // Returns whether a snapshot was written. Identical content is not rewritten between heartbeats.
    public bool Save(SessionIdentity identity, GitContext git, DateTimeOffset? now = null, string? nativeName = null)
    {
        var at = now ?? DateTimeOffset.UtcNow;
        var projection = new IdentityPresentation(identity.Key, at, identity.Name, identity.Subject,
            identity.Palette, identity.Checkout(identity.LaunchDirectory ?? ""), git,
            identity.Provenance, nativeName);
        var path = FilePath(identity.Key);
        try
        {
            if (AtomicFile.Read<IdentityPresentation>(path) is { Version: 1 } existing && existing.Key == identity.Key &&
                at - existing.At < Heartbeat && existing with { At = at } == projection)
            {
                return false;
            }
        }
        catch (Exception e) when (e is IOException or System.Text.Json.JsonException or InvalidDataException) { }
        AtomicFile.Write(path, Json.Encode(projection));
        return true;
    }

    public IdentityPresentation? Read(string key, DateTimeOffset? now = null)
    {
        try
        {
            var value = AtomicFile.Read<IdentityPresentation>(FilePath(key));
            return value is { Version: 1 } && value.Key == key && (now ?? DateTimeOffset.UtcNow) - value.At < Staleness ? value : null;
        }
        catch (Exception e) when (e is IOException or System.Text.Json.JsonException or InvalidDataException or UnauthorizedAccessException) { return null; }
    }
}
