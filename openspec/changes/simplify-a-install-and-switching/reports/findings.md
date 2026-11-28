# Findings: simplify-a-install-and-switching

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.332
- Session identity: Claude Code main session that proposed this change on 2026-11-28
- Since (UTC): 2026-11-28T13:55Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-001 | developer | Claude Code 2.1.332 / role default | none: role default | Tasks 1.1 to 7.1 and the checks of 8.1, on baseline `a9c5556` (branch `simplify-a-install-and-switching`) | evidence/codex-trust-probe.md, evidence/implementation-001.md | none | returned done 2026-11-28; resolved model claude-sonnet-5-5; target `head=a9c5556 baseline=a9c5556 files=65 diff=e4baf6029019 untracked=7/811d66e92cc9` (orchestrator re-ran and matched) |
| QA-001 | qa | Claude Code 2.1.332 / role default | none: role default | DEV-001 target above | verified | developer (DEV-002) | [qa-002](qa-002.md) |
| ANALYSIS-001 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | DEV-001 target above | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |

| DEV-002 | developer (same agent as DEV-001) | Claude Code 2.1.332 / role default | none: role default | Fix QA-001 to -004 and ANALYSIS-001 to -007 (ANALYSIS-004 as decided), the `README.md` lines, and the changed task 2.3 and retention rule | evidence/implementation-002.md | none | returned done 2026-11-28; target `head=a9c5556 baseline=a9c5556 files=75 diff=37a57d26887c untracked=6/f6c8185b1978` (orchestrator re-ran and matched) |
| QA-002 | qa (same agent as QA-001) | Claude Code 2.1.332 / role default | none: role default | Recheck QA-001 to -004 plus regression, including the changed retention rule, on the DEV-002 target | verified | QA-100 through QA-199 | [qa-002](qa-002.md) |
| ANALYSIS-002 | code-analyzer (same agent as ANALYSIS-001) | Claude Code 2.1.332 / role default | none: role default | Recheck ANALYSIS-001 to -007 plus regression on the DEV-002 target | verified | ANALYSIS-100 through ANALYSIS-199 | [analysis-002](analysis-002.md) |

Allocation, reservation, and ownership rules are in the [orchestrator workflow](../../../../.agents/workflows/openspec-delegation.md); this table records them.

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 3.3; Direct capability-aware provider hooks | warning | yes: setup for one client deletes the per-hash images the other client's hooks still name, breaking that client's hooks | verified | developer (DEV-002) | [qa-002](qa-002.md) |
| QA-002 | [qa-001](qa-001.md) | 8.1 | suggestion | no | verified | developer (DEV-002) | [qa-002](qa-002.md) |
| QA-003 | [qa-001](qa-001.md) | 7.1 | warning | yes: task 7.1's verify clause (no doc describes removed behavior as current) fails | verified | developer (DEV-002) | [qa-002](qa-002.md) |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 2.4; Integration and data compatibility | suggestion | no | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 6.1 | suggestion | no | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 2.1, 2.2, 5.1, 6.2 | suggestion | no | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 2.3, 2.4, 5.1, 5.2; Retiring dev payloads; Safe cleanup; R1, R4 | warning | decided by the user 2026-11-28 | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.4 | suggestion | no | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 2.1, 2.2 | suggestion | no | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| ANALYSIS-007 | [analysis-001](analysis-001.md) | 2.4 | suggestion | no | verified | developer (DEV-002) | [analysis-002](analysis-002.md) |
| QA-004 | [qa-001](qa-001.md) | 6.1 | suggestion | no | verified | developer (DEV-002) | [qa-002](qa-002.md) |

## History

- 2026-11-28: task 8.3 passed on the maintainer's machine (details in `tasks.md`). Two observations, deferred as follow-ups (not gated: neither breaks an acceptance criterion, and the dev script already avoids the first): (1) the restarted tray inherits the stdout handle of `update --from` and `use`, so a caller reading their output through a pipe waits until that tray exits; candidate for `simplify-d`, which touches tray start; (2) returning from a version built before this change needs the newer payload's own `use` (`versions\<dev>\bell-tower.exe use <dev>`), because the older version has no `use`; a one-line note in the skill. Completion: every finding verified, all tasks done; implementation committed in `0be3cc2` on branch `simplify-a-install-and-switching`.
- 2026-11-28: ANALYSIS-002 verified ANALYSIS-001 to -007 with no new findings (report saved verbatim after a refused write). Known limitation recorded: if the `__apply-update` helper fails before it takes over the plan (gate busy beyond 5 s, crash at start, or an older payload's `Apply` during `use` of a pre-change version), `update --from` and `use` wait their full 2 minutes and then report a timeout pointing to `update --status`; the selection is unchanged. Every finding is verified; tasks 1.1 to 8.2 marked done. Task 8.3 (installed check) awaits the user's authorization.
- 2026-11-28: QA-002 verified QA-001 to -004 and the changed retention rule, with no new findings. Full suite 2153 passed, 3 load-sensitive failures that passed alone (B1).
- 2026-11-28: DEV-002 returned done; every finding is awaiting verification. One full suite run had five failures in load-sensitive classes (B1) that passed together on rerun. Rechecks QA-002 and ANALYSIS-002 assigned (fix-and-recheck cycle 1 of 2).
- 2026-11-28: user decisions. ANALYSIS-004: automatic cleanup is the only payload removal; it keeps the selected version, the newest installed stable release and leased versions, and removes older dev builds (proposal R1 and R4, design decision 2, task 2.3 and the `application-distribution` and `development-builds` deltas updated; "Retiring dev payloads" is now REMOVED). All suggestions are folded into this fix round. The first installed switch uses the old `install-dev.ps1` from `a9c5556` once. The user also asked for a standing simplification rule for the code analyzer, added to `.agents/roles/code-analyzer.md`. DEV-002 assigned.
- 2026-11-28: ANALYSIS-001 returned; its report write was refused ("Subagents should return findings as text") and the orchestrator saved it verbatim under the fallback header. ANALYSIS-004 (warning) needs a user decision; ANALYSIS-001, -002, -003, -005, -006 and -007 are suggestions. Asked the user about ANALYSIS-004, whether to fold the suggestions into the fix round, and the bootstrap of the first installed switch.
- 2026-11-28: QA-001 returned with QA-001 and QA-003 (warnings, gated) and QA-002 and QA-004 (suggestions, deferred). Fix round waits for ANALYSIS-001 so both go to the developer together, with the orchestrator's `README.md` item (legacy import and rollback at lines 40 and 64).
- 2026-11-28: DEV-001 returned done. Task 1.1 chose the stable ingress file: Codex 0.172.0 keys hook trust on the command text (`evidence/codex-trust-probe.md`). Open points from the handoff: the bootstrap of the first switch on the maintainer's machine (the installed 0.1.9034 has no `update --from`), `README.md` still mentions legacy import and rollback (outside the developer's paths), and two load-sensitive tests failed in the full run and passed alone (handoff item B1). QA-001 and ANALYSIS-001 assigned.
- 2026-11-28: change proposed from the explore session recorded in `docs/handoffs/post-0.1.11-handoff.md`, section F. Planning committed in `a9c5556` on branch `simplify-a-install-and-switching`. DEV-001 assigned.
