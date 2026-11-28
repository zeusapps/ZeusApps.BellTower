using System.Text.Json.Nodes;
using BellTower.IO;
using BellTower.Setup;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Setup;

public sealed class StableIngressSetupTests
{
    // Setup writes both providers' hook commands with the one stable ingress path. A setup rerun over commands that name an old per-hash image replaces only the owned
    // entries and keeps unrelated hooks. The per-hash folder goes only when no owned hook of either provider names it, so setup for one client keeps the other's hooks working.
    [Theory]
    [InlineData("claude", "codex")]
    [InlineData("codex", "claude")]
    public void SetupRewritesOwnedPerHashHooksToTheStablePathAndKeepsTheImagesUntilNoProviderNamesThem(string first, string second)
    {
        using var workspace = new TestWorkspace();
        var root = workspace.Paths.Root;
        var perHash = Path.Combine(StableIngress.LegacyImages(root), new string('a', 64), StableIngress.FileName);
        Directory.CreateDirectory(Path.GetDirectoryName(perHash)!);
        File.WriteAllText(perHash, "old image");
        Directory.CreateDirectory(StableIngress.Directory(root));
        File.WriteAllText(StableIngress.PathIn(root), "selected ingress");

        var oldEditor = new ProviderSettingsEditor(new HookCommandBuilder("unused", workspace.Paths, perHash));
        var ownership = new IntegrationOwnership([], []);
        var settings = new Dictionary<string, string>();
        foreach (var provider in new[] { first, second })
        {
            var path = Path.Combine(workspace.Root, provider + (provider == "claude" ? "-settings.json" : "-hooks.json"));
            var text = oldEditor.Edit(provider, path, null, new([], []), ownership, false, false);
            var document = JsonNode.Parse(text)!;
            document["hooks"]!["PreCompact"] = new JsonArray(new JsonObject { ["hooks"] = new JsonArray(new JsonObject { ["type"] = "command", ["command"] = "echo mine" }) });
            settings[provider] = path;
            File.WriteAllText(path, document.ToJsonString());
        }
        AtomicFile.Write(Path.Combine(root, "integration.json"), Json.Encode(ownership));

        Rerun(workspace, first, settings[first]);
        Assert.True(Directory.Exists(StableIngress.LegacyImages(root)), "The other client's hooks still name the images.");
        Assert.Contains(PerHashCommands(settings[second]), command => command.Length > 0);

        Rerun(workspace, second, settings[second]);
        Assert.False(Directory.Exists(StableIngress.LegacyImages(root)));
        foreach (var path in settings.Values)
        {
            var commands = Commands(path);
            Assert.Contains("echo mine", commands);
            var owned = commands.Where(command => command != "echo mine").ToList();
            Assert.NotEmpty(owned);
            Assert.All(owned, command => Assert.Contains("provider-ingress/bell-tower-ingress.exe", command));
        }
    }

    private static void Rerun(TestWorkspace workspace, string provider, string path)
    {
        var manifest = Path.Combine(workspace.Paths.Root, "integration.json");
        var previous = Json.Decode<IntegrationOwnership>(File.ReadAllText(manifest));
        var next = new IntegrationOwnership(new(previous.Commands), new(previous.StatusLines)) { Handlers = new(previous.Handlers) };
        var before = File.ReadAllText(path);
        var after = new ProviderSettingsEditor(new HookCommandBuilder("unused", workspace.Paths, StableIngress.PathIn(workspace.Paths.Root))).Edit(provider, path, before, previous, next, false, false);
        var commit = new FileChange(manifest, File.ReadAllText(manifest), Json.Encode(next));
        new SetupPlan([new FileChange(path, before, after), commit], commitAfterActions: commit).Apply(workspace.Paths);
    }

    private static List<string> Commands(string path) => JsonNode.Parse(File.ReadAllText(path))!["hooks"]!.AsObject().SelectMany(pair => pair.Value!.AsArray())
        .SelectMany(group => group!["hooks"]!.AsArray()).Select(handler => handler!["command"]!.GetValue<string>().Replace('\\', '/')).ToList();

    private static List<string> PerHashCommands(string path) => Commands(path).Where(command => command.Contains("provider-ingress/1/")).ToList();
}
