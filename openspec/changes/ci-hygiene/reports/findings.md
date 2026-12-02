# Findings: ci-hygiene

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

- Client / version: Claude Code
- Session identity: claude-ci-hygiene-apply
- Since (UTC): 2026-12-02T15:30:00Z
- Previous owner: none

Implementation checkout: worktree `../ZeusApps.BellTower-cihygiene` on branch `ci-hygiene`, from `main` at `0c5abba`.

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-001 | developer | Claude Code / role default | none: role default | 1.1, 2.1, 2.2, 3.1, 3.2 | `.agents/workflows/openspec-delegation.md`, `.github/workflows/validate.yml`, `docs/`, `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs`, `evidence/` | none | returned done |
| DEV-002 | developer | Claude Code / role default | none: role default | 3.1, 3.2 (remaining budget race) | test file, `evidence/flakes-001.md` | none | returned done |
| QA-R1 | qa | Claude Code / role default | none: role default | 4.1; target `diff=21541321c399 untracked=2/3aebd8c025a4` | `reports/qa-001.md` | QA-001 to QA-019 | returned: QA-001, QA-002 (suggestions) |
| ANALYSIS-R1 | code-analyzer | Claude Code / role default | none: role default | 4.1; same target | `reports/analysis-001.md` (saved by orchestrator: write refused) | ANALYSIS-001 to ANALYSIS-019 | returned: ANALYSIS-001 to 005 (suggestions) |
| DEV-003 | developer | Claude Code / role default | none: role default | ANALYSIS-001, 003, 004, 005 | test file, workflow file, `docs/releases.md` | none | returned done |
| ANALYSIS-R2 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | recheck after DEV-003; `diff=6968de84666b` | `reports/analysis-002.md` (saved by orchestrator) | ANALYSIS-020 | returned: 001, 003, 005 verified; 004 partly; ANALYSIS-020 raised |
| QA-R2 | qa | Claude Code / role default | none: role default | regression after DEV-003; same target | `reports/qa-002.md` | QA-020 to QA-029 | returned: QA-001 verified; QA-020 (suggestion); full suite 1984/1984 |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 3.2 / design 3 | suggestion | no | verified | orchestrator | [qa-002](qa-002.md) |
| QA-020 | [qa-002](qa-002.md) | 3.2 / design Risks | suggestion | no: wording | fixed by orchestrator (task 3.2 aligned for ANALYSIS-020; design Risks reworded) | orchestrator | this ledger |
| QA-002 | [qa-001](qa-001.md) | 3.2 | suggestion | no | accepted as known limitation (in design decision 3) | orchestrator | design.md |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no: taken because it removes code and matches task 3.2 wording | verified | DEV-003 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no | deferred: touches pre-existing classes outside scope | none | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 3.1, 3.2 | suggestion | no: comment only; limitation recorded in design | verified | DEV-003 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no: shorter, one copy of the rule; Completion clause dropped (design 4 superseded) | verified; the opening naming both clients is kept deliberately (AGENTS.md asks for explicit parity) | DEV-003 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.2 | suggestion | no: removes a third copy of the rule | verified | DEV-003 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-020 | [analysis-002](analysis-002.md) | 1.1, 3.2 | warning | yes: task text must match before ticking | fixed by orchestrator (tasks 1.1, 3.2 and proposal Impact aligned) | orchestrator | this ledger |

## History

- 2026-12-02: the user started apply. DEV-001 was assigned tasks 1.1 to 3.2.
- 2026-12-02: DEV-001 found that the backoff flake came from a wall-clock window (fixed with a frozen clock), and that a production-budget race against the 3 s caller timeout remained. The orchestrator decided, test-only: short budget for the behavior tests, plus a deterministic budget-vs-caller-timeout test (DEV-002). Full suite 1984/1984; class 10/10 under load (load level not independently measured).
- 2026-12-02: ANALYSIS-020 and QA-020 fixed in the orchestrator's own artifacts (tasks 1.1 and 3.2, proposal Impact, design Risks). DEV-003's single unnamed full-suite failure did not recur in QA-R2's named run (1984/1984); recorded as an unidentified load flake, to be watched in CI.

## Completion assessment (tasks 1.1-4.1)

- Workflow: one merge rule in "Commits" for both clients; push stays behind user authorization; a red run is a finding.
- Baseline: Validate selects the newest published stable release below the built version, logs it, and fails on API errors. Verified against the real repository for 0.2.0, 0.2.1 and 0.0.1 by the developer and independently by QA.
- Tests: frozen clock and short budget for the stalled tests, one responsive budget, a configured-value budget test. Codex-only path; Claude Code has no equivalent transport. Full suite 1984/1984 (QA-R2), class stable under load.
- Deferred: ANALYSIS-002 (shared budget across older classes). Known limitations: the budget test guards only the `Shared` side; one unidentified full-suite flake seen once locally.
- Open: task 4.2 (branch push and Validate) needs the user's authorization.
- 2026-12-02: task 4.2. The user authorized the branch push. Validate run 46922732596 on `c4b70df` passed: .NET tests 1984/1984, `Baseline: published v0.1.11`, update acceptance `old 0.1.11 -> new 0.2.0 -> 0.2.1`. Merged into `main`.
