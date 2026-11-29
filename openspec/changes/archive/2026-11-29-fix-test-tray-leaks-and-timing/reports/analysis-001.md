> Saved by the orchestrator from the reviewer's returned text. Reviewer: code-analyzer subagent (assignment AN-1), Claude Code 2.1.332, subagent mode under auto mode, model claude-opus-5-5. The client refused the reviewer's own write with: "Subagents should return findings as text". Known restriction: see docs/agent-workflow.md#known-client-restrictions.

# Analysis report: fix-test-tray-leaks-and-timing / round 1

## Review target

- Reviewer / role: code-analyzer subagent (assignment AN-1) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 (`claude --version`) / subagent run under auto mode / claude-opus-5-5
- Date: 2026-11-29T20:03:38Z
- Change root / assignment: `openspec/changes/fix-test-tray-leaks-and-timing` / AN-1
- Task and requirement references: tasks 1.1, 2.1, 3.1 to 3.4, 4.1, 4.2 ([tasks.md](../tasks.md)); design decisions 1 to 4 ([design.md](../design.md)); evidence [full-run.md](../evidence/full-run.md), [native-adoption.md](../evidence/native-adoption.md)
- Scope and relevant neighboring paths: the 24 assigned paths. Neighbors read for context: `src/BellTower/IO/TrayInvocationCommand.cs`, `src/BellTower/IO/ProcessProbe.cs`, `src/BellTower/IO/DataLock.cs`, `src/BellTower/Tray/AudioQueue.cs`, `src/BellTower/Providers/CodexConnection.cs`, `src/BellTower/Providers/ICodexTransport.cs`, `src/BellTower/Diagnostics/DiagnosticsReporter.cs`, `src/BellTower/Diagnostics/StateReporter.cs`, `src/BellTower.Protocol/TrayProcess.cs`, `src/BellTower.Protocol/HookTrayStart.cs`, `src/BellTower.Ingress/Program.cs`, `tests/BellTower.Tests/Providers/CaptureTests.cs`, `tests/BellTower.Tests/Hosts/CodexRuntimeProcessTests.cs`, `tests/BellTower.Tests/IO/LiveSessionColorAllocationTests.cs`
- Baseline commit: `c66c388`
- Implementation identity (before): `Tracked diff SHA-256: f136316865b73375dd166eae75ad3905a8cb8204c6c2dda8d65c229ec738d5f8`, no untracked files in scope; `Summary: head=c66c388 baseline=c66c388 files=24 diff=f136316865b7 untracked=0/e3b0c44298fc`
- Before/after identity: after the analysis the same command printed `Summary: head=c66c388 baseline=c66c388 files=24 diff=f136316865b7 untracked=0/e3b0c44298fc`. Identical; no mutation of the target.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Sweep correctness (data-dir match) | Inspection of `TestWorkspace.NamesDataDirectory` against product starters (`TrayController`, `TrayProcess`, `HookStartTaskSetup`, `UpdateTransaction`, `TrayApplication`, `CodexRuntimeHost`) | Every product starter passes `paths.Root` (absolute, backslashes) as a separate `--data-dir` argument; the matcher handles separate and `=` forms, case and a trailing separator, and compares whole values, so a prefix sibling never matches. The launcher and the payload share the image name `bell-tower`, so both are covered; the ingress (`bell-tower-ingress`) is short-lived and not swept. | Correct for every path the suite uses. No `GetFullPath` normalization, which is not needed because no starter passes a relative path or forward slashes to a `bell-tower` image. |
| Reuse of existing parsing | Comparison with `TrayInvocationCommand.Classify` / `TryReadOption` | `Classify` throws on unknown commands, requires an executable match and only classifies tray invocations; the sweep must match any `bell-tower` command (`launch`, `update`, `codex-runtime-host`). `TryReadOption` is private product code, and the change forbids product edits. The sweep reuses `ProcessProbe.CommandLine` and `WindowsCommandLine.Parse` and adds an 18-line option scan. | The small re-implementation is justified. No finding. |
| Sweep cost | Measured `Process.GetProcessesByName("bell-tower")` 200 times in pwsh 7.6.10 / .NET 10.0.15 on this machine (426 processes, 4 `bell-tower`) | Average 7.96 ms per call | See ANALYSIS-008 (measured per call; suite impact is a hypothesis) |
| Isolation coverage | Count of process starts vs `ScrubEnvironment` calls per test file; inspection of the hook-start path | 21 sites now scrub; `CaptureTests.cs:560` still has a hand-rolled copy of the scrub; hook-started trays get a fresh user environment block (`TrayProcess.cs:242`) | ANALYSIS-001, ANALYSIS-002 |
| `ScrubEnvironment` signature and spread | Inspection of all 21 call sites | Every caller that sets `CODEX_HOME` does it after the scrub; no caller sets either home before it | One-line call per site is already the single helper; a start-info factory would be churn (start shapes differ). Simplification in ANALYSIS-003. |
| Transport budgets | Inspection of `CodexTransportTests`, `CodexSharedAccessTests`, `CodexConnection.ConnectAsync` | `OpenAsync` uses only `Connect` and `Handshake` (`CodexConnection.cs:96-102`); `Read` applies to later requests (`:156`) | Patient/Quick split is the right rule. Duplication in ANALYSIS-004. |
| AudioQueue sentinel and mute event | Inspection against `AudioQueue.Run` | The sentinel reuses the class's existing pattern (`"sentinel"` items at lines 134 and 375 predate the change); the queue is single-threaded and sequential, so waiting for `Next` after a sentinel proves an earlier replay would be visible. The mute event fires inside the only `config()` call that a muted batch makes; the per-call copy in the muting test is needed so unmuting cannot race the read. | Added complexity is minimal and justified. The muted matrix row is no weaker than the removed 100 ms sleep, and a muted batch drops Test items too, so no sentinel can replace it. No finding. |
| Idle source, shared runtime service, Codex name tests | Inspection | Waits moved to `StandIns.Deadline`; `CodexNameTests` passes an explicit empty `GitContext` (the injection the service already offers) | No finding |
| PowerShell test state contention | Inspection against `DataLock` (5 s wait, `IOException("Bell Tower state is busy.")`) | Wait for tray running plus retry of `Drain`, sharing one deadline | ANALYSIS-005 |
| Tray-running polling | Inspection of `CliTests.WaitForTray` vs `DiagnosticsReporter.Report` | `doctor`'s `trayRunning` is `new TrayController(paths).IsRunning()` (`DiagnosticsReporter.cs:13`) | ANALYSIS-006 |
| New test (task 1.1) | Inspection; one-test-per-behavior check | `DisposingAWorkspaceStopsItsDetachedTrayAndSparesASiblingDataDirectory` is the only test of the sweep. Its `Names` helper re-parses command lines on purpose, as an oracle independent of the sweep's matcher; reusing `NamesDataDirectory` would let a broken matcher pass its own test. | No duplicate test. Failure-path leak in ANALYSIS-007. |
| Remaining wall-clock budgets | `grep -rnE "Elapsed\s*<|UtcNow\s*-\s*\w+\s*<"` over tests | `HookTrayStartTests.cs:774` (1500 ms), `LiveSessionColorAllocationTests.cs:270` (2 s) | ANALYSIS-009 |
| Retry removal | `grep -rln test-with-retry` | Only `docs/handoffs`, the archive and this change still mention it; `validate.yml` runs `dotnet test -c Release --no-build --no-restore` | Complete. No finding. |
| Architecture | Judged against `docs/development.md` layering | Changes are confined to `tests/`, CI and `docs/follow-ups.md`; no product code changed | No drift |
| Claude Code / Codex parity | Inspection | `ScrubEnvironment` isolates both homes the same way (`home/.claude`, `home/.codex`, the layout `SetupTests` already uses). The PowerShell test stays one theory over the provider. The Codex transport, shared-access and name tests are Codex-only capabilities, and the audio and idle tests are provider-agnostic. Side effect: `CliTests.StatusLineAndPaletteWorkOnACleanCodexOnlyDataDirectory` (`CliTests.cs:273`) asserted no `home/.claude` before the change, which was vacuous; it now checks something real. | Parity holds for the fixtures. The ledger records the task 2.1 provider-path check as not run (DEV-1). That gap belongs to QA. |
| Tests / build / format | Not run | QA is running the suite in the same worktree, and the assignment forbids building | Not performed |

## Findings

### ANALYSIS-001: Provider-home isolation does not reach hook-started trays, contrary to design decision 2

- Severity: warning
- Related task / requirement: 2.1; design goal "No test-started process resolves a provider home outside its workspace, for either client"; design decision 2 ("Processes started by those processes inherit the same environment")
- Locations: `src/BellTower.Protocol/TrayProcess.cs:242` (`CreateEnvironmentBlock(out environment, token, false)`); `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs:108` (`Leaks` includes `CODEX_HOME` and asserts that none of it reaches the started tray); `tests/BellTower.Tests/Hosts/CodexRuntimeProcessTests.cs:18` (starts the built executable through the product starter with the test host's environment)
- Observation: an ingress hook starts a stopped tray with an environment block built from the user token without inheritance. By product design, that tray gets the user's default environment, so it sees neither `CLAUDE_CONFIG_DIR` nor `CODEX_HOME` from `ScrubEnvironment`, and `HookTrayStartTests` asserts exactly that. Both providers are affected equally, so parity holds, but the stated goal and the inheritance claim are not true for this path. The sweep still kills such trays at `Dispose`, which removes the lasting harm (a leaked tray reading the real profile).
- Proposed improvement and benefit: no code change. Add one known-limitation line to `design.md` (Risks) or the evidence: hook-started trays use the user's default environment by product design, so they resolve the real provider homes for their short life, and the sweep bounds them. That keeps the artifacts honest and avoids a product change.
- Behavior-preservation risks: none (documentation only)
- Evidence type: source observation
- Verification / measurement plan: inspect the corrected artifact; no test
- Relationship: none

### ANALYSIS-002: One hand-rolled copy of the environment scrub remains, plus one redundant removal

- Severity: suggestion
- Related task / requirement: 2.1 ("Every process a test starts gets `CLAUDE_CONFIG_DIR` and `CODEX_HOME` inside its workspace")
- Locations: `tests/BellTower.Tests/Providers/CaptureTests.cs:560` (own `BELLTOWER_*` removal loop before starting `BuiltApplication.Ingress`); `tests/BellTower.Tests/Cli/CliTests.cs:101` (`info.Environment.Remove("BELLTOWER_ATTACHMENT")` directly before `ScrubEnvironment`, which already removes every `BELLTOWER_*` key)
- Observation: `CaptureTests` keeps a second copy of the scrub rule, without the terminal variables or the provider homes, so its ingress starts with the host's homes. The `CliTests` line is a leftover the new call makes redundant.
- Proposed improvement and benefit: replace the `CaptureTests` loop with `StandIns.ScrubEnvironment(start, workspace)`, and delete the `CliTests.cs:101` line. Net change is about -3 lines, one copy of the rule and full coverage of test-started Bell Tower binaries.
- Behavior-preservation risks: `CaptureTests` would also lose `WT_SESSION` and `TERM_PROGRAM`, which the ingress does not read for capture
- Evidence type: source observation
- Verification / measurement plan: run `CaptureTests` and `CliTests` once
- Relationship: complements ANALYSIS-001

### ANALYSIS-003: `IsolateHome`'s "unless the caller already set it" rule has no caller

- Severity: suggestion
- Related task / requirement: 2.1, design decision 2
- Locations: `tests/BellTower.Tests/Testing/StandIns.cs:38-49`; the callers that set `CODEX_HOME`: `Hosts/ManagementOwnershipProcessTests.cs:67,456,510`, `Updates/SwitchProcessTests.cs:162,178`
- Observation: every caller that sets `CODEX_HOME` does so after `ScrubEnvironment`, and no caller sets either home before it. Callers that set `BELLTOWER_*` variables already follow "scrub first, then set", because the scrub removes them, as in `NativeOwnedRuntimeProcessTests.cs:63`. The conditional, and the comparison against the host's value it depends on, is a second ordering rule for one job, and nothing exercises it.
- Proposed improvement and benefit: assign both homes unconditionally, and state the existing convention in the method comment ("call before setting caller-specific variables"). That removes the private helper's condition, about 5 lines, and the host-value comparison.
- Behavior-preservation risks: a future caller that sets a home before the scrub would be overwritten. The same convention already applies to `BELLTOWER_*`, and the effect is visible, because the test would see the workspace home.
- Evidence type: source observation
- Verification / measurement plan: grep for `CODEX_HOME`/`CLAUDE_CONFIG_DIR` assignments to confirm the order, then run the affected process classes once
- Relationship: none

### ANALYSIS-004: Transport budgets are copied across two classes, and `Bounded` near-duplicates an inline budget

- Severity: suggestion
- Related task / requirement: 3.1
- Locations: `tests/BellTower.Tests/Providers/CodexTransportTests.cs:11-12`; `tests/BellTower.Tests/Providers/CodexSharedAccessTests.cs:18-20, 269, 312, 346`
- Observation: `Patient` and `Quick` are defined identically in both classes. `Quick` was already a copy; this change adds a copy of `Patient`. In `CodexSharedAccessTests`, `Bounded` (2 s, 3 s, 3 s) and the inline `new(2 s, 3 s, 1 s)` at lines 312 and 346 serve the same purpose: a timeout followed by a success on one access instance, through `OpenAsync`. `OpenAsync` reads only `Connect` and `Handshake` (`src/BellTower/Providers/CodexConnection.cs:96-102`), so for these three tests the budgets are the same.
- Proposed improvement and benefit: keep one definition of `Patient` and `Quick`. Either `CodexTransportTests` references `CodexSharedAccessTests`' internal statics, or both use a small static in `Testing`. Use `Bounded` at lines 312 and 346. That leaves one value per timing rule, so a later tuning (the residual 3 s success budget under load) happens in one place.
- Behavior-preservation risks: none, since the values are identical for the code paths these tests exercise
- Evidence type: source observation
- Verification / measurement plan: run both classes once
- Relationship: none

### ANALYSIS-005: The PowerShell test waits for the tray and also retries `Drain`, which is two mechanisms for one job

- Severity: suggestion
- Related task / requirement: 3.3
- Locations: `tests/BellTower.Tests/Setup/PowerShellModuleTests.cs:131-149`
- Observation: the retry of `Drain` on `IOException` until the deadline alone resolves the contention with the tray's start-up lock. If `Drain` runs before the tray starts, it processes the inbox itself, and the assertions hold. Waiting for `IsRunning` first adds nothing to correctness. Both loops share `stateDeadline`, so a slow or failed tray start uses up the retry window, and the first busy `Drain` then throws immediately.
- Proposed improvement and benefit: drop the wait-for-running loop and keep the retry. That removes 5 lines, and the full deadline goes to the retry. Task 3.3 asks for both, so the orchestrator or user decides whether to amend it.
- Behavior-preservation risks: none for the assertions. The tray may start after `Drain`, and the `Dispose` sweep kills it.
- Evidence type: source observation
- Verification / measurement plan: run the 8 theory rows once
- Relationship: none

### ANALYSIS-006: `CliTests.WaitForTray` polls by starting a `doctor` process per iteration

- Severity: suggestion
- Related task / requirement: 1.1
- Locations: `tests/BellTower.Tests/Cli/CliTests.cs:250-264`; `src/BellTower/Diagnostics/DiagnosticsReporter.cs:13`
- Observation: `doctor`'s `trayRunning` is exactly `new TrayController(paths).IsRunning()`. Each poll starts a full `bell-tower doctor` process, which also constructs the microphone and idle probes and reads every reporter. That adds CPU load to the very waits this change de-flakes. `PowerShellModuleTests` already uses the in-process `TrayController.IsRunning()` for the same question, so the suite now has two ways to ask it. The pattern predates the change, but the change moved it into a shared helper and added a third caller (the new sweep test).
- Proposed improvement and benefit: poll `new TrayController(workspace.Paths).IsRunning()` in-process. The helper gets simpler, the 2 to 3 tests stop starting processes in a loop, and the suite asks the question one way.
- Behavior-preservation risks: these tests would no longer check `doctor`'s `trayRunning` field end to end. None of the three tests is about that field (their behaviors are detached survival, scoping and the sweep).
- Evidence type: source observation (process cost not measured)
- Verification / measurement plan: run the three `CliTests` once
- Relationship: none

### ANALYSIS-007: The new sweep test leaks its tray when it fails before `Dispose`

- Severity: suggestion
- Related task / requirement: 1.1
- Locations: `tests/BellTower.Tests/Cli/CliTests.cs:204-233`
- Observation: `stopped` is created without `using`, because a second `Dispose` would throw on the deleted directory, and it is disposed only on the success path (line 220). If `Run(start)` or `WaitForTray` fails, nothing disposes it, and its detached tray outlives the run. That is the symptom the change removes, and in particular it blocks the next Release build.
- Proposed improvement and benefit: in `finally`, call `stopped.Dispose()` when `Directory.Exists(stopped.Root)`, which is 2 lines. A failing run of this test then cleans up like every other test.
- Behavior-preservation risks: none on the success path
- Evidence type: source observation
- Verification / measurement plan: inspection; no new test
- Relationship: none

### ANALYSIS-008: Sweep cost per `Dispose` is about 8 ms; the suite-level impact is unmeasured

- Severity: suggestion (no change recommended)
- Related task / requirement: 1.1, design decision 1 ("Cost")
- Locations: `tests/BellTower.Tests/Testing/TestWorkspace.cs:37, 50-69`
- Observation: measured on this machine with 426 processes, `Process.GetProcessesByName("bell-tower")` averaged 7.96 ms per call (200 calls, pwsh 7.6.10 on .NET 10.0.15). It snapshots every process on the system, whatever the name. The command-line reads that follow apply only to the few `bell-tower` processes and are small by comparison. The source has 421 `new TestWorkspace(` sites, and with theory rows the run disposes on the order of 1,000 to 2,000 workspaces.
- Proposed improvement and benefit: none now. Hypothesis: 1,000 to 2,000 disposals × about 8 ms is about 8 to 16 s of CPU, spread over xUnit's parallel collections, so likely 1 to 3 s of wall time in the 75 s run (run 4 in [full-run.md](../evidence/full-run.md)). A cheaper filter, such as sweeping only workspaces whose helpers started a process, is the opt-in design the change rejected, and a file-based pre-check would miss a just-started tray that has not written yet. That is exactly the leak this change fixes.
- Behavior-preservation risks: n/a
- Evidence type: measured result (per call); performance hypothesis (suite impact)
- Verification / measurement plan: compare the wall time of one full Release run at `c66c388` with one at the change, same machine and load, after QA's run. Revisit only if the difference exceeds about 5 s.
- Relationship: none

### ANALYSIS-009: Two wall-clock budgets remain, and without the retry they now fail CI under load

- Severity: suggestion
- Related task / requirement: 4.2 (the follow-ups entry for load-sensitive failures is removed); project test rule "No wall-clock budgets"
- Locations: `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs:774` (`watch.Elapsed < 1500 ms`); `tests/BellTower.Tests/IO/LiveSessionColorAllocationTests.cs:270` (`watch.Elapsed < 2 s`)
- Observation: neither test failed in the four recorded runs, so design decision 3's scope rule correctly left them alone. With `test-with-retry.ps1` gone and the general follow-ups entry removed, nothing tracks them. Run 3's `StripRenderingTests` failure (recorded in the evidence, not changed) is in the same position.
- Proposed improvement and benefit: add one line to `docs/follow-ups.md` that names these two budgets and the `StripRenderingTests` layout flake as known load-sensitive candidates. Do not change code now. The next CI failure then points to a known item instead of a closed one.
- Behavior-preservation risks: none (documentation only)
- Evidence type: source observation
- Verification / measurement plan: inspection
- Relationship: none

## Re-verification

None (first round).

## Assessment and limitations

The implementation is small, stays in tests, CI and docs, and follows the design. The sweep is placed and matched correctly, reuses the existing command-line parsing as far as the product-code freeze allows, and costs about 8 ms per workspace (measured per call; the suite-level figure is a hypothesis). The `ScrubEnvironment` change is the simplest way to reach every start site. The deadline, sentinel and event changes add little complexity, and each one replaces a sleep or a tight budget with a condition the code under test already provides. No added test duplicates an existing one.

The one warning (ANALYSIS-001) is an artifact-honesty correction: hook-started trays cannot inherit the isolated homes, by product design. It needs a limitation line, not code. The other findings are optional simplifications that each remove a few lines (ANALYSIS-002 to 007) or add a short follow-up line (ANALYSIS-009). ANALYSIS-005 conflicts with the wording of task 3.3, so it needs an orchestrator or user decision.

Not performed: build, test runs and format verification, all excluded by the assignment because QA runs the suite concurrently. My client refused the write of this report, so the orchestrator saves this text. I made no other writes, and the target identity did not change.
