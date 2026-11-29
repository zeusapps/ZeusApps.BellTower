namespace BellTower.Core;

public sealed record ReminderReceipt(
    string Key,
    string Episode,
    DateTimeOffset FirstEligibleAt,
    DateTimeOffset NextReminderAt,
    DateTimeOffset? LastReminderAt,
    int Ordinal,
    string ReceiptId,
    EscalationEligibility? Escalation = null)
{
}
