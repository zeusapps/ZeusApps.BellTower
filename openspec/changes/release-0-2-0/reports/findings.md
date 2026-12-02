# Findings: release-0-2-0

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code
- Session identity: claude-release-0-2-0-apply
- Since (UTC): 2026-12-02T10:30:00Z
- Previous owner: none

Implementation checkout: worktree `../ZeusApps.BellTower-release` on branch `release-0-2-0`, from `main` at `b23d199`.

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-001 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 1.1-1.5, 2.1-2.3 | `evidence/upgrade-window-probe.ps1`, `evidence/upgrade-window-001.md` | none | returned partial: 1.1-1.5 done; probe stopped at isolation gate |
| DEV-002 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 2.1-2.3 (revised probe) | same evidence paths | none | returned done: both clients' waits arrived |
| QA-R1 | qa | Claude Code / role default | none: role default | 3.1, 3.2; target `diff=04b938031a13 untracked=2/f1306295ae70` | `reports/qa-001.md` | QA-001 to QA-019 | returned partial: 3.2 not satisfied (QA-001, QA-002) |
| DEV-003 | developer | Claude Code / role default | none: role default | ANALYSIS-001, ANALYSIS-002, QA-001 fixes; QA-002 investigation | DEV-001 implementation paths | none | returned done: QA-002 cause is build output left by package.ps1 (class a) |
| QA-R2 | qa | Claude Code / role default | none: role default | recheck QA-001, QA-002, notes regression, remaining 3.2 checks; target `diff=6a15b68bf7ea` | `reports/qa-002.md` | QA-020 to QA-029 | returned: QA-001, QA-002 verified; QA-020 raised |
| ANALYSIS-R2 | code-analyzer | Claude Code / role default | none: role default | recheck ANALYSIS-001, ANALYSIS-002; same target | `reports/analysis-002.md` (saved by orchestrator: write refused) | ANALYSIS-020 to ANALYSIS-029 | returned done: both verified, no new findings |
| DEV-004 | developer | Claude Code / role default | none: role default | ANALYSIS-003, ANALYSIS-004, ANALYSIS-005, QA-003, Strip page omission (user request) | `docs/release-notes-0.2.0.md`, `docs/releases.md` | none | returned done |
| QA-R3 | qa | Claude Code / claude-sonnet-5-5 | none: role default | recheck QA-003, Strip page, regression; target `head=eb9dbe9 diff=3042cc9112ff` | `reports/qa-003.md` | QA-030 to QA-039 (unused) | returned: verified, no findings |
| ANALYSIS-R3 | code-analyzer | Claude Code 2.1.334 / claude-opus-5-5 | none: role default | recheck ANALYSIS-003/004/005; same target | `reports/analysis-003.md` (saved by orchestrator: write refused) | ANALYSIS-030 to ANALYSIS-039 (unused) | returned: verified, no findings |
| ANALYSIS-R1 | code-analyzer | Claude Code / role default model | docs-only/config-only target; the override is allowed by the workflow but not applied | 3.1; same target | `reports/analysis-001.md` (saved by orchestrator: write refused) | ANALYSIS-001 to ANALYSIS-019 | returned done |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md#analysis-001-relative-links-break-when-the-notes-become-the-github-release-body) | 1.2, 4.3 | warning | yes: the signature check must be doable from the release page | verified | DEV-003 | [analysis-002.md](analysis-002.md#re-verification) |
| ANALYSIS-002 | [analysis-001](analysis-001.md#analysis-002-the-window-section-makes-statements-that-are-wrong-for-a-0111-user-and-contradict-later-sections) | 1.2, 1.3 | warning | yes: notes contradict themselves and 0.1.11 | verified | DEV-003 | [analysis-002.md](analysis-002.md#re-verification) |
| QA-001 | [qa-001](qa-001.md#qa-001-formatps1--verify-fails-on-a-touched-file-line-endings) | 3.2 | warning | yes: 3.2 requires a clean format verify | verified | DEV-003 | [qa-002.md](qa-002.md) |
| QA-002 | [qa-001](qa-001.md#qa-002-three-switchprocesstests-fail-in-this-worktree-one-more-test-failed-in-the-full-run) | 3.2 | warning | yes: 3.2 requires a passing test run; cause unknown | verified | DEV-003 | [qa-002.md](qa-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 1.5 | suggestion | no (user asked to fix, 2026-12-02) | verified | DEV-004 | [analysis-003.md](analysis-003.md) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 1.2 | suggestion | no (user asked to fix, 2026-12-02) | verified | DEV-004 | [analysis-003.md](analysis-003.md) |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.3 | suggestion | no (user asked to fix, 2026-12-02) | verified | DEV-004 | [analysis-003.md](analysis-003.md) |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 2.2 | suggestion | no | deferred | unassigned | n/a |
| QA-003 | [qa-001](qa-001.md) | 2.3 | suggestion | no (user asked to fix, 2026-12-02) | verified | DEV-004 | [qa-003.md](qa-003.md) |
| QA-004 | [qa-001](qa-001.md) | 3.2 | suggestion | no | deferred | unassigned | n/a |
| QA-020 | [qa-002](qa-002.md) | 3.2 | warning | no: test-timing flake (`CodexSharedRuntimeServiceTests.AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome` asserts before the stand-in's accept thread runs); not a product defect, the class passes alone and the DEV-003 full run on the same target passed 1984/1984 | deferred | unassigned | n/a |

## Finding details and history

### ANALYSIS-001, ANALYSIS-002, QA-001
- 2026-12-02: gated warnings with clear fixes inside agreed acceptance; assigned to DEV-003 (docs links pinned to `v0.2.0`; app-window entry scoped to the move and table rows limited to items 0.1.11 had; CRLF restored in the working copy of edited files). QA rechecks.

### QA-002
- 2026-12-02: three `SwitchProcessTests` fail deterministically in the release worktree but pass in a clean `git archive` copy with the version set to 0.2.0. Cause unknown. Bounded investigation assigned to DEV-003; a product cause escalates to the user, a worktree-state cause is recorded and the full test check is rerun once. The load-sensitive `CodexSharedRuntimeServiceTests` failure (one of two runs) is recorded only; CI is the authoritative run.

### Suggestions (ANALYSIS-003 to ANALYSIS-006, QA-003, QA-004)
- 2026-12-02: deferred under the severity gate; offered to the user. QA-004's stray ignored package output in the main checkout (four files created 2026-12-02 11:42 by QA-R1) was removed by the orchestrator.

## Decisions

- 2026-12-02, user: the upgrade window probe runs the published 0.1.11 ingress executable directly against a sandbox 0.2.0 tray instead of running the 0.1.11 setup. That setup registers a per-user Task Scheduler entry no sandbox redirects, and its Codex shell probe fails with redirected app-data folders. DEV-001 confirmed that nothing was written. Design decision 1, the upgrade window requirement and task 2.1 were revised.
- 2026-12-02, orchestrator: the remaining `0.1.11` defaults in `scripts/field-acceptance.ps1` (`FixtureVersion`) and `docs/distribution-validation.md` line 14 are fixture-version defaults of the field harness, not "current release" references, so they stay unchanged.

### DEV-003 result (2026-12-02)
- ANALYSIS-001: links in the notes pinned to `v0.2.0`, raw key URL with the fingerprint inline. ANALYSIS-002: the line is scoped to the tray move, and the table is limited to items 0.1.11 had. QA-001: working-copy CRLF restored on the 8 edited files. QA-002: `scripts/package.ps1` leaves `src/BellTower/bin/Release/net10.0-windows/win-x64/`, and `SwitchProcessTests` copy it into payloads that then exceed the inventory file limit. Worktree state, not a product defect. With the folder moved away, the full suite passed (1984/1984). CI runs tests before packaging. Rechecks: QA-R2, ANALYSIS-R2.
- 2026-12-02: ANALYSIS-R2 verified ANALYSIS-001 and ANALYSIS-002. Observation outside the recheck scope: notes line 20 omits the Strip page from the window page list. It is recorded with the deferred suggestions.
- 2026-12-02: QA-R2 verified QA-001 (format verify clean) and QA-002 (cause confirmed in `SwitchProcessTests.AddPayload` and the 512-file inventory limit; CI runs tests before packaging). Its remaining 3.2 checks passed: build, stable package, and update acceptance from the published 0.1.11 (`old 0.1.11 -> new 0.2.0 -> 0.2.1`). The full test run had one failure, QA-020.
- 2026-12-02, QA-020: deferred and treated as non-blocking by the orchestrator. It is a test-harness timing gap, and project guidance says only product problems get fix rounds. CI is the authoritative run (task 4.1). If it fails there, it gets the `SpinWait.SpinUntil` fix its sibling test already uses, through a separate fix.

## Completion assessment (implementation groups 1-3)

- Tasks 1.1-1.5 and 2.1-2.3: implemented, reviewed by QA-R1/R2 and ANALYSIS-R1/R2, and every gated finding is verified.
- Task 3.2: restore, build, JS tests, format verify, stable package and update acceptance from the published 0.1.11 baseline passed. Full tests passed 1984/1984 in DEV-003 and 1983/1984 in QA-R2 (QA-020 flake). Accepted as above.
- Deferred suggestions: ANALYSIS-003 to ANALYSIS-006, QA-003, QA-004, QA-020, and the Strip page omission on notes line 20. They were offered to the user.
- 2026-12-02, user: asked to fix the deferred note suggestions before the push (ANALYSIS-003, ANALYSIS-004, ANALYSIS-005, QA-003 and the Strip page omission) and authorized pushing `main` afterwards. ANALYSIS-006, QA-004 and QA-020 stay deferred.
- 2026-12-02: QA-R3 and ANALYSIS-R3 verified ANALYSIS-003, ANALYSIS-004, ANALYSIS-005, QA-003 and the Strip page fix, with no new findings. Still deferred: ANALYSIS-006, QA-004, QA-020.
