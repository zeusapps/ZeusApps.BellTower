# Findings: fix-null-process-hook-identity

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.332
- Session identity: Claude Code main session that proposed this change on 2026-11-27
- Since (UTC): 2026-11-27T18:37Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-001 | developer | Claude Code 2.1.332 / claude-sonnet-5-5 (role default) | none: role default | Tasks 1.1 to 5.1 on baseline `b187a3f` (branch `fix-null-process-hook-identity`) | evidence/implementation-001.md | none | returned partial; identity `head=b187a3f baseline=b187a3f files=28 diff=365b78fc676b untracked=5/bf3b886ed36f` |
| DEV-002 | developer (same agent) | Claude Code 2.1.332 / claude-sonnet-5-5 (role default) | none: role default | Design correction to decision 1 (Claude managed process-less capture is not a placeholder); revert the baseline-test edits | evidence/implementation-002.md | none | returned done; superseded by DEV-003 (fix cycle 1 for ANALYSIS-001 to -003, evidence/implementation-003.md, returned done; target `diff=fd20a9bcedde untracked=5/73a7800ea745` on baseline `6033dac`); identity `head=b187a3f baseline=b187a3f files=25 diff=07fc9657fa2b untracked=5/9594d2f9a421` (confirmed by orchestrator) |
| QA-001 | qa | Claude Code 2.1.332 / role default | none: role default | Implementation 002 target `diff=07fc9657fa2b untracked=5/9594d2f9a421`, including one `faults-and-rollback` run | reports/qa-001.md | QA-001 through QA-099 (unused) | returned; resolved model claude-sonnet-5-5 |
| ANALYSIS-001 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | Implementation 002 target `diff=07fc9657fa2b untracked=5/9594d2f9a421` | reports/analysis-001.md (saved verbatim by the orchestrator after a refused write) | ANALYSIS-001 through ANALYSIS-099 (001 to 006 used) | returned; resolved model claude-opus-5-5 |
| ANALYSIS-002 | code-analyzer (same agent) | Claude Code 2.1.332 / claude-opus-5-5 (role default) | none: role default | Recheck of ANALYSIS-001 to -003 on `6033dac` `diff=fd20a9bcedde untracked=5/73a7800ea745` | reports/analysis-002.md (saved verbatim by the orchestrator after a refused write) | ANALYSIS-100 through ANALYSIS-199 (100, 101 used) | returned |
| QA-002 | qa (same agent) | Claude Code 2.1.332 / role default | none: role default | Recheck plus regression on the same target; no harness re-run | reports/qa-002.md | QA-100 through QA-199 (unused) | returned; resolved model claude-sonnet-5-5 |

Allocation, reservation, and ownership rules are in the [orchestrator workflow](../../../../.agents/workflows/openspec-delegation.md); this table records them.

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 2.1, 2.2; Conversation and running attachment identity | warning | yes: an agreed scenario fails on the resume path (a later identified hook must upgrade) | verified | developer (DEV-003) | [analysis-002](analysis-002.md), [qa-002](qa-002.md) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 4.2; design Migration Plan | warning | yes for the documentation only (user decision: no behaviour change) | verified | developer (DEV-003) and orchestrator (design) | [analysis-002](analysis-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 1.1; Recoverable attachment health | warning | yes: spec and code disagreed; user decision option (a), docs and spec only | verified | orchestrator (spec) and developer (DEV-003, docs) | [analysis-002](analysis-002.md) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 1.1, 3.1 | suggestion | no | deferred (severity gate) | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 5.1 | suggestion | no | deferred (severity gate) | unassigned | n/a |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 3.1 | suggestion | no | deferred (severity gate) | unassigned | n/a |
| ANALYSIS-100 | [analysis-002](analysis-002.md) | 2.1; Recoverable attachment health; design decision 2 | warning | yes: the normative text contradicted the tested rule | resolved by an orchestrator artifact edit (spec exception sentence, new scenario "Resume hook misses the process", design table row); `openspec validate --strict` passed | orchestrator | artifact edit 2026-11-27; no code |
| ANALYSIS-101 | [analysis-002](analysis-002.md) | 4.2 | suggestion | no | deferred (severity gate): the nested-agent limitation line could say "any Bell Tower-launched session"; destination `docs/follow-ups.md` | unassigned | n/a |

QA-001 and QA-002 returned with no findings.

## Finding details and history

### ANALYSIS-001: a resume hook with no process revives the ended direct attachment

- Required behavior: a resumed conversation whose resume hook cannot identify the process must be upgraded by its later identified hook (spec: "Plain launch whose first hook misses the process" and "Bell Tower launch whose first hook misses the process", applied to a resumed run).
- Triage: blocking. The fix the analyzer proposes is in scope: in the shared reducer, deliver a placeholder `Register` to the current direct attachment only while the session is not ended and the source is not `resume`. The preservation risks (same-run `compact`/`clear` keeps waits; replay of old observations; causal order) become acceptance for the fix.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-27 | none | reported | orchestrator | analysis-001, probe 1, both providers |
| 2026-11-27 | reported | assigned | orchestrator | DEV-003, fix cycle 1: the minimal reducer condition, with matched tests |
| 2026-11-27 | assigned | awaiting-verification | developer | evidence/implementation-003.md; rechecks QA-002 and ANALYSIS-002 |

### ANALYSIS-002: rollback replay undoes an upgrade

- Required behavior: the docs and the Migration Plan state the actual rollback behaviour.
- Triage: the docs correction is blocking. Keeping upgrades across a rollback would need old readers to understand the new fields, which is a protocol change this change excludes. Recommendation to the user: document it as a known manual-rollback limitation (recovery: resume or restart the conversation).

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-27 | none | reported | orchestrator | analysis-001, probe 2 (a simulation, not a 0.1.11 binary run) |
| 2026-11-27 | reported | assigned (docs only) | user | User decision: option A, document it and change no behaviour. The user never rolls back (dev builds locally, released versions elsewhere), and the worst case is ignored events until the conversation restarts. One short known-limitation line in the Migration Plan, `docs/compatibility.md` and the pending release notes is enough. |

### ANALYSIS-003: process-less Claude Bell Tower capture versus the spec's parity sentence

- Required behavior: the spec and the implementation agree, and any provider difference is explained.
- Triage: a scope decision for the user.
  - Option (a), recommended: scope the spec sentence to captures the shared policy fails closed. Record the nested-Claude case (a nested agent inheriting `att-` whose first hook has no process stalls, as in 0.1.11) as a known limitation in the capability matrix, with a follow-up.
  - Option (b): add a bounded upgrade from the inherited identifier to the nested agent's own identifier.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-27 | none | awaiting-user-decision | orchestrator | analysis-001; pre-existing in 0.1.11 |
| 2026-11-27 | awaiting-user-decision | assigned (docs only) | user | Option (a). The orchestrator amended the spec sentence: fail-closed captures only, the Claude Bell Tower launch keeps its identity, and the providers differ only by whether they can share a backend. DEV-003 adds a known-limitation line to the capability matrix and `docs/follow-ups.md`. |

### ANALYSIS-004, -005, -006 (suggestions)

- Deferred by the severity gate, with follow-up destination `docs/follow-ups.md` at archive. Reconsider ANALYSIS-006 if the launch palette reservation causes visible color repeats.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-27 | none | deferred | orchestrator | analysis-001 |

## History

- 2026-11-27: Change proposed and committed on branch `fix-null-process-hook-identity` (`b187a3f`). User decisions: not tied to a release; task 6.3's installed check covers the normal path only, with the null-process start covered by the harness; the palette guard uses a new optional palette-origin marker. DEV-001 assigned for tasks 1.1 to 5.1.
- 2026-11-27: DEV-001 returned partial. Build, full suite (three flakes passed on retry) and format passed; harness `faults-and-rollback` ran once with 173 of 177 checks, all null-process checks passing for both providers and mixed. The 4 failures were Codex `upgrade` and `reupgrade` candidate checks declared as expected failures for the 0.1.11 limitation, which the product now fixes. The harness was then flipped to required pass and not re-run; QA will run it once on the final target. Orchestrator triage of the developer's limitations:
  - Limitation 3: a regression caused by design decision 1. A process-less Claude Bell Tower capture lost its launch palette and launch-shell ending, and four baseline tests had been changed to hide it. Decision 1 and task 1.1 amended (a direct capture with a launch identifier is not a placeholder). DEV-002 assigned to correct this and revert the test edits.
  - Limitation 2: the presentation mark on the identity accepted as a deviation, recorded in decision 3. A conversation already open from 0.1.11 recovers without launch presentation.
  - Limitations 4 and 5 left to the reviewers.
- 2026-11-27: DEV-002 returned done; orchestrator confirmed identity `diff=07fc9657fa2b untracked=5/9594d2f9a421`. QA-001 and ANALYSIS-001 started on it. Both ended early on the account's weekly usage limit (HTTP 429, resets 2026-11-30 22:00 Europe/Warsaw; Claude Code 2.1.332, role-default models). No report was written, the QA harness run had not started, no harness processes remain, and the target identity is unchanged after the stop. Both assignments are paused, their reservations kept (qa-001.md, analysis-001.md, QA-001 to -099, ANALYSIS-001 to -099), and the next step is waiting on the user.
- 2026-11-27: The user reset the limit. QA-001 and ANALYSIS-001 resumed in their existing agents, with the same assignments and the target identity reconfirmed unchanged.
- 2026-11-27: ANALYSIS-001 returned on the unchanged target. The client refused its report write, so the orchestrator saved the text verbatim with the fallback header. Three warnings (ANALYSIS-001 to -003) and three suggestions (-004 to -006, deferred). The fix cycle waits for QA-001. ANALYSIS-002's behaviour question and ANALYSIS-003 went to the user.
- 2026-11-27: QA-001 returned on the unchanged target, with no findings.
  - Checks: build passed; the full suite passed (four known flaky tests passed on retry, none of them Placeholder tests); format passed; hygiene passed; the baseline tests are unchanged from `b187a3f`.
  - `faults-and-rollback` run `20261127-210619`: 177/177, including the Claude Code, Codex and mixed null-process checks and the Codex `wait-plain` checks that are now required to pass.
  - QA observation, consistent with ANALYSIS-001: the reducer applies every placeholder observation under the session's current attachment, whatever that binding is.
  - QA noted a process slip of its own: it spawned a no-op helper agent, which made no reads or writes.
  - The fix cycle waits for the user's decisions on ANALYSIS-002 and -003, so that one cycle covers ANALYSIS-001 to -003.
- 2026-11-27: User rules, now in `.agents/roles/project-facts.md` under "Scope of robustness":
  - one user, who never rolls back and restarts sessions after every update;
  - no code for update or rollback survival;
  - the simplest fix first.

  ANALYSIS-002 is to be documented only, and ANALYSIS-003 takes option (a) with the spec amended. DEV-003 assigned as fix cycle 1 for ANALYSIS-001 (code) and -002/-003 (docs). The user also asked for a later simplification review of the existing code, outside this change.
- 2026-11-27: DEV-003 returned done.
  - Checks: build, the affected tests, the full suite (one retry: `ReminderPlaybackTests.ActualWindowsSourceDuringMixedToneCancelsStaleReminderSpeechAndKeepsOrdinaryTone`) and format all passed.
  - During its run, a tray started by a test locked the Release build. The developer stopped it with `exit --data-dir` against that disposable test directory; the user's installation was not touched.
  - The orchestrator corrected the design Migration Plan for ANALYSIS-002, and committed its handoff and project-facts edits as `6033dac`.
  - New implementation target: `head=6033dac baseline=6033dac files=25 diff=fd20a9bcedde untracked=5/73a7800ea745`.
  - QA-002 assigned as a recheck plus regression, with no harness re-run (177/177 on implementation 002, and the reducer change is covered by unit tests). ANALYSIS-002 assigned as a recheck of ANALYSIS-001 to -003.
- Reservations: `reports/qa-002.md` with QA-100 to -199, and `reports/analysis-002.md` with ANALYSIS-100 to -199.

- 2026-11-27: ANALYSIS-002 (recheck) returned; the client refused the write, so the orchestrator saved it verbatim. It verified ANALYSIS-001 (probes: resume, crashed-run resume, same-run compact/clear/startup, causal out of order; both providers) and ANALYSIS-002/-003 (docs). It raised ANALYSIS-100 (the spec and design text lagged the resume fix), which the orchestrator resolved by editing the artifacts (strict validation passed), and ANALYSIS-101 (suggestion, deferred).
- 2026-11-27: QA-002 returned on the unchanged target `diff=fd20a9bcedde untracked=5/73a7800ea745`, with no findings. ANALYSIS-001 to -003 verified. Checks: build passed; 117/117 Placeholder and CapabilityMatrix tests; full suite passed (three known flaky tests passed on retry); format and hygiene passed. The harness was not re-run, by instruction; its last run was 177/177 on implementation 002, before the reducer change. Tasks 1.1 to 5.1 and 6.1 to 6.2 checked off.

- 2026-11-28: Task 6.3, installed check, with user authorization. The orchestrator packaged and installed dev build `0.1.9034 dev 6033dac dirty` through `install-dev-build` (Preflight, then Switch; tray restarted and confirmed; selection previously `0.1.9033`). The user ran a Bell Tower-launched Codex conversation and a plain Claude Code conversation at the same time and used one permission prompt in each: both waits appeared on separate chips and cleared after approval, and the Codex launch name and color were shown. Result: passed (installed native trial, user-observed). Rollback is available from the Switch operation record under `artifacts/dev-builds/operations/`.

- 2026-11-28: Archived by user request. Delta spec `session-tracking` synced to the main spec (two modified requirements; `openspec validate --specs --strict` passed). Deferred suggestions ANALYSIS-004, -005, -006 and -101 recorded in `docs/follow-ups.md` under "Null-process hook identity". Merged to `main` locally, not pushed.

## Completion assessment

- Current QA / analysis reports: [qa-002](qa-002.md) and [analysis-002](analysis-002.md) on `6033dac` `diff=fd20a9bcedde untracked=5/73a7800ea745`; [qa-001](qa-001.md) holds the 177/177 harness run on implementation 002.
- Required acceptance: satisfied for tasks 1.1 to 6.3. Task 6.3 passed on installed dev build `0.1.9034` on 2026-11-28 (normal path, both providers at once).
- Findings:
  - verified: ANALYSIS-001, -002, -003;
  - resolved by an orchestrator artifact edit: ANALYSIS-100;
  - deferred suggestions: ANALYSIS-004, -005, -006, -101;
  - no QA findings.
- Nonblocking follow-ups: ANALYSIS-004 to -006 and -101, which go to `docs/follow-ups.md` at archive.
- Evidence gaps / provider restrictions: the null-process start is reproducible only in the harness (user decision); the harness has not run after the ANALYSIS-001 reducer change, which is covered by unit tests and probes for both providers.
- Commit: planning `b187a3f`, orchestrator docs `6033dac`, implementation and change records `a3fbd56` (2026-11-28, after task 6.3; hygiene search over the change folder and changed docs passed). Not pushed.
- OpenSpec task reconciliation: tasks 1.1 to 6.3 verified.
