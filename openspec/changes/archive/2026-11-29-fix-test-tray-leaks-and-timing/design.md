# Design

## Context

See proposal.md, "Why", for the three causes. The constraints that shape the approach:

- Each `TestWorkspace` has its own data root under `artifacts/unit-tests/<guid>`. `DataPaths.LockName` comes from that root, so tests share no mutexes or pipes. Interference between tests can only come from processes that outlive their workspace, or from CPU load.
- A detached tray is started by product code (`TrayController.Start`, with `UseShellExecute = true`). The test never gets its `Process` handle, and the tray can take its instance mutex well after the starting command returns.
- `ProcessProbe.CommandLine(pid)` already reads a process's command line, and `TrayInvocationCommand` already parses `--data-dir`.
- Project rules: one test per behavior, start processes only for OS integration, no wall-clock budgets, and the simplest fix for a single-user project.

## Goals / Non-Goals

**Goals:**
- No `bell-tower` process outlives the workspace that started it, whatever path started it.
- No test-started process resolves a provider home outside its workspace, for either client.
- A test fails under load only when the behavior is wrong, not because a real-time budget ran out.

**Non-Goals:**
- Product code changes. Product timeouts such as `DataLock`'s 5 s wait and the transport budgets keep their values.
- A job object or a run-wide cleanup fixture. One sweep per workspace is enough, and it needs no native interop.
- Rewriting the process tests that already own and kill their tray handle (`ManagementOwnershipProcessTests`, `SwitchProcessTests`).
- Sweeping trays from earlier runs whose workspace is already gone. Those were stopped by hand once; after this change none are created.

## Decisions

### 1. Sweep by data dir in `TestWorkspace.Dispose`

Before deleting `Root`, `Dispose` enumerates `Process.GetProcessesByName("bell-tower")`. For each one whose command line passes `--data-dir` equal to `Paths.Root`, ignoring case and a trailing separator, it kills the process tree and waits for it to exit. The match goes through the existing command-line parsing, not a substring test, so a sibling workspace whose path shares a prefix is never matched.

- **Why here:** every test that can start a detached tray already uses `TestWorkspace`, so one place covers `launch`, `start`, hook starts and update restarts. That is why the per-test "wait until running, request exit" blocks can go: they are both racy and redundant.
- **Why kill rather than request exit:** a graceful exit is not what the sweep checks. Killing is immediate and does not depend on the tray having started its request watcher yet. Tests that check graceful exit, such as the `exit` command in `DetachedTraySurvivesStartingProcessAndManagementIsScoped`, still assert it themselves before `Dispose`.
- **Cost:** `GetProcessesByName` is cheap and usually returns only the user's own tray and statusline processes. Their command lines name a different data dir and are skipped. Reading a command line costs a few milliseconds per matched-name process. The user's real tray is never touched, because its data dir is never a workspace root.
- **Alternatives:**
  - An opt-in `workspace.StopTrays()` call: it forgets new tests.
  - A job object around the test host: detached trays use `UseShellExecute` and break away, and it needs P/Invoke.
  - `StandIns.KillUnder(Root)`: it matches on image path, and the image is outside the workspace.

### 2. Both provider homes in `ScrubEnvironment`

`StandIns.ScrubEnvironment(start)` gains the workspace. It sets `CLAUDE_CONFIG_DIR` to `<Root>/home/.claude` and `CODEX_HOME` to `<Root>/home/.codex`, unless the caller has already set them; existing tests that point `CODEX_HOME` at a fixture keep working. `CliTests.Run` and the PowerShell test's shell start call it. Processes started by those processes inherit the same environment. The exception is a tray started by an ingress hook: by product design it gets the user's default environment block, which `HookTrayStartTests` asserts, so it resolves the real provider homes for its short life. The sweep in decision 1 bounds that life (known limitation, ANALYSIS-001).

- **Alternative:** override `USERPROFILE`. It breaks `powershell.exe` and `pwsh` start-up and module paths, and it reaches far beyond the provider homes.

### 3. Wait for success with the shared deadline, decide time with the clock

Two kinds of timing need different treatment:

| Kind | Example | Rule |
|---|---|---|
| Wait for an expected event | `sink.Started.Wait(2s)`, `SpinUntil(..., 2s)`, poll loops with `DateTime.UtcNow.AddSeconds(5)` | Use `StandIns.Deadline` (25 s). A passing test returns as soon as the event fires, so only a broken test pays the wait. |
| Budget that decides the outcome | `Quick` handshake/read 400 ms, where the test asserts ImageMismatch | A test that asserts a non-timeout failure gets a generous budget (`Deadline` for every phase). A test that asserts a Timeout keeps the tight budget, since a slow machine only makes that outcome more certain. |

- **Assertions on elapsed time:** an assertion such as `DateTime.UtcNow - started < 5s` in `CodexTransportTests` is replaced by the injected clock or schedule the class already supports, or removed when the behavior is covered by the outcome assertion.
- **Fixed sleeps:** a `Thread.Sleep` that "lets something not happen", as in `AudioQueueTests`, is replaced by advancing the fake clock and asserting the state directly, or by an event the code under test already raises.
- **Scope:** the developer applies this rule to the classes named in the proposal and to their shared helpers. Other tests are left alone unless they showed up as flaky.
- **PowerShell test contention:** the cause is the test's own tray holding the state lock during start-up. The test waits for the tray to be running (with `Deadline`) before it reads state, and reads with the existing non-blocking or retrying path if one exists. Otherwise it simply retries `Drain` until `Deadline`. A product change to `DataLock` is out of scope (see Non-Goals).
- **`NativeAdoptionReconcileTests`:** no wall-clock wait is visible. The developer first finds which assertion failed under load: run the class under the load of a full suite, once, and read the failure. Then the same rule applies. If the cause is not timing, it is reported to the orchestrator instead of being fixed by guessing.

### 4. Remove the retry stopgap after one clean run

Once tasks 1 to 3 are done, one full `dotnet test -c Release --no-build --no-restore` must pass with zero failures. Afterwards, no `bell-tower` process may name an `artifacts/unit-tests` data dir. Then `validate.yml` runs `dotnet test -c Release --no-build --no-restore` directly, and `scripts/test-with-retry.ps1` is deleted. One run per check, following the project's practice. A failure in that run is fixed within the rules above, not retried.

- **Alternative:** keep the script as a safety net. A retry hides exactly the class of bug this change removes, and the user prefers no stopgap code that has no remaining purpose.

## Risks / Trade-offs

- **[A sweep kills a tray a test still needs]:** `Dispose` runs after the test body, so nothing still needs the tray.
- **[Command-line read fails for an elevated or protected process]:** it is skipped, as `KillUnder` does. A test tray runs under the same user, unelevated.
- **[An unnamed flaky test remains, so the CI run fails without retry]:** the one clean full run before removal catches common cases. A later flake is a normal test bug to fix, which is intended.
- **[Bigger waits hide a hang]:** a hang now fails after 25 s instead of 2 s. It still fails, only more slowly.
