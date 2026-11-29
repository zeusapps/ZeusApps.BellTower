namespace BellTower.Core;

// Provenance of SessionIdentity.Change: a user pin or a launch value. Automatic work lives in ActiveWork. A stored
// Change without one of these origins (for example written before 0.1.9) is not a pin and is dropped on read.
public static class ChangeOrigin
{
    public const string User = "user";
    public const string Launch = "launch";

    // The origin of the current Change, null when there is no Change or its origin is not recognized.
    public static string? Of(SessionIdentity identity) =>
        identity.Change is not null && identity.ChangeSource is User or Launch ? identity.ChangeSource : null;

    public static bool IsPin(SessionIdentity identity) => Of(identity) is not null;

    // An explicit association (rename, launch). Clearing it removes the marker.
    public static void Pin(SessionIdentity identity, string? change, string origin = User)
    {
        identity.Change = change;
        identity.ChangeSource = change is null ? null : origin;
    }
}
