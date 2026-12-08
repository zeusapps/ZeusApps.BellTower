> Saved verbatim by the orchestrator. Reviewer: code-analyzer (ANALYSIS-2), Claude Code 2.1.339, subagent mode, claude-opus-5-5. No write was attempted this time: the client refused the same write for [analysis-001](analysis-001.md) with `Subagents should return findings as text, not write report files. Include this content in your final response instead.`

# Analysis report: fix-intermittent-ci-tests / 002

## Review target

- Reviewer / role: ANALYSIS-2 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code / 2.1.339 / subagent / claude-opus-5-5
- Date: 2026-12-08T20:58Z
- Change root / assignment: `openspec/changes/fix-intermittent-ci-tests` / ANALYSIS-2 (recheck)
- Task and requirement references: tasks 1.2 and 1.3 in [tasks.md](../tasks.md); decisions 2 and 3 in [design.md](../design.md)
- Scope and relevant neighboring paths: the corrections in `tests/BellTower.Tests/Tray/AudioQueueTests.cs` and `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs`, and the product code they exercise
- Baseline commit: 78206bf
- Implementation identity: `Summary: head=78206bf baseline=78206bf files=7 diff=8415d6a65573 untracked=0/e3b0c44298fc`. Tracked diff SHA-256 `8415d6a65573b70b4dfbb128911ccec06c63e615d53afe3718514ed3d96953ba`.
- Before/after identity: identical summary line after the analysis.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md); ANALYSIS-001 and ANALYSIS-002

## Analysis performed

All probes ran in a disposable scratch copy of the target, which was built in Release and deleted afterwards. They called the repository's own test methods. For each corrected test, a control copy had the earlier configuration restored, to show that the injected stall was strong enough to cause the original failure.

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Audio test | A sleep inserted just before `allQueued.Set()`; one run each at 0, 600 and 4000 ms | Corrected: passed all three. Control with the `IsFresh` clause: passed at 0 ms, failed at 600 and 4000 ms with `Sequence contains more than one element` | Corrected; the control gives the exact CI message |
| Stalled backend, name service | Thread pool capped at 24 workers and filled with sleeping work items for at least 4 s, starting 100 ms into the test; 6 runs each | Corrected: 6 of 6 passed. Control: 2 of 6 failed with the generic connection status | Corrected |
| Stalled backend, permission pump | Same method; 6 runs each | Corrected: 6 of 6 passed. Control: 4 of 6 failed with `Failures` 0 instead of 1 | Corrected |
| Proof of starvation | A 100 ms timer started with each block | It ran after 4001 to 4016 ms in the blocked runs, and every blocked test took at least 4.1 s, against about 0.4 s unblocked when warm | The pool was really blocked past the 3 s limit |
| Regressions from the corrections | Source reading | See the assessment | None found |
| Full suite, format | Not performed | Assigned to QA | Not applicable |

## Findings

**No findings.** No new IDs were used.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | diff=8415d6a65573 | The corrected test passes with 600 ms and 4 s stalls; the control fails with both | verified |
| ANALYSIS-002 | diff=8415d6a65573 | Both corrected tests pass 12 of 12 runs with the pool blocked for 4 s; the controls fail 6 of 12 | verified |

## Assessment and limitations

- **ANALYSIS-001:** the predicate has no real-time limit left except the 25 s gate. The test still checks its subject: the recent input during the tone sets `IdleFor` to zero, which cancels the speech and keeps the tone. The assertions are unchanged.
- **ANALYSIS-002:** the 0.3 s handshake budget still ends the open, so the tests still check a recorded transport timeout and the backoff after it. The corrected comments match the code.
- **Regressions:** none found. The corrections are in test code only. A failing connect could now take up to 25 s to report, which affects only a failing run.

Measured and inferred:

- Measured: the results above, with an injected sleep for the audio test and a blocked thread pool for the two services.
- Inferred: that CI stalls behave like these. How often CI stalls was not measured. A stall near or above the 25 s deadline could still fail these tests, which is the suite's accepted limit.
- Inferred from source: the benefit of the longer connect budget alone. The probe blocked the pool after the test had started and did not isolate a slow connect.

The probes created no CPU load beyond one single-node scratch build. ANALYSIS-003, ANALYSIS-004 and ANALYSIS-005 were not reviewed again, as assigned.
