# Findings: fix-clear-inherited-title

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.334
- Session identity: claude:dcbd6414-c2cc-4b20-852a-6ba86e89aa64
- Since (UTC): 2026-12-02T19:10:37Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code 2.1.334 / claude-sonnet-5-5 | none: role default | 1.1-4.1, 5.1; baseline 7e3da0d | reports/codex-probe.md | n/a | returned (partial: 5.1 failures, see note) |
| QA-1 | qa | Claude Code 2.1.334 / claude-sonnet-5-5 | none: role default | 2.1-4.1 spec delta; identity head=7e3da0d diff=ae8ee4669dc0 untracked=1/5e6b5886cc09 | reports/qa-001.md | QA-001..QA-020 | returned |
| AN-1 | code-analyzer | Claude Code 2.1.334 / claude-opus-5-5 | none: role default | same target as QA-1 | reports/analysis-001.md (saved by orchestrator: native write refused) | ANALYSIS-001..ANALYSIS-020 | returned |
| DEV-2 | developer | Claude Code 2.1.334 / role default | none: role default | fix ANALYSIS-001 | src/BellTower/Core/NativeNamePolicy.cs, src/BellTower/Sessions/IdentityHistoryReader.cs | n/a | returned |
| AN-2 | code-analyzer | Claude Code 2.1.334 / claude-opus-5-5 | none: role default | recheck ANALYSIS-001 + regression; diff=a4d8a5e2b734 | reports/analysis-002.md (saved by orchestrator: native write refused) | ANALYSIS-006..ANALYSIS-010 (unused) | returned |
| DEV-3 | developer | Claude Code 2.1.334 / role default | none: role default | task 3.4 (user-approved scope addition 2026-12-02 after live acceptance: bounded wait at cleared Claude start); baseline 2605b07 | src/BellTower.Protocol, src/BellTower.Ingress, src/BellTower, tests | n/a | returned |
| QA-2 | qa | Claude Code 2.1.334 / claude-sonnet-5-5 | none: role default | 3.4; head=2605b07 diff=c6877e215a7e | reports/qa-002.md | QA-021..QA-040 | returned |
| AN-3 | code-analyzer | Claude Code 2.1.334 / claude-opus-5-5 | none: role default | 3.4; same target | reports/analysis-003.md (saved by orchestrator: native write refused) | ANALYSIS-021..ANALYSIS-040 | returned |

Note DEV-1 5.1: the developer's full run in the main checkout had 3-4 process-test failures (SwitchProcessTests, PowerShellModuleTests). The orchestrator reproduced the 3 SwitchProcessTests failures in the main checkout only. In a clean worktree at 7e3da0d with the same diff applied, the filtered tests pass 11/11, and the full suite passes 1998/1998 plus the VS Code tests. The failures come from the main checkout's environment (build output state), not from the change.

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 3.3 / Cleared conversations do not inherit a native user title (Codex) | suggestion | no: severity gate | deferred | unassigned | n/a |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 2.2, 3.1, 3.3 / design decision 2 | warning | yes: duplicated provider policy breaks the agreed parity rule (AGENTS.md, one shared policy) | verified | DEV-2 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 2.3 | suggestion | no: severity gate | deferred | unassigned | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 3.3 / design decision 4 | suggestion | no: severity gate | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 3.1 | suggestion | no: severity gate | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 3.1 tests | suggestion | no: severity gate | deferred | unassigned | n/a |
| QA-021 | [qa-002](qa-002.md) | 3.4 | suggestion | no: severity gate | deferred | unassigned | n/a |
| QA-022 | [qa-002](qa-002.md) | 3.4 | suggestion | no: severity gate; duplicate of ANALYSIS-021 | duplicate | unassigned | n/a |
| ANALYSIS-021 | [analysis-003](analysis-003.md) | 3.4 / design decision 7 | suggestion | no: severity gate | deferred | unassigned | n/a |
| ANALYSIS-022 | [analysis-003](analysis-003.md) | 3.4 tests | suggestion | no: severity gate | deferred | unassigned | n/a |
| VALIDATE-001 | Validate run 46972660477 | merge gate | critical | yes: red Validate blocks merge; user chose to fix within the change (2026-12-02) | verified | DEV-4 | [qa-003](qa-003.md), [analysis-004](analysis-004.md), Validate run 46975035656 green on 4bafd5e |

## Finding details and history

### QA-001: Codex start window may close before the runtime read

- Sources and evidence: [qa-001](qa-001.md)
- Required behavior: Codex carried-over name is inherited (spec delta, scenario "Codex conversation cleared").
- Triage: suggestion. Codex carry-over itself is unverified (reports/codex-probe.md), so the risk is hypothetical. Severity gate: no fix round.
- Action / assignment: none.
- Duplicate of: none
- Deferral: reconsider if live acceptance 5.2 or later use shows a Codex cleared or `/new` thread carrying its name over and pausing sync.
- User decision: not needed
- Verification: n/a

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | deferred | orchestrator | severity gate; reconsideration condition above |

### ANALYSIS-001: Released-name rule written twice with different guards

- Sources and evidence: [analysis-001](analysis-001.md#analysis-001-the-released-name-rule-is-written-twice-with-different-guards)
- Required behavior: one shared released-name rule for both providers (design decision 2, AGENTS.md parity).
- Triage: blocking; small clear fix within scope.
- Action / assignment: DEV-2, a single Core predicate used by `Conflict` and `IdentityHistoryReader.Merge`, without the `ClearedStart` guard; recheck by the analyzer.
- Duplicate of: none
- Deferral: none
- User decision: not needed
- Verification: analyzer, identity diff=a4d8a5e2b734, [analysis-002](analysis-002.md#re-verification), verified

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | assigned | orchestrator | DEV-2 |
| 2026-12-02 | assigned | awaiting-verification | DEV-2 | single `NativeNamePolicy.Released` predicate |
| 2026-12-02 | awaiting-verification | verified | orchestrator | analysis-002 re-verification |

### ANALYSIS-002 to ANALYSIS-005: optional tightenings

- Sources and evidence: [analysis-001](analysis-001.md)
- Triage: suggestions; severity gate, no fix round.
- Deferral: ANALYSIS-003 and ANALYSIS-004 are reconsidered with task 5.2 live data (Codex carry-over and the first-read timing; the head offset of the first user record, which was line 8 in the observed cleared transcript, well under 32 KB). ANALYSIS-002 and ANALYSIS-005 are follow-ups only if the user asks.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | deferred | orchestrator | severity gate |

### QA-021, QA-022, ANALYSIS-021, ANALYSIS-022: task 3.4 suggestions

- Sources and evidence: [qa-002](qa-002.md), [analysis-003](analysis-003.md)
- Triage: suggestions; severity gate, no fix round. QA-022 duplicates ANALYSIS-021 (the new session is presented last in a pass).
- Deferral: ANALYSIS-021 is reconsidered with the 5.2 live retest: act only if cleared titles still arrive at the next prompt with the usual number of sessions. QA-021 (full wait with no tray or sync off) is a rare path, recorded as a known limitation. ANALYSIS-022 only on user request.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | deferred / duplicate | orchestrator | severity gate |

### VALIDATE-001: Codex hook probe endpoint shutdown race fails packaged update acceptance

- Sources and evidence: Validate run 46972660477 on 24cc673, step "Packaged session-preserving update acceptance": `ObjectDisposedException` from `HttpResponseStream.WriteAsync` in the probe serve loop, rethrown by `ProviderHookProbe.ProbeEndpoint.Stop` (only `HttpListenerException` is caught).
- Required behavior: setup's Codex hook probe shuts down its endpoint without failing.
- Triage: pre-existing race outside the change's code, blocking the merge. User decision 2026-12-02: fix within this change.
- Action / assignment: DEV-4.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | assigned | orchestrator | user chose to fix within the change |
| 2026-12-02 | assigned | awaiting-verification | DEV-4 | `Stop()` also catches ObjectDisposedException and IOException; qa-003 and analysis-004 found no issues; closure needs a green Validate |
| 2026-12-02 | awaiting-verification | verified | orchestrator | Validate run 46975035656 passed on 4bafd5e |

## Completion assessment

- Current QA / analysis reports: [qa-001](qa-001.md) (target diff=ae8ee4669dc0; the later change is limited to ANALYSIS-001 and was regression-checked in [analysis-002](analysis-002.md)), [analysis-001](analysis-001.md), [analysis-002](analysis-002.md) (target diff=a4d8a5e2b734)
- Required acceptance: fixture and test acceptance satisfied for both providers; Claude live acceptance passed (user, 0.2.9002); Codex live acceptance unverified. Full suite passes in a clean worktree; one intermittent DataLock lock timeout in a PowerShell process test passed on rerun. Task 5.2 live acceptance pending (needs dev-build install authorization).
- Findings: 1 verified (ANALYSIS-001); 5 deferred suggestions (QA-001, ANALYSIS-002..005); none open blocking.
- Nonblocking follow-ups: QA-001 and ANALYSIS-003/004 reconsidered with 5.2 live data; ANALYSIS-002/005 only on user request.
- Evidence gaps / provider restrictions: Codex carry-over on clear or `/new` is unverified (source inspection only, codex-cli 0.172.0; [codex-probe](codex-probe.md)); the matrix says Unverified.
- Commit: 2605b07, d837c0a, 24cc673, 4bafd5e on branch fix-clear-inherited-title; Validate run 46975035656 green on 4bafd5e (run 46972660477 on 24cc673 failed: VALIDATE-001, fixed)
- OpenSpec task reconciliation: 1.1 to 4.1 (including 3.4 via qa-002 and analysis-003) and 5.1 verified by reports; 5.2 open. 5.2 first round on dev build 2605b07: the carried-over title was ignored and the name followed work, but one cleared start kept the old title until a prompt, which led to task 3.4. Second round on dev build 0.2.9002 (d837c0a): the user confirmed Claude `/clear` behaviour is good (title replaced at the cleared start, name follows later work). Codex live trial and a simultaneous Claude+Codex trial were not performed: unverified.
