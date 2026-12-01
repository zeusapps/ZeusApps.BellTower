# Findings: add-app-window

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.333
- Session identity: Claude Code apply session for add-app-window (2026-12-01)
- Since (UTC): 2026-12-01T12:20:00Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-A | developer | Claude Code 2.1.333 / role default | none: role default | 1.1, 1.2 (implementation; live checks run with the user in 7.1), 2.1-2.3, 3.1-3.4 (implementation; live checks in 7.1); baseline 0e5fa81 | evidence/implementation-001.md | n/a | returned (identity diff=58867d9a2dba untracked=25/668e2285efc9; lazy window and Use Bell Tower name decisions recorded in design.md) |
| DEV-B | developer | Claude Code 2.1.333 / role default | none: role default | 4.1-4.5, 5.1 remainder, 5.2, 6.1, plus Random/Reset pins as draft actions (spec "Session detail view": one Save) | evidence/implementation-002.md | n/a | returned (identity diff=f60a2da70400 untracked=35/e321f72d7bc0) |
| QA-R1 | qa | Claude Code 2.1.333 / role default | none: role default | all implemented tasks; target head=0e5fa81 files=60 diff=f60a2da70400 untracked=35/e321f72d7bc0 | reports/qa-001.md; screenshots/qa-001-*.png | QA-001..QA-020 | running |
| AN-R1 | code-analyzer | Claude Code 2.1.333 / role default | none: role default | same target | reports/analysis-001.md | ANALYSIS-001..ANALYSIS-020 | returned (report saved by orchestrator after refused write) |
| DEV-FIX1 | developer | Claude Code 2.1.333 / role default | none: role default | QA-001, QA-002, ANALYSIS-001, ANALYSIS-002 | evidence/implementation-003.md | n/a | returned (identity files=66 diff=696dccc851f9 untracked=35/0682d3a6d5de; SetEnabled now throws NotSupportedException for any unsupported provider, accepted: no other provider exists) |
| QA-R2 | qa | Claude Code 2.1.333 / role default | none: role default | recheck QA-001, QA-002 + regression; target files=66 diff=696dccc851f9 untracked=35/0682d3a6d5de | reports/qa-002.md | QA-021..QA-030 | running |
| AN-R2 | code-analyzer | Claude Code 2.1.333 / role default | none: role default | recheck ANALYSIS-001, ANALYSIS-002; same target | reports/analysis-002.md | ANALYSIS-021..ANALYSIS-030 | returned (report saved by orchestrator after refused write) |
| DEV-FIX2 | developer | Claude Code 2.1.333 / role default | none: role default | ANALYSIS-002 residual, ANALYSIS-021 | evidence/implementation-004.md | n/a | returned (identity files=66 diff=25cc28dadda1 untracked=35/0682d3a6d5de) |
| QA-R3 | qa | Claude Code 2.1.333 / role default | none: role default | light regression on DEV-FIX2 files; target diff=25cc28dadda1 | reports/qa-003.md | QA-031..QA-040 | returned (no findings) |
| AN-R3 | code-analyzer | Claude Code 2.1.333 / role default | none: role default | recheck ANALYSIS-002, ANALYSIS-021; same target | reports/analysis-003.md | ANALYSIS-031..ANALYSIS-040 | returned (no findings; saved by orchestrator after refused write) |

QA-R1 returned [qa-001.md](qa-001.md); identity unchanged before/after. AN-R1 returned its report as text because the client refused the write (Claude Code 2.1.333, delegated code-analyzer); saved verbatim at [analysis-001.md](analysis-001.md) under a header.

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md#qa-001-navigation-and-save-outcomes-are-not-visible-in-the-detail-view) | 3.3, 5.1; Go to session from the window | warning | yes: breaks spec scenario | verified | developer (DEV-FIX1) | [qa-002](qa-002.md) (inspection; live view in 7.1) |
| QA-002 | [qa-001](qa-001.md#qa-002-failure-paths-do-not-bring-the-window-forward-as-the-spec-requires) | 4.1, 4.4, 5.1; Page-local status messages | warning | yes: breaks spec sentence on raising | verified | developer (DEV-FIX1) | [qa-002](qa-002.md) (test + inspection) |
| QA-003 | [qa-001](qa-001.md#qa-003-draft-can-briefly-show-the-old-value-right-after-save) | 3.3 | suggestion | no | deferred | unassigned | n/a |
| QA-004 | [qa-001](qa-001.md#qa-004-installationmd-still-describes-a-menu-path-for-the-tone-selection) | 6.1 | suggestion | no | verified (user asked to fix) | developer (DEV-FIX3) | [qa-004](qa-004.md); residue QA-041 |
| ANALYSIS-001 | [analysis-001](analysis-001.md#analysis-001-product-text-still-points-the-user-to-the-removed-tray-menu-setting) | 5.2, 6.1 | warning | yes: user-facing instruction points to a removed control | verified | developer (DEV-FIX1) | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-002 | [analysis-001](analysis-001.md#analysis-002-the-native-title-capability-is-decided-in-three-places-not-in-one-place), [analysis-002](analysis-002.md#re-verification) | 2.2, 3.4; parity rule | warning | yes: design "one place" and AGENTS.md no duplicated provider policy | verified | developer (DEV-FIX2) | [analysis-003](analysis-003.md#re-verification); regression [qa-003](qa-003.md) |
| QA-041 | [qa-004](qa-004.md) | 6.1 | suggestion | no (fixed within user-approved QA-004 scope) | verified | developer (DEV-FIX4) | [qa-005](qa-005.md) |
| ANALYSIS-041 | [analysis-004](analysis-004.md) | 6.1 | warning | yes: docs name a removed UI path | verified | developer (DEV-FIX5) | [analysis-005](analysis-005.md); [qa-006](qa-006.md) |
| ANALYSIS-042 | [analysis-004](analysis-004.md) | 6.1 | suggestion | no | duplicate of QA-041 | n/a | [qa-005](qa-005.md) |
| ANALYSIS-043 | [analysis-004](analysis-004.md) | 3.4, 6.1 | suggestion | no (fixed in the same docs pass for task 6.1 acceptance) | verified | developer (DEV-FIX5) | [analysis-005](analysis-005.md); [qa-006](qa-006.md) |
| ANALYSIS-044 | [analysis-004](analysis-004.md) | 3.2, 6.1 | suggestion | no (fixed in the same docs pass for task 6.1 acceptance) | verified | developer (DEV-FIX5) | [analysis-005](analysis-005.md); [qa-006](qa-006.md) |
| ANALYSIS-021 | [analysis-002](analysis-002.md#analysis-021-background-update-reporting-also-reports-the-cached-retry-short-circuit-even-with-automatic-checks-off) | QA-002 fix | suggestion | no | verified | developer (DEV-FIX2) | [analysis-003](analysis-003.md#re-verification); regression [qa-003](qa-003.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md#analysis-003-chips-keep-their-own-copy-of-the-needs-you-rule-and-their-own-navigation-table) | 2.1, 3.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md#analysis-004-session-view-models-have-unused-members-and-a-path-that-cannot-run) | 3.1, 3.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md#analysis-005-the-configuration-changed-callback-duplicates-the-ticks-configuration-read-and-mute-has-two-write-paths) | 4.x, 5.x | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-006 | [analysis-001](analysis-001.md#analysis-006-exit-race-with-an-in-flight-refresh-after-the-window-was-opened-document-it-as-a-known-limitation-no-code) | 1.2, 5.1 | suggestion | no | dismissed (documented) | orchestrator | design.md Risks line added |
| ANALYSIS-007 | [analysis-001](analysis-001.md#analysis-007-two-behaviors-are-tested-again-through-another-layer) | 2.2, 3.3, 4.5 | suggestion | no | deferred | unassigned | n/a |

## Finding details and history

2026-12-01: the user chose to fix QA-004 now and to install the dev build 0.1.9062 for live acceptance. DEV-FIX3 and DEV-FIX4 (docs only) followed; QA-R4/QA-R5 verified them, and AN-R4 found ANALYSIS-041..044; DEV-FIX5 fixed 041, 043 and 044 (042 duplicates QA-041); AN-R5 and QA-R6 verified them. Reports analysis-004 and analysis-005 were saved by the orchestrator after the client refused the reviewer writes.

Gated warnings (QA-001, QA-002, ANALYSIS-001, ANALYSIS-002) have clear in-scope fixes and go to DEV-FIX1 without a user decision. Suggestions are deferred per the severity gate. Follow-up destination: a later cleanup change, or a fix in this change if the user asks. QA-003 is reconsidered if it is seen live in 7.1. ANALYSIS-006 is resolved by the design.md known-limitation line, so the extra switch check is not added to 7.1. For ANALYSIS-005(b) the ConfigurationChanged callback is kept, as designed.

| Date (UTC) | ID(s) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- | --- |
| 2026-12-01T13:10Z | QA-001..QA-004 | - | reported | QA-R1 | qa-001.md |
| 2026-12-01T13:10Z | ANALYSIS-001..ANALYSIS-007 | - | reported | AN-R1 | analysis-001.md |
| 2026-12-01T13:15Z | QA-001, QA-002, ANALYSIS-001, ANALYSIS-002 | reported | assigned | orchestrator | severity gate: breaks acceptance |
| 2026-12-01T13:15Z | QA-003, QA-004, ANALYSIS-003, -004, -005, -007 | reported | deferred | orchestrator | suggestions; severity gate |
| 2026-12-01T13:15Z | ANALYSIS-006 | reported | dismissed | orchestrator | documented as a known limitation in design.md |
| 2026-12-01T13:20Z | QA-001, QA-002, ANALYSIS-001, ANALYSIS-002 | assigned | awaiting-verification | DEV-FIX1 | implementation-003.md |
| 2026-12-01T13:25Z | QA-001, QA-002 | awaiting-verification | verified | orchestrator | qa-002.md |
| 2026-12-01T13:30Z | ANALYSIS-001 | awaiting-verification | verified | orchestrator | analysis-002.md (saved by orchestrator after refused write) |
| 2026-12-01T13:30Z | ANALYSIS-002 | awaiting-verification | reported | AN-R2 | analysis-002.md: residual provider check in UseBellTowerName |
| 2026-12-01T13:30Z | ANALYSIS-002 | reported | assigned | orchestrator | cycle 2 of 2; ~3-line fix |
| 2026-12-01T13:40Z | ANALYSIS-002, ANALYSIS-021 | assigned | verified | orchestrator | implementation-004.md; analysis-003.md; qa-003.md regression |
| 2026-12-01T13:30Z | ANALYSIS-021 | - | assigned | orchestrator | suggestion, but it is an unprompted window raise introduced by the QA-002 fix and the reorder is two lines in a file already in the round, so it is fixed in DEV-FIX2 instead of deferred |

## Completion assessment

- Current QA / analysis reports: [qa-003](qa-003.md) and [analysis-003](analysis-003.md) on head=0e5fa81 files=66 diff=25cc28dadda1 untracked=35/0682d3a6d5de; earlier rounds qa-001/002 and analysis-001/002
- Required acceptance: build, 1900 tests, format and `openspec validate --strict` pass. Partial live acceptance on dev 0.1.9062 ([acceptance-001](../evidence/acceptance-001.md)): Go to session and the Needs you/Idle grouping work. The remaining live checks were not tested yet, so tasks 1.2, 3.2, 3.4, 5.2 and 7.1 stay unchecked. On 2026-12-01 the user decided to archive with these live checks accepted without a live run; they are not recorded as passed.
- Findings: 5 blocking findings (QA-001, QA-002, ANALYSIS-001, ANALYSIS-002, ANALYSIS-021) verified; ANALYSIS-006 dismissed as a documented limitation; QA-003, QA-004, ANALYSIS-003, -004, -005, -007 deferred.
- Nonblocking follow-ups: QA-003, ANALYSIS-003, -004, -005, -007 deferred; QA-003 is reconsidered if seen in 7.1. User-requested follow-up change (2026-12-01): a viewed wait (chip click or window navigation) stops reminder sounds and leaves Needs you, for both clients; see acceptance-001.
- Evidence gaps / provider restrictions: no provider restriction claimed; Claude Code native-title writing is unfinished work (sync-native-session-titles), not a restriction.
- Commit: 7cd67fd on branch add-app-window (implementation and artifacts); the archive commit follows on the same branch and is merged to main locally by the user's request; not pushed.
- OpenSpec task reconciliation: 14/19 checked; open: 1.2, 3.2, 3.4, 5.2 (live checks) and 7.1, waiting for the user's live run on dev 0.1.9062 (installed with authorization; return target 0.1.11).
