using System.Diagnostics;
using System.Text;
using System.Text.Json;
using BellTower.Core;
using BellTower.IO;
using BellTower.Setup;
using BellTower.Tests.Testing;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Setup;

public sealed class PowerShellModuleTests
{
    [Theory]
    [InlineData("claude", false, false)]
    [InlineData("claude", true, false)]
    [InlineData("codex", false, false)]
    [InlineData("codex", true, false)]
    [InlineData("claude", false, true)]
    [InlineData("claude", true, true)]
    [InlineData("codex", false, true)]
    [InlineData("codex", true, true)]
    public async Task SessionFunctionsLaunchNativeChildrenAndRestoreShellEnvironment(string provider, bool powerShellCore, bool legacyRole)
    {
        using var workspace = new TestWorkspace();
        var module = Path.Combine(workspace.Root, "BellTower.psm1");
        File.WriteAllText(module, PowerShellModule.Render(BuiltApplication.Executable, workspace.Paths.Root, [provider]), new UTF8Encoding(true));
        var snapshot = Path.Combine(workspace.Root, "agent.json");
        var release = Path.Combine(workspace.Root, "release");
        var projectDirectory = Path.Combine(workspace.Root, "Project Ω's");
        Directory.CreateDirectory(projectDirectory);
        var fake = Path.Combine(workspace.Root, "fake-agent.ps1");
        var fakeBody = $$"""
            param([string]$SnapshotPath, [string]$ReleasePath)
            $savedArguments = @($args)
            $hook = @{ session_id = 'native-test'; hook_event_name = 'SessionStart'; cwd = (Get-Location).Path } | ConvertTo-Json -Compress
            $hook | & {{PowerShellModule.Literal(BuiltApplication.Ingress)}} --provider {{provider}} --data-dir $env:BELLTOWER_DATA_DIR | Out-Null
            $details = @{ pid = $PID; shell = $env:BELLTOWER_SHELL_PID; name = $env:BELLTOWER_NAME; role = $env:BELLTOWER_ROLE; dedicated = $env:BELLTOWER_DEDICATED; arguments = $savedArguments; cwd = (Get-Location).Path }
            [IO.File]::WriteAllText($SnapshotPath + '.tmp', ($details | ConvertTo-Json -Compress))
            Move-Item -LiteralPath ($SnapshotPath + '.tmp') -Destination $SnapshotPath
            $deadline = [DateTime]::UtcNow.AddSeconds({{StandIns.Deadline.TotalSeconds}})
            while (!(Test-Path -LiteralPath $ReleasePath) -and [DateTime]::UtcNow -lt $deadline) { Start-Sleep -Milliseconds 50 }
            exit 7
            """;
        File.WriteAllText(fake, fakeBody, new UTF8Encoding(true));
        var fakeExecutable = "powershell.exe";
        string[] nativeArguments = ["-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", fake, snapshot, release, "two words", "--flag"];
        if (provider == "codex")
        {
            var fakeCmd = Path.Combine(workspace.Root, "fake-agent.cmd");
            File.WriteAllText(fakeCmd, $"@echo off\r\npowershell.exe -NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{fake}\" \"{snapshot}\" \"{release}\" %*\r\nexit /b %errorlevel%\r\n");
            // Adoption needs process evidence, so this non-server fake agent is a process image named codex.exe.
            // It is a standalone (embedded) client: its command line has no app-server subcommand.
            fakeExecutable = Path.Combine(workspace.Root, "codex.exe");
            File.Copy(Path.Combine(Environment.SystemDirectory, "cmd.exe"), fakeExecutable);
            nativeArguments = ["/c", fakeCmd, "--no-daemon", "two words", "--flag"];
        }
        var script = Path.Combine(workspace.Root, "launch.ps1");
        var function = (provider == "claude" ? "Start-ClaudeCode" : "Start-Codex") + (legacyRole ? "PM" : "");
        File.WriteAllText(script, $$"""
            [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
            Import-Module {{PowerShellModule.Literal(module)}} -Force
            $beforeDirectory = (Get-Location).Path
            {{function}} -Name 'Task Ω' -Directory {{PowerShellModule.Literal(projectDirectory)}} -Silent -Executable {{PowerShellModule.Literal(fakeExecutable)}} -AgentArguments @({{string.Join(", ", nativeArguments.Select(PowerShellModule.Literal))}})
            @{ code = $LASTEXITCODE; restored = $env:BELLTOWER_NAME; directoryRestored = ((Get-Location).Path -eq $beforeDirectory) } | ConvertTo-Json -Compress
            """, new UTF8Encoding(true));
        var shell = powerShellCore ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PowerShell", "7", "pwsh.exe") : "powershell.exe";
        var start = new ProcessStartInfo(shell)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script })
        {
            start.ArgumentList.Add(argument);
        }
        StandIns.ScrubEnvironment(start, workspace);
        start.Environment["BELLTOWER_NAME"] = "outer value";
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        try
        {
            var deadline = DateTime.UtcNow + StandIns.Deadline;
            string? snapshotText = null;
            while (snapshotText is null && !process.HasExited && DateTime.UtcNow < deadline)
            {
                try
                {
                    if (File.Exists(snapshot))
                    {
                        snapshotText = File.ReadAllText(snapshot);
                    }
                }
                catch (IOException)
                {
                    // Windows can briefly lock the renamed fixture before it is readable.
                }
                if (snapshotText is null)
                {
                    await Task.Delay(50);
                }
            }
            Assert.True(snapshotText is not null, process.HasExited ? await error : "The disposable agent did not report a readable startup snapshot.");
            using var agent = JsonDocument.Parse(snapshotText);
            var ancestors = ProcessProbe.Ancestors(agent.RootElement.GetProperty("pid").GetInt32());
            Assert.Contains(ancestors, ancestor => ancestor.Pid == process.Id);
            Assert.DoesNotContain(ancestors.TakeWhile(ancestor => ancestor.Pid != process.Id),
                ancestor => ancestor.Name.Equals("bell-tower.exe", StringComparison.OrdinalIgnoreCase));
            Assert.Equal(process.Id.ToString(), agent.RootElement.GetProperty("shell").GetString());
            Assert.Equal("Task Ω", agent.RootElement.GetProperty("name").GetString());
            Assert.Equal(projectDirectory, agent.RootElement.GetProperty("cwd").GetString());
            var role = agent.RootElement.GetProperty("role").GetString();
            // The legacy Start-*PM shortcut still launches normally but no longer hands a role to the agent environment.
            Assert.True(string.IsNullOrEmpty(role));
            string[] expectedArguments = provider == "codex" ? ["--no-daemon", "two words", "--flag"] : ["two words", "--flag"];
            Assert.Equal(expectedArguments, agent.RootElement.GetProperty("arguments").EnumerateArray().Select(value => value.GetString()));
            File.WriteAllText(release, "exit");
            Assert.True(process.WaitForExit((int)StandIns.Deadline.TotalMilliseconds));
            var errors = await error;
            Assert.True(string.IsNullOrEmpty(errors), errors);
            using var result = JsonDocument.Parse(await output);
            Assert.Equal(7, result.RootElement.GetProperty("code").GetInt32());
            Assert.Equal("outer value", result.RootElement.GetProperty("restored").GetString());
            Assert.True(result.RootElement.GetProperty("directoryRestored").GetBoolean());
            // The tray this launch started holds the state lock while it starts up, so wait for it and retry a busy lock.
            var tray = new TrayController(workspace.Paths);
            var stateDeadline = DateTime.UtcNow + StandIns.Deadline;
            while (!tray.IsRunning() && DateTime.UtcNow < stateDeadline)
            {
                await Task.Delay(50);
            }
            AppState finalState;
            while (true)
            {
                try
                {
                    finalState = new StateStore(workspace.Paths).Drain();
                    break;
                }
                catch (IOException) when (DateTime.UtcNow < stateDeadline)
                {
                    await Task.Delay(50);
                }
            }
            Assert.True(finalState.Sessions.ContainsKey(provider + ":native-test"),
                (File.Exists(Path.Combine(workspace.Paths.Root, "bell-tower.log")) ? File.ReadAllText(Path.Combine(workspace.Paths.Root, "bell-tower.log")) : "no log"));
            Assert.True(finalState.Sessions[provider + ":native-test"].Ended);
            Assert.Equal("Task Ω", new IdentityStore(workspace.Paths).Get(provider + ":native-test", workspace.Root).Name);
        }
        finally
        {
            File.WriteAllText(release, "exit");
            if (!process.HasExited && !process.WaitForExit((int)StandIns.Deadline.TotalMilliseconds))
            {
                process.Kill(entireProcessTree: true);
            }
        }
    }
}
