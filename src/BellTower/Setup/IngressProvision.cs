using System.Diagnostics;
using BellTower.Distribution;
using BellTower.IO;
using BellTower.Protocol;

namespace BellTower.Setup;

public sealed record IngressProvision(string Source, string Hash, string Target, string[] Providers, CodexHookShell? CodexShell = null, string? Launcher = null)
{
    public static IngressProvision? Plan(string executable, DataPaths paths, IEnumerable<string>? providers = null)
    {
        var root = Path.GetDirectoryName(Path.GetFullPath(executable))!;
        if (!File.Exists(Path.Combine(root, "installation.json")))
        {
            return null; // Development CLI keeps its separately tested normalized event path.
        }
        var installation = new Installation(root);
        var payload = installation.Payload(installation.Selection().Version);
        var contract = DistributionJson.Read<ReleaseContract>(Path.Combine(payload, "release.json"));
        if (contract.Files?.GetValueOrDefault("bell-tower-ingress.exe") is not { } hash)
        {
            throw new InvalidDataException("Selected package has no compatible fast ingress. Install a complete compatible package before setup.");
        }
        var source = Path.Combine(payload, "bell-tower-ingress.exe");
        if (!File.Exists(source) || Installation.Hash(source) != hash)
        {
            throw new InvalidDataException("Packaged ingress hash mismatch.");
        }
        var target = StableIngress.PathIn(paths.Root);
        var selectedProviders = (providers ?? []).Distinct(StringComparer.Ordinal).ToArray();
        CodexHookShell? codexShell = OperatingSystem.IsWindows() && selectedProviders.Contains("codex", StringComparer.Ordinal)
            ? ProviderHookProbe.SelectCodexShell(executable, source)
            : null;
        return new(source, hash, target, selectedProviders, codexShell, installation.Launcher);
    }

    public void Apply(DataPaths paths)
    {
        Installation.EnsurePlainPath(Target);
        if (Installation.Hash(Source) != Hash)
        {
            throw new IOException("Ingress changed since preview; rerun setup.");
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Target)!);
        // The stable file carries the selected version's ingress; provider hooks name this one path.
        StableIngress.Place(Target, Source);
        if (Installation.Hash(Target) != Hash)
        {
            throw new IOException("Ingress copy verification failed.");
        }

        // Validate the exact helper path that will be written into provider settings.
        // Provider events still go to a disposable data directory until both provider probes pass.
        foreach (var provider in Providers)
        {
            ProviderHookProbe.Verify(provider, Source, Target, provider == "codex" ? CodexShell : null);
        }

        var start = new ProcessStartInfo(Target)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("--protocol-info");
        using var process = Process.Start(start) ?? throw new IOException("Ingress probe could not start.");
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(3000))
        {
            process.Kill(); // Only the disposable protocol-probe process belongs to this operation.
            throw new IOException("Ingress protocol probe timed out.");
        }
        if (process.ExitCode != 0 || error.GetAwaiter().GetResult().Length != 0 ||
            output.GetAwaiter().GetResult().Trim() != "{\"protocol\":1,\"minimumConsumer\":1,\"maximumConsumer\":1}")
        {
            throw new InvalidDataException("Ingress protocol probe failed.");
        }
        // The ingress starts a stopped tray only from this recorded stable launcher (never a versioned payload) and searches nowhere.
        if (Launcher is not null)
        {
            HookTrayStart.RecordLauncher(paths.Root, Launcher);
            // The fallback start: an on-demand task with no trigger. A failure leaves only the shell start, which doctor reports.
            HookStartTaskSetup.Register(paths.Root, Launcher);
        }
    }
}
