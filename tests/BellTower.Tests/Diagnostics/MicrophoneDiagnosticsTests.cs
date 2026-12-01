using System.Text.Json;
using BellTower.Core;
using BellTower.Diagnostics;
using BellTower.IO;
using BellTower.Tests.Testing;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Diagnostics;

public sealed class MicrophoneDiagnosticsTests
{
    private sealed class Probe(MicrophoneActivitySnapshot snapshot) : IMicrophoneActivitySource
    {
        public int Calls { get; private set; }

        public MicrophoneActivitySnapshot GetSnapshot()
        {
            Calls++;
            return snapshot;
        }
    }

    [Fact]
    public void DoctorUsesOneInjectedMicrophoneSnapshotAndReportsPolicyScope()
    {
        using var workspace = new TestWorkspace();
        new ConfigStore(workspace.Paths).Update(config => config.MicrophoneAwareVoice = true);
        var observedAt = DateTimeOffset.UtcNow;
        var probe = new Probe(new(MicrophoneUsageState.Inactive, observedAt, "fixture: no shared capture session"));

        using var report = JsonDocument.Parse(Json.Encode(new DiagnosticsReporter(workspace.Paths, probe).Report()));
        var microphone = report.RootElement.GetProperty("microphoneAwareVoice");

        Assert.True(microphone.GetProperty("enabled").GetBoolean());
        Assert.Equal("inactive", microphone.GetProperty("state").GetString());
        Assert.Equal(observedAt, microphone.GetProperty("observedAt").GetDateTimeOffset());
        Assert.Equal("fixture: no shared capture session", microphone.GetProperty("reason").GetString());
        Assert.Contains("shared-mode", microphone.GetProperty("scope").GetString());
        Assert.Equal(1, probe.Calls);
    }

    [Theory]
    [InlineData(50, 0.75f, false, "50%", "75%", "49%")]
    [InlineData(50, 0.35f, false, "50%", "35%", "100%")]
    public void DoctorReportsTheNotificationVolumeFromAnInjectedEndpointReading(int target, float master, bool muted, string setting, string masterText, string session)
    {
        using var workspace = new TestWorkspace();
        new ConfigStore(workspace.Paths).Update(config => config.NotificationVolume = target);
        using var report = JsonDocument.Parse(Json.Encode(new DiagnosticsReporter(workspace.Paths, null, () => (master, muted)).Report()));
        var volume = report.RootElement.GetProperty("notificationVolume");
        Assert.Equal(setting, volume.GetProperty("setting").GetString());
        Assert.Equal(masterText, volume.GetProperty("masterVolume").GetString());
        Assert.Equal(session, volume.GetProperty("nextSessionVolume").GetString());
        Assert.Contains("never exceeds or changes the master volume", volume.GetProperty("scope").GetString());
    }
}
