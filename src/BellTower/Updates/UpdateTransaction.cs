using System.Diagnostics;
using BellTower.Distribution;
using BellTower.IO;
using BellTower.Setup;
using BellTower.Tray;

namespace BellTower.Updates;

public static class UpdateTransaction
{
    private const int BusyWaitMilliseconds = 5000;
    public static string Marker(DataPaths paths) => Path.Combine(paths.Root, "updates", "restart.json");
    public static string Presence(DataPaths paths) => Path.Combine(paths.Root, "updates", "tray.json");
    public static string PlanPath(Installation installation, string id) => Path.Combine(installation.Root, "updates", id, "plan.json");
    public static string OutcomePath(Installation installation) => Path.Combine(installation.Root, "updates", "outcome.json");
    private static string PendingPath(Installation installation) => Path.Combine(installation.Root, "updates", "pending.json");
    public static bool RestartPending(DataPaths paths)
    {
        try
        {
            if (!File.Exists(Marker(paths)))
            { return false; }
            var plan = DistributionJson.Read<UpdatePlan>(Marker(paths), 16384);
            return DateTimeOffset.UtcNow - plan.Created < TimeSpan.FromMinutes(10) && ProcessProbe.IsAlive(plan.Owner);
        }
        catch (Exception error) when (error is IOException or System.Text.Json.JsonException) { return false; }
    }
    public static bool CanStartTray(DataPaths paths)
    {
        if (!RestartPending(paths))
        { return true; }
        var plan = DistributionJson.Read<UpdatePlan>(Marker(paths), 16384);
        return Environment.GetEnvironmentVariable("BELLTOWER_UPDATE_ACTIVATION") == plan.Id;
    }
    /// <summary>Stages a downloaded stable release. It must be newer than the selected stable base version.</summary>
    public static UpdatePlan Stage(Installation installation, DataPaths paths, string archive, ReleaseOffer offer)
    {
        offer.EnsureStable();
        return Stage(installation, paths, archive, offer, local: false);
    }
    /// <summary>Stages a local package, such as a dev build: any version that is not installed yet.</summary>
    public static UpdatePlan StageLocal(Installation installation, DataPaths paths, string archive, ReleaseOffer offer)
    {
        offer.Validate();
        return Stage(installation, paths, archive, offer, local: true);
    }
    private static UpdatePlan Stage(Installation installation, DataPaths paths, string archive, ReleaseOffer offer, bool local)
    {
        using var mutation = Begin(installation, paths, out var selected);
        var target = Path.Combine(installation.Root, "versions", offer.Version);
        if (local)
        {
            if (Directory.Exists(target))
            { throw new IOException($"Version {offer.Version} is already installed; select it with: bell-tower use {offer.Version}"); }
        }
        // A dev selection counts as its stable base version, so a stable release can replace it.
        else if (ReleaseContract.Parse(offer.Version) <= installation.Contract(selected.Version).EffectiveVersion)
        { throw new IOException("This version is already selected or superseded."); }
        var id = Guid.NewGuid().ToString("N");
        var staging = Path.Combine(installation.Root, "updates", id);
        Installation.EnsurePlainPath(staging);
        Directory.CreateDirectory(staging);
        var payload = ReleasePackage.Extract(archive, Path.Combine(staging, "package"), offer);
        ReleasePackage.Probe(payload, offer.Version);
        using (var launch = new InstallationGate(installation.Root))
        {
            if (Directory.Exists(target))
            { throw new IOException("Candidate version already exists."); }
            Directory.Move(payload, target);
        }
        return Publish(installation, paths, selected.Version, offer.Version, id);
    }
    /// <summary>Plans selecting an installed version, newer or older. Nothing is extracted: the payload's contract and file hashes must verify.</summary>
    public static UpdatePlan StageUse(Installation installation, DataPaths paths, string version)
    {
        _ = ReleaseContract.Parse(version);
        using var mutation = Begin(installation, paths, out var selected);
        if (selected.Version == version)
        { throw new IOException($"Version {version} is already selected."); }
        if (!Directory.Exists(Path.Combine(installation.Root, "versions", version)))
        { throw new IOException($"Version {version} is not installed."); }
        var payload = installation.Payload(version);
        Installation.VerifyFiles(payload, installation.Contract(version));
        return Publish(installation, paths, selected.Version, version, Guid.NewGuid().ToString("N"));
    }
    /// <summary>The start of every staging: separate directories, then the update gate (waiting briefly while a transaction or cleanup holds it, otherwise refusing as busy), then the selection.</summary>
    private static InstallationGate Begin(Installation installation, DataPaths paths, out VersionSelection selected)
    {
        Installation.EnsurePlainPath(paths.Root);
        if (Contains(installation.Root, paths.Root) || Contains(paths.Root, installation.Root))
        { throw new IOException("Keep installation and data directories separate."); }
        var gate = new InstallationGate(installation.Root, "update", BusyWaitMilliseconds);
        try
        { selected = installation.Selection(); }
        catch
        { gate.Dispose(); throw; }
        return gate;
    }
    private static UpdatePlan Publish(Installation installation, DataPaths paths, string original, string target, string id)
    {
        var plan = new UpdatePlan(id, Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)), installation.Root,
            paths.Root, original, target, Installation.Hash(Path.Combine(installation.Payload(target), "release.json")), DateTimeOffset.UtcNow,
            ProcessProbe.Identify(Environment.ProcessId)!, new TrayController(paths).IsRunning());
        DistributionJson.Write(PlanPath(installation, id), plan);
        DistributionJson.Write(PendingPath(installation), plan);
        WriteOutcome(installation, plan, "staged", "Verified payload staged; activation and monitoring recovery are not complete.");
        return plan;
    }
    public static void Start(UpdatePlan plan)
    {
        var start = new ProcessStartInfo(Path.Combine(plan.Root, "versions", plan.Target, "bell-tower.exe"))
        { UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden };
        foreach (var arg in new[] { "__apply-update", PlanPath(new Installation(plan.Root), plan.Id), plan.Token })
        { start.ArgumentList.Add(arg); }
        using var helper = Process.Start(start) ?? throw new IOException("Update coordinator could not start.");
    }
    public static int Apply(string path, string token)
    {
        UpdatePlan? plan = null;
        Installation? installation = null;
        var switched = false;
        var paths = default(DataPaths);
        try
        {
            var candidate = DistributionJson.Read<UpdatePlan>(path, 16384);
            if (!Guid.TryParseExact(candidate.Id, "N", out _) || candidate.Token.Length != 64 || candidate.Token != token ||
                candidate.Created > DateTimeOffset.UtcNow || DateTimeOffset.UtcNow - candidate.Created > TimeSpan.FromMinutes(10))
            { throw new InvalidDataException("Invalid or expired update plan."); }
            installation = new Installation(candidate.Root);
            if (Path.GetFullPath(path) != PlanPath(installation, candidate.Id) ||
                !string.Equals(Environment.ProcessPath, Path.Combine(installation.Payload(candidate.Target), "bell-tower.exe"), StringComparison.OrdinalIgnoreCase))
            { throw new InvalidDataException("Coordinator does not match staged payload."); }
            using var mutation = new InstallationGate(installation.Root, "update", BusyWaitMilliseconds);
            var pending = DistributionJson.Read<UpdatePlan>(PendingPath(installation), 16384);
            if (pending.Id != candidate.Id || pending.Token != token)
            { throw new IOException("Update plan was superseded."); }
            plan = candidate with { Owner = ProcessProbe.Identify(Environment.ProcessId)! };
            paths = new DataPaths(plan.DataDirectory);
            paths.Ensure();
            Installation.EnsurePlainPath(paths.Root);
            if (Installation.Hash(Path.Combine(installation.Payload(plan.Target), "release.json")) != plan.ContractHash)
            { throw new InvalidDataException("Staged metadata changed."); }
            Installation.VerifyFiles(installation.Payload(plan.Target), DistributionJson.Read<ReleaseContract>(Path.Combine(installation.Payload(plan.Target), "release.json")));
            if (installation.Selection().Version != plan.Original)
            { throw new IOException("Selection changed after staging; update superseded."); }
            DistributionJson.Write(PendingPath(installation), plan);
            DistributionJson.Write(Marker(paths), plan);
            if (plan.HadTray)
            {
                var controller = new TrayController(paths);
                if (controller.IsRunning())
                {
                    controller.RequestExit();
                    WaitUntil(() => !controller.IsRunning(), "Tray did not stop; sessions were left running.");
                }
            }
            using (var launch = new InstallationGate(installation.Root))
            {
                if (installation.Selection().Version != plan.Original)
                { throw new IOException("Selection changed before activation."); }
                DistributionJson.Write(installation.SelectionPath, new VersionSelection(plan.Target, plan.Original, plan.Id));
            }
            switched = true;
            // The hook commands name the stable ingress path; from here on every hook runs the selected version's ingress.
            StableIngress.Replace(StableIngress.PathIn(paths.Root), Path.Combine(installation.Payload(plan.Target), StableIngress.FileName));
            WriteOutcome(installation, plan, "activated", "New invocations use this version. Existing session helpers continue on their original version.");
            var integration = RefreshIntegrations(paths, installation);
            if (plan.HadTray)
            {
                StartTray(installation, paths, plan.Id);
                WriteOutcome(installation, plan, "monitoring-restored", "Tray reconnected; agent sessions were preserved. " + integration);
            }
            else
            { WriteOutcome(installation, plan, "activated", "Version activated; tray remains stopped. " + integration); }
            File.Delete(Marker(paths));
            File.Delete(PendingPath(installation));
            try
            { Cleanup(installation); }
            catch (Exception cleanup) when (cleanup is IOException or UnauthorizedAccessException) { new LocalLog(paths).Write("update-cleanup-deferred"); }
            return 0;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            if (installation is not null && plan is not null)
            {
                try
                {
                    using var mutation = new InstallationGate(installation.Root, "update", 1000);
                    var selected = DistributionJson.Read<VersionSelection>(installation.SelectionPath, 4096);
                    if (switched && selected.Activation == plan.Id)
                    {
                        if (paths is not null && new TrayController(paths).IsRunning())
                        {
                            var presence = DistributionJson.Read<TrayPresence>(Presence(paths) + ".starting", 4096);
                            if (presence.Activation != plan.Id)
                            { throw new IOException("Another tray now owns monitoring; recovery requires inspection."); }
                            new TrayController(paths).RequestExit();
                            WaitUntil(() => !new TrayController(paths).IsRunning(), "Candidate tray could not exit for recovery.");
                        }
                        using (var launch = new InstallationGate(installation.Root))
                        { DistributionJson.Write(installation.SelectionPath, new VersionSelection(plan.Original, plan.Target, plan.Id)); }
                        StableIngress.Replace(StableIngress.PathIn(paths!.Root), Path.Combine(installation.Payload(plan.Original), StableIngress.FileName));
                    }
                    if (plan.HadTray && paths is not null && !new TrayController(paths).IsRunning())
                    { StartTray(installation, paths, plan.Id); }
                    WriteOutcome(installation, plan, switched ? "rolled-back" : "failed", error.Message + " Prior selection/monitoring retained or restored; state was not rolled back.");
                    if (paths is not null)
                    { File.Delete(Marker(paths)); }
                    var pendingPath = PendingPath(installation);
                    if (File.Exists(pendingPath) && DistributionJson.Read<UpdatePlan>(pendingPath).Id == plan.Id)
                    { File.Delete(pendingPath); }
                }
                catch (Exception recovery) when (recovery is not OutOfMemoryException)
                { WriteOutcome(installation, plan, "failed", error.Message + " Recovery needs attention: " + recovery.Message); }
            }
            Console.Error.WriteLine("bell-tower update: " + error.Message);
            return 1;
        }
    }
    /// <summary>
    /// The only payload removal. Keeps the selected version, the newest installed stable release (a payload without the dev marker, so `use` can always return to it),
    /// the original and target of a running transaction and leased versions; removes every other payload and every update folder no pending transaction uses.
    /// </summary>
    public static void Cleanup(Installation installation)
    {
        using var mutation = new InstallationGate(installation.Root, "update");
        var pending = ReadPending(installation);
        var keep = new HashSet<string>(StringComparer.Ordinal) { installation.Selection().Version };
        if (pending is not null)
        { keep.Add(pending.Original); keep.Add(pending.Target); }
        var versions = Directory.GetDirectories(Path.Combine(installation.Root, "versions")).Select(Path.GetFileName).OfType<string>().ToList();
        if (NewestStable(installation, versions) is { } stable)
        { keep.Add(stable); }
        foreach (var version in versions.Where(version => !keep.Contains(version)))
        { TryRemovePayload(installation, version); }
        var updates = Path.Combine(installation.Root, "updates");
        if (!Directory.Exists(updates))
        { return; }
        foreach (var folder in Directory.GetDirectories(updates))
        {
            if (Path.GetFileName(folder) == pending?.Id)
            { continue; }
            try
            { Installation.EnsurePlainPath(folder); Directory.Delete(folder, true); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }
    private static string? NewestStable(Installation installation, IEnumerable<string> versions)
    {
        System.Version? newest = null;
        string? name = null;
        foreach (var version in versions)
        {
            try
            {
                var contract = DistributionJson.Read<ReleaseContract>(Path.Combine(installation.Root, "versions", version, "release.json"));
                if (contract.Build is null && !ReleaseContract.IsDevVersion(version) && ReleaseContract.Parse(version) is var parsed && (newest is null || parsed > newest))
                { newest = parsed; name = version; }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException) { }
        }
        return name;
    }
    private static UpdatePlan? ReadPending(Installation installation)
    {
        try
        { return DistributionJson.Read<UpdatePlan>(PendingPath(installation), 16384); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        { return null; }
    }
    /// <summary>Deletes one payload that is not selected and not leased. The caller holds the update gate; this keeps the launch gate only while checking selection and acquiring an exclusive payload lease.</summary>
    private static void TryRemovePayload(Installation installation, string version)
    {
        FileStream lease;
        using (var launch = new InstallationGate(installation.Root))
        {
            try
            {
                if (installation.Selection().Version == version)
                { return; }
                lease = installation.Lease(version, true);
            }
            catch (Exception error) when (error is IOException or InvalidDataException)
            { return; }
        }
        using (lease)
        {
            try
            {
                var directory = Path.Combine(installation.Root, "versions", version);
                Installation.EnsurePlainPath(directory);
                Directory.Delete(directory, true);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }
    /// <summary>
    /// Waits until this plan's transaction is over, which is when pending.json no longer holds the plan or its recorded owner has ended, and returns its outcome.
    /// "activated" alone can still be followed by the tray restart, so the outcome is read only after that point.
    /// </summary>
    public static UpdateOutcome WaitForOutcome(Installation installation, string planId, TimeSpan timeout)
    {
        var watch = Stopwatch.StartNew();
        while (true)
        {
            var pending = ReadPending(installation);
            if (pending is null && !File.Exists(PendingPath(installation)) || pending is not null && (pending.Id != planId || !ProcessProbe.IsAlive(pending.Owner)))
            {
                var outcome = DistributionJson.Read<UpdateOutcome>(OutcomePath(installation), 16384);
                return outcome.Id == planId ? outcome : throw new IOException("Another update or switch replaced this one.");
            }
            if (watch.Elapsed > timeout)
            { throw new TimeoutException("The update or switch did not finish; check bell-tower update --status."); }
            Thread.Sleep(100);
        }
    }
    private static string RefreshIntegrations(DataPaths paths, Installation installation)
    {
        try
        { return new IntegrationRefresh(paths, installation.Launcher).Apply(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidOperationException)
        { return "Integration refresh pending: " + error.Message; }
    }
    private static void StartTray(Installation installation, DataPaths paths, string activation)
    {
        var start = new ProcessStartInfo(installation.Launcher) { UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden };
        foreach (var arg in new[] { "tray", "--data-dir", paths.Root })
        { start.ArgumentList.Add(arg); }
        start.Environment["BELLTOWER_UPDATE_ACTIVATION"] = activation;
        using var child = Process.Start(start) ?? throw new IOException("Tray restart could not start.");
        WaitUntil(() =>
        {
            if (!File.Exists(Presence(paths)))
            { return false; }
            var presence = DistributionJson.Read<TrayPresence>(Presence(paths), 4096);
            return presence.Activation == activation && presence.Version == installation.Selection().Version &&
                presence.DataDirectory == paths.Root && ProcessProbe.IsAlive(presence.Process) && new TrayController(paths).IsRunning();
        }, "Updated tray did not confirm monitoring readiness.");
    }
    private static void WaitUntil(Func<bool> ready, string message)
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < TimeSpan.FromSeconds(20))
        {
            if (ready())
            { return; }
            Thread.Sleep(50);
        }
        throw new IOException(message);
    }
    private static bool Contains(string parent, string child) => Path.GetFullPath(parent).Equals(Path.GetFullPath(child), StringComparison.OrdinalIgnoreCase) ||
        Path.GetFullPath(child).StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(parent)) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    public static void WriteOutcome(Installation installation, UpdatePlan plan, string state, string message) =>
        DistributionJson.Write(OutcomePath(installation), new UpdateOutcome(plan.Id, state, plan.Target, message, DateTimeOffset.UtcNow));
}
