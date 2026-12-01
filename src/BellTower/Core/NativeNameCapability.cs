namespace BellTower.Core;

// Caption says why it is unsupported when that is unfinished work and not a limit of the session.
public sealed record NativeNameSupport(bool Supported, string? Reason, string? Caption = null);

// The one answer to "can Bell Tower write this client's native session title". Both clients are supported: Codex through
// its runtime, Claude Code through the hook session title.
public static class NativeNameCapability
{
    public const string Unsupported = "Writing native titles is not supported for this client";

    public static NativeNameSupport For(string provider) => provider switch
    {
        "codex" or "claude" => new(true, null),
        _ => new(false, Unsupported)
    };

    // Session-specific limits (a shared backend, a paused name) come from the stored status; only a supported client has one.
    public static string Status(string provider, SessionIdentity identity) =>
        For(provider) is { Supported: false, Reason: { } reason } ? reason : identity.NativeSyncStatus;
}
