# Proposal

## Why

Every full run of the .NET suite fails a different 1 to 3 tests that pass alone, and some runs leave a detached `bell-tower tray --silent` running on a deleted `artifacts/unit-tests` data dir. A leaked tray blocks the next Release build and reads the real `~/.claude` settings. The failures are hidden by a CI retry stopgap (`scripts/test-with-retry.ps1`), which also hides real regressions.

Exploration on 2026-11-29 found three causes:

- **Racy teardown of detached trays.** `bell-tower launch` and `bell-tower start` start a detached tray through `TrayController.Start`. Three tests stop it with "if it is running now, ask it to exit" in `finally`:
  - `CliTests.LaunchForwardsAgentArgumentsAndKeepsOwnMetadataSeparate`, 2 rows
  - `CliTests.DetachedTraySurvivesStartingProcessAndManagementIsScoped`
  - `PowerShellModuleTests.SessionFunctionsLaunchNativeChildrenAndRestoreShellEnvironment`, 8 rows

  Under load the tray takes its mutex too late for that check. The workspace is deleted, and the tray then recreates `data\` and runs forever. The leaked PID 45156 confirmed this: its parent had exited, its data dir had been written 7 s after start, and it had none of the test's files. `StandIns.KillUnder` cannot catch these trays, because the image runs from `src\BellTower\bin`, not from the workspace.
- **Half-isolated provider homes.** Test-started processes get `CODEX_HOME` only in some tests and never `CLAUDE_CONFIG_DIR`, so Claude Code paths resolve to the real user profile. That breaks parity in the fixtures and couples tests to the user's machine.
- **Real-time budgets decide outcomes.** The `Quick` transport budget (handshake and read 400 ms) in `CodexTransportTests` and `CodexSharedAccessTests` turns ImageMismatch into Timeout when the machine is slow. `AudioQueueTests` and `WindowsUserIdleSourceTests` wait 2 to 4 s for success and use a fixed `Thread.Sleep`. In the PowerShell test, the final `StateStore.Drain()` contends with that test's own starting tray for the 5 s `DataLock`. Leaked trays are not the cause: lock and pipe names come from each data-dir root, so tests share none.

## What Changes

- `TestWorkspace.Dispose` stops every `bell-tower` process whose command line names this workspace's data dir, before deleting the directory. It covers trays started by `launch`, `start`, hooks and update restarts in one place, and the three ad-hoc tray teardowns are removed.
- Every process a test starts gets `CLAUDE_CONFIG_DIR` and `CODEX_HOME` inside its workspace, through `StandIns.ScrubEnvironment` (which `CliTests.Run` and the PowerShell test adopt). Claude Code and Codex are isolated the same way.
- Waits for an expected success use `StandIns.Deadline`, which costs nothing when the test passes. A tight budget remains only in a test that checks timeout behavior. Where an outcome depends on elapsed time, it comes from the injected clock, not the wall clock. This covers the Codex transport and shared-access tests, `AudioQueueTests`, `WindowsUserIdleSourceTests`, `NativeAdoptionReconcileTests`, and the PowerShell test's state contention.
- **Removal:** `scripts/test-with-retry.ps1` and its CI step are replaced by a plain `dotnet test`, once a full Release run passes with no failures and no leftover test trays. The follow-ups entry for the flakes is closed.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. This is test-suite and CI hygiene: product behavior and requirements do not change. `release-readiness` already requires isolated data and settings for automated acceptance; this change makes the unit suite comply. The change sets `skip_specs: true`.

## Impact

- **Test helpers:** `tests/BellTower.Tests/Testing/TestWorkspace.cs` and `StandIns.cs`.
- **Tests:**
  - `Cli/CliTests.cs`, `Setup/PowerShellModuleTests.cs`
  - `Providers/CodexTransportTests.cs`, `Providers/CodexSharedAccessTests.cs`, `Providers/NativeAdoptionReconcileTests.cs`
  - `Tray/AudioQueueTests.cs`, `Tray/WindowsUserIdleSourceTests.cs`
- **CI and docs:** `.github/workflows/validate.yml`, `scripts/test-with-retry.ps1` (removed), `docs/follow-ups.md`, and `docs/development.md` if it mentions the retry.
- **Product code:** none. If a fix seems to need a product change, such as an injectable `DataLock` wait, it is raised with the user instead of being made.
- **Both clients:** the shared helpers apply to both. Provider-specific tests stay one `[Theory]` over the provider.
