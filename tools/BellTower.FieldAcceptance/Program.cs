using System.Security.Cryptography;
using System.Text.Json;
using BellTower.FieldAcceptance.Evidence;
using BellTower.FieldAcceptance.Harness;
using BellTower.FieldAcceptance.Isolation;
using BellTower.FieldAcceptance.Scenarios;

namespace BellTower.FieldAcceptance;

internal static class Program
{
    private const string Usage =
        "Usage: BellTower.FieldAcceptance --candidate <fixture-version candidate zip> --run-dir <dir> [--scenario <id>|all]\n" +
        "       [--candidate-label <text>] [--candidate-build-command <text>] [--command-text <text>] [--evidence-out <md>] [--keep-sandbox] [--list]";

    private static int Main(string[] args)
    {
        // Evidence text and numbers read the same on every machine.
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        // The harness executable doubles as the fake provider process: copies named claude.exe and codex.exe never reach this parser.
        if (args.Length > 1 && args[0] == FakeAgent.ManagerArgument)
        {
            return FakeAgent.RunManager(args[1..]);
        }
        if (args.Length > 1 && args[0] == FakeAgent.SpawnDetachedArgument)
        {
            return FakeAgent.SpawnDetached(args[1..]);
        }
        if (FakeAgent.IsFakeImage(Environment.ProcessPath))
        {
            return FakeAgent.Run(args);
        }
        try
        {
            var options = Parse(args);
            if (options.ContainsKey("list"))
            {
                foreach (var scenario in ScenarioCatalog.All)
                {
                    Console.WriteLine(scenario.Id + "\t" + scenario.Title);
                }
                return 0;
            }
            return Execute(options, args);
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or IsolationException or InvalidDataException)
        {
            Console.Error.WriteLine(exception.Message);
            return 2;
        }
    }

    private static Dictionary<string, string> Parse(string[] args)
    {
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var index = 0; index < args.Length; index++)
        {
            if (!args[index].StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException("Unexpected argument '" + args[index] + "'.\n" + Usage);
            }
            var name = args[index][2..];
            if (name is "keep-sandbox" or "list")
            {
                options[name] = "true";
            }
            else if (index + 1 < args.Length)
            {
                options[name] = args[++index];
            }
            else
            {
                throw new ArgumentException("Missing value for --" + name + ".\n" + Usage);
            }
        }
        return options;
    }

    private static int Execute(Dictionary<string, string> options, string[] args)
    {
        string Required(string name) => options.TryGetValue(name, out var value) ? value : throw new ArgumentException("--" + name + " is required.\n" + Usage);
        var repository = FindRepositoryRoot();
        var runDirectory = Path.GetFullPath(Required("run-dir"));
        var candidate = Path.GetFullPath(Required("candidate"));
        // One run at a time: a second run's preflight sweep would end this run's trays.
        using var runLock = RunLock.TryAcquire() ?? throw new IOException("Another field acceptance run is active on this machine (named mutex " + RunLock.DefaultName + "). Wait for it to finish; the runs cannot share the preflight sweep.");
        var production = ProductionLocations.Current();
        // Before anything is created: the run directory itself must be inside the harness artifacts and clear of every production location.
        ProductionGuard.Require(ProductionGuard.CheckLayout(new InstanceLayout("run", runDirectory), production, Path.Combine(repository, "artifacts", "field-acceptance")));
        var report = new RunReport { Command = options.GetValueOrDefault("command-text") ?? "BellTower.FieldAcceptance" };
        Directory.CreateDirectory(runDirectory);
        report.Candidate = DescribeCandidate(candidate, options.GetValueOrDefault("candidate-label") ?? "fixture-version candidate", options.GetValueOrDefault("candidate-build-command") ?? "");
        var sanitizer = EvidenceSanitizer.ForCurrentUser(repository);
        var tools = SystemTools.Resolve();
        var selfTest = GuardSelfTest.Run(production, Path.Combine(repository, "artifacts", "field-acceptance"), tools.All);
        foreach (var probe in selfTest)
        {
            report.Add(new CheckResult("guard-selftest", probe.Id, ProviderNames.Harness, EvidenceLabel.Fixture, probe.Passed, probe.Detail));
        }
        if (selfTest.Any(probe => !probe.Passed))
        {
            report.Isolation = new([], [], [], [], false, "The guard self-test failed; no sandbox was created.");
            Finish(report, runDirectory, options, sanitizer, null);
            return 1;
        }
        var selected = options.GetValueOrDefault("scenario") ?? "five-conversations";
        var scenarios = selected == "all" ? ScenarioCatalog.All : ScenarioCatalog.All.Where(scenario => scenario.Id == selected).ToList();
        if (scenarios.Count == 0)
        {
            throw new ArgumentException("Unknown scenario '" + selected + "'.");
        }
        var harnessBase = Path.Combine(repository, "artifacts", "field-acceptance");
        // Preflight: remove only what an earlier interrupted run of this harness left behind (its processes),
        // so a leftover can neither pass silently nor pile up.
        var preflight = LeftoverSweep.Run(harnessBase, Environment.ProcessId).Select(item => sanitizer.Sanitize(item)).ToList();
        foreach (var item in preflight)
        {
            Console.WriteLine("PREFLIGHT removed " + item);
        }
        var abort = RunAbort.Current;
        var context = new RunContext(new RunOptions(repository, runDirectory, candidate, options.ContainsKey("keep-sandbox")), report, production, tools, abort);
        var interruptedOptions = new Dictionary<string, string>(options);
        interruptedOptions.Remove("evidence-out"); // an interrupted run never writes the committed evidence file
        // Ctrl+C sets the stop flag and ends the run's own sandbox processes. The main thread then unwinds through the finally block below:
        // per-instance cleanup and result.json. A second Ctrl+C takes the default action; the next run's preflight sweep removes what it left.
        Console.CancelKeyPress += (_, eventArgs) =>
        {
            if (abort.Requested)
            {
                return;
            }
            eventArgs.Cancel = true;
            abort.Request("The run was interrupted (Ctrl+C or break).");
            EndSandboxProcesses(context.SandboxBase);
        };
        var layoutViolations = new List<string>();
        try
        {
            foreach (var scenario in scenarios)
            {
                Console.WriteLine("== " + scenario.Id + ": " + scenario.Title);
                try
                {
                    scenario.Run(context);
                }
                catch (RunInterruptedException)
                {
                    break;
                }
                catch (IsolationException exception)
                {
                    layoutViolations.AddRange(exception.Violations);
                    context.Check(scenario.Id, "isolation-guard", ProviderNames.Harness, false, "The guard refused: " + exception.Message);
                }
                catch (Exception exception) when (exception is not OutOfMemoryException)
                {
                    context.Check(scenario.Id, "scenario-completed", ProviderNames.Harness, false, "Scenario stopped: " + exception.GetType().Name + ": " + exception.Message);
                }
            }
        }
        finally
        {
            // Each instance is cleaned in its own try/catch so one failing cleanup cannot skip the others or the result file.
            foreach (var instance in context.Instances.ToArray())
            {
                try
                {
                    instance.Dispose();
                }
                catch (Exception exception) when (exception is not OutOfMemoryException)
                {
                    report.Add(new CheckResult("cleanup", "instance-" + instance.Layout.Name, ProviderNames.Harness, EvidenceLabel.InstalledHarness, false, "Cleanup was incomplete: " + exception.Message));
                }
            }
            if (!context.Options.KeepSandbox)
            {
                foreach (var instance in context.Instances.ToArray())
                {
                    try
                    {
                        instance.DeleteFiles();
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        report.Add(new CheckResult("cleanup", "files-" + instance.Layout.Name, ProviderNames.Harness, EvidenceLabel.InstalledHarness, false, "The sandbox files could not be deleted: " + exception.Message));
                    }
                }
            }
            var environmentViolations = context.Instances.SelectMany(instance => instance.EnvironmentViolations).ToList();
            report.Isolation = new IsolationReport(layoutViolations, environmentViolations, context.Instances.SelectMany(instance => instance.RemovedPathEntries).Distinct().Select(entry => sanitizer.Sanitize(entry)).ToList(),
                production.Roots.Select(root => sanitizer.Sanitize(root)).ToList(), layoutViolations.Count == 0 && environmentViolations.Count == 0,
                "The sandboxes stayed outside the guarded production locations and the child environments carried none of them; the user's installation and provider settings are neither read nor compared.", preflight);
            context.Check("isolation", "isolation-held", ProviderNames.Harness, report.Isolation.Passed,
                report.Isolation.Passed ? "No layout or environment violation was recorded." : "The guard refused or an environment violation was recorded: see the isolation section.");
        }
        if (abort.Requested)
        {
            report.Add(new CheckResult("run", "interrupted", ProviderNames.Harness, EvidenceLabel.InstalledHarness, false, abort.Reason + " Cleanup ran; result.json holds what was collected, and no committed evidence was written."));
            Finish(report, runDirectory, interruptedOptions, sanitizer, context);
            return 130;
        }
        Finish(report, runDirectory, options, sanitizer, context);
        return report.ExitCode;
    }

    /// <summary>Ends every process whose image is in this run's sandbox directory (trays, fake sessions, hook shells), never the harness itself.</summary>
    private static void EndSandboxProcesses(string sandboxBase)
    {
        try
        {
            LeftoverSweep.KillProcessesUnder(sandboxBase, Environment.ProcessId);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            Console.Error.WriteLine("Could not end every sandbox process: " + exception.Message);
        }
    }

    private static void Finish(RunReport report, string runDirectory, Dictionary<string, string> options, EvidenceSanitizer sanitizer, RunContext? context)
    {
        report.FinishedAt = DateTimeOffset.UtcNow;
        if (context is not null && context.Instances.Count > 0)
        {
            report.Notes.Add("Commands run through the installed launcher (sandbox-relative): " + string.Join("; ", context.Instances.SelectMany(instance => instance.CommandLog).Distinct().Take(40).Select(command => "`" + command + "`")));
        }
        File.WriteAllText(Path.Combine(runDirectory, "result.json"), report.ToJson());
        File.WriteAllText(Path.Combine(runDirectory, "summary.md"), report.ToMarkdown());
        if (options.TryGetValue("evidence-out", out var evidence))
        {
            var text = report.ToMarkdown(sanitizer.Sanitize);
            if (sanitizer.ContainsPrivateValue(text))
            {
                throw new InvalidDataException("The sanitized evidence still contains a private value; it was not written.");
            }
            File.WriteAllText(Path.GetFullPath(evidence), text);
        }
        Console.WriteLine("FIELD ACCEPTANCE " + report.Verdict + ": " + report.Checks.Count(check => check.Passed) + "/" + report.Checks.Count + " checks passed, " + report.UnfinishedItems + " unfinished parity items (not passes). Result: " + Path.Combine(runDirectory, "result.json"));
    }

    private static CandidateProvenance DescribeCandidate(string archive, string label, string buildCommand)
    {
        var descriptorFile = archive[..^4] + ".release.json";
        using var document = JsonDocument.Parse(File.ReadAllText(descriptorFile));
        var version = document.RootElement.GetProperty("contract").GetProperty("version").GetString()!;
        return new(label, version, Path.GetFileName(archive), HashOf(archive), buildCommand);
    }

    private static string HashOf(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "ZeusApps.BellTower.slnx")))
            {
                return directory.FullName;
            }
        }
        return Directory.GetCurrentDirectory();
    }
}
