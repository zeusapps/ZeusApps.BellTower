using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class AlertSilenceTests
{
    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void Silences_only_the_clicked_sessions_current_episode(string provider)
    {
        var silence = new AlertSilence();
        var other = provider == "claude" ? "codex" : "claude";
        AudioItem Alert(string key, string episode) => new(key, episode, "phrase");
        AudioItem Reminder(string key, string episode) => new(key, episode, "phrase", Kind: AudioNotificationKind.Reminder, ReminderOrdinal: 1);
        var key = $"{provider}:one";

        silence.Silence(key, "e1");

        Assert.True(silence.IsSilenced(Alert(key, "e1")));
        Assert.True(silence.IsSilenced(Reminder(key, "e1")));
        Assert.False(silence.IsSilenced(Alert($"{provider}:two", "e1")));
        Assert.False(silence.IsSilenced(Alert($"{other}:one", "e1")));
        Assert.False(silence.IsSilenced(Alert(key, "e2")));
    }
}
