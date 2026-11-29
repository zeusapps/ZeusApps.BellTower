using System.Text.Json;

namespace BellTower.IO;

// Latest observation of a provider's human-wait confirmation signal (Claude permission_prompt notification, Codex
// owning-runtime approval status), kept so doctor can distinguish "configured" from "observed". It records no session
// content, only when the signal was last seen and in which permission modes.
public sealed record ConfirmationObservation(DateTimeOffset At, string Signal, List<string> Modes);

public static class ConfirmationEvidence
{
    public const string ClaudeSignal = "Notification permission_prompt";
    public const string CodexSignal = "owning-runtime waitingOnApproval status";
    public const string CodexTranscriptSignal = "transcript turn_context approvals_reviewer";
    private const int MaximumModes = 8;

    public static string Path(DataPaths paths, string provider) => System.IO.Path.Combine(paths.Root, provider + "-confirmation-observed.json");

    public static void Record(DataPaths paths, string provider, string signal, string? mode, DateTimeOffset at)
    {
        var path = Path(paths, provider);
        var modes = Read(paths, provider)?.Modes ?? [];
        if (!string.IsNullOrWhiteSpace(mode) && mode.Length <= 64 && !modes.Contains(mode) && modes.Count < MaximumModes)
        {
            modes.Add(mode);
        }
        AtomicFile.Write(path, Json.Encode(new ConfirmationObservation(at, signal, modes)));
    }

    public static ConfirmationObservation? Read(DataPaths paths, string provider)
    {
        try
        {
            var path = Path(paths, provider);
            return File.Exists(path) && new FileInfo(path).Length < 4096 ? JsonSerializer.Deserialize<ConfirmationObservation>(File.ReadAllText(path), Json.Options) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }
}
