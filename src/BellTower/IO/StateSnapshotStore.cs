using System.Text.Json;
using BellTower.Core;

namespace BellTower.IO;

public sealed class StateSnapshotStore(DataPaths paths)
{
    /// <summary>
    /// Reads the monitoring state. A missing, unreadable or invalid file yields empty state (one log line for the unreadable cases):
    /// sessions reappear from their next hooks, and the identity store keeps names, colors and change associations.
    /// </summary>
    public AppState Read()
    {
        try
        {
            var state = AtomicFile.Read<AppState>(paths.State);
            if (state is null)
            {
                return new();
            }
            if (IsValid(state))
            {
                return state;
            }
            new LocalLog(paths).Write("state-invalid");
        }
        catch (Exception exception) when (exception is IOException or JsonException or InvalidDataException)
        {
            new LocalLog(paths).Write("state-invalid");
        }
        return new();
    }

    public void Save(AppState state) => AtomicFile.Write(paths.State, Json.Encode(state));

    private static bool IsValid(AppState? state) => state is not null && state.SchemaVersion == 1 &&
        state.Sessions is not null && state.AppliedEvents is not null && state.CaptureReceipts is not null && state.ReminderReceipts is not null &&
        state.ReminderReceipts.Count <= 10000 && state.ReminderReceipts.All(pair => pair.Key is not null && pair.Value is not null && pair.Value.Key is not null &&
            pair.Value.Episode is not null && pair.Value.Ordinal is >= 0 and <= 10 && pair.Value.ReceiptId is { Length: <= 64 } &&
            (pair.Value.Escalation is null || pair.Value.Escalation.ReceiptId is { Length: <= 64 } && pair.Value.Escalation.ProtocolVersion == 1)) &&
        state.CaptureReceipts.All(receipt => receipt.Value is not null && receipt.Value.Length <= 128) && state.Sessions.Values.All(session =>
            session is not null && session.Waits is not null && session.Background is not null &&
            session.CausalEvents is not null && session.CausalEvents.Count <= CausalSessionReducer.Window &&
            session.Operations is not null && session.CompletedOperations is not null &&
            session.Waits.All(wait => wait is not null) && session.Background.All(task => task is not null));
}
