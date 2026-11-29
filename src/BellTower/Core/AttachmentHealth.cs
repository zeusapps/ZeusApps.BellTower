using BellTower.IO;

namespace BellTower.Core;

public sealed record AttachmentVerdict(Attachment Attachment, string Health, DateTimeOffset? UnverifiedSince);

/// <summary>
/// The single evaluator of attachment health. A directly attached process (and any non-shared record) keeps the original exit,
/// grace and stickiness rules unchanged. A shared-backend conversation, which has no process of its own, is reduced by
/// <see cref="ConversationLifecycle"/> from the stored evidence and an optional read-only facts snapshot. Pure policy: process
/// liveness is injected, nothing here reads the disk or the machine.
/// </summary>
public sealed class AttachmentHealth(Func<ProcessIdentity, ProcessLiveness> inspect)
{
    /// <summary>
    /// The health is derived from the attachment's evidence and live process state. The previous verdict (the session's stored health and
    /// unverified anchor) only carries stickiness: an unavailable attachment stays unavailable until a live agent is seen, and the
    /// anchor does not move while unverified. A previous anchor older than the attachment's registration belongs to an earlier run.
    /// </summary>
    public AttachmentVerdict Evaluate(Attachment attachment, DateTimeOffset now, TimeSpan grace, ConversationFacts? facts = null,
        string previousHealth = "unverified", DateTimeOffset? previousSince = null)
    {
        if (previousSince is { } anchor && anchor < attachment.RegisteredAt)
        {
            previousHealth = "unverified";
            previousSince = null;
        }
        if (attachment.EndedAt is null && ConversationLifecycle.IsSharedConversation(attachment))
        {
            return ConversationLifecycle.Reduce(attachment, facts, now, grace, inspect, previousSince);
        }
        var agent = attachment.Process is { } process ? inspect(process) : ProcessLiveness.Unverified;
        var shell = attachment.Host.Shell is { } owner ? inspect(owner) : ProcessLiveness.Unverified;
        if (attachment.EndedAt is not null || agent == ProcessLiveness.Ended || shell == ProcessLiveness.Ended)
        {
            return new(attachment with { EndedAt = attachment.EndedAt ?? now }, "confirmed-ended", previousSince);
        }
        if (agent == ProcessLiveness.Live)
        {
            return new(attachment, "verified-live", null);
        }
        var since = previousSince ?? (previousHealth == "verified-live" && attachment.Process is not null ? now : attachment.RegisteredAt);
        return new(attachment, previousHealth == "unavailable" || now - since >= grace ? "unavailable" : "unverified", since);
    }
}
