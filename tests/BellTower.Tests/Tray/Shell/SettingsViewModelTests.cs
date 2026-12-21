using System.Text.Json;
using BellTower.Core;
using BellTower.Distribution;
using BellTower.IO;
using BellTower.Tests.Testing;
using BellTower.Tray.Shell;
using Xunit;
using static BellTower.Tests.Tray.Shell.ShellFixtures;

namespace BellTower.Tests.Tray.Shell;

public sealed class SettingsViewModelTests
{
    private static (SoundViewModel Page, ConfigStore Store, List<string> Changes) Sound(TestWorkspace workspace, Func<string?>? choose = null)
    {
        var store = new ConfigStore(workspace.Paths);
        var changes = new List<string>();
        return (new SoundViewModel(store, new ToneLibrary(workspace.Paths), () => changes.Add("changed"), () => changes.Add("test"), choose ?? (() => null), () => "microphone unknown"), store, changes);
    }

    [Fact]
    public void EachSoundControlWritesTheValueTheTrayMenuItemWrote()
    {
        using var workspace = new TestWorkspace();
        var (page, store, changes) = Sound(workspace);
        page.Muted = true;
        page.Voice = false;
        page.MicrophoneAware = false;
        page.Volume = SoundViewModel.VolumeOptions.Single(option => option.Value == 50);
        page.ClassicChimeCommand.Execute(null);
        var config = store.Read();
        Assert.True(config.Muted);
        Assert.False(config.Voice);
        Assert.False(config.MicrophoneAwareVoice);
        Assert.Equal(50, config.NotificationVolume);
        Assert.Equal("builtin:chime", config.ToneFile);
        Assert.Equal("Classic chime", page.Tone);
        Assert.Equal(4, changes.Count);
        page.Volume = SoundViewModel.VolumeOptions[0];
        Assert.Null(store.Read().NotificationVolume);
        page.TestSoundCommand.Execute(null);
        Assert.Equal("test", changes[^1]);
    }

    [Fact]
    public void SoundValuesChangedElsewhereAreReadWhenThePageIsShown()
    {
        using var workspace = new TestWorkspace();
        var (page, store, changes) = Sound(workspace);
        store.Update(config => { config.NotificationVolume = 30; config.Muted = true; });
        page.OnShown();
        Assert.Equal(30, page.Volume.Value);
        Assert.True(page.Muted);
        // Reading the stored values is not a change.
        Assert.Empty(changes);
        store.Update(config => config.NotificationVolume = null);
        page.OnShown();
        Assert.Equal("Off", page.Volume.Label);
    }

    [Fact]
    public void AToneErrorIsShownOnTheSoundPage()
    {
        using var workspace = new TestWorkspace();
        var (page, store, _) = Sound(workspace, () => Path.Combine(workspace.Root, "missing.wav"));
        page.ChooseWavCommand.Execute(null);
        Assert.StartsWith("The notification tone could not be selected:", page.Status);
        Assert.Null(store.Read().ToneFile);
    }

    [Fact]
    public void ReminderValuesAreValidatedWithTheirAllowedRangeAndStoredTogether()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        var changes = 0;
        var page = new RemindersViewModel(store, () => changes++);
        page.InitialDelay = "1441";
        page.Save();
        Assert.Contains("from 1 to 1440", page.Error);
        page.InitialDelay = "8";
        page.MaxPerEpisode = "11";
        page.Save();
        Assert.Contains("from 1 to 10", page.Error);
        page.MaxPerEpisode = "2";
        page.EscalationAfter = "3";
        page.Save();
        Assert.Contains("cannot exceed", page.Error);
        Assert.Equal(new ReminderSettings().InitialDelayMinutes, store.Read().Reminders.InitialDelayMinutes);
        Assert.Equal(0, changes);
        page.EscalationAfter = "2";
        page.IdleThreshold = "9";
        page.RepeatInterval = "11";
        page.Save();
        var saved = store.Read().Reminders;
        Assert.Equal((8, 9, 11, 2, 2), (saved.InitialDelayMinutes, saved.IdleThresholdMinutes, saved.RepeatIntervalMinutes, saved.MaxPerEpisode, saved.EscalationAfterReminder));
        Assert.Equal("", page.Error);
        page.Enabled = false;
        Assert.False(store.Read().Reminders.Enabled);
        Assert.Equal(2, changes);
    }

    [Fact]
    public void TheRemindersPageStoresTheInPlaceValuesAndLeavesOtherConfigurationAlone()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        store.Update(config => { config.Muted = true; config.Reminders.RepeatIntervalMinutes = 17; });
        var changes = 0;
        var page = new RemindersViewModel(store, () => changes++);
        Assert.Equal(("2", "5"), (page.RecentInputMinutes, page.HeldBackDelayMinutes));
        page.RecentInputMinutes = "3";
        page.HeldBackDelayMinutes = "10";
        page.Save();
        var saved = store.Read();
        Assert.Equal((3, 10), (saved.InPlace.RecentInputMinutes, saved.InPlace.HeldBackDelayMinutes));
        Assert.True(saved.Muted);
        Assert.Equal(17, saved.Reminders.RepeatIntervalMinutes);
        Assert.Equal(1, changes);
        store.Update(config => config.InPlace.HeldBackDelayMinutes = 20);
        page.OnShown();
        Assert.Equal("20", page.HeldBackDelayMinutes);
    }

    [Theory]
    [InlineData("0", "5", "from 1 to 60")]
    [InlineData("61", "5", "from 1 to 60")]
    [InlineData("2", "1441", "from 1 to 1440")]
    public void TheRemindersPageRejectsInPlaceValuesOutsideTheirRange(string recent, string held, string range)
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        var changes = 0;
        var page = new RemindersViewModel(store, () => changes++);
        page.RecentInputMinutes = recent;
        page.HeldBackDelayMinutes = held;
        page.Save();
        Assert.Contains(range, page.Error);
        Assert.Equal((2, 5), (store.Read().InPlace.RecentInputMinutes, store.Read().InPlace.HeldBackDelayMinutes));
        Assert.Equal(0, changes);
    }

    [Fact]
    public void SavingRemindersKeepsFieldsThisBuildDoesNotKnow()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        using var extension = JsonDocument.Parse("{\"version\":1}");
        store.Update(value =>
        {
            value.AdditionalData = new() { ["futureRoot"] = extension.RootElement.Clone() };
            value.Reminders.AdditionalData = new() { ["futureReminder"] = extension.RootElement.Clone() };
        });
        var page = new RemindersViewModel(store, () => { });
        page.RepeatInterval = "12";
        page.Save();
        var reloaded = store.Read();
        Assert.Equal(12, reloaded.Reminders.RepeatIntervalMinutes);
        Assert.True(reloaded.AdditionalData!.ContainsKey("futureRoot"));
        Assert.True(reloaded.Reminders.AdditionalData!.ContainsKey("futureReminder"));
    }

    [Fact]
    public void TheTerminalsToggleWritesNativePresentationAndRaisesConfigurationChanged()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        var changes = 0;
        var page = new TerminalsViewModel(store, () => changes++);
        Assert.True(page.NativePresentation);
        page.NativePresentation = false;
        Assert.False(store.Read().NativePresentation);
        Assert.Equal(1, changes);
        store.Update(config => config.NativePresentation = true);
        page.OnShown();
        Assert.True(page.NativePresentation);
        Assert.Equal(1, changes);
    }

    [Fact]
    public void TheStripPageStoresTheOrientationAndLeavesOtherConfigurationAlone()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        store.Update(config =>
        {
            config.Muted = true;
            config.Reminders.RepeatIntervalMinutes = 17;
        });
        var changes = 0;
        var page = new StripPageViewModel(store, () => changes++);
        Assert.True(page.IsHorizontal);
        page.IsVertical = true;
        var saved = store.Read();
        Assert.Equal(StripOrientation.Vertical, saved.StripOrientation);
        Assert.True(saved.Muted);
        Assert.Equal(17, saved.Reminders.RepeatIntervalMinutes);
        Assert.Equal(1, changes);
        store.Update(config => config.StripOrientation = StripOrientation.Horizontal);
        page.OnShown();
        Assert.True(page.IsHorizontal);
        Assert.Equal(1, changes);
    }

    [Fact]
    public async Task TheUpdatesPageChecksInstallsAndTogglesAutomaticChecks()
    {
        using var workspace = new TestWorkspace();
        var store = new ConfigStore(workspace.Paths);
        var updates = new FakeUpdates();
        var page = new UpdatesViewModel(store, () => { }, updates);
        Assert.False(page.CanInstall);
        await page.CheckAsync();
        Assert.Equal("No newer compatible stable release available.", page.Status);
        Assert.False(page.CanInstall);
        updates.Offer = "0.2.0";
        updates.CheckMessage = "Update available: 0.2.0. Use Install update on this page.";
        await page.CheckAsync();
        Assert.Equal("0.2.0", page.Offer);
        Assert.True(page.CanInstall);
        await page.InstallAsync();
        Assert.Equal("staged: 0.2.0", page.Status);
        updates.InstallFails = new IOException("Update command could not start.");
        await page.InstallAsync();
        Assert.Equal("Update could not complete: Update command could not start.", page.Status);
        Assert.False(page.Busy);
        page.AutomaticChecks = false;
        Assert.False(store.Read().Updates.Enabled);
        Assert.True(store.Read().Voice);
    }

    [Theory]
    [InlineData("0.1.11", null, "0.1.11")]
    [InlineData("0.1.9001", "dev", "0.1.9001 dev abc1234 (2026-12-01 10:00 UTC)")]
    public void AboutAndTheWindowTitleShowTheRunningVersion(string version, string? channel, string expected)
    {
        var display = channel is null ? version : VersionDisplay.Format(version, new ReleaseBuild(channel, "abc1234", false, new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), "0.1.9"));
        Assert.Equal(expected, display);
        var about = new AboutViewModel(display, @"C:\Data");
        Assert.Equal(expected, about.Version);
        Assert.Equal("Bell Tower v" + expected, AboutViewModel.WindowTitle(display));
        Assert.Equal(!string.IsNullOrEmpty(channel), VersionDisplay.IsDev(AboutViewModel.WindowTitle(display)));
    }

    [Fact]
    public async Task AnUpdateFailureReachesTheUpdatesPageAndRaisesTheWindow()
    {
        using var workspace = new TestWorkspace();
        var shell = NewShell(workspace);
        var raised = 0;
        shell.RaiseRequested += () => raised++;
        var updates = new FakeUpdates { InstallFails = new IOException("Update command could not start.") };
        var page = new UpdatesViewModel(new ConfigStore(workspace.Paths), () => { }, updates, message => shell.Show(AppPage.Updates, message, raise: true));
        await page.InstallAsync();
        Assert.Equal(1, raised);
        Assert.Equal(AppPage.Updates, shell.Current.Page);
        Assert.Equal("Update could not complete: Update command could not start.", shell.PageOf(AppPage.Updates).Status);
        Assert.Equal("", shell.PageOf(AppPage.Sessions).Status);
    }
}
