using BellTower.Core;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class AlertEffectsTests
{
    private static readonly DateTimeOffset Start = DateTimeOffset.Parse("2026-01-01T00:00:00Z");

    private static SessionState Wait(string provider) => new()
    {
        Key = provider + ":session",
        Provider = provider,
        SessionId = "session",
        AttachmentId = "attachment",
        AttachmentHealth = "verified-live",
        Episode = "episode-" + provider,
        EpisodeStarted = Start,
        Waits = [new(AttentionReason.Done, Start, null, null, Episode: "episode-" + provider, Confirmation: HumanConfirmation.Confirmed)]
    };

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void HeldBackPlaysNothingTheAnnouncementPulsesAndSoundsUnlessMutedAndADropOnlyLogs(string provider)
    {
        var session = Wait(provider);
        AlertDecision Decision(AlertKind kind, bool audio = false) => new(session.Key, session.Episode!, session, kind, audio);

        var held = AlertEffects.From([Decision(AlertKind.HeldBack)]);
        Assert.Empty(held.Audio);
        Assert.Empty(held.Pulses);
        Assert.Contains("held-back", Assert.Single(held.Logs).Code, StringComparison.Ordinal);

        var announced = AlertEffects.From([Decision(AlertKind.HeldBackAnnounce, audio: true)]);
        Assert.Same(session, Assert.Single(announced.Audio));
        Assert.Equal((session.Key, session.Episode!), Assert.Single(announced.Pulses));

        var muted = AlertEffects.From([Decision(AlertKind.HeldBackAnnounce)]);
        Assert.Empty(muted.Audio);
        Assert.Single(muted.Pulses);

        var dropped = AlertEffects.From([Decision(AlertKind.HeldBackDropped)]);
        Assert.Empty(dropped.Audio);
        Assert.Empty(dropped.Pulses);
        Assert.Single(dropped.Logs);

        Assert.Same(session, Assert.Single(AlertEffects.From([Decision(AlertKind.Announce, audio: true)]).Audio));
    }

    [Fact]
    public void SilencedEpisodesAreGivenInTheReminderKeyForm()
    {
        var silence = new AlertSilence();
        silence.Silence("claude:one", "e1");
        Assert.Equal(["claude:one\ne1"], silence.Episodes());
    }
}
