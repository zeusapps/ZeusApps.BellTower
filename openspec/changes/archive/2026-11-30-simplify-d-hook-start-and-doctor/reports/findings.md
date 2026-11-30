# Findings: simplify-d-hook-start-and-doctor

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.332
- Session identity: Claude Code session in main checkout, working in worktree `ZeusApps.BellTower-worktrees/simplify-d-hook-start-and-doctor`
- Since (UTC): 2026-11-30T09:00:00Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code 2.1.332 / role default | none: role default | 1.1, 1.2, 2.1, 3.1, 3.2, 4.1, 4.2, 5.1; baseline `d358079` | `evidence/test-size.md`, `evidence/full-run.md` | n/a | returned: done; `diff=bddd611126bc` files=59 untracked=4/a1a0bff1f9fe (paths incl. `scripts`); 1861/1861, VS Code 39/39, validate strict passed; one out-of-path one-line message edit in `scripts/field-acceptance.ps1` accepted into scope (it named the removed production comparison); `FreshIdLoss` already gone at baseline; `CodexSharedAccessTests` load-sensitive flake once (untouched code) |
| QA-1 | qa | Claude Code 2.1.332 / role default | none: role default | all tasks except 5.3; `diff=bddd611126bc` files=59 | `reports/qa-001.md` | QA-001..QA-020 (003-020 unused) | returned: QA-001 warning, QA-002 suggestion; identity unchanged; suite flaky (QA-001; `SwitchProcessTests` load flake in untouched code) |
| AN-1 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | all tasks except 5.3; `diff=bddd611126bc` files=59 | `reports/analysis-001.md` (saved by orchestrator; client refused the write) | ANALYSIS-001..ANALYSIS-020 (014-020 unused) | returned: 2 warnings, 11 suggestions; identity unchanged |
| DEV-2 | developer | Claude Code 2.1.332 / role default | none: role default | QA-001, QA-002, ANALYSIS-001..012 (013 done by orchestrator); baseline `d358079` + DEV-1 tree `diff=bddd611126bc` | `evidence/full-run.md` (update) | n/a | returned: all applied; `diff=dcffd296e73c` files=67 untracked=5/71ea16029551; 1835/1835; HookTrayStartTests 3x 38/38; `CodexPermissionTests` load flake once (untouched code) |
| QA-2 | qa | Claude Code 2.1.332 / role default | none: role default | recheck QA-001, QA-002, ANALYSIS-002, -003, -007, -010, -011, -013 + regression; `diff=dcffd296e73c` | `reports/qa-002.md` | QA-021..QA-030 (unused) | returned: all rechecked verified except ANALYSIS-003 still failing; 1835/1835, HookTrayStartTests 3x 38/38; no new findings; identity unchanged |
| AN-2 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | recheck ANALYSIS-001..013 + regression of the fix round; `diff=dcffd296e73c` | `reports/analysis-002.md` (saved by orchestrator; client refused the write) | ANALYSIS-021..ANALYSIS-030 (023-030 unused) | returned: 11 of 13 verified (009, 010 with residuals), ANALYSIS-003 still failing, new ANALYSIS-021, -022; identity unchanged |
| DEV-3 | developer | Claude Code 2.1.332 / role default | none: role default | ANALYSIS-003, -021, -022, ANALYSIS-009 and -010 residuals; third round authorized by the user after two cycles; `diff=dcffd296e73c` | `evidence/full-run.md` (note) | n/a | returned: all five applied; `diff=e5896f9ea82f` untracked=5/1945fbc9daeb; control-byte scan clean; `CodexSharedRuntimeServiceTests` stall test flake once (untouched code) |
| QA-3 | qa | Claude Code 2.1.332 / role default | none: role default | light recheck of DEV-3 items + regression; `diff=e5896f9ea82f` | `reports/qa-003.md` | QA-031..QA-040 (032-040 unused) | returned: all five marked verified (ANALYSIS-021 checked only `docs/development.md`); new QA-031 warning; identity unchanged |
| AN-3 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | light recheck of DEV-3 items; `diff=e5896f9ea82f` | `reports/analysis-003.md` (saved by orchestrator; client refused the write) | ANALYSIS-031..ANALYSIS-040 (unused) | returned: 4 of 5 verified, ANALYSIS-021 still failing at `docs/distribution-validation.md:21` (orchestrator confirmed by grep); identity unchanged |
| DEV-4 | developer | Claude Code 2.1.332 / role default | none: role default | ANALYSIS-021, QA-031; authorized by the user; `diff=e5896f9ea82f` | `evidence/full-run.md` (note) | n/a | returned: both applied; `diff=d37c27308814` untracked=5/0d4c71bfb86f; HookTrayStartTests 3x 38/38; 1835/1835 |
| QA-4 | qa | Claude Code 2.1.332 / role default | none: role default | recheck QA-031, ANALYSIS-021 + regression; `diff=d37c27308814` | `reports/qa-004.md` | QA-041..QA-050 (042-050 unused) | returned: both verified; HookTrayStartTests 5x 38/38; full suite 1835/1835 on run 2 (run 1: `CodexSharedRuntimeServiceTests` load flake in untouched code, passed 3/3 alone); new QA-041 suggestion; identity unchanged |
| AN-4 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | recheck ANALYSIS-021, QA-031 structure; `diff=d37c27308814` | `reports/analysis-004.md` (saved by orchestrator; client refused the write) | ANALYSIS-041..ANALYSIS-050 (042-050 unused) | returned: both verified; new ANALYSIS-041 suggestion; identity unchanged |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 1.2, 5.1 | warning | yes: breaks a passing suite (acceptance 5.1) | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| QA-002 | [qa-001](qa-001.md) | 3.2 | suggestion | no: fixed at user request | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 2.1 | warning | yes: duplicate facts against design decision 4, `Core` layering | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 1.2, spec | warning | yes: spec scenario gap; user chose docs + spec | verified | DEV-2 (docs); spec/design by orchestrator | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 1.2 | suggestion | no: fixed at user request | verified | DEV-3 | [qa-003](qa-003.md), [analysis-003](analysis-003.md) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no: fixed at user request; overlaps QA-002 | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no: fixed at user request | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no: fixed at user request | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-007 | [analysis-001](analysis-001.md) | 4.1 | suggestion | no: fixed at user request | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-008 | [analysis-001](analysis-001.md) | 2.1, 4.1 | suggestion | no: fixed at user request | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-009 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no: fixed at user request | verified | DEV-3 | [qa-003](qa-003.md), [analysis-003](analysis-003.md) |
| ANALYSIS-010 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no: fixed at user request | verified | DEV-3 | [qa-003](qa-003.md), [analysis-003](analysis-003.md) |
| ANALYSIS-011 | [analysis-001](analysis-001.md) | 1.2, design | suggestion | no: user chose to drop the cleanup | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-012 | [analysis-001](analysis-001.md) | 1.1, 1.2 | suggestion | no: fixed at user request | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-021 | [analysis-002](analysis-002.md) | 3.2, 4.2 | suggestion | no: fixed at user request | verified | DEV-4 | [qa-004](qa-004.md), [analysis-004](analysis-004.md) |
| ANALYSIS-022 | [analysis-002](analysis-002.md) | 3.2 | suggestion | no: fixed at user request | verified | DEV-3 | [qa-003](qa-003.md), [analysis-003](analysis-003.md) |
| QA-031 | [qa-003](qa-003.md) | 4.1, 5.1 | warning | yes: flaky test breaks acceptance 5.1; fixed delay against the test rules | verified | DEV-4 | [qa-004](qa-004.md), [analysis-004](analysis-004.md) |
| ANALYSIS-041 | [analysis-004](analysis-004.md) | 5.1 | suggestion | no: committed content unaffected (Git stores LF) | dismissed | orchestrator | working copy re-checked out as CRLF after the commit |
| QA-041 | [qa-004](qa-004.md) | 5.1 | suggestion | no; overlaps ANALYSIS-041 | verified | orchestrator | `evidence/full-run.md` normalized to CRLF (49/49) |
| ANALYSIS-013 | [analysis-001](analysis-001.md) | 4.2 | suggestion | no: fixed at user request | verified | orchestrator (planning artifacts of another change) | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |

## Finding details and history

### QA-001

- 2026-11-30: reported by QA-1. `ConcurrentHooksOfBothProvidersLeaveOneTrayRunning` flakes: with the unlocked `last-attempt.txt` both racing hooks may start a stand-in (as designed), but the fake stand-in keeps running after losing the tray mutex, so the single-alive assertion counts both. Test-side fix. Gated: breaks acceptance 5.1.

- 2026-11-30: assigned to DEV-2 (test-side fix).

### QA-002

- 2026-11-30: reported by QA-1. Three comments still cite the deleted `tools/BellTower.Ingress.Bench`. First deferred under the suggestion gate; then the user asked to fix the stale references in this round. Assigned to DEV-2 together with ANALYSIS-004.

### ANALYSIS-001 to ANALYSIS-013

- 2026-11-30: reported by AN-1 ([analysis-001](analysis-001.md), saved by the orchestrator after the client refused the analyzer's write). ANALYSIS-001 is gated (duplicate facts against design decision 4; `Core` layering in `docs/development.md`). The user chose to fix every suggestion in this round as well.
- 2026-11-30, user decisions: ANALYSIS-002 document both elevation directions and add the exception to the spec, no code (orchestrator updated the delta spec and design decision 2; DEV-2 updates the docs). ANALYSIS-011 drop the legacy-record cleanup (orchestrator updated the design Migration Plan and task 1.2). ANALYSIS-005 remove the task sweep (orchestrator updated design decision 5).
- 2026-11-30: ANALYSIS-013 fixed by the orchestrator: `verify-signed-releases-and-update-policy` proposal and design now name `docs/handoffs/post-0.1.11-handoff.md`.

### Recheck round (2026-11-30)

- QA-2 and AN-2 verified QA-001, QA-002, ANALYSIS-001, -002, -004 to -008 and -011 to -013. ANALYSIS-003 still failing (raw TAB bytes remain); ANALYSIS-009 and -010 verified with small residuals; new ANALYSIS-021 (stale `tools/Shared` path in `docs/development.md`) and ANALYSIS-022 (form-feed byte in a comment). The orchestrator corrected the ANALYSIS-001 wording residual in design decision 4 and task 2.1.
- 2026-11-30: two fix-and-recheck cycles reached; escalated to the user, who authorized one last small round (DEV-3) with a byte-level check.

### Final recheck round (2026-11-30)

- QA-3 and AN-3 verified ANALYSIS-003, -022 and the ANALYSIS-009 and -010 residuals. AN-3 found ANALYSIS-021 still failing at a second location, `docs/distribution-validation.md:21`; QA-3 had checked only `docs/development.md`. The orchestrator confirmed the stale line by grep.
- QA-031 (warning) reported by QA-3: `ConcurrentHooksOfBothProvidersLeaveOneTrayRunning` saw 10 of 12 captures after a fixed 1.5 s delay in 1 of 4 full runs. The single-tray assertion held. This is a test timing race, not a product defect.
- 2026-11-30: the user chose to fix both before the commit (DEV-4): one doc clause, and a bounded poll in place of the fixed delay.

### Closing recheck (2026-11-30)

- QA-4 and AN-4 verified ANALYSIS-021 and QA-031. QA-031 was verified by source inspection; no mutation run with two live trays was performed. Residual (both reviewers): the poll stops on the first sample with one live fake and 12 captures. A second tray that had not yet written its record would be missed, but only if the tray mutex were already broken. The old fixed delay had the same blind spot.
- ANALYSIS-041 / QA-041: DEV-4 wrote LF line endings. The orchestrator normalized `evidence/full-run.md` to CRLF and re-checks out the two tracked files after the commit. Git stores LF either way. Correction: DEV-4's note in `evidence/full-run.md` and the orchestrator's interim remark say the baseline test file had the same endings. That is wrong; only the index blob is LF, and the baseline working copy was CRLF.

## Completion assessment

- 2026-11-30: tasks 1.1 to 5.2 are complete on target `diff=d37c27308814` (untracked=5, `evidence/full-run.md` since normalized to CRLF).
  - Current QA ([qa-004](qa-004.md)) and analysis ([analysis-004](analysis-004.md)) reports cover the last fix round. Earlier rounds cover the unchanged parts: [qa-002](qa-002.md), [analysis-002](analysis-002.md), [qa-003](qa-003.md) and [analysis-003](analysis-003.md).
  - Every finding is triaged. No blocking finding is open.
  - Release build 0 warnings. Full suite 1835/1835. Load-sensitive tests in untouched code (`CodexSharedAccessTests`, `SwitchProcessTests`, `CodexPermissionTests`, `CodexSharedRuntimeServiceTests`) failed once each and passed when rerun.
  - VS Code tests 39/39. `openspec validate --strict` valid.
  - Hygiene was passed by QA-4 over the evidence. The orchestrator re-ran a search after the later report writes: no hits.
  - Spec and design were updated by user decision: ANALYSIS-002 elevation limitation in both directions, ANALYSIS-011 no legacy cleanup, ANALYSIS-005 process-only sweep.
- 2026-11-30: with the user's explicit authorization, dev build 0.1.9057 (`8b619db`) was installed through `install-dev.ps1 -Action Switch`: `monitoring-restored`. Doctor shows the Claude Code and Codex ingress `current`, shell start available and no user stop. The stable release to return to is 0.1.11. Note: `package.ps1 -Dev` in a worktree needs an absolute `-OutputDirectory`, because it resolves a relative path against the process working directory.
- 2026-11-30: task 5.3 (installed check) performed by the user on 0.1.9057, non-elevated, and reported as passing: after Exit, a Claude Code hook did not start the tray (doctor `userStopRecord` "this sign-in"); `bell-tower start` cleared the stop ("none"); after the tray process was ended without Exit, the next Codex hook started the tray. The task wording was corrected: its step 2 said to close the tray from its menu, but the menu's only close item is Exit, which records a new stop and would block step 3.
- Commit: `02d822e` on branch `simplify-d-hook-start-and-doctor` (not pushed, not merged). After the commit, the two LF working copies were re-checked out as CRLF.
