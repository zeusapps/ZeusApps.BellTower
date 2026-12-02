using System.Text;
using System.Text.Json;
using BellTower.IO;

namespace BellTower.Protocol;

/// <summary>
/// The only non-neutral hook output: a Claude Code session title taken from the presentation snapshot the tray published.
/// It is presentation, never a permission or blocking decision. Anything missing, stale or unreadable yields the neutral output.
/// </summary>
public static class HookOutput
{
    public const string Neutral = "{}";
    // Two heartbeats of the tray's snapshot rewrite; a stopped tray yields no title instead of an outdated one.
    public static readonly TimeSpan SnapshotStaleness = TimeSpan.FromSeconds(30);

    public static string SnapshotPath(string dataDirectory, string key) =>
        Path.Combine(dataDirectory, "presentations", ContentHash.Compute(key) + ".json");

    // A cleared session start waits at most this long for the tray's first snapshot of the new conversation, well inside the 3 s hook timeout.
    public static readonly TimeSpan ClearWait = TimeSpan.FromSeconds(1);
    public static readonly TimeSpan ClearPoll = TimeSpan.FromMilliseconds(100);

    /// <param name="sleep">Pauses between snapshot polls of a cleared session start; replaced in tests.</param>
    public static string For(string dataDirectory, string provider, JsonElement input, DateTimeOffset now, Action<TimeSpan>? sleep = null)
    {
        var hook = Providers.HookInput.Text(input, "hook_event_name");
        var source = Providers.HookInput.Text(input, "source");
        var applies = hook == "UserPromptSubmit" || hook == "SessionStart" && source is "startup" or "resume" or "clear";
        if (provider != "claude" || !applies || Providers.HookInput.Text(input, "session_id") is not { Length: > 0 } session)
        { return Neutral; }
        var key = provider + ":" + session;
        var name = Title(dataDirectory, key, now);
        // The capture is already queued; the new key has no snapshot until the tray's next presentation pass. Other starts and prompts never wait.
        if (name is null && hook == "SessionStart" && source == "clear")
        {
            sleep ??= Thread.Sleep;
            for (var waited = TimeSpan.Zero; name is null && waited < ClearWait;)
            {
                sleep(ClearPoll);
                waited += ClearPoll;
                name = Title(dataDirectory, key, now + waited);
            }
        }
        if (name is null)
        { return Neutral; }
        using var output = new MemoryStream();
        using (var writer = new Utf8JsonWriter(output))
        {
            writer.WriteStartObject();
            writer.WriteStartObject("hookSpecificOutput");
            writer.WriteString("hookEventName", hook);
            writer.WriteString("sessionTitle", name);
            writer.WriteEndObject();
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(output.ToArray());
    }

    private static string? Title(string dataDirectory, string key, DateTimeOffset now)
    {
        try
        {
            using var stream = new FileStream(SnapshotPath(dataDirectory, key), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var document = JsonDocument.Parse(stream);
            var root = document.RootElement;
            if (Providers.HookInput.Text(root, "key") != key || !root.TryGetProperty("at", out var at) || !at.TryGetDateTimeOffset(out var written) ||
                now - written >= SnapshotStaleness || Providers.HookInput.Text(root, "nativeName") is not { Length: > 0 } name)
            { return null; }
            return name;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException)
        { return null; }
    }
}
