using BellTower.Core;

namespace BellTower.Tray.Shell;

public sealed class SessionsViewModel : PageViewModel
{
    private readonly ISessionActions actions;
    private readonly Dictionary<string, SessionCardViewModel> cards = [];
    private SessionDetailViewModel? detail;
    private bool hasSessions;
    private DateTimeOffset applied = DateTimeOffset.UtcNow;

    public SessionsViewModel(ISessionActions actions) : base(AppPage.Sessions, "Sessions")
    {
        this.actions = actions;
        Groups = [new(SessionGroup.NeedsYou), new(SessionGroup.Working), new(SessionGroup.Idle)];
    }

    public IReadOnlyList<SessionGroupViewModel> Groups { get; }

    public bool HasSessions
    {
        get => hasSessions;
        private set
        {
            if (Set(ref hasSessions, value))
            { Raise(nameof(IsEmpty)); }
        }
    }

    public bool IsEmpty => !HasSessions;

    public SessionDetailViewModel? Detail
    {
        get => detail;
        private set
        {
            if (Set(ref detail, value))
            {
                Raise(nameof(IsDetailOpen));
                Raise(nameof(IsListOpen));
            }
        }
    }

    public bool IsDetailOpen => detail is not null;
    public bool IsListOpen => detail is null;

    // Brings the page to the live sessions: existing cards are updated in place by key, so scroll position, focus and the open
    // detail view survive; new sessions are added, ended ones removed and a card changes group only when its group changes.
    public void Apply(IReadOnlyList<SessionCard> snapshots, DateTimeOffset now)
    {
        applied = now;
        var live = snapshots.Select(snapshot => snapshot.Key).ToHashSet();
        foreach (var key in cards.Keys.Where(key => !live.Contains(key)).ToArray())
        { cards.Remove(key); }
        foreach (var snapshot in snapshots)
        {
            if (cards.TryGetValue(snapshot.Key, out var card))
            { card.Update(snapshot, now); }
            else
            { cards[snapshot.Key] = new SessionCardViewModel(snapshot, now, GoToSession, OpenDetail); }
        }
        foreach (var group in Groups)
        {
            var members = cards.Values.Where(card => card.Group == group.Group);
            group.Sync((group.Group == SessionGroup.NeedsYou
                ? members.OrderBy(card => card.WaitingSince ?? DateTimeOffset.MaxValue).ThenBy(card => card.Key, StringComparer.Ordinal)
                : members.OrderBy(card => card.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(card => card.Key, StringComparer.Ordinal)).ToArray());
        }
        HasSessions = cards.Count > 0;
        detail?.Update(cards.TryGetValue(detail.Key, out var shown) ? shown.Source : null, now);
    }

    public void GoToSession(string key) => actions.Navigate(key);

    public void OpenDetail(string key)
    {
        if (cards.TryGetValue(key, out var card))
        { Detail = new SessionDetailViewModel(card.Source, applied, actions, message => Status = message); }
    }

    // Back to the list. With unsaved edits the caller's prompt decides; false means the detail stays open.
    public bool TryCloseDetail(Func<bool> confirmDiscard)
    {
        if (detail is { IsDirty: true } && !confirmDiscard())
        { return false; }
        Detail = null;
        return true;
    }
}
