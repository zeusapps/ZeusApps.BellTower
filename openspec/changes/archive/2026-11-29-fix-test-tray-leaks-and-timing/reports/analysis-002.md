> Saved by the orchestrator from the reviewer's returned text. Reviewer: code-analyzer subagent (assignment AN-2), Claude Code 2.1.332, subagent mode under auto mode, model claude-opus-5-5. The client refused the reviewer's own write with: "Subagents should return findings as text". Known restriction: see docs/agent-workflow.md#known-client-restrictions.

# Analysis report: fix-test-tray-leaks-and-timing / round 2 (recheck)

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 (`claude --version`) / subagent run under auto mode / claude-opus-5-5
- Date: 2026-11-29T20:12:25Z
- Change root / assignment: `openspec/changes/fix-test-tray-leaks-and-timing` / recheck of ANALYSIS-007 and ANALYSIS-009 (light review)
- Task and requirement references: tasks 1.1 and 4.2 ([tasks.md](../tasks.md)); evidence [full-run.md](../evidence/full-run.md)
- Scope and relevant neighboring paths: `tests/BellTower.Tests/Cli/CliTests.cs`, `docs/follow-ups.md`. Neighbors read: `tests/BellTower.Tests/Testing/TestWorkspace.cs`, `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs:774`, `tests/BellTower.Tests/IO/LiveSessionColorAllocationTests.cs:270`, `tests/BellTower.Tests/Tray/StripRenderingTests.cs:87`
- Baseline commit: `7de0e11`
- Implementation identity (before): `Tracked diff SHA-256: 44b6766dd91c8b288370174b520dc4752de600b2133a51bdd69bd71a3cf39a9b`, no untracked files in scope; `Summary: head=7de0e11 baseline=7de0e11 files=2 diff=44b6766dd91c untracked=0/e3b0c44298fc`, matching the assignment
- Before/after identity: after the analysis the same command printed `Summary: head=7de0e11 baseline=7de0e11 files=2 diff=44b6766dd91c untracked=0/e3b0c44298fc`. Identical; no mutation of the target.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md), ANALYSIS-007 and ANALYSIS-009

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-007 fix correctness | `git diff 7de0e11 -- tests/BellTower.Tests/Cli/CliTests.cs`; inspection of the test against `TestWorkspace.Dispose` | The `finally` block now calls `stopped.Dispose()` when `Directory.Exists(stopped.Paths.Root)`. `Paths.Root` is `<Root>/data`, which the constructor creates and only `Dispose` deletes, so the guard is true exactly when `Dispose` has not run to completion. On the success path the directory is gone and the second `Dispose` is skipped. On an early failure (`Run(start)`, `WaitForTray`, `CopyImage` or `Process.Start`) the sweep runs and kills the detached tray. The cleanup runs before the survivor is killed, and the survivor's `-sibling` data directory never matches the sweep, so the order is harmless. | Correct, 4 lines, as proposed. Checking `stopped.Root` would have been equivalent. |
| ANALYSIS-007 residual edge | Inspection | If the success-path `Dispose` gets past the sweep but `Directory.Delete` fails halfway, the guard retries `Dispose`, and a second throw would replace the original exception. The tray is already killed at that point, so nothing leaks. | Rare path with no harm. No finding. |
| ANALYSIS-009 fix correctness | `git diff 7de0e11 -- docs/follow-ups.md`; `Select-String` on the cited locations; [full-run.md](../evidence/full-run.md) row 3 | The new line names both budgets with their current values and lines (`HookTrayStartTests.cs:774` 1500 ms, `LiveSessionColorAllocationTests.cs:270` 2 s), and names the `StripRenderingTests.IncreasingTheInheritedFontRefitsTheChipAndItsStrip` test (exists at `StripRenderingTests.cs:87`). The evidence says it "passed in 3 isolated runs of its class and in run 4". The line says "passed alone", which matches. The line sits under "0.1.11 release follow-ups" next to other cross-change items and cites its source change. | Correct, as proposed. |
| Duplication / simplification | Inspection of both hunks | The test change adds no second cleanup mechanism, because it reuses `Dispose`. The follow-up line is the only tracker of these items now that the general entry is removed. | No finding |
| Regression | `git diff 7de0e11 --stat` | Only the two scoped files change in product or test scope (plus the orchestrator's `reports/findings.md`, outside this target) | No regression observed |
| Claude Code / Codex parity | Inspection | The sweep test and the follow-up line are provider-agnostic | Not applicable |
| Build / tests / format | Not run | The assignment forbids builds and test runs while QA runs `CliTests` concurrently | Not performed |

## Findings

**No findings.**

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-007 | `head=7de0e11 diff=44b6766dd91c` | Source inspection: the guarded `stopped.Dispose()` in `finally` (`tests/BellTower.Tests/Cli/CliTests.cs:226-229`) covers every failure before the success-path `Dispose` and is skipped after it. Not executed (QA owns the run). | verified (inspection) |
| ANALYSIS-009 | `head=7de0e11 diff=44b6766dd91c` | `docs/follow-ups.md:63` names both remaining wall-clock budgets and the `StripRenderingTests` flake, and the cited lines, values and test name match the source and the evidence | verified |

## Assessment and limitations

Both corrections are implemented as proposed in [analysis-001.md](analysis-001.md). They are minimal and add no duplication. Under the recheck rule I raised no new suggestions, so reserved IDs ANALYSIS-021 to ANALYSIS-030 are unused. The ANALYSIS-007 check is by inspection only: I did not run the test's failure path, and QA runs the test. Not performed: build, tests and format verification, all excluded by the assignment. My client refused the write of this report, so the orchestrator saves this text. The target identity did not change. The orchestrator owns closure and ledger status.
