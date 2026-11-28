using System.CommandLine;
using BellTower.Distribution;
using BellTower.Updates;

namespace BellTower.Cli;

internal sealed class UpdateCommand : Command
{
    public UpdateCommand(Option<string?> dataDirectory) : base("update", "Check for or install a Bell Tower version in the versioned Windows installation.")
    {
        var check = new Option<bool>("--check") { Description = "Check release metadata without installing a package." };
        var status = new Option<bool>("--status") { Description = "Read the last local update outcome without network access." };
        var from = new Option<string?>("--from") { Description = "Install a local package (such as a dev build) and select it. Its .sha256 and .release.json files sit next to the zip." };
        Options.Add(check);
        Options.Add(status);
        Options.Add(from);
        Validators.Add(result =>
        {
            var chosen = new[] { result.GetValue(check), result.GetValue(status), result.GetValue(from) is not null }.Count(value => value);
            if (chosen > 1)
            { result.AddError("--check, --status and --from cannot be combined."); }
        });
        SetAction(async (result, token) =>
        {
            var output = result.InvocationConfiguration.Output;
            var installation = Installation.ForPayload(Environment.ProcessPath!);
            if (result.GetValue(status))
            {
                var path = installation is null ? null : UpdateTransaction.OutcomePath(installation);
                var outcome = path is not null && File.Exists(path) ? DistributionJson.Read<UpdateOutcome>(path, 16384) : null;
                output.WriteLine($"Running {ApplicationInfo.Display}; selected {(installation is null ? "unpackaged" : installation.DisplayVersion(installation.Selection().Version))}.");
                output.WriteLine(outcome is null ? "No update outcome recorded." : $"{outcome.State}: {outcome.Version}. {outcome.Message}");
                return outcome?.State == "failed" ? 1 : 0;
            }
            if (!result.GetValue(check) && installation is null)
            { throw new InvalidOperationException("Self-update requires the versioned Windows ZIP layout. Extract a release into a stable separate installation and preview setup --desktop. Existing legacy sessions may require a one-time maintenance window; no sessions were stopped. See " + ReleaseOffer.Releases); }
            var paths = CommonOptions.Paths(result, dataDirectory);
            if (!result.GetValue(check))
            { Installation.EnsurePlainPath(paths.Root); }
            if (result.GetValue(from) is { } package)
            {
                var archive = Path.GetFullPath(package);
                var offer = DistributionJson.Read<ReleaseOffer>(archive[..^4] + ".release.json", 262144);
                return Launch(output, installation!, UpdateTransaction.StageLocal(installation!, paths, archive, offer), offer.Version, wait: true);
            }
            using var http = ReleaseClient.CreateClient();
            var client = new ReleaseClient(http);
            var discovery = new UpdateDiscovery(paths, client);
            var release = await discovery.CheckAsync(true, token);
            if (release?.Error is { } error)
            { throw new IOException(error); }
            var selected = installation is null ? ApplicationInfo.Display : installation.DisplayVersion(installation.Selection().Version);
            var effective = installation?.EffectiveVersion() ?? ReleaseContract.Effective(ApplicationInfo.Version, null);
            var basis = VersionDisplay.IsDev(selected) ? $" Stable releases are compared with its base version {effective}." : "";
            if (release?.Offer is not { } latest || ReleaseContract.Parse(latest.Version) <= effective)
            { output.WriteLine($"Running {ApplicationInfo.Display}; selected {selected}. No newer compatible stable release available.{basis}"); return 0; }
            output.WriteLine($"Running {ApplicationInfo.Display}; selected {selected}; available {latest.Version}. {latest.Page}");
            if (result.GetValue(check))
            { return 0; }
            var download = Path.Combine(paths.Root, "updates", "downloads", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(download);
            Installation.EnsurePlainPath(download);
            var downloaded = Path.Combine(download, latest.Contract.PackageName);
            await client.DownloadAsync(latest.Url, downloaded, ReleasePackage.MaximumBytes, token);
            await client.DownloadAsync(latest.Url + ".sha256", downloaded + ".sha256", 4096, token);
            return Launch(output, installation!, UpdateTransaction.Stage(installation!, paths, downloaded, latest), latest.Version, wait: false);
        });
    }

    /// <summary>
    /// Starts the target payload's coordinator for a staged plan; the transaction itself runs there. With <paramref name="wait"/> it also waits for that
    /// transaction to finish, prints its outcome and returns non-zero unless the version is active.
    /// </summary>
    internal static int Launch(TextWriter output, Installation installation, UpdatePlan plan, string version, bool wait)
    {
        try
        { UpdateTransaction.Start(plan); }
        catch (Exception startError)
        {
            UpdateTransaction.WriteOutcome(installation, plan, "failed", "Coordinator could not start: " + startError.Message);
            throw;
        }
        if (!wait)
        {
            output.WriteLine("staged: " + version + ". Wait for activation/monitoring recovery, then use bell-tower update --status. Running agent sessions remain open.");
            return 0;
        }
        var outcome = UpdateTransaction.WaitForOutcome(installation, plan.Id, TimeSpan.FromMinutes(2));
        output.WriteLine($"{outcome.State}: {outcome.Version}. {outcome.Message}");
        return outcome.State is "activated" or "monitoring-restored" ? 0 : 1;
    }
}
