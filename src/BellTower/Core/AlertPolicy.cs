namespace BellTower.Core;

/// <summary>What the tray does with one alert decision.</summary>
public enum AlertKind
{
    /// <summary>Announce now: pulse and audio (audio unless muted, as today).</summary>
    Announce,
    /// <summary>The episode appeared while the user is in place: pulse the chip, no audio.</summary>
    HeldBack,
    /// <summary>The held-back announcement: pulse, and audio when <see cref="AlertDecision.Audio"/> is true.</summary>
    HeldBackAnnounce,
    /// <summary>A held-back episode ended, was acknowledged or silenced: no pulse, no audio. For the log.</summary>
    HeldBackDropped
}

/// <summary>One alert decision. Session is null only for a dropped episode that is no longer in the session list.</summary>
public sealed record AlertDecision(string Key, string Episode, SessionState? Session, AlertKind Kind, bool Audio);

public sealed class AlertPolicy(DateTimeOffset startedAt)
{
    private readonly HashSet<string> announced = [];
    private readonly Dictionary<string, (string Key, string Episode, DateTimeOffset HeldAt)> held = new(StringComparer.Ordinal);

    /// <summary>Held-back episodes waiting for their announcement, as <see cref="ReminderPolicy.Key"/> values.</summary>
    public IReadOnlySet<string> PendingHeldBack => held.Keys.ToHashSet(StringComparer.Ordinal);

    /// <summary>Episodes to announce now with audio, without the in-place rule.</summary>
    public List<SessionState> Collect(IEnumerable<SessionState> sessions, DateTimeOffset now, bool muted) =>
        Evaluate(sessions, now, muted, null, null, new()).Where(d => d.Kind == AlertKind.Announce).Select(d => d.Session!).ToList();

    /// <param name="facts">The host facts of this tick; null means no episode is in place.</param>
    /// <param name="silenced">Silenced episodes as <see cref="ReminderPolicy.Key"/> values.</param>
    public List<AlertDecision> Evaluate(IEnumerable<SessionState> sessions, DateTimeOffset now, bool muted, InPlaceFacts? facts,
        IReadOnlySet<string>? silenced, InPlaceSettings settings)
    {
        var list = sessions as IReadOnlyCollection<SessionState> ?? sessions.ToList();
        var result = new List<AlertDecision>();
        foreach (var pair in held.ToArray())
        {
            var (key, episode, heldAt) = pair.Value;
            var session = list.FirstOrDefault(s => s.Key == key && s.Episode == episode);
            if (session is null || !session.RequiresAttention(now) || silenced?.Contains(pair.Key) == true)
            {
                held.Remove(pair.Key);
                result.Add(new(key, episode, session, AlertKind.HeldBackDropped, false));
            }
            else if (now - heldAt >= settings.HeldBackDelay)
            {
                held.Remove(pair.Key);
                result.Add(new(key, episode, session, AlertKind.HeldBackAnnounce, !muted));
            }
        }

        foreach (var s in list)
        {
            if (!s.RequiresAttention(now) || s.Episode is null || s.NotificationDue is not { } due || due > now)
            {
                continue;
            }

            var key = s.Key + ":" + s.Episode;
            if (!announced.Add(key))
            {
                continue;
            }

            if (muted || due <= startedAt)
            {
                continue;
            }

            if (s.Reason is AttentionReason.Done or AttentionReason.Question && facts is not null &&
                InPlace.Decide(facts.OwningWindow(s), facts.ForegroundWindow, facts.Idle, settings.RecentInput))
            {
                held[ReminderPolicy.Key(s)] = (s.Key, s.Episode, now);
                result.Add(new(s.Key, s.Episode, s, AlertKind.HeldBack, false));
            }
            else
            {
                result.Add(new(s.Key, s.Episode, s, AlertKind.Announce, true));
            }
        }

        return result;
    }

    // The unverified chip text: no supported signal confirms a person is needed. Never shown with sound or as a confirmed wait.
    public const string UnverifiedText = "possibly waiting for approval";

    public static string ReasonText(AttentionReason? reason) => reason switch
    {
        AttentionReason.Permission => "needs permission",
        AttentionReason.Question => "has a question",
        AttentionReason.Error => "needs help",
        AttentionReason.Done => "finished",
        _ => "working"
    };
    public static string Elapsed(DateTimeOffset since, DateTimeOffset now)
    {
        var elapsed = now > since ? now - since : TimeSpan.Zero;
        return $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
    }

    public const int SpokenSubjectWords = 4;

    // One shared spoken form for both providers: at most four subject words, then the reason. Bell Tower has no
    // session role; hyphens, underscores and colons become spaces.
    public static string Phrase(SessionState session, SessionIdentity identity)
    {
        var subject = identity.Name;
        var words = subject.Replace('-', ' ').Replace('_', ' ').Replace(':', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(", ", new[] { string.Join(" ", words.Take(SpokenSubjectWords)), ReasonText(session.Reason) }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
    }
}
