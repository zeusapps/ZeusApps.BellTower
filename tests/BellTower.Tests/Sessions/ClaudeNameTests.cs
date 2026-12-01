using BellTower.Core;
using BellTower.IO;
using BellTower.Sessions;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Sessions;

// The Claude native-title adapter: the tray decides and publishes the name, the hook ingress delivers it. Fake data only.
public sealed class ClaudeNameTests : IDisposable
{
    private readonly TestWorkspace workspace = new();
    private IdentityStore Identities => new(workspace.Paths);
    private static readonly GitContext Plain = new();

    public void Dispose() => workspace.Dispose();

    private SessionState Claude(string id = "one", string? name = "Change A")
    {
        var session = IdentityFixtures.Session("claude", id, workspace.Root);
        Identities.Update(session.Key, workspace.Root, value => { value.ManualName = name; return true; });
        return session;
    }

    [Fact]
    public void ANamedSessionPublishesItsNameWithIntentRecordedFirstAndAFallbackPublishesNone()
    {
        var named = Claude();
        var fallback = Claude("two", null);
        var service = new ClaudeNameService(workspace.Paths);
        var store = new IdentityPresentationStore(workspace.Paths);
        var name = service.Prepare(named, Plain, Plain);
        Assert.Equal("Change A", name);
        var identity = Identities.Get(named.Key, workspace.Root);
        Assert.Equal("Change A", identity.NativePendingName);
        Assert.Equal(NativeNamePolicy.ClaudePendingStatus, NativeNamePolicy.StatusFor("claude", identity));
        store.Save(identity, Plain, nativeName: name);
        Assert.Equal("Change A", store.Read(named.Key)!.NativeName);

        Assert.Null(service.Prepare(fallback, Plain, Plain));
        store.Save(Identities.Get(fallback.Key, workspace.Root), Plain, nativeName: null);
        Assert.Null(store.Read(fallback.Key)!.NativeName);
    }

    [Fact]
    public void ASnapshotWrittenWithoutTheFieldReadsAsNoName()
    {
        var session = Claude();
        var path = Path.Combine(workspace.Paths.Root, "presentations", ContentHash.Compute(session.Key) + ".json");
        new IdentityPresentationStore(workspace.Paths).Save(Identities.Get(session.Key, workspace.Root), Plain);
        var legacy = System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path), @"\s*""nativeName"":[^\r\n]*", "");
        File.WriteAllText(path, legacy);
        Assert.DoesNotContain("nativeName", legacy);
        Assert.Null(new IdentityPresentationStore(workspace.Paths).Read(session.Key)!.NativeName);
    }

    [Fact]
    public void ANativeTitleSetOutsideBellTowerAtFirstEvaluationStartsPausedAndPublishesNothing()
    {
        var session = Claude();
        Identities.Update(session.Key, workspace.Root, value => { value.NativeTitle = "Typed by the user"; return true; });
        Assert.Null(new ClaudeNameService(workspace.Paths).Prepare(session, Plain, Plain));
        var identity = Identities.Get(session.Key, workspace.Root);
        Assert.False(identity.NativeSyncEnabled);
        Assert.StartsWith("paused", NativeNamePolicy.StatusFor("claude", identity));
        Assert.Equal("Typed by the user", identity.NativeTitle);
    }

    [Fact]
    public void ClaudeAndCodexSessionsInOneRepositoryKeepTheirOwnNamesAndPausingOneLeavesTheOther()
    {
        var claude = Claude(name: "Change A");
        var codex = IdentityFixtures.Session("codex", "one", workspace.Root);
        Identities.Update(codex.Key, workspace.Root, value => { value.ManualName = "Change B"; return true; });
        var service = new ClaudeNameService(workspace.Paths);
        Assert.Equal("Change A", service.Prepare(claude, Plain, Plain));
        var codexName = SessionPresentation.NativeName(Identities.Get(codex.Key, workspace.Root), Plain, Plain);
        Assert.Equal("Change B", codexName);
        NativeNameControl.SetEnabled(workspace.Paths, claude, false);
        Assert.Null(service.Prepare(claude, Plain, Plain));
        Assert.Equal("Change B", SessionPresentation.NativeName(Identities.Get(codex.Key, workspace.Root), Plain, Plain));
        Assert.True(Identities.Get(codex.Key, workspace.Root).NativeSyncEnabled);
    }
}
