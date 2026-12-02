using BellTower.Core;
using BellTower.IO;
using BellTower.Protocol;

namespace BellTower.Providers;

public sealed class CaptureConsumer(DataPaths paths)
{
    public const int BatchSize = 128;

    // Diagnostics evidence is best effort and never affects ingestion.
    private void RecordEvidence(Observation observation)
    {
        try
        {
            if (observation.HumanPrompt)
            {
                ConfirmationEvidence.Record(paths, observation.Provider, ConfirmationEvidence.ClaudeSignal, observation.PermissionMode, DateTimeOffset.UtcNow);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }

    public List<string> Prepare(AppState state)
    {
        var accepted = new List<string>();
        var inbox = Path.Combine(paths.Root, CaptureProtocol.SpoolName);
        if (!Directory.Exists(inbox))
        {
            return accepted;
        }
        foreach (var path in Directory.EnumerateFiles(inbox, "*.json").Take(BatchSize))
        {
            CaptureEnvelope envelope;
            try
            {
                using var stream = File.OpenRead(path);
                envelope = CaptureProtocol.Decode(stream);
                if (!Path.GetFileNameWithoutExtension(path).EndsWith("-" + envelope.Id, StringComparison.Ordinal))
                {
                    throw new InvalidDataException("capture-filename");
                }
            }
            catch (Exception exception) when (exception is System.Text.Json.JsonException or InvalidDataException or ArgumentException)
            {
                CaptureSpool.RecordRejection(paths.Root, exception);
                File.Delete(path);
                continue;
            }
            // IO/access failures leave valid captures for retry. Effects below are idempotent by identity.
            state.CaptureReceipts[envelope.Id] = Path.GetFileName(path);
            if (!state.AppliedEvents.Contains(envelope.Id))
            {
                var observation = envelope.Observation with { ProcessedAt = DateTimeOffset.UtcNow };
                var attachments = new AttachmentStore(paths);
                var adopted = CaptureAdoption.Adopt(attachments, envelope.Attachment, envelope.Dedicated, envelope.Name, envelope.Change,
                    observation.SessionId, observation.At, observation.Kind == EventKind.Register && observation.RegistrationSource == "resume");
                // An inherited managed identifier that belongs to another live generation, or a process-less capture, is replaced by this client's own.
                observation = CaptureAdoption.Mark(observation, adopted);
                var launches = new LaunchPresentationStore(paths);
                CaptureAdoption.Identify(new IdentityStore(paths), observation, adopted,
                    () => launches.Consume(adopted.Attachment.Id, adopted.Attachment.Host.Shell, envelope.IngressAt, requireLive: false));
                var transcript = envelope.TranscriptPath is { } candidate && Path.IsPathFullyQualified(candidate) ? candidate : null;
                new IdentityStore(paths).Update(observation.Key, observation.Directory, value =>
                {
                    var bound = transcript is not null && HistoryState.Bind(value, transcript);
                    var marked = observation.Kind == EventKind.Register && observation.RegistrationSource == "clear" && NativeNamePolicy.MarkClearedStart(value);
                    // Codex reads its native name at runtime, so the first prompt ends the start window. Claude decides by transcript
                    // position (IdentityHistoryReader), not by when a prompt arrives, so it is not closed here.
                    var closed = observation.Kind == EventKind.Prompt && observation.Provider == "codex" && NativeNamePolicy.CloseStart(value);
                    return CheckoutEvidence.Observe(value, observation.Directory, observation.IsMainThread) | bound | marked | closed;
                });
                new OpenSpecSelectionObserver(paths).Observe(envelope);
                SessionReducer.Apply(state, observation);
                RecordEvidence(observation);
                AtomicFile.Write(Path.Combine(paths.Root, observation.Provider + "-observed.json"), IO.Json.Encode(new
                {
                    At = envelope.IngressAt,
                    ProcessedAt = observation.ProcessedAt,
                    Hook = observation.Kind.ToString()
                }));
            }
            accepted.Add(path);
        }
        return accepted;
    }
}
