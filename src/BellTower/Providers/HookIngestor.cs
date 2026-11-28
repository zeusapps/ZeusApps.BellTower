using System.Text.Json;
using BellTower.Core;
using BellTower.Hosts;
using BellTower.IO;

namespace BellTower.Providers;

public sealed class HookIngestor(DataPaths paths, Func<string, string, string?, NativeAdoption.Outcome>? resolve = null)
{
    public void Ingest(string provider, TextReader reader)
    {
        using var document = JsonDocument.Parse(HookInput.ReadBounded(reader));
        var input = document.RootElement;
        var sessionId = HookInput.Text(input, "session_id") ?? throw new InvalidDataException("Session ID missing.");
        var outcome = (resolve ?? AttachmentCapture.Resolve)(provider, HookInput.Text(input, "cwd") ?? Environment.CurrentDirectory, sessionId);
        var attachments = new AttachmentStore(paths);
        var adopted = CaptureAdoption.Adopt(attachments, outcome.Attachment, outcome.Dedicated, Environment.GetEnvironmentVariable("BELLTOWER_NAME"),
            Environment.GetEnvironmentVariable("BELLTOWER_CHANGE"), sessionId, DateTimeOffset.UtcNow, HookInput.Text(input, "source") == "resume");
        var observation = HookAdapter.Parse(provider, input, adopted.Attachment);
        if (observation is null)
        {
            return;
        }
        observation = CaptureAdoption.Mark(observation, adopted);

        // The launch is consumed inside the identity step, under the identity lock, only when this call creates the identity or upgrades it.
        CaptureAdoption.Identify(new IdentityStore(paths), observation, adopted,
            () => new LaunchPresentationStore(paths).Consume(adopted.Attachment.Id, adopted.Attachment.Host.Shell));
        try
        {
            var transcript = HookInput.Text(input, "transcript_path") is { } path && Path.IsPathFullyQualified(path) ? path : null;
            new IdentityStore(paths).Update(observation.Key, observation.Directory, value =>
            {
                var bound = transcript is not null && HistoryState.Bind(value, transcript);
                return CheckoutEvidence.Observe(value, HookInput.Text(input, "cwd"), observation.IsMainThread) | bound;
            });
            new OpenSpecSelectionObserver(paths).Observe(observation.Key, observation.Directory, input);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or JsonException)
        {
            new LocalLog(paths).Write("selection-unavailable");
        }
        new EventStore(paths).Publish(observation);
        AtomicFile.Write(Path.Combine(paths.Root, provider + "-observed.json"), IO.Json.Encode(new
        {
            At = DateTimeOffset.UtcNow,
            Hook = observation.Kind.ToString()
        }));
    }
}
