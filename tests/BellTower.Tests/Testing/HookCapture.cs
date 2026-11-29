using System.Text.Json;
using BellTower.Core;
using BellTower.Protocol;

namespace BellTower.Tests.Testing;

internal static class HookCapture
{
    /// <summary>Delivers a hook the way the tray receives it: a capture envelope of a process-less attachment (or the given one) in the spool, drained into state and identities.</summary>
    public static void Deliver(TestWorkspace workspace, string provider, string hookJson, DateTimeOffset? at = null, Attachment? attachment = null)
    {
        using var document = JsonDocument.Parse(hookJson);
        var now = at ?? DateTimeOffset.UtcNow;
        var directory = document.RootElement.TryGetProperty("cwd", out var cwd) && cwd.GetString() is { Length: > 0 } text ? text : workspace.Root;
        var envelope = CaptureFactory.Create(provider, document.RootElement,
            attachment ?? new Attachment("hook-" + provider, provider, null, new(), directory, now), now)!;
        CaptureSpool.Write(workspace.Paths.Root, envelope);
        new BellTower.IO.StateStore(workspace.Paths).Drain();
    }
}
