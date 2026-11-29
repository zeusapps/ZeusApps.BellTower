using System.Text.Json;
using BellTower.Core;
using BellTower.Protocol;
using BellTower.Providers;

namespace BellTower.Tests.Testing;

internal static class SelectionObserverExtensions
{
    /// <summary>Observes a hook's OpenSpec selection through the capture envelope the ingress would have spooled for it.</summary>
    public static void Observe(this OpenSpecSelectionObserver observer, string key, string directory, JsonElement input)
    {
        var separator = key.IndexOf(':');
        var (provider, session) = (key[..separator], key[(separator + 1)..]);
        var now = DateTimeOffset.UtcNow;
        var envelope = CaptureFactory.Create(provider, input, new Attachment("selection-" + provider, provider, null, new(), directory, now), now)!;
        observer.Observe(envelope with { Observation = envelope.Observation with { SessionId = session, Directory = directory } });
    }
}
