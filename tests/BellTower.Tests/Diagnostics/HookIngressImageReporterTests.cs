using System.Text;
using System.Text.Json;
using BellTower.Diagnostics;
using BellTower.IO;
using BellTower.Setup;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Diagnostics;

public sealed class HookIngressImageReporterTests
{
    private static readonly byte[] Selected = Encoding.UTF8.GetBytes("selected ingress");
    private static readonly byte[] Other = Encoding.UTF8.GetBytes("another ingress");

    // The owned hook commands of one provider name either the stable ingress file or an old per-hash image; the stable file holds some version's ingress.
    [Theory]
    [InlineData("claude", false, true, HookIngressImageReporter.Current)]
    [InlineData("claude", false, false, HookIngressImageReporter.Mismatch)]
    [InlineData("claude", true, true, HookIngressImageReporter.PerHash)]
    [InlineData("codex", false, true, HookIngressImageReporter.Current)]
    [InlineData("codex", false, false, HookIngressImageReporter.Mismatch)]
    [InlineData("codex", true, true, HookIngressImageReporter.PerHash)]
    public void ReportsCurrentMismatchOrPerHashForTheProvider(string provider, bool perHash, bool stableIsSelected, string expected)
    {
        using var workspace = new TestWorkspace();
        var root = workspace.Paths.Root;
        Directory.CreateDirectory(StableIngress.Directory(root));
        File.WriteAllBytes(StableIngress.PathIn(root), stableIsSelected ? Selected : Other);
        var ingress = perHash ? Path.Combine(StableIngress.LegacyImages(root), new string('a', 64), StableIngress.FileName) : StableIngress.PathIn(root);
        var command = new HookCommandBuilder("bell-tower.exe", workspace.Paths, ingress).Build("event", provider);
        var home = Path.Combine(workspace.Root, provider + "-home");
        var settings = Path.Combine(home, provider == "claude" ? "settings.json" : "hooks.json");
        Directory.CreateDirectory(home);
        File.WriteAllText(settings, Json.Encode(new { hooks = new { Stop = new[] { new { hooks = new[] { new { type = "command", command } } } } } }));
        AtomicFile.Write(Path.Combine(root, "integration.json"), Json.Encode(new IntegrationOwnership(new() { [settings] = [command] }, [])));

        var launcher = Path.Combine(workspace.Root, "install", "bell-tower.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(launcher)!);
        File.WriteAllText(launcher, "launcher");
        BellTower.Protocol.HookTrayStart.RecordLauncher(root, launcher);
        var selected = BellTower.Distribution.Installation.Hash(WriteSelected(workspace));
        var image = provider == "claude"
            ? new HookIngressImageReporter(workspace.Paths, () => selected, home, null).Provider(provider)
            : new HookIngressImageReporter(workspace.Paths, () => selected, null, home).Provider(provider);

        Assert.Equal(expected, image.Status);
        Assert.Equal(expected == HookIngressImageReporter.Current, image.Advice is null);
        using var report = JsonDocument.Parse(Json.Encode(new HookStartReporter(workspace.Paths, () => selected, provider == "claude" ? home : null, provider == "codex" ? home : null).Report()));
        Assert.Equal(expected == HookIngressImageReporter.Current ? "available" : "needs attention: " + image.Advice, Availability(report));
    }

    private static string Availability(JsonDocument report) =>
        report.RootElement.EnumerateObject().Single(property => property.Name.Equals("availability", StringComparison.OrdinalIgnoreCase)).Value.GetString()!;

    private static string WriteSelected(TestWorkspace workspace)
    {
        var path = Path.Combine(workspace.Root, "selected-ingress.exe");
        File.WriteAllBytes(path, Selected);
        return path;
    }
}
