# Findings: rework-notification-strip

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code (Opus 5.5 orchestrator)
- Session identity: Claude Code session in worktree `ZeusApps.BellTower-strip`, branch `rework-notification-strip`
- Since (UTC): 2026-12-02 (resumed in a new Claude Code session, same worktree)
- Previous owner: earlier Claude Code orchestrator session (2026-12-01T20:45Z, ended)

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-A | developer | Claude Code / role default | none: role default | 1.1-1.4, 2.1-2.2; baseline 2b13255 | developer handoff (identity files=22 diff=17d06ffa48d3 untracked=10/465ba1c38629) | n/a | returned (done) |
| DEV-B | developer | Claude Code / claude-sonnet-5-5 | none: role default | 3.1-3.5, 4.1-4.3, 5.1-5.2, 6.1 | developer handoff (identity files=56 diff=d2781f1af3cc untracked=24/be9137d9d00f) | n/a | returned (done) |
| QA-R1 | qa | Claude Code / claude-sonnet-5-5 | none: role default | tasks 1.1-6.1; identity files=56 diff=d2781f1af3cc untracked=24/be9137d9d00f | [qa-001.md](qa-001.md); screenshots/qa-001-*.png | QA-001..QA-030 (used 001-007) | returned (done) |
| AN-R1 | code-analyzer | Claude Code 2.1.333 / claude-opus-5-5 | none: role default | same target | [analysis-001.md](analysis-001.md) (saved by orchestrator: write refused) | ANALYSIS-001..ANALYSIS-030 (used 001-009) | returned (done) |
| DEV-FIX1 | developer | Claude Code / claude-sonnet-5-5 | none: role default | QA-001, QA-002, QA-003, QA-004, ANALYSIS-002 | developer handoff (identity files=55 diff=70cb7ee9b7b4 untracked=24/3e1d48eeca7f) | n/a | returned (done) |
| DEV-CARD | developer | Claude Code / claude-sonnet-5-5 | none: role default | user feedback on dev build 0.1.9065: card lacks visual hierarchy; design D8 card layout | developer handoff (identity files=55 diff=e3b21d68ce0e untracked=24/706c3e7b6a09) | n/a | returned (done) |
| QA-R3 | qa | Claude Code / claude-sonnet-5-5 | none: role default | DEV-CARD target | [qa-003.md](qa-003.md); screenshots/qa-003-*.png | QA-046..QA-060 (used 046-048) | returned (done) |
| AN-R3 | code-analyzer | Claude Code 2.1.333 / claude-opus-5-5 | none: role default | DEV-CARD target | [analysis-003.md](analysis-003.md) (saved by orchestrator: write refused) | ANALYSIS-046..ANALYSIS-060 (used 046-049) | returned (done) |
| DEV-FIX2 | developer | Claude Code / role default | none: role default | QA-046, ANALYSIS-046, investigate QA-048 | none (session ended; partial edits to ChipViewModel.cs, ChipCardWindow.xaml, StripPreview.cs, StripViewModelTests.cs, StripWindowTests.cs; SwitchProcessTests.cs touched, content equals HEAD) | n/a | interrupted |
| DEV-FIX2b | developer | Claude Code / role default | none: role default | complete DEV-FIX2: QA-046, ANALYSIS-046, investigate QA-048; start identity files=55 diff=b1b39c527d53 untracked=24/609f4866fed7 | developer handoff | n/a | returned (done; no edits, DEV-FIX2 leftovers verified correct; identity unchanged) |
| QA-R4 | qa | Claude Code / role default | none: role default | recheck QA-046, QA-048 + regression; identity files=55 diff=b1b39c527d53 untracked=24/609f4866fed7 | [qa-004.md](qa-004.md); screenshots/qa-004-*.png | QA-061..QA-075 (unused) | returned (done) |
| AN-R4 | code-analyzer | Claude Code / role default | none: role default | recheck ANALYSIS-046 + regression; same identity | [analysis-004.md](analysis-004.md) (saved by orchestrator: write refused) | ANALYSIS-061..ANALYSIS-075 (unused) | returned (done) |
| DEV-HINT | developer | Claude Code / role default | none: role default | user decision 2026-12-02: restore the VS Code "Developer: Reload Window" hint in the card's `terminal only` navigation text (ANALYSIS-005/QA-007 hint part); remove dead `ChipNavigation`, its test column and stale tooltip comments (ANALYSIS-005, QA-007); start identity files=55 diff=b1b39c527d53 untracked=24/609f4866fed7 | developer handoff (identity files=57 diff=dbbc231ab242 untracked=24/609f4866fed7) | n/a | returned (done) |
| QA-R5 | qa | Claude Code / role default | none: role default | light review of DEV-HINT (ANALYSIS-005, QA-007) + regression; identity files=57 diff=dbbc231ab242 untracked=24/609f4866fed7 | [qa-005.md](qa-005.md); screenshots/qa-005-*.png | QA-076..QA-085 (unused) | returned (done) |
| AN-R5 | code-analyzer | Claude Code / role default | none: role default | light review of DEV-HINT (ANALYSIS-005, QA-007) + regression; same identity | [analysis-005.md](analysis-005.md) (saved by orchestrator: write refused) | ANALYSIS-076..ANALYSIS-085 (unused) | returned (done) |
| QA-R2 | qa | Claude Code / claude-sonnet-5-5 | none: role default | recheck QA-001..QA-004 + regression; identity files=55 diff=70cb7ee9b7b4 untracked=24/3e1d48eeca7f | [qa-002.md](qa-002.md); screenshots/qa-002-*.png | QA-031..QA-045 (unused) | returned (done) |
| AN-R2 | code-analyzer | Claude Code 2.1.333 / claude-opus-5-5 | none: role default | recheck ANALYSIS-002 + regression; same identity | [analysis-002.md](analysis-002.md) (saved by orchestrator: write refused) | ANALYSIS-031..ANALYSIS-045 (unused) | returned (done) |

DEV-B deviations noted (2026-12-01): code-behind animations instead of XAML storyboards; vertical strips shrink only via `+N`; jitter fallback applied at right/bottom anchors without native check; `CliTests.ActualConsumerStartsAndRestartsWithCommittedHealth` duration raised 700→1500 ms after an exit race in `RefreshOverview` surfaced (product fix not made — reviewers to assess).

DEV-A decisions accepted by the orchestrator (2026-12-01): unverified chips carry `Reason == null`; chips are sorted longest wait first in `SessionViewFactory`; an unverified chip that becomes confirmed pulses (it is announced then, consistent with the fresh-episode rule); reminders pulse even on the first update, so the tick advances reminders before updating the strip; `StripOrientation` uses a property-level JSON converter. Full suite had one unrelated Codex shared-runtime timing failure per run (different test each time; filter rerun 50/50 passed).

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 4.1, 6.1 | warning | yes: tray crashes on exit during an overview refresh (12/12 at 700 ms) | verified | DEV-FIX1 | [qa-002](qa-002.md) |
| QA-002 | [qa-001](qa-001.md) | 4.1; proposal (WPF loads with first chip) | warning | yes: breaks agreed proposal behavior, +84 MB idle | verified | DEV-FIX1 | [qa-002](qa-002.md) |
| QA-003 | [qa-001](qa-001.md) | 5.1 | warning | yes: preview deliverable clipped | verified | DEV-FIX1 | [qa-002](qa-002.md) |
| QA-004 | [qa-001](qa-001.md) | 3.2; position persistence and display recovery | warning | yes: right/bottom-anchored strip resolves the neighbouring display | verified | DEV-FIX1 | [qa-002](qa-002.md) |
| QA-005 | [qa-001](qa-001.md) | 3.2, 3.4 | suggestion | no | duplicate (timer part of ANALYSIS-002); reminder-count lag deferred | unassigned | n/a |
| QA-006 | [qa-001](qa-001.md) | 4.3 | suggestion | no | deferred | unassigned | n/a |
| QA-007 | [qa-001](qa-001.md) | 1.1 | suggestion | no (taken into scope by user decision 2026-12-02) | duplicate of ANALYSIS-005; verified | DEV-HINT | [qa-005](qa-005.md) |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 4.1, 6.1 | warning | see QA-001 | duplicate of QA-001 | DEV-FIX1 | [qa-002](qa-002.md) via QA-001 |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 2.1, 3.2; strip density | warning | yes: compact strip can exceed the working area without re-fit | verified | DEV-FIX1 | [analysis-002](analysis-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 2.1, 3.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 3.2, 3.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 1.1, 4.1 | suggestion | no (taken into scope by user decision 2026-12-02) | verified | DEV-HINT | [analysis-005](analysis-005.md), [qa-005](qa-005.md) |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 2.1, 3.x | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-007 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-008 | [analysis-001](analysis-001.md) | 3.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-009 | [analysis-001](analysis-001.md) | tests | suggestion | no | deferred | unassigned | n/a |
| QA-046 | [qa-003](qa-003.md) | 3.4; chip detail card | warning | yes: navigation/branch text cut off at the card edge | verified | DEV-FIX2b | [qa-004](qa-004.md) |
| QA-047 | [qa-003](qa-003.md) | 3.4 | suggestion | no | deferred | unassigned | n/a |
| QA-048 | [qa-003](qa-003.md) | outside scope | suggestion | pending: 3 SwitchProcessTests failed in QA's run only; developer full run at the same identity passed; possible concurrent test runs in one worktree | dismissed (not reproduced alone or in two full runs; consistent with concurrent test runs) | DEV-FIX2b | [qa-004](qa-004.md) |
| ANALYSIS-046 | [analysis-003](analysis-003.md) | 3.4; D8 | warning | yes (orchestrator): regression introduced by the card change, ~20 refreshes per chip per second on a software-rendered layered window; small fix | verified | DEV-FIX2b | [analysis-004](analysis-004.md) |
| ANALYSIS-047 | [analysis-003](analysis-003.md) | D8, D10 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-048 | [analysis-003](analysis-003.md) | D8 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-049 | [analysis-003](analysis-003.md) | D8 | suggestion | no | deferred | unassigned | n/a |

## Finding details and history

All entries below were triaged 2026-12-01 by the orchestrator under the severity gate.

### QA-001: Tray exit race during an in-flight overview refresh
- Sources and evidence: [qa-001](qa-001.md) (real tray: 12/12 crashes at 700 ms on the target, 0 on baseline); [analysis-001](analysis-001.md) ANALYSIS-001 (mechanism: `async void RefreshOverview` continuation posted to the disposed WinForms marshaling context).
- Required behavior: the tray exits cleanly (user Exit, `exit.request`, `--duration-ms`) at any point; `CliTests.ActualConsumerStartsAndRestartsWithCommittedHealth` back to 700 ms.
- Triage: blocking (safety of exit and update switch). Action: DEV-FIX1, product fix per ANALYSIS-001 or equivalent; restore 700 ms. Duplicate: ANALYSIS-001 links here.

### QA-002: WPF loads at tray start instead of with the first chip
- Required behavior: proposal ("WPF now loads when the first chip appears"); create the strip/card/notice windows on first use; fix the stale comment at `TrayApplication.cs:20`.
- Triage: blocking (agreed proposal behavior; doubles idle working set). Action: DEV-FIX1.

### QA-003: Preview PNGs clipped on the right and bottom
- Required behavior: task 5.1 preview renders the whole strip including margin and border. Triage: blocking for 5.1. Action: DEV-FIX1.

### QA-004: Display lookup at the exclusive corner edge
- Required behavior: right/bottom-anchored strips resolve their own display (position persistence and display recovery). Triage: blocking. Action: DEV-FIX1; native multi-display confirmation stays in 7.2 if available.

### ANALYSIS-002: Compact timer length change without re-fit
- Required behavior: strip density requirement (single line inside the working area). Triage: blocking, one-line fix. Action: DEV-FIX1. QA-005's timer part duplicates this.

### Verification history (2026-12-01)
- DEV-FIX1 fixed QA-001 (private `ExitSafeContext` around `RefreshOverview`; 700 ms restored), QA-002 (lazy strip/card/notice, deferred update-check failure display), QA-003 (preview margin), QA-004 (`StripAnchor.Inside`), ANALYSIS-002 (compact timer length check) -> awaiting-verification.
- QA-R2 [qa-002](qa-002.md): QA-001 0/15 crashes at 700 ms (was 12/12); QA-002 idle 65-67 MB, no WPF modules; QA-003 all four PNGs complete; QA-004 by source and test (single display) -> verified.
- AN-R2 [analysis-002](analysis-002.md): ANALYSIS-002 verified; `ExitSafeContext` accepted over the proposed dispatcher context because the latter would load WPF; no regressions.
- Orchestrator marks QA-001..QA-004, ANALYSIS-001 (via QA-001) and ANALYSIS-002 verified.
- Note (no finding, predates change): `ExitThreadCore` still references `AppWindow`, so exit may load WPF on an idle tray; exit-only cost.

### User feedback 2026-12-01 (dev build 0.1.9065)
- The detail card reads as a block of text with no attention point. Orchestrator recorded a card layout in design D8 (accent header with reason glyph, headline and large timer; icon rows; primary Go to session) and assigned DEV-CARD. QA and analysis review of the card change follow.

### Verification history (2026-12-02)
- DEV-FIX2 (2026-12-01) was interrupted when its session ended; DEV-FIX2b found its leftover edits correct and made no further edits: card rows are Grids with a wrapping text column (QA-046); brushes rebuilt only on first Apply or Palette/Unverified change, derived properties raised from source setters (ANALYSIS-046). QA-048 investigated: `SwitchProcessTests` 3/3 alone; no product defect.
- QA-R4 [qa-004](qa-004.md): QA-046 verified for Claude Code and Codex, light and dark (single, viewed, unverified, list); full suite 1969/1969; `SwitchProcessTests` 3/3 alone; hygiene passed. QA-048 not reproduced.
- AN-R4 [analysis-004](analysis-004.md): ANALYSIS-046 verified by source and the existing elapsed-only test; CPU benefit remains a hypothesis; no regressions.
- Orchestrator triage: QA-046 and ANALYSIS-046 verified; QA-048 dismissed (not reproduced, outside scope). `+N` list rows size to content instead of wrapping (window measured with unbounded width); nothing is clipped and behavior predates the fix, so this part of QA-046's recommendation is deferred with QA-047 (list row content) to the follow-up cleanup.
- Second fix cycle complete; no open blocking findings.

### User decision 2026-12-02
- Restore the "Developer: Reload Window" hint on the card's `terminal only` text. ANALYSIS-005 and QA-007 (dead `ChipNavigation` and stale tooltip comments, which carried that hint) are taken into scope with it and assigned to DEV-HINT; both roles give a light review.
- DEV-HINT: `CardNavigation("terminal only")` carries the Reload Window advice; `ChipNavigation` and its test column deleted; `GitLine` comment reworded. QA-R5 [qa-005](qa-005.md): terminal-only card rendered for Claude Code and Codex, light and dark, hint fully readable; full suite 1970/1970; hygiene passed. AN-R5 [analysis-005](analysis-005.md): no findings, ANALYSIS-005 verified. Orchestrator marks ANALYSIS-005 and QA-007 verified.

### Native acceptance (task group 7), 2026-12-02
- Live user observation on installed dev build 0.1.9066 (identity files=57 diff=dbbc231ab242 untracked=24/609f4866fed7), Claude Code and Codex sessions in Windows Terminal and VS Code: the user reported that all task 7.1, 7.2 and 7.3 checks pass (focus retention on chip appear/hover/bell click and drag/card Dismiss, left-click navigate with viewed mark, right-click dismiss; compact/minimal/`+N`, one line in both orientations, `+N` card actions, collapse persistence across restart, collapsed bell pulse, edge growth; smooth motion and instant changes with animation effects off). Evidence type: user-reported live check, not independently recorded by a reviewer. A remote desktop session was not reported separately and is treated as not performed.

### Deferred suggestions
- QA-005 (reminder count lags one tick and counts muted reminders), QA-006 (Open in window falls back to the list when the detail is not loaded or another detail is dirty), ANALYSIS-003/004/008 (per-tick and re-fit cost hypotheses), ANALYSIS-005/QA-007 (dead `ChipNavigation`; the card's `terminal only` text no longer carries the "Developer: Reload Window" hint), ANALYSIS-006/007/009 (unused members, two orientation mechanisms, test duplication). Destination: follow-up cleanup change or user request; reconsider ANALYSIS-003/004 if native trials show CPU or smoothness problems.

## Completion assessment

- Current QA / analysis reports: [qa-005.md](qa-005.md), [analysis-005.md](analysis-005.md) on identity `files=57 diff=dbbc231ab242 untracked=24/609f4866fed7` (DEV-HINT light review, full suite 1970/1970, hygiene); [qa-004.md](qa-004.md), [analysis-004.md](analysis-004.md) on identity `files=55 diff=b1b39c527d53 untracked=24/609f4866fed7` (rechecks of the card fixes, incl. full suite and hygiene); [qa-003.md](qa-003.md), [analysis-003.md](analysis-003.md) for the DEV-CARD card redesign; [qa-002.md](qa-002.md), [analysis-002.md](analysis-002.md) on identity `files=55 diff=70cb7ee9b7b4 untracked=24/3e1d48eeca7f` (DEV-FIX1 rechecks); [qa-001.md](qa-001.md), [analysis-001.md](analysis-001.md) cover the rest of the target, carried forward because DEV-FIX1 touched only the finding areas, which the rechecks reviewed for regression.
- Required acceptance: tasks 1.1-6.1 satisfied by automated checks (build, 1969/1969 tests, format, strict validation, preview renders, isolated-tray exit/idle/foreground probes). Task group 7 (native acceptance in real terminals, motion) passed by user-reported live check on dev build 0.1.9066 (2026-12-02); multi-display and remote desktop not separately reported.
- Findings: 8 blocking verified (QA-001..QA-004, QA-046, ANALYSIS-002, ANALYSIS-046, ANALYSIS-001 as duplicate); QA-048 dismissed; 0 open blocking; suggestions deferred (incl. QA-047, ANALYSIS-047..049, `+N` list-row wrapping).
- Nonblocking follow-ups: QA-005 (reminder count lag/muted), QA-006, ANALYSIS-003..009 incl. ANALYSIS-005 (card lacks the VS Code "Developer: Reload Window" hint; product decision offered to the user).
- Evidence gaps / provider restrictions: no provider restriction claimed. Not separately verified: multi-display edge growth and remote desktop motion. Follow-up: `scripts/package.ps1 -Dev` resolves its default output folder against the process working directory, so it fails when run from a worktree with a different process directory (workaround: pass `-OutputDirectory` explicitly).
- Commit: e6bcc89 (implementation and change artifacts) on branch `rework-notification-strip`.
- OpenSpec task reconciliation: 20/20; 1.1-6.1 verified by automated checks and reviews, 7.1-7.3 by user-reported live check.
