> Saved by the orchestrator. Reviewer: AN-1 (code-analyzer), Claude Code 2.1.332, auto mode subagent, model `claude-opus-5-5`. The client refused the reviewer's native write with: "Subagents should return findings as text". The report below is the reviewer's returned text, verbatim.

# Analysis report: simplify-d-hook-start-and-doctor / AN-1

## Review target

- Reviewer / role: AN-1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 / auto mode, subagent / `claude-opus-5-5`
- Date: 2026-11-30T11:18Z
- Change root / assignment: `openspec/changes/simplify-d-hook-start-and-doctor` (worktree `simplify-d-hook-start-and-doctor`) / AN-1
- Task and requirement references: tasks 1.1, 1.2, 2.1, 3.1, 3.2, 4.1 and 4.2 ([tasks](../tasks.md)); requirement "Hook tray start from the user's shell" ([delta spec](../specs/session-tracking/spec.md)); [design](../design.md) decisions 1 to 6
- Scope and relevant neighboring paths:
  - Product code: `src/BellTower.Protocol/{HookTrayStart,TrayProcess}.cs`, `src/BellTower/Setup/{HookStartTaskSetup,IntegrationSetup,IngressProvision}.cs`, `src/BellTower/Tray/TrayHost.cs`, `src/BellTower/Cli/TrayCommand.cs`, `src/BellTower/Core/{CapabilityRow,NativeAdoption}.cs`, `src/BellTower/Diagnostics/*Reporter.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `src/BellTower/Sessions/IdentityHistoryReader.cs`, `src/BellTower/IO/IdentityStore.cs`.
  - Tools: `tools/BellTower.FieldAcceptance/**`, `tools/Shared/HookTiming.cs`.
  - The changed tests under `tests/` and the changed docs.
  - Neighbors read: `src/BellTower/Providers/CaptureAdoption.cs`, `tools/BellTower.FieldAcceptance/Isolation/LeftoverSweep.cs`, `tools/BellTower.FieldAcceptance/Harness/LockedList.cs`, `v0.1.11:src/BellTower.Protocol/{HookTrayStart,HookStartTask}.cs`, and the open changes under `openspec/changes/`.
- Baseline commit: `d358079`
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline d358079 -Paths src tests tools docs scripts ZeusApps.BellTower.slnx openspec/changes/simplify-d-hook-start-and-doctor/evidence`
  - HEAD `d3580790bb38`; 59 manifest entries, 4 of them untracked.
  - Tracked diff SHA-256: `bddd611126bc53e1f5be22703bcd2485181fb81354df37d5332da26cef263586`.
  - Untracked files: `full-run.md` `009d013b…`, `test-size.md` `dd50033e…`, `CapabilityRow.cs` `41ccacab…`, `LeftoverTaskRemovalTests.cs` `0e29633f…`.
  - Summary line: `Summary: head=d358079 baseline=d358079 files=59 diff=bddd611126bc untracked=4/a1a0bff1f9fe`.
- Before/after identity: after the analysis the same command printed `Summary: head=d358079 baseline=d358079 files=59 diff=bddd611126bc untracked=4/a1a0bff1f9fe`. The two match, so nothing changed unexpectedly.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Leftover references to removed code | `grep` in `src tests tools docs scripts vscode .agents openspec` for `HookStartTask`, `TrayJobGuard`, `JobRefusal`, `HookStartVariable`, `SelectSignInIdentity`, `WithVariable`, `FallbackTask`, `LatestRoute`, `Ingress.Bench`, `ProductionSnapshot`, `UnclassifiedStartupFailsClosed`, `FreshIdLoss` and "production comparison" | Product code has no leftovers. Leftovers remain in comments and dead members under `tools/`, in one harness message, and in two open changes | ANALYSIS-004, -005, -006, -013 |
| Hook start route (1.1, 1.2) | Read `HookTrayStart`, `TrayProcess`, `HookStartTaskSetup`, `IntegrationSetup`, `TrayHost` and `HookStartReporter`, compared with `d358079` and `v0.1.11` | One route, one attempt record and a simpler launcher check. Cross-version check with v0.1.11, the supported stable: `last-attempt.txt` (`O\toutcome\tdetail`) and `user-stop.txt` still parse in both directions. v0.1.11 shipped the task, so removing a leftover task is justified | ANALYSIS-002, -003, -010, -011, -012 |
| Byte check of the attempt record | `od -c` on `HookTrayStart.cs:234` | The string literals contain literal TAB bytes; the baseline used `"\t"` | ANALYSIS-003 |
| Doctor short facts (2.1) | Read `CapabilityRow`, `CapabilityMatrix`, `IdentityHistoryReader.Capabilities`, `DiagnosticsReporter`, `ConfirmationCoverageReporter`, the other reporters and their tests | Rows are `(surface, provider, state, reason)`. Three `(surface, provider)` pairs are emitted twice, and static descriptive fields still restate matrix rows and versions | ANALYSIS-001, -008, -009 |
| Architecture (`docs/development.md`) | Layer check | `CapabilityRow` is a doctor record, but it sits in `Core` only because `Sessions` builds doctor rows | ANALYSIS-001 |
| Dead code (3.1) | Read `IdentityStore`, `NativeAdoption`, `CaptureAdoption` and `ProviderModel` | The only product caller of `AsPlaceholder` checks `IsPlaceholder` first. Every product identity path now uses `IdentityPath` | No finding |
| Harness (3.2) | Read `Program.cs`, `Instance.cs`, `RunAbort`, `RunLock`, `LeftoverSweep`, `HookTiming` and `PackagedHookBenchmarkScenario` | Run control is reduced to the Ctrl+C flag. The plumbing for several cleanup callers and the scheduled-task sweep remain | ANALYSIS-004, -005, -006 |
| Tests (4.1) | Outlined `HookTrayStartTests`, `CapabilityMatrixTests`, `LeftoverTaskRemovalTests` and `IdentityHistoryTests` and checked them against the project-facts "Tests" rules | Gates that do not depend on the provider are tested through real hook processes and again through the injected-shell policy test. States are pinned twice | ANALYSIS-007, -008 |
| Parity (Claude Code / Codex) | Inspection | Hook start, leftover-task removal and the matrix use shared code, and provider theories cover both clients. No per-provider copy of a policy was added. Every finding below applies to both clients alike | No parity gap introduced |
| Goal: fewer records and less surface | Line counts with `find <tree> -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*' \| xargs cat \| wc -l`; baseline `tools` counted via `git show` | `tests` 28,632 and `src` 20,128, matching [test-size](../evidence/test-size.md). `tools` went from 5,031 to 4,406. `hook-start/` holds three live records (`launcher.txt`, `user-stop.txt`, `last-attempt.txt`) instead of five kinds. Doctor no longer has `latestRoute`, `fallbackTask` or `trayRefusedKillOnCloseJob` | Achieved for hook start and the harness. Doctor output is shorter, but it has as many fields as before and one set of facts is now emitted twice (ANALYSIS-001, -009) |
| Formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <38 changed/new .cs files>` | exit 0 | Passed. The formatter does not flag ANALYSIS-003 |
| Performance | Counted from constants in the test source only | 1.5 s `Settle` waits in `HookTrayStartTests` | Hypothesis in ANALYSIS-007; not measured |
| Build / test | not run | QA-1 owns functional checks. [full-run](../evidence/full-run.md) records 1861 of 1861 passing | Not performed by this role |

## Findings

### ANALYSIS-001: History capability rows copy matrix rows and pull a doctor record into `Core`

- Severity: warning
- Related task / requirement: 2.1; design decision 4
- Locations: `src/BellTower/Sessions/IdentityHistoryReader.cs:21-27`; `src/BellTower/Diagnostics/CapabilityMatrix.cs:41-43`; `src/BellTower/Diagnostics/DiagnosticsReporter.cs:58`; `src/BellTower/Core/CapabilityRow.cs` (new); `tests/BellTower.Tests/Diagnostics/CapabilityMatrixTests.cs:18,29`; `tests/BellTower.Tests/Sessions/IdentityHistoryTests.cs:428-429`
- Observation:
  - `IdentityHistoryReader.Capabilities` emits `History recovery of work (bounded, incremental)` for claude and codex, and `History recovery of the native title` for codex. `CapabilityMatrix.Rows` already holds the same three `(surface, provider)` pairs, with the same states but different reasons.
  - Doctor therefore prints them twice: in `capabilityMatrix.rows` and in `desktop.history.capabilities`. The test confirms the duplication: its distinctness check runs only over `CapabilityMatrix.Rows`, because `AllRows` contains the repeated pairs.
  - The state constants live in `Diagnostics`, which `Sessions` cannot see, so the copy uses string literals (`"supported"`, `"unverified"`).
  - `CapabilityRow` moved to `Core` only so that `Sessions` can build doctor rows. `docs/development.md` limits `Core` to session data, the reducer, attention policy, identity text and palette rules.
  - `IdentityHistoryTests` still pins reason prose (`apply_patch`), against the change's rule to check states rather than prose.
- Proposed improvement and benefit:
  - Delete `IdentityHistoryReader.Capabilities` and the `Capabilities` member of `Desktop.History`. Keep `History` as its one-line summary, or point it at the matrix rows by surface name.
  - Move `CapabilityRow` to `Diagnostics`, next to `CapabilityMatrix`.
  - In the tests, use `CapabilityMatrix.Rows` instead of `AllRows`, and drop the two `IdentityHistoryTests` assertions.
  - This removes about 10 product lines and one file, gives each fact one source and ends the layer drift.
- Behavior-preservation risks: doctor's `desktop.history` loses its nested rows, but the matrix still prints the same states. Nothing in `vscode/`, `scripts/` or `tools/` reads `desktop.history`.
- Evidence type: source observation
- Verification / measurement plan: build; run `CapabilityMatrixTests` and `IdentityHistoryTests`; check that `bell-tower doctor --data-dir <temp>` prints each `(surface, provider)` once.
- Relationship: none

### ANALYSIS-002: The user stop no longer matches across elevation in either direction, but the docs name only one

- Severity: warning
- Related task / requirement: 1.2; requirement "Hook tray start from the user's shell", scenarios "Exit suppresses hook start" and "Elevated hook"; design decision 2
- Locations: `src/BellTower.Protocol/TrayProcess.cs:103-122` (`SignInToken`); `src/BellTower.Protocol/HookTrayStart.cs:174-197`; `src/BellTower/Tray/TrayApplication.cs:232`; `src/BellTower/Tray/TrayController.cs:55`; `docs/hook-ingress.md:18`; `docs/compatibility.md:120`; `docs/installation.md:83`
- Observation:
  - The user-stop record is now the logon-session LUID and logon time of the calling process token.
  - Under UAC, an elevated token and its filtered linked token belong to different logon sessions. The removed `SelectSignInIdentity` existed to map an elevated caller to its linked identity.
  - The docs name only one direction: **Exit** from an elevated terminal may let a later hook start the tray.
  - The reverse case is the more common one. A tray started by a hook runs with the shell's non-elevated token, so its menu **Exit** records the limited session. A later hook from a Claude Code or Codex session in an elevated terminal computes the elevated session, finds no match, and starts the tray again within 30 seconds.
  - The spec scenario "Exit suppresses hook start" makes no exception for elevated hooks, and the "Elevated hook" scenario keeps elevated hooks in scope. Both clients are affected in the same way.
- Proposed improvement and benefit:
  - Simplest fix, in line with "Scope of robustness": in the three docs, widen the one-line limitation to say that a stop and a hook at different elevation levels do not match. If the orchestrator wants the spec to be exact, update the delta spec scenario too. The code does not change.
  - Alternative, a hypothesis that needs a probe: key the record on values the linked tokens share, so the limitation goes away without bringing back the linked-token code. One candidate is the terminal-services session id plus the logon time, if both linked sessions have the same logon time.
- Behavior-preservation risks: the doc-only fix changes no behavior. The alternative changes what counts as "a new sign-in" and needs a probe from an elevated and a non-elevated process on the target build.
- Evidence type: source observation, plus documented Windows UAC split-token behavior. Not reproduced live, because that needs an elevated session.
- Verification / measurement plan: for the doc fix, review only. For the alternative, a one-off probe that prints `SignInToken()` from an elevated and a non-elevated process in the same sign-in.
- Relationship: may overlap a QA correctness finding; the orchestrator can merge them.

### ANALYSIS-003: The attempt-record separator is a literal TAB inside the string literals

- Severity: suggestion
- Related task / requirement: 1.2
- Locations: `src/BellTower.Protocol/HookTrayStart.cs:234`
- Observation:
  - `RecordAttempt` writes `... + "<TAB>" + outcome + "<TAB>" + detail` with raw 0x09 bytes, confirmed with `od -c`. At `d358079` the code used `"\t"`, and `LastAttempt` splits on `'\t'`.
  - The character is invisible, and `dotnet format --verify-no-changes` passes with it.
  - If an editor or tool turns tabs into spaces, the format breaks silently. `LastAttempt` then returns null, which turns off the 30-second throttle and blanks doctor's latest attempt.
- Proposed improvement and benefit: use `"\t"`. This one-line change restores the baseline form and removes the hidden dependency.
- Behavior-preservation risks: none; the bytes written stay the same.
- Evidence type: source observation (byte dump)
- Verification / measurement plan: the existing policy test in `HookTrayStartTests`
- Relationship: none

### ANALYSIS-004: `HookTiming` leftovers after `Ingress.Bench` was removed

- Severity: suggestion
- Related task / requirement: 3.2; design decision 5
- Locations: `tools/Shared/HookTiming.cs:13,24` (`BaselineFirst`); `tools/BellTower.FieldAcceptance/Scenarios/PackagedHookBenchmarkScenario.cs:15,174`; `tests/BellTower.Tests/FieldAcceptance/LoadScenarioTests.cs:44-46`; `tools/BellTower.FieldAcceptance/BellTower.FieldAcceptance.csproj:5`
- Observation:
  - `HookTiming.BaselineFirst` was the bench's two-leg ordering. The harness uses `Rotate`, so `BaselineFirst` is now used only by three assertions in its own test.
  - Three comments still describe the code as shared with `tools/BellTower.Ingress.Bench`, which this change deletes.
  - `tools/Shared` now has a single consumer, which compiles it through a `Compile Include` link.
  - `TimingSample` and `SampleDuration` are two records with the same fields.
- Proposed improvement and benefit: delete `BaselineFirst` and its three assertions, and correct the three comments. Optionally, move `HookTiming.cs` into the harness project, remove the link and `tools/Shared`, and fold `SampleDuration` into `TimingSample`. That removes about 5 to 10 lines and the shared-source indirection.
- Behavior-preservation risks: the field names in `result.json` come from `SampleDuration`, so keep its property names if the two records are merged.
- Evidence type: source observation
- Verification / measurement plan: build; run the `FieldAcceptance` unit tests; check `--list`.
- Relationship: none

### ANALYSIS-005: Nothing creates the tasks that the harness's scheduled-task sweep removes any more

- Severity: suggestion
- Related task / requirement: 3.2; design decision 5
- Locations: `tools/BellTower.FieldAcceptance/Isolation/LeftoverSweep.cs:14-41,57-70`; `tools/BellTower.FieldAcceptance/Program.cs:115,240-253` (`RunSchtasks`); `tools/BellTower.FieldAcceptance/Harness/Tooling.cs:7-18` (`SystemTools.Schtasks`); `tools/BellTower.FieldAcceptance/Isolation/ProductionGuard.cs:108` (allow-list); the task cases in `tests/BellTower.Tests/FieldAcceptance/LeftoverSweepTests.cs`; `docs/distribution-validation.md:15-16`
- Observation:
  - The sweep deletes `\ZeusApps.BellTower\HookStart-*` tasks that a killed run left behind.
  - The harness candidate is built from this tree, and setup no longer registers a task, so no harness run can create one. `Instance` already lost its own task cleanup in this change.
  - What is left exists only for the removed feature: the task half of the sweep, the `schtasks` tool and its allow-list entry, the XML matcher and its tests.
  - The only remaining case is a task left by a killed harness run from before this change. That needs a one-time manual cleanup, which the doc already describes.
- Proposed improvement and benefit: keep `LeftoverSweep` as the process sweep only. Remove `IsHarnessTask`, the task loop, `RunSchtasks`, `SystemTools.Schtasks` and its guard entry, the task test cases and the task sentences in the doc. That is about 60 tool lines plus tests, and the harness no longer starts `schtasks.exe`.
- Behavior-preservation risks: a `HookStart-*` task left by an old interrupted run is no longer removed automatically.
- Evidence type: source observation
- Verification / measurement plan: build; run `LeftoverSweepTests` (process part); check `--list`.
- Relationship: extends design decision 5 ("`LeftoverSweep` stays"); the process part stays.

### ANALYSIS-006: Run-control code for the removed extra cleanup callers remains

- Severity: suggestion
- Related task / requirement: 3.2
- Locations: `tools/BellTower.FieldAcceptance/Program.cs:86` (exception text) and `:196-238` (`InstanceCleanup` and its `reported` set); `tools/BellTower.FieldAcceptance/Harness/Instance.cs:209-211` (doc comment "from the interrupt handlers"); `tools/BellTower.FieldAcceptance/Isolation/RunLock.cs:4` ("trays and tasks")
- Observation:
  - With the SIGHUP and `ProcessExit` handlers gone, `InstanceCleanup.Run` has one caller: the `finally` block on the main thread. The wrapper class and its `reported` de-duplication set existed for several callers.
  - The doc comment on `Instance.Dispose` still says it is called from interrupt handlers.
  - The `IOException` at `Program.cs:86` still says that runs "cannot share the preflight sweep or the production comparison". The same wording was already corrected in `scripts/field-acceptance.ps1`.
- Proposed improvement and benefit: inline the cleanup loop in the `finally` block, drop `reported`, and fix the three texts. That removes about 15 lines and keeps the messages accurate.
- Behavior-preservation risks: none, because there is a single caller.
- Evidence type: source observation
- Verification / measurement plan: build; run `RunControlTests`.
- Relationship: none

### ANALYSIS-007: Hook-start gates that ignore the provider are tested twice, once through real hook processes

- Severity: suggestion
- Related task / requirement: 4.1; project facts, "Tests"
- Locations in `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs`:
  - `:237-269`: process theories for a running tray and for the user stop.
  - `:407-439`: the injected-shell policy test, which already covers the user stop, a failed start, the throttle and a pending update.
  - `:479-512`: five process cases for the launcher record.
  - `:514-532`: a process theory for a pending update.
  - `:177-182`: the `Settle` helper.
- Observation:
  - `TryStart` takes no provider input. A `[Theory]` over `claude` and `codex` for the mutex, user-stop and update gates therefore runs identical code twice through a real hook process.
  - The injected-shell policy test already covers the user-stop and update gates.
  - The five launcher-record cases test `LauncherProblem` policy.
  - Each case starts a hook process and then waits a fixed 1.5 s `Settle` to prove that nothing started. Twelve `Settle` calls add about 18 s of fixed waiting to this class, which xUnit runs serially. The 18 s figure comes from the source constants and was not measured.
  - The project rules ask for policy tests without processes and one test per behavior.
- Proposed improvement and benefit:
  - Express the running-tray, user-stop, update (including the stale marker) and launcher-record gates as one table `[Theory]` over `TryStart` with the injected shell, and test the `LauncherProblem` cases directly.
  - Keep process tests for OS integration only: a clean start that consumes the queue, a failed start, the kill-on-close job, concurrency with the mutex, and the Exit command paths.
  - Expected result: about 10 fewer process starts and most of the fixed waits removed (hypothesis).
- Behavior-preservation risks: the process tests also check that the hook output stays `{}` under each gate. Keeping one process test, for example the user-stop case, preserves that check.
- Evidence type: source observation; the time saving is a performance hypothesis.
- Verification / measurement plan: run `dotnet test --filter FullyQualifiedName~HookTrayStartTests` once before and once after the change and compare the durations.
- Relationship: none

### ANALYSIS-008: Capability states are pinned twice in tests

- Severity: suggestion
- Related task / requirement: 2.1, 4.1
- Locations: `tests/BellTower.Tests/Diagnostics/CapabilityMatrixTests.cs:40-54` (`SurfaceStatesAreHonestPerProvider`) and `:67-85` (`EverySurfaceIsARowOfTheCompatibilityDocumentWithTheSameStates`)
- Observation: the document test already requires every row's state to equal the state its `docs/compatibility.md` cell leads with. The theory pins 12 of those states again, so one intended state change needs three edits: code, doc and theory.
- Proposed improvement and benefit: delete the theory and keep the document test as the only check of states. That removes about 15 lines.
- Behavior-preservation risks: a deliberate change made to both the code and the doc is no longer caught. That is intended, because the doc is the reviewed source.
- Evidence type: source observation
- Verification / measurement plan: run `CapabilityMatrixTests`.
- Relationship: none

### ANALYSIS-009: Doctor still restates matrix facts and versions outside the matrix

- Severity: suggestion
- Related task / requirement: 2.1; design decision 4 ("the evidence text (versions, fixtures, probes, limitations) lives only in `docs/compatibility.md`")
- Locations: `src/BellTower/Diagnostics/DiagnosticsReporter.cs:36,40,52,56,79,108-113`; `src/BellTower/Diagnostics/ConfirmationCoverageReporter.cs:49,79`; `src/BellTower/Diagnostics/CapabilityMatrix.cs:20-21`, with reasons at `:40,43` ("at 0.164.0")
- Observation: the paragraphs were shortened, not removed, and several static fields still restate matrix rows:
  - `codex.nameSynchronization` restates the per-mode native-name rows.
  - `codex.attachment` and `nativeSessions.codexPlainDefault.{supported,unfinished}` repeat the plain-default rows, so the 2026-11-13 decision appears in three places.
  - `desktop.attachmentHealth` repeats the placeholder row.
  - `desktop.checkout` and `desktop.selectionCoverage` repeat the checkout and work-evidence rows.
  - Versions are still literals in code: `ClaudeVersion` and `CodexVersion`, plus new inline `VerifiedVersionModes` strings that replaced named constants. A provider version bump therefore still means editing both the code and the doc.
- Proposed improvement and benefit: keep doctor's computed fields (observed status, settings, counts and records). Drop the static fields that repeat a matrix row, and either drop the version literals or keep them in one constant that every reporter uses. That covers about 10 static strings and completes the change's goal of not stating facts in two places.
- Behavior-preservation risks: doctor output is less self-contained, and readers have to look up the surface in the doc. `CapabilityMatrixTests.DoctorReportsTheRowsTheDeferredClaudeNativeWriteAndTheIdentityDocument` reads `claude.nameSynchronization`, which is computed from `NativeNamePolicy` and can stay.
- Evidence type: source observation
- Verification / measurement plan: build; run the diagnostics tests; run doctor once against disposable data.
- Relationship: same goal as ANALYSIS-001; can be fixed independently.

### ANALYSIS-010: The leftover-task removal has two seams and an unused parameter, and its test bypasses the production record clearing

- Severity: suggestion
- Related task / requirement: 1.1
- Locations: `src/BellTower/Setup/HookStartTaskSetup.cs:56-65`; `src/BellTower/Setup/IntegrationSetup.cs:8,144-150`; `tests/BellTower.Tests/Setup/LeftoverTaskRemovalTests.cs:15-21,48-60,62-96`; the Task Scheduler note in [full-run](../evidence/full-run.md)
- Observation:
  - No caller passes the `executable` parameter of `RemoveLeftover(root, executable)`.
  - Only `RemoveLeftover` calls `RemoveAction`.
  - `IntegrationSetup.RemoveTaskAction` replaces the whole `SetupAction`. `AFailedRemovalKeepsTheRecordAndAnyRetrySucceeds` supplies its own `OnSuccess` that deletes the record, so the production `ClearRecord` never runs. In effect the test checks the generic rule in `SetupPlan.Apply` that `OnSuccess` runs only after success.
  - The evidence says the Task Scheduler is never used, but that is not accurate. The real unregister script run by `OnlyAGenuineNotFoundCountsAsRemoved…` connects to `Schedule.Service` and tries `DeleteFolder('BellTowerTest-DEV060')` on the real scheduler. This is harmless inside its `try` block.
- Proposed improvement and benefit:
  - Keep one seam that replaces only the executable, for example `internal string? RemoveTaskExecutable`, passed through `RemoveLeftover`.
  - Fold `RemoveAction` into `RemoveLeftover`, so the test runs the production `OnSuccess`.
  - Correct the sentence in the evidence.
  - This is a few lines, and the test then uses the same path as production.
- Behavior-preservation risks: none for production.
- Evidence type: source observation
- Verification / measurement plan: run `LeftoverTaskRemovalTests`.
- Relationship: none

### ANALYSIS-011: `DeleteLegacyRecords` removes files that no version reads

- Severity: suggestion
- Related task / requirement: 1.2; design "Migration Plan"
- Locations: `src/BellTower.Protocol/HookTrayStart.cs:243-254`; `src/BellTower/Tray/TrayHost.cs:16`; `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs:465-477`; the sentence in `docs/hook-ingress.md:18`
- Observation:
  - This version never reads `attempt-*.lock` or `tray-job.txt`.
  - v0.1.11, the supported stable, prunes its own locks and deletes `tray-job.txt` when its tray takes the mutex (`v0.1.11:src/BellTower.Protocol/HookTrayStart.cs:34,299-305`). Switching back to v0.1.11 recreates both files.
  - The cleanup therefore changes nothing observable beyond leaving a few bytes of stray files in `hook-start/`.
- Proposed improvement and benefit: remove the method, its call, its test and the doc sentence, about 25 lines. Under "Scope of robustness", leftovers of an older record format that nothing reads need no code.
- Behavior-preservation risks: a few small stale files may stay in `hook-start/` after switching from v0.1.11.
- Evidence type: source observation
- Verification / measurement plan: build; run `HookTrayStartTests`.
- Relationship: contradicts a line in the design, so this is an orchestrator decision.

### ANALYSIS-012: `HookTrayStart` widened its public surface for a test seam

- Severity: suggestion
- Related task / requirement: 1.1, 1.2
- Locations: `src/BellTower.Protocol/HookTrayStart.cs:72` (`TryStart(..., shellStart)`), `:143` (`LauncherProblem`) and `:221` (`TryClaimAttempt`); `src/BellTower.Protocol/BellTower.Protocol.csproj:8` (`InternalsVisibleTo BellTower.Tests`)
- Observation:
  - The start seam used to be an `internal` overload. It is now a public optional parameter of the method the ingress calls.
  - `TryClaimAttempt` and `LauncherProblem` are public but are used only inside `HookTrayStart` and its tests, which can already see internals.
- Proposed improvement and benefit: make the `shellStart` seam internal again (an internal overload, or an internal method without the default), and make `TryClaimAttempt` and `LauncherProblem` private or internal. The public API gets smaller and behavior does not change.
- Behavior-preservation risks: none
- Evidence type: source observation
- Verification / measurement plan: build
- Relationship: none

### ANALYSIS-013: An open change still links the deleted `next-release-plan.md`

- Severity: suggestion
- Related task / requirement: 4.2
- Locations: `openspec/changes/verify-signed-releases-and-update-policy/design.md:7` and `openspec/changes/verify-signed-releases-and-update-policy/proposal.md:32`, which are outside the review-identity paths
- Observation: both files name `docs/handoffs/next-release-plan.md` as the ordered program handoff, and this change deletes that file.
- Proposed improvement and benefit: point both references at `docs/handoffs/post-0.1.11-handoff.md`, or remove them, so the link does not dangle when that change resumes.
- Behavior-preservation risks: none (docs only)
- Evidence type: source observation
- Verification / measurement plan: `grep -rn next-release-plan openspec docs`
- Relationship: none

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | not applicable |

## Assessment and limitations

- Scope covered: all of tasks 1.1 to 4.2 at the stated identity, for both clients.
  - Hook start, leftover-task removal and the capability matrix are shared code with provider theories.
  - No per-provider copy of a policy and no parity gap were introduced. Every finding applies to Claude Code and Codex alike.
- Goal: partly met.
  - The change removes the second start route, the job guard, the bucketed locks, the linked-token lookup, the snapshot, the bench and the extra run-control handlers. Measured C# lines: `src` -544, `tests` -831, `tools` -625.
  - Hook start is down to three live records.
  - Doctor texts are shorter, but the same facts are still stated in two places (ANALYSIS-001, ANALYSIS-009).
- Recommendations: ANALYSIS-001 and ANALYSIS-002 (the warnings) are worth fixing in this change, and ANALYSIS-002 can be fixed in the docs alone. ANALYSIS-003 is a one-line latent defect. The other findings are simplifications that can be deferred.
- Not performed: the build and the test suite (QA-1 owns functional checks); an elevated-token probe for ANALYSIS-002; timing measurement for ANALYSIS-007.
- Checks run: `dotnet format ... --verify-no-changes --include <38 changed .cs files>` passed. The line counts above were measured.
- Unexpected writes: none. My attempt to write this report to `reports/analysis-001.md` was refused by the client, so nothing was written.
- Decisions needed: ANALYSIS-002 (document both directions, or probe the alternative) and ANALYSIS-011 (keep or drop the design's legacy-record cleanup).
