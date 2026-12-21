using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Core;

public sealed class InPlaceTests
{
    private static readonly DateTimeOffset Start = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
    private static readonly InPlaceSettings Settings = new();

    [Theory]
    [InlineData(10L, 10L, 30, true)]
    [InlineData(10L, 11L, 30, false)]
    [InlineData(null, 10L, 30, false)]
    [InlineData(10L, null, 30, false)]
    [InlineData(10L, 10L, null, false)]
    [InlineData(10L, 10L, 120, false)]
    [InlineData(10L, 10L, 119, true)]
    public void DecisionNeedsKnownEqualWindowsAndRecentInput(long? owning, long? foreground, int? idleSeconds, bool expected) =>
        Assert.Equal(expected, InPlace.Decide(owning, foreground, idleSeconds is { } s ? TimeSpan.FromSeconds(s) : null, TimeSpan.FromMinutes(2)));

    [Fact]
    public void ConfigurationDefaultsMissingSectionAndUnknownDataAreKept()
    {
        using var w = new TestWorkspace();
        var config = new ConfigStore(w.Paths);
        Assert.Equal(2, config.Read().InPlace.RecentInputMinutes);
        Assert.Equal(5, config.Read().InPlace.HeldBackDelayMinutes);
        File.WriteAllText(w.Paths.Config, "{\"inPlace\":{\"recentInputMinutes\":3,\"future\":{\"keep\":true}}}");
        config.Update(value => value.InPlace.HeldBackDelayMinutes = 10);
        var reloaded = config.Read().InPlace;
        Assert.Equal(3, reloaded.RecentInputMinutes);
        Assert.Equal(10, reloaded.HeldBackDelayMinutes);
        Assert.True(reloaded.AdditionalData!["future"].GetProperty("keep").GetBoolean());
        File.WriteAllText(w.Paths.Config, "{\"reminders\":{\"enabled\":false}}");
        Assert.Equal(2, config.Read().InPlace.RecentInputMinutes);
    }

    [Theory]
    [InlineData("recentInputMinutes", 0)]
    [InlineData("recentInputMinutes", 61)]
    [InlineData("heldBackDelayMinutes", 0)]
    [InlineData("heldBackDelayMinutes", 1441)]
    public void OutOfRangeValuesAreRejectedAndKeepLastGood(string property, int value)
    {
        using var w = new TestWorkspace();
        var config = new ConfigStore(w.Paths);
        Assert.Equal(5, config.Read().InPlace.HeldBackDelayMinutes);
        File.WriteAllText(w.Paths.Config, "{\"inPlace\":{\"" + property + "\":" + value + "}}");
        Assert.Equal(2, config.Read().InPlace.RecentInputMinutes);
        Assert.Equal(5, config.Read().InPlace.HeldBackDelayMinutes);
        Assert.Throws<ArgumentOutOfRangeException>(() => config.Update(current => current.InPlace.RecentInputMinutes = 61));
    }

    [Theory]
    [InlineData("claude", AttentionReason.Done)]
    [InlineData("codex", AttentionReason.Done)]
    [InlineData("claude", AttentionReason.Question)]
    [InlineData("codex", AttentionReason.Question)]
    public void InPlaceEpisodeAppearsSilentlyThenAnnouncesOnceAfterTheDelay(string provider, AttentionReason reason)
    {
        var session = Wait(provider, reason, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        var at = Start.AddSeconds(20);
        var held = Assert.Single(policy.Evaluate([session], at, false, Facts(session, inPlace: true), null, Settings));
        Assert.Equal(AlertKind.HeldBack, held.Kind);
        Assert.False(held.Audio);
        Assert.Contains(ReminderPolicy.Key(session), policy.PendingHeldBack);

        Assert.Empty(policy.Evaluate([session], at.AddMinutes(5).AddMilliseconds(-1), false, Facts(session, true), null, Settings));
        var announce = Assert.Single(policy.Evaluate([session], at.AddMinutes(5), false, Facts(session, true), null, Settings));
        Assert.Equal(AlertKind.HeldBackAnnounce, announce.Kind);
        Assert.True(announce.Audio);
        Assert.Empty(policy.PendingHeldBack);
        Assert.Empty(policy.Evaluate([session], at.AddMinutes(6), false, Facts(session, false), null, Settings));
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void EpisodeNotInPlaceAnnouncesAtOnce(string provider)
    {
        var session = Wait(provider, AttentionReason.Done, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        var now = Start.AddSeconds(20);
        var decision = Assert.Single(policy.Evaluate([session], now, false, Facts(session, inPlace: false), null, Settings));
        Assert.Equal(AlertKind.Announce, decision.Kind);
        Assert.True(decision.Audio);
        Assert.Empty(policy.PendingHeldBack);
        Assert.Single(new AlertPolicy(Start.AddSeconds(-1)).Collect([session], now, false));
    }

    [Theory]
    [InlineData("claude", AttentionReason.Permission)]
    [InlineData("codex", AttentionReason.Permission)]
    [InlineData("claude", AttentionReason.Error)]
    [InlineData("codex", AttentionReason.Error)]
    public void PermissionAndErrorStayImmediateInPlace(string provider, AttentionReason reason)
    {
        var session = Wait(provider, reason, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        var decision = Assert.Single(policy.Evaluate([session], Start.AddSeconds(30), false, Facts(session, inPlace: true), null, Settings));
        Assert.Equal(AlertKind.Announce, decision.Kind);
    }

    [Fact]
    public void MixedSessionsOnlyTheOneBehindAnnouncesAndBothPulse()
    {
        var claude = Wait("claude", AttentionReason.Done, Start);
        var codex = Wait("codex", AttentionReason.Done, Start);
        var facts = new InPlaceFacts(s => s.Provider == "claude" ? 1 : 2, 1, TimeSpan.FromSeconds(10));
        var result = new AlertPolicy(Start.AddSeconds(-1)).Evaluate([claude, codex], Start.AddSeconds(20), false, facts, null, Settings);
        Assert.Equal(AlertKind.HeldBack, result.Single(d => d.Key == claude.Key).Kind);
        var behind = result.Single(d => d.Key == codex.Key);
        Assert.Equal(AlertKind.Announce, behind.Kind);
        Assert.True(behind.Audio);
    }

    [Fact]
    public void StillInTheSameWindowAfterTheDelayStillAnnounces()
    {
        var session = Wait("codex", AttentionReason.Question, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        policy.Evaluate([session], Start, false, Facts(session, true), null, Settings);
        var result = Assert.Single(policy.Evaluate([session], Start.AddMinutes(5), false, Facts(session, true), null, Settings));
        Assert.Equal(AlertKind.HeldBackAnnounce, result.Kind);
    }

    [Theory]
    [InlineData("answered")]
    [InlineData("acknowledged")]
    [InlineData("silenced")]
    [InlineData("ended")]
    public void HeldBackEpisodeIsDroppedWithoutSound(string how)
    {
        var session = Wait("claude", AttentionReason.Question, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        policy.Evaluate([session], Start, false, Facts(session, true), null, Settings);
        var later = Start.AddMinutes(5);
        IReadOnlySet<string>? silenced = null;
        var current = session;
        switch (how)
        {
            case "answered":
                current = Wait("claude", AttentionReason.Question, Start);
                current.Waits = [];
                break;
            case "acknowledged":
                current.AcknowledgedEpisode = current.Episode;
                break;
            case "silenced":
                silenced = new HashSet<string> { ReminderPolicy.Key(session) };
                break;
            default:
                current.Ended = true;
                break;
        }

        var drop = Assert.Single(policy.Evaluate([current], later, false, Facts(current, true), silenced, Settings));
        Assert.Equal(AlertKind.HeldBackDropped, drop.Kind);
        Assert.False(drop.Audio);
        Assert.Empty(policy.PendingHeldBack);
        Assert.Empty(policy.Evaluate([current], later.AddMinutes(1), false, Facts(current, true), null, Settings));
    }

    [Fact]
    public void HeldBackAnnouncementWhileMutedPulsesWithoutAudio()
    {
        var session = Wait("claude", AttentionReason.Done, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        policy.Evaluate([session], Start.AddSeconds(20), false, Facts(session, true), null, Settings);
        var result = Assert.Single(policy.Evaluate([session], Start.AddMinutes(6), true, Facts(session, true), null, Settings));
        Assert.Equal(AlertKind.HeldBackAnnounce, result.Kind);
        Assert.False(result.Audio);
    }

    [Fact]
    public void RestartedPolicyDoesNotAnnouncePreviouslyHeldEpisode()
    {
        var session = Wait("codex", AttentionReason.Done, Start);
        new AlertPolicy(Start.AddSeconds(-1)).Evaluate([session], Start.AddSeconds(20), false, Facts(session, true), null, Settings);
        var restarted = new AlertPolicy(Start.AddMinutes(10));
        Assert.Empty(restarted.Evaluate([session], Start.AddMinutes(11), false, Facts(session, false), null, Settings));
        Assert.Empty(restarted.PendingHeldBack);
    }

    [Fact]
    public void ChangedSettingsApplyToTheNextDecision()
    {
        var session = Wait("claude", AttentionReason.Done, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        policy.Evaluate([session], Start.AddSeconds(20), false, Facts(session, true), null, new() { HeldBackDelayMinutes = 10 });
        Assert.Empty(policy.Evaluate([session], Start.AddMinutes(8), false, Facts(session, true), null, new() { HeldBackDelayMinutes = 10 }));
        Assert.Single(policy.Evaluate([session], Start.AddMinutes(11), false, Facts(session, true), null, new() { HeldBackDelayMinutes = 10 }));
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void RemindersWaitForTheHeldBackAnnouncement(string provider)
    {
        var session = Wait(provider, AttentionReason.Question, Start);
        var state = new AppState();
        var settings = new ReminderSettings();
        var pending = new HashSet<string> { ReminderPolicy.Key(session) };
        for (var minute = 0; minute <= 12; minute++)
        {
            Assert.Empty(ReminderPolicy.Advance(state, [session], Start.AddMinutes(minute), TimeSpan.FromMinutes(30), settings, "run", null, pending).Scheduled);
        }

        Assert.Empty(state.ReminderReceipts);
        var announcedAt = Start.AddMinutes(13);
        Assert.Empty(ReminderPolicy.Advance(state, [session], announcedAt, TimeSpan.FromMinutes(30), settings, "run", null, new HashSet<string>()).Scheduled);
        Assert.Equal(announcedAt.AddMinutes(5), state.ReminderReceipts.Values.Single().NextReminderAt);
        Assert.Empty(ReminderPolicy.Advance(state, [session], announcedAt.AddMinutes(4), TimeSpan.FromMinutes(30), settings, "run", null, new HashSet<string>()).Scheduled);
        Assert.Single(ReminderPolicy.Advance(state, [session], announcedAt.AddMinutes(5), TimeSpan.FromMinutes(30), settings, "run", null, new HashSet<string>()).Scheduled);
    }

    [Fact]
    public void ReminderOffStillLetsTheHeldBackAnnouncementThrough()
    {
        var session = Wait("codex", AttentionReason.Question, Start);
        var policy = new AlertPolicy(Start.AddSeconds(-1));
        var state = new AppState();
        var off = new ReminderSettings { Enabled = false };
        policy.Evaluate([session], Start, false, Facts(session, true), null, Settings);
        ReminderPolicy.Advance(state, [session], Start, null, off, "run", null, policy.PendingHeldBack);
        var result = Assert.Single(policy.Evaluate([session], Start.AddMinutes(5), false, Facts(session, true), null, Settings));
        Assert.Equal(AlertKind.HeldBackAnnounce, result.Kind);
        Assert.True(result.Audio);
        Assert.Empty(ReminderPolicy.Advance(state, [session], Start.AddMinutes(5), TimeSpan.FromMinutes(30), off, "run", null, policy.PendingHeldBack).Scheduled);
        Assert.Empty(state.ReminderReceipts);
    }

    private static InPlaceFacts Facts(SessionState session, bool inPlace) =>
        new(_ => 7, inPlace ? 7 : 8, TimeSpan.FromSeconds(30));

    private static SessionState Wait(string provider, AttentionReason reason, DateTimeOffset started)
    {
        var episode = "episode-" + provider;
        return new()
        {
            Key = provider + ":session",
            Provider = provider,
            SessionId = "session",
            AttachmentId = "attachment-" + provider,
            AttachmentHealth = "verified-live",
            Episode = episode,
            EpisodeStarted = started,
            Waits = [new(reason, started, null, null, Episode: episode, Confirmation: HumanConfirmation.Confirmed)],
            NativePermissionPending = reason == AttentionReason.Permission ? true : null,
            NativePermissionSince = reason == AttentionReason.Permission ? started : null
        };
    }
}
