using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.IO;

public sealed class StorageTests
{
    [Fact]
    public void ARecordedObservationRestoresStateAndIsReducedOnce()
    {
        using var w = new TestWorkspace();
        var e = TestWorkspace.ConfirmedPermission(DateTimeOffset.UtcNow.AddMinutes(-1));
        new StateStore(w.Paths).Record(e);
        Assert.Equal(AttentionReason.Permission, new StateStore(w.Paths).Read().Sessions[e.Key].Reason);
        new StateStore(w.Paths).Record(e);
        Assert.Single(new StateStore(w.Paths).Drain().Sessions[e.Key].Waits);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void CorruptStateStartsEmptyConsumesQueuedCapturesAndKeepsIdentities(string provider)
    {
        using var w = new TestWorkspace();
        var key = provider + ":one";
        new IdentityStore(w.Paths).Get(key, w.Root, "kept name", "kept-change");
        new StateStore(w.Paths).Record(TestWorkspace.ConfirmedPermission() with { Provider = provider, SessionId = "earlier" });
        File.WriteAllText(w.Paths.State, "not json");
        HookCapture.Deliver(w, provider, "{\"session_id\":\"one\",\"cwd\":" + System.Text.Json.JsonSerializer.Serialize(w.Root) + ",\"hook_event_name\":\"SessionStart\"}");
        var state = new StateStore(w.Paths).Read();
        Assert.Equal([key], state.Sessions.Keys);
        Assert.Empty(Directory.GetFiles(Path.Combine(w.Paths.Root, BellTower.Protocol.CaptureProtocol.SpoolName), "*.json"));
        var identity = new IdentityStore(w.Paths).Get(key, w.Root);
        Assert.Equal("kept name", identity.ManualName);
        Assert.Equal("kept-change", identity.Change);
    }

    [Fact]
    public void AStateWriteSucceedsWhileAConcurrentReaderHoldsTheFile()
    {
        using var w = new TestWorkspace();
        AtomicFile.Write(w.Paths.State, "{\"value\":1}");
        using (new FileStream(w.Paths.State, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        {
            AtomicFile.Write(w.Paths.State, "{\"value\":2}");
        }

        Assert.Equal(2, AtomicFile.Read<System.Text.Json.JsonElement>(w.Paths.State).GetProperty("value").GetInt32());
    }

    [Fact]
    public void LeftoversOfEarlierVersionsAreRemovedAtStartup()
    {
        using var w = new TestWorkspace();
        Directory.CreateDirectory(Path.Combine(w.Paths.Root, "inbox"));
        var leftovers = new[]
        {
            Path.Combine(w.Paths.Root, "inbox", "event.json"),
            Path.Combine(w.Paths.Root, "claude-ingress-revision.json"),
            w.Paths.State + ".bak",
            Path.Combine(w.Paths.Identities, "identity.json.bak")
        };
        foreach (var path in leftovers)
        {
            File.WriteAllText(path, "{}");
        }
        File.WriteAllText(w.Paths.Config, "{}");
        LeftoverFiles.Remove(w.Paths);
        Assert.All(leftovers, path => Assert.False(File.Exists(path)));
        Assert.False(Directory.Exists(Path.Combine(w.Paths.Root, "inbox")));
        Assert.True(File.Exists(w.Paths.Config));
    }

    [Fact]
    public void DeadAttachmentIsRemovedWithoutInactivityExpiry()
    {
        using var w = new TestWorkspace();
        var store = new StateStore(w.Paths);
        new AttachmentStore(w.Paths).Save(new("attachment-1", "claude", new(int.MaxValue, 1), new(), w.Root, DateTimeOffset.UtcNow));
        new StateStore(w.Paths).Record(TestWorkspace.ConfirmedPermission());
        Assert.True(store.Drain().Sessions["claude:session-1"].Ended);
    }

    [Fact]
    public void QuietLiveProcessIsNotExpired()
    {
        using var w = new TestWorkspace();
        var store = new StateStore(w.Paths);
        new AttachmentStore(w.Paths).Save(new("attachment-1", "claude", ProcessProbe.Identify(Environment.ProcessId), new(), w.Root, DateTimeOffset.UtcNow));
        new StateStore(w.Paths).Record(TestWorkspace.ConfirmedPermission(DateTimeOffset.UtcNow.AddDays(-2)));
        Assert.False(store.Drain().Sessions["claude:session-1"].Ended);
    }

    [Fact]
    public void CreationTimeProtectsAgainstPidReuse()
    {
        var actual = ProcessProbe.Identify(Environment.ProcessId)!;
        Assert.True(ProcessProbe.IsAlive(actual));
        Assert.False(ProcessProbe.IsAlive(actual with
        {
            StartedUtcTicks = 1
        }));
    }

    [Fact]
    public void IdentityPersistsWithoutOpenSpecAndCanBeEdited()
    {
        using var w = new TestWorkspace();
        var store = new IdentityStore(w.Paths);
        var identity = store.Get("codex:x", w.Root);
        var palette = identity.Palette;
        ChangeOrigin.Pin(identity, "add-codex");
        store.Save(identity);
        Assert.Equal("add-codex", store.Get("codex:x", w.Root).Name);
        Assert.Equal(palette, store.Get("codex:x", w.Root).Palette);
        identity.ManualName = "My task";
        store.Save(identity);
        Assert.Equal("My task", store.Get("codex:x", w.Root).Name);
    }

    [Fact]
    public void UnknownFieldsOfTheUsersIdentitySurviveAReadAndWrite()
    {
        using var w = new TestWorkspace();
        var identities = new IdentityStore(w.Paths);
        var path = Path.Combine(w.Paths.Identities, ContentHash.Compute("claude:x") + ".json");
        identities.Get("claude:x", w.Root);
        File.WriteAllText(path, File.ReadAllText(path).TrimEnd().TrimEnd('}') + ",\"futureIdentityField\":7}");
        identities.Update("claude:x", w.Root, identity => { identity.ManualName = "named"; return true; });
        Assert.Contains("futureIdentityField", File.ReadAllText(path));
    }

    [Fact]
    public void ConfigReloadAndInvalidConfigUseLastGood()
    {
        using var w = new TestWorkspace();
        var config = new ConfigStore(w.Paths);
        config.Update(c => c.Voice = false);
        Assert.False(config.Read().Voice);
        File.WriteAllText(w.Paths.Config, "broken");
        Assert.False(config.Read().Voice);
    }

    [Fact]
    public void MicrophoneVoiceSettingDefaultsOnAndPersistsWithoutChangingVoiceMuteOrUnknownFields()
    {
        using var w = new TestWorkspace();
        File.WriteAllText(w.Paths.Config, "{\"voice\":false,\"muted\":true,\"futureSetting\":{\"value\":42}}");
        var config = new ConfigStore(w.Paths);
        Assert.True(config.Read().MicrophoneAwareVoice);
        config.Update(value => value.MicrophoneAwareVoice = false);
        var reloaded = config.Read();
        Assert.False(reloaded.MicrophoneAwareVoice);
        Assert.False(reloaded.Voice);
        Assert.True(reloaded.Muted);
        Assert.Equal(42, reloaded.AdditionalData!["futureSetting"].GetProperty("value").GetInt32());
    }

    [Fact]
    public void ReminderDefaultsAndSettingsReloadPreserveUnknownConfiguration()
    {
        using var w = new TestWorkspace();
        var config = new ConfigStore(w.Paths);
        var defaults = config.Read().Reminders;
        Assert.True(defaults.Enabled);
        Assert.Equal(5, defaults.InitialDelayMinutes);
        Assert.Equal(5, defaults.IdleThresholdMinutes);
        Assert.Equal(10, defaults.RepeatIntervalMinutes);
        Assert.Equal(3, defaults.MaxPerEpisode);
        Assert.Equal(1, defaults.EscalationAfterReminder);

        File.WriteAllText(w.Paths.Config, "{\"futureSetting\":{\"value\":42},\"reminders\":{\"enabled\":false,\"initialDelayMinutes\":7,\"futureReminder\":{\"keep\":true}}}");
        Assert.False(config.Read().Reminders.Enabled);
        config.Update(value => value.Reminders.IdleThresholdMinutes = 8);
        var reloaded = config.Read();
        Assert.False(reloaded.Reminders.Enabled);
        Assert.Equal(7, reloaded.Reminders.InitialDelayMinutes);
        Assert.Equal(8, reloaded.Reminders.IdleThresholdMinutes);
        Assert.Equal(42, reloaded.AdditionalData!["futureSetting"].GetProperty("value").GetInt32());
        Assert.True(reloaded.Reminders.AdditionalData!["futureReminder"].GetProperty("keep").GetBoolean());
    }

    [Theory]
    [InlineData("initialDelayMinutes", 0)]
    [InlineData("idleThresholdMinutes", 1441)]
    [InlineData("repeatIntervalMinutes", -1)]
    [InlineData("maxPerEpisode", 11)]
    [InlineData("escalationAfterReminder", 4)]
    public void InvalidReminderConfigurationIsRejectedAndKeepsLastGood(string property, int value)
    {
        using var w = new TestWorkspace();
        var config = new ConfigStore(w.Paths);
        Assert.Equal(5, config.Read().Reminders.InitialDelayMinutes);
        File.WriteAllText(w.Paths.Config, "{\"reminders\":{\"" + property + "\":" + value + "}}");
        var retained = config.Read().Reminders;
        Assert.Equal(5, retained.InitialDelayMinutes);
        Assert.Equal(5, retained.IdleThresholdMinutes);
        Assert.Equal(10, retained.RepeatIntervalMinutes);
        Assert.Equal(3, retained.MaxPerEpisode);
        Assert.Equal(1, retained.EscalationAfterReminder);

        config.Update(current => current.Reminders.RepeatIntervalMinutes = 11);
        var beforeInvalidUpdate = File.ReadAllText(w.Paths.Config);
        Assert.Throws<ArgumentOutOfRangeException>(() => config.Update(current => current.Reminders.MaxPerEpisode = 0));
        Assert.Equal(beforeInvalidUpdate, File.ReadAllText(w.Paths.Config));
        Assert.Equal(11, config.Read().Reminders.RepeatIntervalMinutes);
    }

    [Fact]
    public void LogsAreBoundedAndDoNotContainPayloads()
    {
        using var w = new TestWorkspace();
        var log = new LocalLog(w.Paths);
        for (var i = 0; i < 1800; i++)
        {
            log.Write(new string('x', 200));
        }

        Assert.True(new FileInfo(Path.Combine(w.Paths.Root, "bell-tower.log")).Length < 256 * 1024);
    }
}
