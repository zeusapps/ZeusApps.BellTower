using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using BellTower.Core;
using BellTower.Distribution;
using BellTower.Hosts;
using BellTower.IO;
using BellTower.Protocol;
using BellTower.Setup;
using BellTower.Updates;

namespace BellTower.Smoke;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            if (args.FirstOrDefault() == "app-server")
            { FixtureServer.RunAsync(args).GetAwaiter().GetResult(); return 0; }
            if (args is ["--fixture-agent", var finish])
            {
                DistributionJson.Write(finish + ".start.json", new { directory = Environment.CurrentDirectory, marker = Environment.GetEnvironmentVariable("BELLTOWER_FIXTURE_MARKER") });
                Wait(() => File.Exists(finish), 180000);
                return 7;
            }
            if (args is ["--fixture-shell", var root])
            {
                _ = AllocConsole();
                _ = ShowWindow(GetConsoleWindow(), 0);
                File.WriteAllText(Path.Combine(root, "shell.ready"), Environment.ProcessId.ToString());
                Wait(() => File.Exists(Path.Combine(root, "finish")), 180000);
                return 0;
            }
            if (args.Length != 3)
            { throw new ArgumentException("Expected baseline ZIP, candidate ZIP and second candidate ZIP."); }
            Run(Path.GetFullPath(args[0]), Path.GetFullPath(args[1]), Path.GetFullPath(args[2]));
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    private static void Run(string baseline, string candidate, string second)
    {
        var root = Path.GetFullPath(Path.Combine("artifacts", "update-acceptance", "run-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(root);
        var installationRoot = Path.Combine(root, "installation");
        ZipFile.ExtractToDirectory(baseline, installationRoot);
        var installation = new Installation(installationRoot);
        var original = installation.Selection().Version;
        var offer = DistributionJson.Read<ReleaseOffer>(candidate[..^4] + ".release.json");
        Assert(original != offer.Version, "Acceptance requires distinct compiled versions.");
        var paths = new DataPaths(Path.Combine(root, "custom-data"));
        paths.Ensure();
        var home = Path.Combine(root, "home");
        var fastIngress = ProvisionIngress(installation, paths, home);
        new ConfigStore(paths).Update(c => { c.Muted = true; c.Updates.Enabled = false; });
        var own = Environment.ProcessPath!;
        using var shell = Start(own, ["--fixture-shell", root]);
        Process? manager = null;
        Process? launched = null;
        try
        {
            Wait(() => File.Exists(Path.Combine(root, "shell.ready")));
            var shellIdentity = ProcessProbe.Identify(int.Parse(File.ReadAllText(Path.Combine(root, "shell.ready"))))!;
            var oldPayload = Path.Combine(installation.Payload(original), "bell-tower.exe");
            var start = Info(oldPayload, ["codex-runtime-host", "--attachment", "fixture", "--executable", own, "--data-dir", paths.Root]);
            start.Environment["BELLTOWER_SHELL_PID"] = shellIdentity.Pid.ToString();
            start.Environment["BELLTOWER_FIXTURE_ROOT"] = root;
            manager = Process.Start(start)!;
            var runtimes = new CodexRuntimeStore(paths);
            Wait(() => runtimes.Get("fixture") is not null || manager.HasExited);
            Assert(!manager.HasExited, "Dedicated runtime fixture did not become ready.");
            var runtime = runtimes.Get("fixture")!;
            new AttachmentStore(paths).Save(new("fixture", "codex", shellIdentity, new HostTarget("vscode", shellIdentity), root, DateTimeOffset.UtcNow));
            AtomicFile.Write(Path.Combine(paths.Hosts, "fixture.json"), Json.Encode(new HostRegistration("fixture", shellIdentity, DateTimeOffset.UtcNow, [shellIdentity.Pid])));
            var identities = new IdentityStore(paths);
            var identity = identities.Get("codex:fixture-session", root, "fixture original");
            var events = new EventStore(paths);
            events.Publish(new Observation { Provider = "codex", SessionId = "fixture-session", AttachmentId = "fixture", Kind = EventKind.Register, Directory = root });
            events.Publish(new Observation { Provider = "codex", SessionId = "fixture-session", AttachmentId = "fixture", Kind = EventKind.Permission, Directory = root, At = DateTimeOffset.UtcNow, OperationId = "permission" });
            var initial = new StateStore(paths).Drain().Sessions["codex:fixture-session"];
            new StateStore(paths).MarkViewed(initial.Key, initial.Episode!);
            events.Publish(new Observation { Provider = "claude", SessionId = "dismissed", AttachmentId = "fixture", Kind = EventKind.Question, Directory = root });
            var dismissed = new StateStore(paths).Drain().Sessions["claude:dismissed"];
            new StateStore(paths).Acknowledge(dismissed.Key);
            RunCommand(installation.Launcher, ["rename", "--session", initial.Key, "--name", "literal $() Ω's \"quoted\" path\\", "--data-dir", paths.Root]);
            Assert(identities.Get(initial.Key, root).ManualName == "literal $() Ω's \"quoted\" path\\", "Launcher argument forwarding changed text.");
            RunCommand(installation.Launcher, ["start", "--silent", "--data-dir", paths.Root]);
            Wait(() => File.Exists(UpdateTransaction.Presence(paths)));
            Wait(() => Directory.GetFiles(root, "read-*").Length > 0);
            Wait(() => identities.Get(initial.Key, root).NativeSyncStatus == "synchronized");
            File.WriteAllText(Path.Combine(root, "native-name.txt"), "native user override");
            Wait(() => !identities.Get(initial.Key, root).NativeSyncEnabled);
            var beforeReads = Directory.GetFiles(root, "read-*").Length;
            var agentFinish = Path.Combine(root, "agent.finish");
            var launchStart = Info(installation.Launcher, ["launch", "claude", "--executable", own, "--data-dir", paths.Root, "--silent", "--", "--fixture-agent", agentFinish]);
            launchStart.WorkingDirectory = root;
            launchStart.Environment["BELLTOWER_FIXTURE_MARKER"] = "inherited-fixture-value";
            launched = Process.Start(launchStart)!;
            Assert(!launched.WaitForExit(200), "Pinned launch fixture exited early.");
            Wait(() => File.Exists(agentFinish + ".start.json"));
            var launchReport = DistributionJson.Read<System.Text.Json.JsonElement>(agentFinish + ".start.json");
            Assert(launchReport.GetProperty("directory").GetString() == root && launchReport.GetProperty("marker").GetString() == "inherited-fixture-value", "Bootstrap did not preserve working directory/environment.");
            var plan = UpdateTransaction.Stage(installation, paths, candidate, offer);
            var fastDelivery = Task.Run(() => CaptureBurst(fastIngress.Target, [], paths, "update-capture", 32));
            UpdateTransaction.Start(plan);
            Wait(() => File.Exists(UpdateTransaction.Marker(paths)) && !new BellTower.Tray.TrayController(paths).IsRunning());
            events.Publish(new Observation { Provider = "claude", SessionId = "during-gap", AttachmentId = "fixture", Kind = EventKind.Question, Directory = root });
            using var racingStart = Start(installation.Launcher, ["start", "--silent", "--data-dir", paths.Root]);
            var statusStart = Info(installation.Launcher, ["update", "--status"]);
            statusStart.RedirectStandardOutput = true;
            statusStart.RedirectStandardError = true;
            using var statusReader = Process.Start(statusStart)!;
            // Real new-version hooks run through the stable entry point while activation is in progress.
            var hookStart = AgentInfo("codex", installation.Launcher, ["event", "--provider", "codex", "--data-dir", paths.Root]);
            hookStart.RedirectStandardInput = true;
            hookStart.RedirectStandardOutput = true;
            hookStart.RedirectStandardError = true;
            hookStart.Environment["BELLTOWER_ATTACHMENT"] = "fixture";
            using (var hook = Process.Start(hookStart)!)
            {
                hook.StandardInput.Write("{\"session_id\":\"fixture-session\",\"hook_event_name\":\"PermissionRequest\",\"tool_use_id\":\"permission\",\"cwd\":" + System.Text.Json.JsonSerializer.Serialize(root) + "}");
                hook.StandardInput.Close();
                Assert(hook.WaitForExit(15000) && hook.ExitCode == 0, "Hook delivery failed during activation.");
                Assert(hook.StandardOutput.ReadToEnd().Trim() == "{}", "Hook protocol output changed.");
            }
            var outcome = UpdateTransaction.WaitForOutcome(installation, plan.Id, TimeSpan.FromMinutes(2));
            Assert(outcome.State == "monitoring-restored", outcome.Message);
            Assert(installation.Selection().Version == offer.Version, "New version not selected.");
            var capturedKeys = fastDelivery.GetAwaiter().GetResult();
            Wait(() => capturedKeys.All(key => new StateStore(paths).Read().Sessions.ContainsKey(key)));
            // The update replaced the stable ingress with the candidate's; the hooks setup wrote name that one path and were not rewritten.
            Assert(Installation.Hash(fastIngress.Target) == installation.Contract(offer.Version).Files!["bell-tower-ingress.exe"], "The stable ingress is not the selected version's.");
            Assert(!manager.HasExited && !launched.HasExited && runtimes.Get("fixture") == runtime, "Existing manager/agent/runtime identity changed.");
            Assert(RunCommand(installation.Launcher, ["--version"]).Trim() == offer.Version, "New invocations use wrong version.");
            Wait(() => Directory.GetFiles(root, "read-*").Length > beforeReads);
            var restored = new StateStore(paths).Read().Sessions[initial.Key];
            Assert(new StateStore(paths).Read().Sessions.ContainsKey("claude:during-gap"), "Event queued while tray was stopped was lost.");
            Assert(!restored.Ended && restored.Episode == initial.Episode && restored.ViewedEpisode == initial.Episode, "Attention episode/viewed state changed. ended=" + restored.Ended + " ep=" + restored.Episode + "/" + initial.Episode + " viewed=" + restored.ViewedEpisode);
            Assert(identities.Get(initial.Key, root).Palette == identity.Palette, "Palette changed.");
            Assert(!identities.Get(initial.Key, root).NativeSyncEnabled, "Native user-name ownership changed across update.");
            Assert(new StateStore(paths).Read().Sessions[dismissed.Key].AcknowledgedEpisode == dismissed.Episode, "Dismissed state changed across update.");
            AtomicFile.Write(Path.Combine(paths.Hosts, "fixture.json"), Json.Encode(new HostRegistration("fixture", shellIdentity, DateTimeOffset.UtcNow, [shellIdentity.Pid])));
            // The fixture has no visible native editor window, so window ownership cannot reach "exact terminal"; the registered, process-verified terminal must still resolve.
            Assert(new Navigator(paths).Precision(new AttachmentStore(paths).Get("fixture")) is "exact terminal" or "terminal only", "Verified terminal ownership was not retained.");
            Assert(statusReader.WaitForExit(15000) && statusReader.ExitCode == 0, "Status reading interfered with activation.");
            Assert(racingStart.WaitForExit(15000) && racingStart.ExitCode == 0, "Racing start failed during the update.");
            var competingRefused = false;
            try
            { UpdateTransaction.Stage(installation, paths, candidate, offer); }
            catch (IOException) { competingRefused = true; }
            Assert(competingRefused, "Superseded update was not refused.");
            Task.Run(() => UpdateTransaction.Cleanup(installation)).GetAwaiter().GetResult();
            Assert(!manager.HasExited && Directory.Exists(installation.Payload(original)), "Cleanup interfered with the old runtime.");
            Assert(Directory.Exists(installation.Payload(original)), "Live old payload was deleted.");
            RunCommand(installation.Launcher, ["update", "--status"]);
            // A second disposable installation proves stopped-tray activation and direct payload use without touching the user's install.
            var stoppedRoot = Path.Combine(root, "stopped-installation");
            ZipFile.ExtractToDirectory(baseline, stoppedRoot);
            var stopped = new Installation(stoppedRoot);
            var stoppedPaths = new DataPaths(Path.Combine(root, "stopped-data"));
            stoppedPaths.Ensure();
            // The user's Exit keeps hooks from starting a tray (on a machine with a desktop shell they would), so this installation really has no tray to restart.
            HookTrayStart.RecordUserStop(stoppedPaths.Root);
            var stoppedKeys = CaptureBurst(ProvisionIngress(stopped, stoppedPaths, Path.Combine(root, "stopped-home")).Target, [], stoppedPaths, "stopped-capture", 12);
            var stoppedPlan = UpdateTransaction.Stage(stopped, stoppedPaths, candidate, offer);
            UpdateTransaction.Start(stoppedPlan);
            var stoppedOutcome = UpdateTransaction.WaitForOutcome(stopped, stoppedPlan.Id, TimeSpan.FromMinutes(2));
            Assert(stoppedOutcome.State == "activated" && stopped.Selection().Version == offer.Version && !new BellTower.Tray.TrayController(stoppedPaths).IsRunning(), "Stopped tray activation started a tray or failed.");
            RunCommand(stopped.Launcher, ["start", "--silent", "--data-dir", stoppedPaths.Root]);
            try
            {
                Wait(() => File.Exists(UpdateTransaction.Presence(stoppedPaths)));
                Wait(() => stoppedKeys.All(key => new StateStore(stoppedPaths).Read().Sessions.ContainsKey(key)));
            }
            finally
            { StopTray(stoppedPaths); }

            // A second package with a higher fixture version, installed with update --from and no setup rerun: the hooks of both providers keep
            // their commands and reach the new version's ingress at the stable path right after the switch.
            var secondOffer = DistributionJson.Read<ReleaseOffer>(second[..^4] + ".release.json");
            var settingsBefore = SettingsBytes(home);
            Assert(settingsBefore.Count == 2, "Setup wrote no provider hook settings.");
            // The command waits for the whole transaction and fails unless the version is active. Not redirected: the coordinator and the tray it
            // restarts inherit the command's handles and would hold a pipe open until the tray exits.
            using (var staging = Start(installation.Launcher, ["update", "--from", second, "--data-dir", paths.Root]))
            { Assert(staging.WaitForExit(150000) && staging.ExitCode == 0, "update --from failed."); }
            Assert(DistributionJson.Read<UpdateOutcome>(UpdateTransaction.OutcomePath(installation)).State == "monitoring-restored", "The second switch did not restore monitoring.");
            var switchedKeys = CaptureBurst(fastIngress.Target, [], paths, "second-switch-capture", 6);
            Wait(() => switchedKeys.All(key => new StateStore(paths).Read().Sessions.ContainsKey(key)));
            Assert(switchedKeys.Any(key => key.StartsWith("claude:", StringComparison.Ordinal)) && switchedKeys.Any(key => key.StartsWith("codex:", StringComparison.Ordinal)), "Both providers must deliver after the switch.");
            Assert(installation.Selection().Version == secondOffer.Version, "The second package was not selected.");
            Assert(Installation.Hash(fastIngress.Target) == installation.Contract(secondOffer.Version).Files!["bell-tower-ingress.exe"], "Hooks do not reach the second package's ingress.");
            Assert(settingsBefore.All(file => File.ReadAllBytes(file.Key).AsSpan().SequenceEqual(file.Value)), "The second switch changed provider hook settings.");
            Console.WriteLine("PACKAGED UPDATE PASSED: old " + original + " -> new " + offer.Version + " -> " + secondOffer.Version + "; real dedicated manager/backend, live fixture agent/launch, authenticated loopback reconnect, mixed-provider captures through the stable ingress during and after the switches, viewed state, custom data, stopped tray. Evidence: " + root);
            File.WriteAllText(Path.Combine(root, "agent.finish"), "done");
            Assert(launched.WaitForExit(10000) && launched.ExitCode == 7, "Launcher did not preserve agent exit status.");
        }
        finally
        {
            StopTray(paths);
            File.WriteAllText(Path.Combine(root, "agent.finish"), "done");
            new CodexRuntimeStore(paths).StopAndWait("fixture");
            File.WriteAllText(Path.Combine(root, "finish"), "done");
            foreach (var child in new[] { manager, launched, shell })
            {
                if (child is not null && !child.HasExited && !child.WaitForExit(5000))
                { child.Kill(true); child.WaitForExit(); }
            }
            manager?.Dispose();
            launched?.Dispose();
        }
    }
    private static IngressProvision ProvisionIngress(Installation installation, DataPaths paths, string home)
    {
        new IntegrationSetup(paths, installation.Launcher, home).Plan("both").Apply(paths);
        var provision = IngressProvision.Plan(installation.Launcher, paths)!;
        provision.Apply(paths);
        return provision;
    }

    private static List<string> CaptureBurst(string executable, string[] verb, DataPaths paths, string prefix, int count)
    {
        var keys = new List<string>();
        for (var i = 0; i < count; i++)
        {
            var provider = i % 2 == 0 ? "claude" : "codex";
            var session = prefix + "-" + i;
            var start = AgentInfo(provider, executable, [.. verb, "--provider", provider, "--data-dir", paths.Root]);
            start.RedirectStandardInput = true;
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            start.Environment["BELLTOWER_ATTACHMENT"] = "fixture-" + session;
            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            process.StandardInput.Write(System.Text.Json.JsonSerializer.Serialize(new
            {
                session_id = session,
                hook_event_name = "SessionStart",
                cwd = paths.Root
            }));
            process.StandardInput.Close();
            // A hook never waits for the tray; it only has to finish and answer neutrally.
            if (!process.WaitForExit(3000))
            { process.Kill(true); }
            Assert(process.HasExited && process.ExitCode == 0 && output.GetAwaiter().GetResult().Trim() == "{}" && error.GetAwaiter().GetResult().Length == 0, "Capture failed in lifecycle trial.");
            keys.Add(provider + ":" + session);
        }
        return keys;
    }
    private static Dictionary<string, byte[]> SettingsBytes(string home) =>
        new[] { Path.Combine(home, ".claude", "settings.json"), Path.Combine(home, ".codex", "hooks.json") }.Where(File.Exists).ToDictionary(path => path, File.ReadAllBytes);

    // Stops only the tray of this exact data directory. A tray that was just started is visible (presence) before it can take the exit request,
    // so the request is repeated until the tray is gone.
    private static void StopTray(DataPaths paths)
    {
        var controller = new BellTower.Tray.TrayController(paths);
        Wait(() =>
        {
            if (controller.IsRunning())
            { controller.RequestExit(); }
            return !controller.IsRunning();
        });
    }

    private static readonly Dictionary<string, string> FixtureAgents = [];

    // Hooks run under a process image named like the provider, so adoption sees real ancestry and a command line
    // instead of a Bell Tower flag. The image is a copy of cmd.exe that runs the real command.
    private static ProcessStartInfo AgentInfo(string provider, string exe, string[] args)
    {
        if (!FixtureAgents.TryGetValue(provider, out var agent))
        {
            agent = Path.Combine(Directory.CreateTempSubdirectory("belltower-fixture-agent-").FullName, provider + ".exe");
            File.Copy(Path.Combine(Environment.SystemDirectory, "cmd.exe"), agent);
            FixtureAgents[provider] = agent;
        }
        static string Quote(string value) => value.Length > 0 && value.IndexOfAny([' ', '	', '"']) < 0 ? value : "\"" + value.Replace("\"", "\\\"") + "\"";
        return new ProcessStartInfo(agent)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            Arguments = "/d /s /c \"" + string.Join(' ', new[] { exe }.Concat(args).Select(Quote)) + "\""
        };
    }

    private static ProcessStartInfo Info(string exe, string[] args)
    {
        var start = new ProcessStartInfo(exe) { UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden };
        foreach (var arg in args)
        { start.ArgumentList.Add(arg); }
        return start;
    }
    private static Process Start(string exe, string[] args) => Process.Start(Info(exe, args)) ?? throw new IOException("Fixture could not start.");
    private static string RunCommand(string exe, string[] args)
    {
        var start = Info(exe, args);
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        using var child = Process.Start(start)!;
        var output = child.StandardOutput.ReadToEndAsync();
        var error = child.StandardError.ReadToEndAsync();
        Assert(child.WaitForExit(20000), "Fixture command timed out.");
        Assert(child.ExitCode == 0, error.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult();
    }
    private static void Assert(bool condition, string message) { if (!condition) { throw new InvalidOperationException(message); } }
    private static void Wait(Func<bool> condition, int milliseconds = 20000)
    {
        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < milliseconds)
        { if (condition()) { return; } Thread.Sleep(50); }
        throw new TimeoutException("Packaged fixture timed out.");
    }
    [DllImport("kernel32.dll")] private static extern bool AllocConsole();
    [DllImport("kernel32.dll")] private static extern IntPtr GetConsoleWindow();
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr window, int command);
}
