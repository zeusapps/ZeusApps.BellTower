# Findings: add-notification-volume-level

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code
- Session identity: add-notification-volume-level apply session
- Since (UTC): 2026-11-30T21:45Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 1.1-5.2, baseline 0b207ae | evidence/probe-001.md, evidence/ | n/a | returned (partial: manual checks not performed) |
| QA-1 | qa | Claude Code / claude-sonnet-5-5 | none: role default | target 246fcf218c88 / 1a75f37c5080 | [qa-001.md](qa-001.md) | QA-001..QA-020 | returned |
| AN-1 | code-analyzer | Claude Code 2.1.333 / claude-opus-5-5 | none: role default | target 246fcf218c88 / 1a75f37c5080 | [analysis-001.md](analysis-001.md) (orchestrator-saved fallback, refused write) | ANALYSIS-001..ANALYSIS-020 | returned |
| DEV-2 | developer | Claude Code / role default | none: role default | fix QA-001, QA-002, ANALYSIS-003 | implementation paths only | n/a | returned (target 6cf14e4f2ab0 / 91691529e1ec) |
| QA-2 | qa | Claude Code / role default | none: role default | recheck QA-001, QA-002 + regression | [qa-002.md](qa-002.md) | QA-021..QA-030 (unused) | returned |
| AN-2 | code-analyzer | Claude Code / role default | none: role default | recheck ANALYSIS-003 + regression | [analysis-002.md](analysis-002.md) (orchestrator-saved fallback, refused write) | ANALYSIS-021..ANALYSIS-030 (unused) | returned |
| DEV-3 | developer | Claude Code / role default | none: role default | fix USER-001 (2.1, 3.1, 4.3, 5.1 text), baseline 0b207ae, target diff=6cf14e4f2ab0 untracked=4/d0c20ccba16a | implementation paths only | n/a | returned (target ae35efe1eb1c / 1ba0cb38376d) |
| QA-3 | qa | Claude Code / role default | none: role default | recheck USER-001 + regression, target ae35efe1eb1c / 1ba0cb38376d | [qa-003.md](qa-003.md) | QA-031..QA-040 (unused) | returned |
| AN-3 | code-analyzer | Claude Code / role default | none: role default | review USER-001 fix + regression, target ae35efe1eb1c / 1ba0cb38376d | [analysis-003.md](analysis-003.md) (orchestrator-saved fallback, refused write) | ANALYSIS-031..ANALYSIS-040 (031 used) | returned |
| DEV-4 | developer | Claude Code / role default | none: role default | matrix and compatibility rows to Supported after manual-002 (3.1, 4.1, 5.2 evidence), target ae35efe1eb1c / 1ba0cb38376d | implementation paths only | n/a | returned (target 7634e4ef3924 / 47c68770d2d2) |
| QA-4 | qa | Claude Code / role default | none: role default | light review of DEV-4 + full suite, target 7634e4ef3924 / 47c68770d2d2 | [qa-004.md](qa-004.md) | QA-041..QA-050 (unused) | returned |
| AN-4 | code-analyzer | Claude Code / claude-sonnet-5-5 | docs/text-only target: cost-efficient override per workflow | light review of DEV-4 + ANALYSIS-031 recheck, target 7634e4ef3924 / 47c68770d2d2 | [analysis-004.md](analysis-004.md) (orchestrator-saved fallback, refused write) | ANALYSIS-041..ANALYSIS-050 (041 used) | returned |
| DEV-5 | developer | Claude Code / role default | none: role default | ANALYSIS-041 archive path rewrite, baseline 107c14f | implementation paths only | n/a | returned (target 78f5d6bba026) |
| QA-5 | qa | Claude Code / role default | none: role default | light review of DEV-5, target 107c14f + diff 78f5d6bba026 | [qa-005.md](qa-005.md) | QA-051..QA-060 (unused) | returned |
| AN-5 | code-analyzer | Claude Code / claude-sonnet-5-5 | docs/comment-only target: cost-efficient override per workflow | ANALYSIS-041 recheck, same target | [analysis-005.md](analysis-005.md) (orchestrator-saved fallback, refused write) | ANALYSIS-051..ANALYSIS-060 (unused) | returned |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md), [analysis-001](analysis-001.md#analysis-004-switching-to-off-keeps-the-last-applied-per-app-volume-so-off-alerts-stay-attenuated) | 3.1; Notification volume setting (Off) | warning | yes: breaks Off acceptance | verified | DEV-2 | [qa-002](qa-002.md) / [analysis-002](analysis-002.md) |
| QA-002 | [qa-001](qa-001.md) | 4.3, 5.1; parity / honest matrix | warning | yes: matrix overstates verification | verified | DEV-2 | [qa-002](qa-002.md) / [analysis-002](analysis-002.md) |
| QA-003 | [qa-001](qa-001.md) | 4.3, 3.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 3.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 3.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 3.1; Volume cannot be read or applied | suggestion (escaping-exception part raised to warning by orchestrator) | yes, exception containment only | verified | DEV-2 | [qa-002](qa-002.md) / [analysis-002](analysis-002.md) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 3.1 | warning | see QA-001 | duplicate | n/a | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.1, 4.2, 4.3 | suggestion | no | deferred | unassigned | n/a |
| USER-001 | [manual-001](../evidence/manual-001.md), [probe-002](../evidence/probe-002.md) | 1.1, 3.1; Alert loudness follows min(target, master) | warning | yes: alerts louder than the device at the target | verified | DEV-3 | [qa-003](qa-003.md) / [analysis-003](analysis-003.md) |
| ANALYSIS-031 | [analysis-003](analysis-003.md) | 2.1, 5.1 | suggestion | no | verified | DEV-4 | [analysis-004](analysis-004.md) |
| ANALYSIS-041 | [analysis-004](analysis-004.md) | 5.1 | suggestion | no | verified | DEV-5 | [qa-005](qa-005.md) / [analysis-005](analysis-005.md) |

## Finding details and history

### QA-001: Off does not restore Bell Tower's per-app session volume

- Sources and evidence: qa-001.md QA-001; analysis-001.md ANALYSIS-004 (duplicate).
- Required behavior: spec "Notification volume setting": Off leaves alert loudness as before this feature.
- Triage: blocking; Windows persists the session volume, so after any applied level Off alerts stay attenuated.
- Action / assignment: 2026-11-30 DEV-2: the sink remembers in-process that it applied a level; when it then sees Off, it sets the session volume to 1.0 once and forgets. Off from the start never touches the session. Document the limitation that a switch to Off made while the tray is not running (or across a tray restart) keeps the last applied volume until the Volume Mixer slider is reset. Update README and the doctor Off text accordingly.
- Duplicate of: canonical (ANALYSIS-004 is its duplicate).
- Deferral: none.
- User decision: not needed (clear fix inside agreed acceptance).

### QA-002: Capability matrix row claims plain Supported while audible and live acceptance are unverified

- Sources and evidence: qa-001.md QA-002.
- Required behavior: AGENTS.md honest capability matrix; tasks 1.1, 3.1, 5.2 unverified.
- Triage: blocking for honesty.
- Action / assignment: 2026-11-30 DEV-2: qualify the matrix row and doc row for both providers as implemented with audible/live verification pending (formula approximate, SAPI session unverified), until maintainer acceptance is recorded in evidence/.
- Duplicate of: none. Deferral: none. User decision: not needed.

### QA-003: Doctor Off/muted/unreadable branches and sink failure logging have no executed test

- Triage: suggestion; deferred follow-up per severity gate. Reconsider if those branches change.

### ANALYSIS-001: Core Audio enumerator/device interop duplicated from the microphone probe

- Triage: suggestion; deferred follow-up (touches the microphone probe; no behavior gain). Reconsider on the next Core Audio change.

### ANALYSIS-002: Two endpoint activations per playback

- Triage: suggestion, unmeasured performance hypothesis; deferred. DEV-2 may merge read+set into one lookup only if it falls out naturally from the ANALYSIS-003 fix.

### ANALYSIS-003: Failure contract duplicated and narrower than possible interop exceptions

- Triage: the escaping-exception part can end the audio worker and the tray, breaking spec "Volume cannot be read or applied" (alert still plays); orchestrator raised that part to a blocking warning. The duplication part stays a deferred suggestion.
- Action / assignment: 2026-11-30 DEV-2: contain failures inside `WindowsVolume` with the microphone probe's broad filter (`not OutOfMemoryException or StackOverflowException`), returning a short sanitized reason used by both sink log and doctor; keep the log code and doctor wording.

### ANALYSIS-004: Off keeps last applied per-app volume

- Duplicate of QA-001; retained for history.

### ANALYSIS-005: Test rows repeat policy; doctor test runs the real microphone probe

- Triage: suggestion; deferred follow-up. Reconsider when those tests are next edited.

### USER-001: Simple ratio plays alerts louder than the target

- Sources and evidence: maintainer listening test and notes (manual-001: "we get % from master level, not the normalized value"); silent endpoint sweep probe-002; Microsoft docs: endpoint scalar is audio-tapered, session volume is linear amplitude.
- Required behavior: spec "Alert loudness": heard as loud as the device with its slider at min(target, master).
- Triage: blocking; e.g. level 50% at master 100% applied 0.5 (-6 dB) while the slider at 50% is -10.5 dB.
- Action / assignment: 2026-12-01 DEV-3: SessionLevel returns min(1, (target/master)^1.75); update the theory's expected values, doctor scope text, capability matrix reason, README and compatibility text (dB-matched on the measured Windows curve, approximate where the taper differs).
- 2026-12-01 DEV-3 result: formula with named exponent 1.75, theory and doctor row updated, texts updated (matrix stays Unverified); format, Release build and 55 targeted tests passed; also normalized line endings in MicrophoneDiagnosticsTests.cs.
- 2026-12-01 QA-3 ([qa-003](qa-003.md)): formula matches probe-002 (0.2973 vs 0.298; 0.4806 vs 0.482), texts consistent, no new findings; full suite 1857 passed, 1 known flaky Codex runtime test failed (not rerun). manual-001 labeled pre-fix.
- 2026-12-01 AN-3 ([analysis-003](analysis-003.md)): fixed exponent fits probe-002 within 0.25 dB for every preset (old ratio up to +14.75 dB); right trade-off over an endpoint dB read; texts consistent. Code verified; audible confirmation is the next maintainer round (manual-002).
- 2026-12-01 maintainer round 2 ([manual-002](../evidence/manual-002.md), 0.1.9060): level 50% at master 100/76% matched the reference, 35% followed the master, Off matched; speech matched tone; tray, live Claude Code / Codex / mixed, Mute, Voice and microphone checks passed. USER-001 verified.
- Also observed in manual-001: Off at master 50% was heard "louder" than the identical reference (the session was already 1.0 from the previous case); treated as comparison noise, rechecked in the next listening round.

### ANALYSIS-031: Evidence path for the exponent is change-relative

- Triage: suggestion; deferred to the archive step (name the change in the code comment, link the archived probe-002 path in docs/compatibility.md).

### ANALYSIS-041: Evidence references break at archive

- Narrows ANALYSIS-031 (verified for the present state by AN-4). Triage: suggestion; at archive, rewrite the three `docs/compatibility.md` references and the `NotificationVolume.cs` comment to the dated archive path (routed to the developer as a docs-only fix with light reviews).

### Process notes

- 2026-11-30: AN-1 report write refused by the client ("Subagents should return findings as text"); orchestrator saved the returned text verbatim with a header.
- 2026-11-30: QA-1 ran the full suite twice (one-run rule); 5 unrelated, varying Codex runtime process test failures, new tests passed.
- 2026-11-30: QA-2 verified QA-001 and QA-002 (source and docs); AN-2 verified the blocking part of ANALYSIS-003; no new findings. Target diff=6cf14e4f2ab0 untracked=5/91691529e1ec. QA-2 full suite: 1857 passed, 1 unrelated flaky Codex runtime process test failed (not rerun). AN-2 report write refused; orchestrator saved the returned text.
- 2026-12-01: AN-3 report write refused ("Subagents should return findings as text"); orchestrator saved the returned text as analysis-003.md.
- 2026-12-01: AN-4 report write refused (same message); orchestrator saved the returned text as analysis-004.md.

## Completion assessment

- 2026-11-30: not complete. Code, docs and automated checks are done and reviewed. Open: task 1.1 measurement (formula ships as the documented approximate fallback), 3.1 audible check, 4.1 tray UI check, 5.2 live Claude Code / Codex / mixed acceptance. All need the maintainer. Capability matrix stays Unverified until recorded in evidence/. Not committed.
- 2026-12-01: complete. Target diff=7634e4ef3924 untracked=4/47c68770d2d2: QA-4 format, Release build and full suite 1858/1858 passed, hygiene passed; AN-4 consistent. Maintainer acceptance in evidence/manual-002.md (0.1.9060) covers audible levels, Off, speech, tray, live Claude Code / Codex / mixed, Mute, Voice and microphone. Capability matrix Supported for both providers. USER-001, QA-001, QA-002, ANALYSIS-003 (blocking part), ANALYSIS-031 verified; QA-003, ANALYSIS-001, -002, -003 (duplication), -005 deferred; ANALYSIS-041 at archive. Commit: see git log of this branch.
- 2026-12-01: implementation committed as 107c14f. Archived to openspec/changes/archive/2026-12-01-add-notification-volume-level; main spec openspec/specs/notification-volume/spec.md created from the ADDED requirements (openspec validate --specs passed). ANALYSIS-041 assigned to DEV-5.
- 2026-12-01: ANALYSIS-041 verified by QA-5 and AN-5 (links resolve, no stale path; build and 22 targeted tests passed). AN-5 report write refused; orchestrator saved the returned text. Archive commit follows on this branch, then merge to main.
