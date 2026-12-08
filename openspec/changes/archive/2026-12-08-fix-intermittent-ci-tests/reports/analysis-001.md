> Saved verbatim by the orchestrator because the client refused the reviewer's write. Reviewer: code-analyzer (ANALYSIS-1), Claude Code 2.1.339, subagent mode, claude-opus-5-5. Refusal: `Subagents should return findings as text, not write report files. Include this content in your final response instead.`

# Analysis report: fix-intermittent-ci-tests / 001

## Review target

- Reviewer / role: ANALYSIS-1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code / 2.1.339 / subagent / claude-opus-5-5
- Date: 2026-12-08T20:41Z
- Change root / assignment: `openspec/changes/fix-intermittent-ci-tests` / ANALYSIS-1
- Task and requirement references: tasks 1.1, 1.2, 1.3, 2.1, 3.1 in [tasks.md](../tasks.md); decisions 1 to 4 in [design.md](../design.md)
- Scope and relevant neighboring paths: the 7 changed files; `AudioQueue.cs`, `UserIdleSnapshot.cs`, `CodexRuntimeOpener.cs`, `CodexConnection.cs`, `CodexSharedAccess.cs`, `CodexSharedTransport.cs`, `ICodexTransport.cs`, `CodexAccessStatus.cs`, `TrayApplication.cs`, `CodexStandInServer.cs`
- Baseline commit: 78206bf
- Implementation identity: `Summary: head=78206bf baseline=78206bf files=7 diff=2d7202488ec4 untracked=0/e3b0c44298fc`. Manifest: 7 modified files, none untracked. Tracked diff SHA-256 `2d7202488ec44808350e1e80e182b9e01cd268ec15c25ae4f59010e4a90d5a23`.
- Before/after identity: identical summary line after the analysis.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Production behavior | Read all construction sites of both services | `NativeSyncCommand.cs:25`, `NativeNamePump.cs:25` and `TrayApplication.cs` pass no budget | The limit stays 3 s in production; the user's condition is met |
| Seam and duplication | Source reading | Both services already receive one shared `CodexRuntimeOpener` | Adequate, but not the smallest seam (ANALYSIS-003) |
| Audio test race | Scratch probe against the built assemblies, copying the test's predicate and queue setup | With a 600 ms delay before the release: 2 plays instead of 1 | The test still races (ANALYSIS-001) |
| Stalled-backend race | Scratch probe: `CodexNameService` against the silent stand-in, with the thread pool blocked by sleeping work items for 4 s (no CPU load) | Default 3 s caller: 3 of 4 runs gave the wrong status. 25 s caller: 4 of 4 runs were correct | The tests still race (ANALYSIS-002) |
| Audio locking and disposal | Source reading | See the assessment | No problem found |
| Handshake files | Source reading | Write, rename, then read of the final name | The observed race is fixed |
| Parity | Source reading | The limit exists only on the Codex runtime connection | No unexplained gap |
| Build, full suite, format | Not performed | Assigned to QA | Not applicable |

## Findings

### ANALYSIS-001: The fixed audio test still depends on a 500 ms real-time window

- Severity: warning
- Related task / requirement: 1.2, design goal "cannot recur under CI load"
- Locations: `tests/BellTower.Tests/Tray/AudioQueueTests.cs:174-189`
- Observation: the idle snapshot is stamped with the time at the start of the test. The test's own validity predicate then requires `IsFresh(DateTimeOffset.UtcNow, 500 ms)`. If more than 500 ms pass before the worker checks the reminder, the reminder is dropped. Two items remain, which is below the aggregate threshold, so the queue plays them separately. In the probe, a 600 ms delay gave two plays (`ordinary one`, `ordinary two`) with `SpeechCancelled` false for both. Two plays can also produce the CI message "Sequence contains more than one element". The CI failure therefore fits this cause as well as the enqueue race, and only the enqueue race is fixed.
- Proposed improvement and benefit: remove the `IsFresh(...)` clause from the test's predicate and keep `IdleFor >= 5 minutes`. The test's subject is that the queue re-evaluates validity during the tone, and `DuringTone` triggers that by setting `IdleFor` to zero. The clause is test code, so nothing in the product changes, and the test gets shorter.
- Behavior-preservation risks: none found. The product's 500 ms rule is in `TrayApplication.cs:399`, which this test does not call.
- Evidence type: measured result (injected delay); the CI cause itself is an inference
- Verification / measurement plan: with the clause removed, the same 600 ms delay gave one play, `3 sessions waiting`, with speech cancelled. Run the existing test once.
- Relationship: none

### ANALYSIS-002: The two stalled-backend tests keep the 3 s limit that caused the CI failure

- Severity: warning
- Related task / requirement: 1.3, design decision 3
- Locations: `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs:59-61`, `:365`, `:391`, `:410`
- Observation: these tests check that the transport's own 0.3 s budget ends the open as a recorded timeout. They do not test the caller's limit, but they still use its 3 s default. After a stall longer than 3 s, both tokens can have fired. `CodexConnection.Reason` then treats the failure as the caller's cancellation, so the status is the generic one and no failure is recorded. The probe reproduced this in 3 of 4 runs: `unavailable: native metadata connection failed`, `Failures` = 0. The comment at line 59 ("always ends on its own budget ... however busy the machine is") is not true, and the reason in [investigation-001.md](../evidence/investigation-001.md) for leaving these tests alone mixes up the two budgets.
- Proposed improvement and benefit: pass `callerBudget: StandIns.Deadline` at lines 391 and 410 too. Also give `Stalled` a `StandIns.Deadline` connect budget and keep the 0.3 s handshake budget. The silent stand-in completes the WebSocket upgrade and stalls only on `initialize`, so the handshake budget is the one under test. With a connect budget that had already expired before the send, the probe saw `Accepted` = 0, which fails the tests' `Accepted == 1` wait.
- Behavior-preservation risks: none for the product. The tests still end through a real 0.3 s timeout, and the backoff assertions do not change.
- Evidence type: measured result for the caller limit (blocked thread pool, name service only; the pump uses the same connection code). The connect part was measured only with an artificially expired budget.
- Verification / measurement plan: with the 25 s caller limit, 4 of 4 probe runs under the same stall gave `shared backend did not answer in time`, `Failures` = 1, `Accepted` = 1. Run the class once.
- Relationship: ANALYSIS-003 changes where the budget is passed

### ANALYSIS-003: One budget on the shared opener would replace two parameters, two defaults and 16 test edits

- Severity: suggestion
- Related task / requirement: 1.3, design decision 3
- Locations: `src/BellTower/Sessions/CodexNameService.cs:14,17`; `src/BellTower/Sessions/CodexPermissionPump.cs:11,14`; `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs:364-375` and 16 construction sites
- Observation: the 3 s default is written in both services and a third time in `TheConfiguredSharedBudgetIsBelowTheCallersThreeSecondLiteral`. That test compares the shared budget with its own copy, so it would still pass if a service default changed. Its comment is now wrong: it cites `new CancellationTokenSource(TimeSpan.FromSeconds(3))` in both services, and that code no longer exists.
- Proposed improvement and benefit: put the optional budget (default 3 s) on `CodexRuntimeOpener` and let both services read it from there. Both already hold an opener, and the tray gives both the same one. The tests then set it once in the `Opener` helper, and the 16 call-site edits and both new service parameters go away. A smaller alternative is one named 3 s constant next to `CodexTransportBudget.Shared`, used by both defaults and by the test. If neither is taken, correct the comment at lines 370-371.
- Behavior-preservation risks: low. The default must stay 3 s and must still cover open and read together. The approved design names the services' constructors, so moving the parameter needs a design wording update and the orchestrator's decision.
- Evidence type: source observation
- Verification / measurement plan: build and run `CodexSharedRuntimeServiceTests`, `CodexNameTests` and `CodexPermissionTests`.
- Relationship: none

### ANALYSIS-004: The longer caller budget exposes the pump's 5 s freshness window in two tests

- Severity: suggestion
- Related task / requirement: 1.3
- Locations: `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs:321-325`, `:451-460`; `src/BellTower/Sessions/CodexPermissionPump.cs`, `Apply`
- Observation: `Apply` ignores a result older than 5 s. Both tests refresh several conversations in parallel and then call `Apply` with the current time. The 3 s caller limit used to keep the results close together. With 25 s, one slow read can make an earlier result stale, and `NativePermissionPending` is then null instead of true or false.
- Proposed improvement and benefit: take the time before `RefreshAsync` and pass it to `Apply`. The age is then never positive, so the window cannot decide the result.
- Behavior-preservation risks: none. `Apply` uses the time only for this check, and these tests are not about freshness.
- Evidence type: source observation; not reproduced
- Verification / measurement plan: run the two tests once.
- Relationship: none

### ANALYSIS-005: The sweep does not list some short real-time limits on expected success

- Severity: suggestion
- Related task / requirement: 2.1 ("a report lists every candidate as fixed or checked with a reason")
- Locations: `tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs:237-238` (5 s for PowerShell to start and write its PID, inside an 8 s run limit) and `:263` (5 s for the next launch); `tests/BellTower.Tests/Hosts/ConsoleTitleProcessTests.cs:76` (10 s for startup including `Add-Type`) and `:97`, `:141` (3 s each); `tests/BellTower.Tests/Tray/AudioQueueTests.cs:726` (`Inactive()` is stamped once, and `AudioQueue` accepts it for 1 s; this matters where speech is expected, for example lines 100 and 240)
- Observation: a slow process start or a stall over 1 s can fail these tests with no defect. The first two files are the ones whose handshake this change fixed. None of these limits is in the sweep list, and none is known to have failed in CI.
- Proposed improvement and benefit: record them in the investigation as checked and accepted. Where a one-word change is enough, such as the limit for the next launch, use `StandIns.Deadline`. No harness rework is recommended.
- Behavior-preservation risks: in the `cancel: False` row the 8 s run limit is the subject and must stay short.
- Evidence type: source observation; not reproduced
- Verification / measurement plan: none beyond the normal suite.
- Relationship: none

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | not applicable | not applicable | not applicable |

## Assessment and limitations

Answers to the assigned questions:

- **Seam:** the optional parameter is adequate and keeps production behavior. A single budget on the shared opener would be simpler (ANALYSIS-003). The duplicated default has no effect in use today.
- **Remaining races:** the audio test (ANALYSIS-001) and both stalled-backend tests (ANALYSIS-002) can still fail on a stalled machine. ANALYSIS-004 is a less likely case. No fixed test has lost its original subject.
- **Audio queue:** holding the worker in the validity callback is safe. `AudioQueue` uses a concurrent queue and takes no lock around the callback, so `Enqueue` is never blocked. The queue is disposed before the event. On the expected path all validity calls finish before `Started` is set, so none can reach a disposed event. `NormalAndReminderLikeMixedProviderAggregatesUseSharedPolicy` already uses the same pattern.
- **Parity:** there is no unexplained gap. The caller limit belongs to the Codex runtime connection, and Claude Code has no such connection. The console-title fix covers both providers through its theory; the audio and PID-file fixes are provider-neutral.

Other notes:

- The rename leaves a theoretical moment in which the mover still holds a handle to the renamed file. It should be far shorter than the original write window, was not measured, and needs no change.
- The investigation calls the caller token the only shared-path route to the generic status. That is not exact: an `IOException` from the identity store inside `Sync` gets the same status. The 8 s test duration and the sibling reproduction still make the token the most likely cause.
- The probes ran in a disposable scratch folder, which was deleted afterwards. They used copies of the built Release assemblies, isolated data and a silent sink. The stall was injected and does not measure how often CI stalls.
- All findings affect test reliability or maintainability. None affects the running product.
- Decision needed: whether to take the opener variant of ANALYSIS-003, because the approved design names the two service constructors.
