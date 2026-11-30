> Saved by the orchestrator. Reviewer: AN-2 (code-analyzer), Claude Code 2.1.332, auto mode subagent, model `claude-opus-5-5`. The client refused the reviewer's native write with: "Subagents should return findings as text, not write report files". The report below is the reviewer's returned text, verbatim.

# Analysis report: simplify-d-hook-start-and-doctor / AN-2 (recheck)

## Review target

- Reviewer / role: AN-2 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 / auto mode, subagent / `claude-opus-5-5`
- Date: 2026-11-30T11:40Z
- Change root / assignment: `openspec/changes/simplify-d-hook-start-and-doctor` (worktree `simplify-d-hook-start-and-doctor`) / AN-2, recheck of ANALYSIS-001 to ANALYSIS-013 after DEV-2, plus regression of the fix round
- Task and requirement references: tasks 1.1, 1.2, 2.1, 3.2, 4.1, 4.2 ([tasks](../tasks.md)); requirement "Hook tray start from the user's shell" and scenario "Exit and hook at different elevation" ([delta spec](../specs/session-tracking/spec.md)); [design](../design.md) decisions 2, 4 and 5 and the Migration Plan
- Scope and relevant neighboring paths:
  - Product: `src/BellTower.Protocol/HookTrayStart.cs`, `src/BellTower/Diagnostics/{CapabilityRow,CapabilityMatrix,DiagnosticsReporter,ConfirmationCoverageReporter,CaptureHealthReporter,HookStartReporter}.cs`, `src/BellTower/Sessions/IdentityHistoryReader.cs`, `src/BellTower/Setup/{HookStartTaskSetup,IntegrationSetup,IngressProvision}.cs`, `src/BellTower/Tray/TrayHost.cs`.
  - Tools: `tools/BellTower.FieldAcceptance/{Program.cs,Harness/Instance.cs,Harness/Tooling.cs,Harness/RunAbort.cs,Isolation/LeftoverSweep.cs,Isolation/RunLock.cs,Isolation/ProductionGuard.cs,Isolation/ProductionLocations.cs,Evidence/RunReport.cs,Scenarios/HookTiming.cs,Scenarios/PackagedHookBenchmarkScenario.cs,BellTower.FieldAcceptance.csproj}`.
  - Tests: `HookTrayStartTests`, `CapabilityMatrixTests`, `IdentityHistoryTests`, `LeftoverTaskRemovalTests`, `LeftoverSweepTests`, `LoadScenarioTests`, `tests/BellTower.Tests.FakeLauncher/Program.cs`.
  - Docs: `docs/{development,hook-ingress,compatibility,installation,distribution-validation}.md`.
  - Neighbors: `vscode/*.js`, `scripts/*.ps1`, `tools/**` (readers of doctor output); `openspec/changes/verify-signed-releases-and-update-policy/{proposal,design}.md` (ANALYSIS-013, outside the identity paths).
- Baseline commit: `d358079`
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline d358079 -Paths src tests tools docs scripts ZeusApps.BellTower.slnx openspec/changes/simplify-d-hook-start-and-doctor/evidence`
  - HEAD `d3580790bb38`; 67 manifest entries, 5 of them untracked (`full-run.md`, `test-size.md`, `src/BellTower/Diagnostics/CapabilityRow.cs`, `tests/BellTower.Tests/Setup/LeftoverTaskRemovalTests.cs`, `tools/BellTower.FieldAcceptance/Scenarios/HookTiming.cs`).
  - Tracked diff SHA-256: `dcffd296e73cf743469db427206b3b10d1fa5e06bd4e49f138bb63e67ed55a78`.
  - Summary line: `Summary: head=d358079 baseline=d358079 files=67 diff=dcffd296e73c untracked=5/71ea16029551`.
- Before/after identity: after the analysis the same command printed `Summary: head=d358079 baseline=d358079 files=67 diff=dcffd296e73c untracked=5/71ea16029551`. They match, so nothing changed unexpectedly. Outside the identity paths, `git status` also shows the orchestrator's edits to this change's planning artifacts and to `verify-signed-releases-and-update-policy` (ANALYSIS-013); this review did not change them.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md), ANALYSIS-001 to ANALYSIS-013; ledger [findings](findings.md)

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| `CapabilityRow` layer (ANALYSIS-001) | `ls`, `grep CapabilityRow\|.Capabilities\|AllRows` in `src tests tools` | The record is in `src/BellTower/Diagnostics/CapabilityRow.cs` and `Core/CapabilityRow.cs` is gone. `IdentityHistoryReader.Capabilities` and `AllRows` no longer exist. `Desktop.History` is a one-line summary. The distinctness test runs over `CapabilityMatrix.Rows` | Verified |
| Dropped doctor fields | `grep` in `vscode/`, `scripts/`, `tools/` for `nameSynchronization`, `attachment`, `attachmentHealth`, `selectionCoverage`, `checkout`, `codexPlainDefault`, `verifiedVersionModes`, `capabilities`, `desktop.history`, `latestRoute`, `fallbackTask`, `trayRefused`; read `TowerReader.Doctor` | The harness reads only `trayRunning` from doctor. `attachmentHealth` in `scripts/package.ps1` is the release contract flag, and in `TowerReader` it comes from `list`. `vscode/` does not read doctor. The docs no longer name a dropped field | No reader is affected |
| `HookTiming` move (ANALYSIS-004) | Compared the new file with `d358079:tools/Shared/HookTiming.cs`; read the csproj, the solution and the benchmark scenario | `SampleDuration` is folded into `TimingSample` with the same property names (`Sample`, `Milliseconds`, `Success`), so the `result.json` names stay the same. `BaselineFirst` and its assertions are gone. The `Compile Include` link and `tools/Shared` are gone. The benchmark comments no longer mention Ingress.Bench | Verified. `docs/development.md` still names the old path (ANALYSIS-021) |
| `LeftoverSweep` (ANALYSIS-005) | Read the sweep, `Tooling.cs`, `ProductionGuard`, `Program.cs` and `LeftoverSweepTests`; ran `grep` for `schtasks\|IsHarnessTask\|RunSchtasks` | Only the process sweep remains (`Run`, `KillProcessesUnder`, `IsHarnessImage`). `SystemTools` has no `Schtasks`. The guard comment and the doc are updated, and one process test remains | Verified. A control byte in the new doc comment (ANALYSIS-022) |
| Run control (ANALYSIS-006) | Read the `Program.cs` diff, `Instance.Dispose`, `RunLock` and `RunAbort` | `InstanceCleanup` and `reported` are inlined into the `finally` block, and the SIGHUP and `ProcessExit` handlers and the snapshot are gone. The `IOException` text, the `Instance.Dispose` comment and `RunLock` no longer mention the production comparison or tasks. The isolation check id changed to `isolation-held`, and nothing reads the old id | Verified |
| `TryStart` seam (ANALYSIS-012) | `grep TryStart\|TryClaimAttempt\|LauncherProblem` | `public TryStart(root)` delegates to `internal TryStart(root, at, shellStart)`. `LauncherProblem` is internal and `TryClaimAttempt` is private. The only product caller is `BellTower.Ingress/Program.cs:65` | Verified |
| Attempt-record separator (ANALYSIS-003) | `od -An -tx1` on `HookTrayStart.cs:236`; `git diff` piped to `cat -A`; a control-byte scan of every changed or new file (`grep $'[\x01-\x08\x0b\x0c\x0e-\x1f]'` and `grep $'\t'`) | Bytes `22 09 22` (quote, TAB, quote) appear twice, and `git diff` shows `"^I"`. The scan also found a 0x0C byte in `LeftoverSweep.cs:15`. No other changed file has a control byte | Still failing (ANALYSIS-003); new ANALYSIS-022 |
| Single `RemoveTaskExecutable` seam (ANALYSIS-010) | Read `HookStartTaskSetup`, the `IntegrationSetup` diff and `LeftoverTaskRemovalTests`; compared the task-path formula with `d358079` and `v0.1.11` | `RemoveAction` and `RemoveTaskAction` are gone. `RemoveLeftover(root, executable)` builds the production action, including `OnSuccess = ClearRecord`, and the failure/retry test now runs that action through a `.cmd` stand-in. The task-path formula matches v0.1.11. The evidence sentence about the scheduler is corrected | Verified. Residual: the test class comment still says no test touches the real Task Scheduler (see Re-verification) |
| Legacy-record cleanup (ANALYSIS-011) | `grep DeleteLegacy\|attempt-\*\|tray-job` in `src tests tools docs` | The method, its call in `TrayHost`, its test and the doc sentence are gone. The design Migration Plan and task 1.2 match | Verified |
| Elevation limitation (ANALYSIS-002) | Read `docs/hook-ingress.md:13`, `docs/compatibility.md:120`, `docs/installation.md:83`, the delta spec and design decision 2 | All three docs say "different elevation levels ... in either direction" and give the common case. The spec has the new scenario "Exit and hook at different elevation", and the requirement says it matches the hook's own logon session | Verified |
| Doctor restatements (ANALYSIS-009) | Read the full `DiagnosticsReporter`, `ConfirmationCoverageReporter` and `CaptureHealthReporter`; `grep` for version literals in `src` | `codex.nameSynchronization`, `codex.attachment`, `codexPlainDefault.{supported,unfinished}`, `desktop.{attachmentHealth,checkout,selectionCoverage}` and `VerifiedVersionModes` are gone. Versions live in `CapabilityMatrix.ClaudeVersion` and `CodexVersion`. One display literal remains: `CaptureHealthReporter.cs:66` "Codex 0.164.0". The `0.164.0` in `TranscriptTimeoutReader` is functional matching and stays | Verified, with one residual literal |
| Test duplication (ANALYSIS-007, -008) | Outlined `HookTrayStartTests` (553 lines) and `CapabilityMatrixTests` | The gates are one `[Theory]` over `TryStart` with the injected shell, including the stale update marker. `LauncherProblem` is tested directly. Process tests remain for start, failed start, kill-on-close job, user stop with the hook output, rejected capture, benign event, concurrency and doctor. Two `Settle` calls plus one 1.5 s delay remain, down from twelve. The state-pinning theory is deleted, and the document test is the only state check | Verified |
| FakeLauncher and mutex (QA-001 context) | Read the `FakeLauncher/Program.cs` diff and `ConcurrentHooksOfBothProvidersLeaveOneTrayRunning` | A stand-in that did not create the mutex writes its record and returns 0, as the real `TrayHost` does. The `schtasks` stand-in mode is removed. Hypothesis, not measured: a loser that has written its record but not yet exited when the 1.5 s delay ends would count as alive. The window is the process-exit time after `File.Move`. QA-2 owns this correctness recheck | Behaves as assigned; flake window left to QA-2 |
| Leftovers of removed items | `grep` in `src tests tools docs scripts vscode .agents` for `tools/Shared`, `Ingress.Bench`, `SampleDuration`, `BaselineFirst`, `schtasks`, `RunSchtasks`, `DeleteLegacyRecords`, `tray-job`, `next-release-plan`, `production-unchanged`, `production comparison` | Only `docs/development.md:61` still names `tools/Shared/HookTiming.cs`. The handoff lines that list what was deleted are history | ANALYSIS-021 |
| Planning artifacts | Read the updated `design.md`, `spec.md` and `tasks.md` against the fix | Decisions 2 and 5, the Migration Plan and task 1.2 record the user decisions. Design "Precondition", design decision 4 (second bullet) and task 2.1 still say `IdentityHistoryReader.Capabilities` is cut to short facts, but it is now deleted (ANALYSIS-001) | Wording drift; the orchestrator owns these artifacts (see Assessment) |
| Parity (Claude Code / Codex) | Inspection | The fix round changed only shared code: the hook start, setup leftover removal, the matrix, doctor and the harness. Provider theories remain for start, failed start, leftover-task removal and the job. The user-stop process test runs a Claude hook and then a Codex hook. The elevation limitation is documented for both clients | No parity gap introduced |
| Formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <45 changed or new .cs files>` | exit 0 | Passed. The formatter does not flag ANALYSIS-003 or ANALYSIS-022 |
| Build / test | not run | QA-2 owns functional checks. DEV-2 reported 1835/1835 | Not performed by this role |
| Performance | none | No new performance claims. The ANALYSIS-007 saving was not measured | Not performed |

## Findings

### ANALYSIS-021: `docs/development.md` names the deleted `tools/Shared/HookTiming.cs`

- Severity: suggestion
- Related task / requirement: 3.2, 4.2; regression of the ANALYSIS-004 fix
- Locations: `docs/development.md:61`
- Observation:
  - The sentence reads "the hook timing sampling and statistics live in one shared source, `tools/Shared/HookTiming.cs`, compiled into the harness".
  - This change edited the sentence (it dropped "both … and `tools/BellTower.Ingress.Bench`"). The fix round then moved the file to `tools/BellTower.FieldAcceptance/Scenarios/HookTiming.cs` and removed the `Compile Include` link and `tools/Shared`.
  - The architecture reference now names a path that does not exist and a link step that is gone.
- Proposed improvement and benefit: change the clause to "the hook timing sampling and statistics live in `Scenarios/HookTiming.cs`", or drop it. One clause; the doc then matches the tree.
- Behavior-preservation risks: none (docs only).
- Evidence type: source observation
- Verification / measurement plan: `grep -rn "tools/Shared" docs` returns nothing.
- Relationship: follows from ANALYSIS-004.

### ANALYSIS-022: A form-feed control byte in the new `LeftoverSweep.Run` doc comment

- Severity: suggestion
- Related task / requirement: 3.2; regression of the ANALYSIS-005 fix
- Locations: `tools/BellTower.FieldAcceptance/Isolation/LeftoverSweep.cs:15`
- Observation:
  - The comment reads `<c>artifacts` + 0x0C + `ield-acceptance</c>` (confirmed with `od -c`).
  - The baseline wrote `artifacts\field-acceptance`. The `\f` was turned into a form-feed byte when the comment was rewritten.
  - This is most likely the same cause as the literal TABs that remain in ANALYSIS-003: an editing step turned `\t` and `\f` escapes into control bytes.
  - It has no effect on behavior, but the path in the comment is wrong and the byte is invisible in most editors.
- Proposed improvement and benefit: write `artifacts\field-acceptance` again. One character.
- Behavior-preservation risks: none.
- Evidence type: source observation (byte dump)
- Verification / measurement plan: after the fix, a control-byte scan of the changed files (`grep -n $'[\x01-\x08\x0b\x0c\x0e-\x1f]'` and `grep -n $'\t'` on the `.cs` files) returns nothing.
- Relationship: same likely cause as ANALYSIS-003.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `diff=dcffd296e73c` | `CapabilityRow` is in `Diagnostics`, `Core/CapabilityRow.cs` is deleted, and `IdentityHistoryReader.Capabilities` and `AllRows` are removed. Doctor's `desktop.history` has no nested rows. `CapabilityMatrixTests` checks distinctness over `Rows`, and `IdentityHistoryTests` no longer pins capability prose. No reader in `vscode/`, `scripts/` or `tools/`. Residual for the orchestrator: design "Precondition", decision 4 and task 2.1 still say the member is cut rather than deleted | verified |
| ANALYSIS-002 | `diff=dcffd296e73c` plus the planning artifacts | The three docs state both directions with the common case. The delta spec has the scenario and the reworded requirement, and design decision 2 and Risks match. No code change, as the user decided | verified |
| ANALYSIS-003 | `diff=dcffd296e73c` | `HookTrayStart.cs:236`: hex `22 09 22` twice, and `git diff` shows `"^I"`. The separator is still a raw TAB byte, not the `"\t"` escape. The written bytes are correct, so the policy tests pass, but the hidden dependency the finding described remains. ANALYSIS-022 is likely the same cause | still failing |
| ANALYSIS-004 | `diff=dcffd296e73c` | `BaselineFirst` and its assertions are removed. `HookTiming.cs` moved into the harness, and the link and `tools/Shared` are gone. `SampleDuration` is folded into `TimingSample` with the same property names, so the `result.json` names stay the same. The Ingress.Bench comments are fixed | verified; doc regression in ANALYSIS-021 |
| ANALYSIS-005 | `diff=dcffd296e73c` | The task sweep, `RunSchtasks`, `SystemTools.Schtasks`, the guard mention, the task tests and the doc sentences are gone. The process sweep remains with one test. Design decision 5 records it | verified; comment regression in ANALYSIS-022 |
| ANALYSIS-006 | `diff=dcffd296e73c` | `InstanceCleanup` and `reported` are inlined into the single `finally` block. The `IOException` text, the `Instance.Dispose` comment and `RunLock`/`RunAbort` no longer mention the comparison, tasks or interrupt handlers | verified |
| ANALYSIS-007 | `diff=dcffd296e73c` | The gates are one theory over `TryStart` with the injected shell, the launcher cases test `LauncherProblem` directly, and twelve `Settle` waits are down to two plus one concurrency delay. Process tests are kept for OS integration and the `{}` output under a user stop | verified (time saving not measured) |
| ANALYSIS-008 | `diff=dcffd296e73c` | `SurfaceStatesAreHonestPerProvider` is deleted, and the compatibility-document test is the only check of states | verified |
| ANALYSIS-009 | `diff=dcffd296e73c` | The named static restatements and `VerifiedVersionModes` are removed, and versions live in `CapabilityMatrix.ClaudeVersion` and `CodexVersion`. Residual: `CaptureHealthReporter.cs:66` still prints the literal "Codex 0.164.0" instead of `CapabilityMatrix.CodexVersion` | verified, one residual literal (orchestrator may accept it) |
| ANALYSIS-010 | `diff=dcffd296e73c` | One `internal string? RemoveTaskExecutable` seam passes through `RemoveLeftover`. `RemoveAction` is folded in, and the failure/retry test runs the production `OnSuccess` (`ClearRecord`) through a `.cmd` stand-in. The unused-parameter issue is gone, and the evidence sentence is corrected. Residual: the class comment at `LeftoverTaskRemovalTests.cs:8-9` still says "No test touches the real Task Scheduler", which the corrected evidence contradicts for the script's `Schedule.Service` folder step | verified, comment residual |
| ANALYSIS-011 | `diff=dcffd296e73c` | `DeleteLegacyRecords`, its `TrayHost` call, its test and the doc sentence are removed. The design Migration Plan and task 1.2 match | verified |
| ANALYSIS-012 | `diff=dcffd296e73c` | A public `TryStart(root)` and an internal 3-argument overload. `LauncherProblem` is internal and `TryClaimAttempt` is private | verified |
| ANALYSIS-013 | `openspec/changes/verify-signed-releases-and-update-policy/{proposal,design}.md` (outside the identity paths) | Both now name `docs/handoffs/post-0.1.11-handoff.md`. `grep next-release-plan` finds only lines that describe the deletion | verified |

## Assessment and limitations

- Scope: all of ANALYSIS-001 to ANALYSIS-013 at `diff=dcffd296e73c`, plus a regression pass over the fix round's changed files, for Claude Code and Codex alike. Every change is in shared code, and no per-provider copy of a policy or parity gap was introduced.
- Outcome: 11 of 13 verified (ANALYSIS-009 and ANALYSIS-010 each with a small residual); ANALYSIS-003 still failing; two new regressions, ANALYSIS-021 and ANALYSIS-022, both one-line suggestions.
- ANALYSIS-003 and ANALYSIS-022 are most likely one tooling cause: the developer's write path turned `\t` and `\f` escapes into raw control bytes, and `dotnet format` does not flag either. The developer should check the written bytes, not only the source as typed.
- Residuals for orchestrator triage, not new findings:
  - `CaptureHealthReporter.cs:66` version literal (ANALYSIS-009).
  - The `LeftoverTaskRemovalTests` class comment (ANALYSIS-010).
  - The design "Precondition", decision 4 and task 2.1 still describe `IdentityHistoryReader.Capabilities` as cut rather than deleted (ANALYSIS-001).
- Not performed: build and test suite (QA-2 owns them); timing of `HookTrayStartTests`; any live or elevated check. The possible flake window in `ConcurrentHooksOfBothProvidersLeaveOneTrayRunning` (a losing stand-in counted between its record write and its exit) is a hypothesis that I left to QA-2's QA-001 recheck.
- Checks run: `dotnet format ... --verify-no-changes --include <45 .cs files>` passed; byte dumps and a control-byte scan of the changed files.
- Unexpected writes: none. My attempt to write this report to `reports/analysis-002.md` was refused by the client, so nothing was written.
