namespace BellTower.Core;

// Caption says why it is unsupported when that is unfinished work and not a limit of the session.
public sealed record NativeNameSupport(bool Supported, string? Reason, string? Caption = null);

// The one answer to "can Bell Tower write this client's native session title". sync-native-session-titles changes the Claude Code answer here.
public static class NativeNameCapability
{
    public const string ClaudeUnsupported = "Writing Claude Code native titles is not supported yet";

    public static NativeNameSupport For(string provider) => provider switch
    {
        "codex" => new(true, null),
        _ => new(false, ClaudeUnsupported, "This is unfinished work in Bell Tower, not a limit of this session.")
    };

    // Session-specific limits (a shared backend, a paused name) come from the stored status; only a supported client has one.
    public static string Status(string provider, SessionIdentity identity) =>
        For(provider) is { Supported: false, Reason: { } reason } ? reason : identity.NativeSyncStatus;
}
