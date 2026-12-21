using System.Collections.Concurrent;

namespace BellTower.Tray;

/// <summary>
/// The sessions' silenced episodes. Navigation records a mark on the UI thread; the alert validity check reads it on the audio thread.
/// In memory only. A mark for an older episode does nothing, because items are compared by episode.
/// </summary>
public sealed class AlertSilence
{
    private readonly ConcurrentDictionary<string, string> marks = new();

    public void Silence(string key, string? episode)
    {
        if (episode is not null)
        {
            marks[key] = episode;
        }
    }

    /// <summary>The silenced episodes as <see cref="BellTower.Core.ReminderPolicy.Key"/> values.</summary>
    public IReadOnlySet<string> Episodes() => marks.Select(pair => pair.Key + "\n" + pair.Value).ToHashSet(StringComparer.Ordinal);

    public bool IsSilenced(AudioItem item) => marks.TryGetValue(item.Key, out var episode) && episode == item.Episode;
}
