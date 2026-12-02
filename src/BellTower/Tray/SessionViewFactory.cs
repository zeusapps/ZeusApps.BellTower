using BellTower.Core;
using BellTower.Hosts;
using BellTower.IO;

namespace BellTower.Tray;

public sealed class SessionViewFactory(IdentityStore identities, AttachmentStore attachments, Navigator navigation)
{
    public IReadOnlyList<ChipView> Chips(IEnumerable<SessionState> sessions, DateTimeOffset now, IReadOnlyDictionary<string, GitContext> contexts,
        IReadOnlyDictionary<string, ReminderReceipt>? reminders = null, IReadOnlyDictionary<string, ChangeProgress>? progress = null) =>
        // Longest wait first; the sort is stable, so equal starts keep the session order.
        sessions.Where(session => session.RequiresAttention(now) || session.PossiblyWaiting(now))
            .OrderBy(session => session.RequiresAttention(now) ? session.Since!.Value : session.UnverifiedSince!.Value).Select(session =>
        {
            var identity = identities.Get(session.Key, session.Directory);
            // A confirmed or question wait always wins; the unverified chip is only for a request nothing confirms.
            var unverified = !session.RequiresAttention(now);
            var git = contexts.GetValueOrDefault(session.Key);
            return new ChipView(session.Key, session.Episode!, identity.Name, identity.Palette,
                unverified ? AlertPolicy.UnverifiedText : AlertPolicy.ReasonText(session.Reason),
                AlertPolicy.Elapsed(unverified ? session.UnverifiedSince!.Value : session.Since!.Value, now),
                git?.ToString() ?? "",
                SessionPresentation.CardNavigation(navigation.Precision(attachments.Get(session.AttachmentId))), unverified,
                unverified ? null : session.Reason, SessionPresentation.ProviderLabel(session.Provider), session.ViewedEpisode == session.Episode,
                reminders?.GetValueOrDefault(ReminderPolicy.Key(session))?.Ordinal ?? 0, git?.Branch ?? "", git?.Worktree ?? "", progress?.GetValueOrDefault(session.Key));
        }).ToArray();

    public IReadOnlyList<SessionCard> Cards(IEnumerable<SessionState> sessions, IReadOnlyDictionary<string, GitContext> contexts,
        IReadOnlyDictionary<string, ChangeProgress>? progress = null) =>
        sessions.Select(session => new SessionCard(session.Key, session, identities.Get(session.Key, session.Directory),
            contexts.GetValueOrDefault(session.Key) ?? new(), navigation.Precision(attachments.Get(session.AttachmentId)), progress?.GetValueOrDefault(session.Key))).ToArray();
}
