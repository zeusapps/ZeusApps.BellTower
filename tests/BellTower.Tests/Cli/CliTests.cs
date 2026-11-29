using System.Diagnostics;
using System.Text.Json;
using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Cli;

public sealed class CliTests
{
    [Theory]
    [InlineData("rename", "--session")]
    [InlineData("update", "--check", "--status")]
    [InlineData("rename", "--provider", "codex")]
    [InlineData("process-info", "--pid", "not-a-number")]
    [InlineData("setup", "--clients", "unknown")]
    [InlineData("launch", "codex", "--slient")]
    [InlineData("launch", "codex", "--provider", "claude")]
    public void InvalidCommandOptionsFailBeforeChangingConfiguration(params string[] arguments)
    {
        using var workspace = new TestWorkspace();
        var result = Run(workspace, null, arguments);
        Assert.NotEqual(0, result.Code);
        Assert.NotEmpty(result.Error);
        Assert.False(File.Exists(Path.Combine(workspace.Paths.Root, "integration.json")));
        Assert.Empty(Directory.GetFiles(workspace.Paths.Attachments));
    }

    [Fact]
    public void CommandHelpDescribesOnlyThatCommandsOptions()
    {
        using var workspace = new TestWorkspace();
        var result = Run(workspace, null, "rename", "--help");
        Assert.Equal(0, result.Code);
        Assert.Contains("--session", result.Output);
        Assert.Contains("--name", result.Output);
        Assert.DoesNotContain("--clients", result.Output);
        Assert.Empty(Directory.GetFiles(workspace.Paths.Identities));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaunchForwardsAgentArgumentsAndKeepsOwnMetadataSeparate(bool namedProvider)
    {
        using var workspace = new TestWorkspace();
        var script = Path.Combine(workspace.Root, "fake-agent.ps1");
        File.WriteAllText(script, """
            [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
            @{ arguments = @($args); name = $env:BELLTOWER_NAME; role = $env:BELLTOWER_ROLE; dedicated = $env:BELLTOWER_DEDICATED } | ConvertTo-Json -Compress
            """);
        string[] forwarded = ["two words", "--name", "agent name", "--no-daemon", "--help", "@literal.rsp", "--", "last"];
        string[] provider = namedProvider ? ["--provider", "codex"] : ["codex"];
        var result = Run(workspace, null, ["launch", .. provider, "--executable", "powershell.exe", "--name", "Bell Tower name", "--role", "PM", "--silent", "--",
            "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script, .. forwarded]);
        Assert.True(result.Code == 0, result.Error + result.Output);
        Assert.Empty(result.Error);
        using var report = JsonDocument.Parse(result.Output);
        Assert.Equal(forwarded, report.RootElement.GetProperty("arguments").EnumerateArray().Select(value => value.GetString()));
        Assert.Equal("Bell Tower name", report.RootElement.GetProperty("name").GetString());
        // --role is deprecated: accepted for existing scripts, ignored, and never exported to the agent.
        Assert.True(string.IsNullOrEmpty(report.RootElement.GetProperty("role").GetString()));
        Assert.Equal("1", report.RootElement.GetProperty("dedicated").GetString());
        var attachment = Directory.GetFiles(workspace.Paths.Attachments).Single();
        Assert.NotNull(AtomicFile.Read<Attachment>(attachment)!.EndedAt);
    }

    private static string Executable
    {
        get
        {
            var testOutput = new DirectoryInfo(AppContext.BaseDirectory);
            var directory = testOutput;
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ZeusApps.BellTower.slnx")))
            {
                directory = directory.Parent;
            }

            return Path.Combine(directory!.FullName, "src", "BellTower", "bin", testOutput.Parent!.Name, testOutput.Name, "bell-tower.exe");
        }
    }

    private static (int Code, string Output, string Error) Run(TestWorkspace workspace, string? input, params string[] args)
    {
        var info = new ProcessStartInfo(Executable)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        info.ArgumentList.Add("--data-dir");
        info.ArgumentList.Add(workspace.Paths.Root);
        foreach (var arg in args)
        {
            info.ArgumentList.Add(arg);
        }

        info.Environment.Remove("BELLTOWER_ATTACHMENT");
        StandIns.ScrubEnvironment(info, workspace);
        using var process = Process.Start(info)!;
        if (input is not null)
        {
            process.StandardInput.Write(input);
        }

        process.StandardInput.Close();
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(15000))
        {
            process.Kill();
            throw new TimeoutException("Disposable Bell Tower process timed out.");
        }

        return (process.ExitCode, output.GetAwaiter().GetResult(), error.GetAwaiter().GetResult());
    }

    [Fact]
    public void HelpAndDiagnosticsAreSilentAndVersionIsUsable()
    {
        using var w = new TestWorkspace();
        Assert.Contains("Bell Tower", Run(w, null, "--help").Output);
        var expectedVersion = typeof(BellTower.Program).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
            .Cast<System.Reflection.AssemblyInformationalVersionAttribute>().Single().InformationalVersion.Split('+')[0];
        Assert.Equal(expectedVersion, Run(w, null, "--version").Output.Trim());
        Assert.Equal(0, Run(w, null, "doctor").Code);
        Assert.Equal(1, Run(w, null, "unknown-command").Code);
    }

    [Fact]
    public void MetadataEditingDoesNotChangeWaitEpisode()
    {
        using var w = new TestWorkspace();
        var store = new StateStore(w.Paths);
        new StateStore(w.Paths).Record(TestWorkspace.ConfirmedPermission());
        var episode = store.Drain().Sessions["claude:session-1"].Episode;
        var result = Run(w, null, "rename", "--session", "claude:session-1", "--name", "New task", "--change", "change-one");
        Assert.Equal(0, result.Code);
        Assert.Equal("New task", result.Output.Trim());
        Assert.Equal(episode, store.Read().Sessions["claude:session-1"].Episode);
        Assert.Equal(0, Run(w, null, "rename", "--session", "claude:session-1", "--name", "").Code);
        var identity = new IdentityStore(w.Paths).Get("claude:session-1", w.Root);
        Assert.Null(identity.ManualName);
        Assert.Equal("change-one", identity.Change);
        Assert.Equal(episode, store.Read().Sessions["claude:session-1"].Episode);
    }

    [Fact]
    public void TrayProcessesStateWithoutSoundAndStopsCleanly()
    {
        using var w = new TestWorkspace();
        new StateStore(w.Paths).Record(TestWorkspace.ConfirmedPermission());
        var result = Run(w, null, "tray", "--silent", "--duration-ms", "700");
        Assert.Equal(0, result.Code);
        Assert.Equal("", result.Error);
        Assert.Single(new StateStore(w.Paths).Read().Sessions);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ActualConsumerStartsAndRestartsWithCommittedHealth(string provider)
    {
        using var workspace = new TestWorkspace();
        new ConfigStore(workspace.Paths).Update(config => { config.Muted = true; config.Voice = false; config.Updates.Enabled = false; });
        var process = ProcessProbe.Identify(Environment.ProcessId)!;
        new AttachmentStore(workspace.Paths).Save(new("attachment-1", provider, process, new("unknown", process), workspace.Root, DateTimeOffset.UtcNow));
        var observation = TestWorkspace.ConfirmedPermission() with { Provider = provider, Directory = workspace.Root };
        new StateStore(workspace.Paths).Record(observation);
        var before = new StateStore(workspace.Paths).Drain().Sessions[observation.Key];
        var palette = new IdentityStore(workspace.Paths).Get(observation.Key, workspace.Root).Palette;
        for (var restart = 0; restart < 2; restart++)
        {
            var result = Run(workspace, null, "tray", "--silent", "--duration-ms", "700");
            Assert.Equal(0, result.Code);
            Assert.Empty(result.Error);
            var state = new StateStore(workspace.Paths).Read();
            Assert.Equal("verified-live", state.Sessions[observation.Key].AttachmentHealth);
            Assert.Equal(before.Episode, state.Sessions[observation.Key].Episode);
            Assert.Equal(before.Since, state.Sessions[observation.Key].Since);
            Assert.Equal(palette, new IdentityStore(workspace.Paths).Get(observation.Key, workspace.Root).Palette);
        }
    }

    [Fact]
    public void DetachedTraySurvivesStartingProcessAndManagementIsScoped()
    {
        using var w = new TestWorkspace();
        Assert.Equal(0, Run(w, null, "start", "--silent").Code);
        Assert.True(WaitForTray(w, running: true), "The detached tray did not start.");
        Assert.Equal(0, Run(w, null, "toggle-voice").Code);
        Assert.False(new ConfigStore(w.Paths).Read().Voice);
        Run(w, null, "exit");
        Assert.True(WaitForTray(w, running: false), "The tray did not stop after exit.");
    }

    [Fact]
    public void DisposingAWorkspaceStopsItsDetachedTrayAndSparesASiblingDataDirectory()
    {
        using var sibling = new TestWorkspace();
        var stopped = new TestWorkspace();
        Process? survivor = null;
        try
        {
            Assert.Equal(0, Run(stopped, null, "start", "--silent").Code);
            Assert.True(WaitForTray(stopped, running: true), "The detached tray did not start.");
            // A stand-in bell-tower image whose data dir shares the stopped workspace's data dir as a path prefix; cmd /k stays alive on stdin.
            var image = StandIns.CopyImage(sibling, "bell-tower");
            var start = new ProcessStartInfo(image) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true };
            foreach (var argument in new[] { "/k", "--data-dir", stopped.Paths.Root + "-sibling" })
            {
                start.ArgumentList.Add(argument);
            }
            StandIns.ScrubEnvironment(start, sibling);
            survivor = Process.Start(start)!;
            var stoppedRoot = stopped.Paths.Root;
            stopped.Dispose();
            Assert.DoesNotContain(Process.GetProcessesByName("bell-tower"), process => Names(process, stoppedRoot));
            Assert.False(survivor.HasExited);
        }
        finally
        {
            if (Directory.Exists(stopped.Paths.Root))
            {
                stopped.Dispose();
            }
            if (survivor is { HasExited: false })
            {
                survivor.Kill(entireProcessTree: true);
                survivor.WaitForExit();
            }
            survivor?.Dispose();
        }
    }

    private static bool Names(Process process, string dataDirectory)
    {
        using (process)
        {
            try
            {
                return ProcessProbe.CommandLine(process.Id) is { } line && WindowsCommandLine.Parse(line).Contains(dataDirectory, StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                return false;
            }
        }
    }

    private static bool WaitForTray(TestWorkspace workspace, bool running)
    {
        var deadline = DateTime.UtcNow + StandIns.Deadline;
        while (DateTime.UtcNow < deadline)
        {
            using var report = JsonDocument.Parse(Run(workspace, null, "doctor").Output);
            if (report.RootElement.GetProperty("trayRunning").GetBoolean() == running)
            {
                return true;
            }

            Thread.Sleep(50);
        }
        return false;
    }

    [Fact]
    public void StatusLineAndPaletteWorkOnACleanCodexOnlyDataDirectory()
    {
        using var w = new TestWorkspace();
        var result = Run(w, """{"session_id":"new","cwd":"D:/a/project"}""", "statusline", "--provider", "codex", "--no-color");
        Assert.Equal(0, result.Code);
        Assert.Contains("[ project ]", result.Output);
        Assert.False(Directory.Exists(Path.Combine(w.Root, "home", ".claude")));
    }
}
