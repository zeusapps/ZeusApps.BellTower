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

    public static string For(string dataDirectory, string provider, JsonElement input, DateTimeOffset now)
    {
        var hook = Providers.HookInput.Text(input, "hook_event_name");
        var applies = hook == "UserPromptSubmit" || hook == "SessionStart" && Providers.HookInput.Text(input, "source") is "startup" or "resume" or "clear";
        if (provider != "claude" || !applies || Providers.HookInput.Text(input, "session_id") is not { Length: > 0 } session)
        { return Neutral; }
        try
        {
            var key = provider + ":" + session;
            using var stream = new FileStream(SnapshotPath(dataDirectory, key), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var document = JsonDocument.Parse(stream);
            var root = document.RootElement;
            if (Providers.HookInput.Text(root, "key") != key || !root.TryGetProperty("at", out var at) || !at.TryGetDateTimeOffset(out var written) ||
                now - written >= SnapshotStaleness || Providers.HookInput.Text(root, "nativeName") is not { Length: > 0 } name)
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
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException)
        { return Neutral; }
    }
}
