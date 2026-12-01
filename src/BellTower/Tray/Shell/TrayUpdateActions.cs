using BellTower.Cli;
using BellTower.Distribution;
using BellTower.IO;
using BellTower.Updates;

namespace BellTower.Tray.Shell;

// The Updates page over the tray's discovery and the explicit update command, as the former tray menu items used them.
public sealed class TrayUpdateActions(DataPaths paths, UpdateDiscovery updates, CancellationToken cancellation) : IUpdateActions
{
    public string RunningVersion => ApplicationInfo.Display;

    public string SelectedVersion
    {
        get
        {
            try
            {
                if (Installation.ForPayload(Environment.ProcessPath!) is { } installation)
                { return installation.DisplayVersion(installation.Selection().Version); }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
            { return "unknown"; }
            return "no versioned installation (development build)";
        }
    }

    public string? OfferedVersion() => updates.Hint()?.Version;

    public async Task<string> CheckAsync()
    {
        var result = await updates.CheckAsync(true, cancellation);
        return result?.Error ?? (updates.Hint() is { } offer ? "Update available: " + offer.Version + ". Use Install update on this page." : "No newer compatible stable release available.");
    }

    public async Task<string> InstallAsync()
    {
        var start = new System.Diagnostics.ProcessStartInfo(Installation.StableExecutable(Environment.ProcessPath!))
        { UseShellExecute = false, CreateNoWindow = true, WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in new[] { "update", "--data-dir", paths.Root })
        { start.ArgumentList.Add(argument); }
        using var process = System.Diagnostics.Process.Start(start) ?? throw new IOException("Update command could not start.");
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync(cancellation);
        return (await output) + (await error);
    }
}
