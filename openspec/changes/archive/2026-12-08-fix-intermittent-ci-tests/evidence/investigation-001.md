# Investigation 001: intermittent CI tests (tasks 1.3 and 2.1)

## 1.3 `CodexSharedRuntimeServiceTests.ObserverReadsDiscardPreviewsTurnsAndTokens(owned: False)`

### Failure detail (CI run 46980320428, attempt 1)

The first status assertion (line 455) got `unavailable: native metadata connection f...` instead of `synchronized`. The test took 8 s; it normally takes well under 1 s.

### Every path to `CodexAccessStatus.ConnectionFailed`

- `CodexAccessStatus.For` returns it when the exception is not a `CodexTransportException`.
- `CodexAccessStatus.For` returns it for a transport failure on a non-shared access (the owned path).
- `CodexNameService.Sync` uses it when `access` is null at the catch (only before a runtime was selected).

On the shared path only the first applies. The caller token is the only route to it that was observed in the reproduction, not the only possible one: `Reason`'s fall-through (an exception type it does not map) and an `IOException` from the identity store can also produce the generic status. `CodexConnection.Reason` maps every transport, I/O, protocol and budget failure to a reasoned `CodexTransportException`, with one exception: a cancellation that the caller's own token caused is passed through unchanged (`OperationCanceledException when caller.IsCancellationRequested => null`). That is the only observed shared-path route to the generic status. The caller token is the 3 s `CancellationTokenSource` in `CodexNameService.Sync` (line 65) and `CodexPermissionPump` (line 121), which covers open, handshake and read together. The test's own transport budget (25 s) is not involved.

### Budgets and tokens on this read

| Budget | Value | Source |
| --- | --- | --- |
| Service caller token (name sync, permission pump) | 3 s for open + read | product, fixed |
| Transport connect, handshake, read | 25 s each | test (`Responsive`) |
| Name-sync schedule backoff | none that applies on the first read | |

### Reproduction

- Load: 24 busy-loop processes at normal priority on a 24-logical-processor machine, the class run alone, 20 runs. One failure in 20, in a sibling test of the same class: `ElevatedSharedBackendIsRefusedWithItsOwnStatusAndNothingIsSent` got `unavailable: native metadata connection f...` instead of `unavailable: shared backend runs elevated`, after 5 s. The elevated refusal is thrown inside the connect callback and is normally mapped to a transport exception, so the generic status shows that the caller's 3 s token fired before the open finished. The test took 5 s, consistent with a stall longer than 3 s.
- Load: 12 busy-loop processes at below-normal priority (the reduced load requested later), class alone, 40 runs: no failure.
- The exact failing test (`owned: False`) was not reproduced itself; the mechanism is the same status through the same path.

### Cause

A stalled open under CPU starvation (cold JIT of the HTTP and WebSocket stack, thread-pool delays) exceeds the services' fixed 3 s caller token. This is product behavior: the same token is used in the running tray. A test cannot extend that token, so a longer test budget does not help, and the failure is not a race in the stand-in server (the stand-in listens before the client connects, and the failures show the token, not a refusal).

### Decision and fix

The user approved making the services' caller limit configurable in code. `CodexNameService` and `CodexPermissionPump` take an optional `callerBudget` constructor parameter that defaults to 3 s; production callers are unchanged, so production behavior is identical. No configuration option, transport budget or status mapping changed. `CodexSharedRuntimeServiceTests` passes `StandIns.Deadline` wherever a responsive stand-in must answer (16 sites). The two stalled-backend tests keep the short 0.3 s handshake budget, because the transport's own timeout is their subject, but they also pass `StandIns.Deadline` as the caller budget and use a generous connect part in `Stalled`: the silent stand-in completes the WebSocket upgrade and stalls on `initialize`, so each still ends through the 0.3 s handshake timeout with its backoff assertions unchanged, and the 3 s default can no longer end the open first. Proof (not committed): blocking the thread pool with 64 work items sleeping 4 s left both tests passing. The other classes that construct these services (`CodexNameTests`, `CodexPermissionTests`, `NativeNameTests`, `NativeOwnedRuntimeProcessTests`, `WaitEvidenceTests`) use in-memory fake clients or have no runtime, so they never reach the token over a real transport and are unchanged. The exact CI test (`owned: False`) was not reproduced, only a sibling through the same path; the fix removes the shared cause.

One-off proof (not committed): the stand-in's answer for one thread was delayed by 4 s. `SharedConversationNameIsWrittenThroughTheBackendToThatThreadOnly` passed with the test budget and, with the default 3 s limit restored in the test, failed with `Expected: "synchronized"`, `Actual: "unavailable: native metadata connection f..."`. The delay was reverted afterwards.

## 2.1 Sweep (design decision 4)

### Fixed

- `Hosts/ConsoleTitleProcessTests.cs`: the private-console stand-in wrote `ready.json` with `WriteAllText` and the test read it as soon as the file existed, the same race as the PID file. The script now writes `ready.json.tmp` and renames it. Covers Claude Code and Codex rows alike (one theory over the provider).

### Checked, not changed

- `Hosts/PresentationSchedulerTests.cs` PID file: task 1.1 (fixed).
- `Tray/AudioQueueTests.cs` mixed-aggregate test (task 1.2) has two causes, both fitting the CI message `Sequence contains more than one element`: the worker starting on the first reminder before the other two items were queued (fixed by the `allQueued` gate), and the test's own predicate requiring the idle snapshot to be fresher than 500 ms of real time, which after a longer stall drops the reminder so the other two items play separately. The freshness clause is removed from this test's predicate; the 5-minute idle requirement stays. Proof (not committed): a 600 ms delay before `allQueued.Set()` leaves the test passing.
- `Tray/AudioQueueTests.cs`: `Single()` and `First()` on sink collections. The sink writes every list before it signals `Started`, so the reads are ordered. Item batches under test are queued while the sink holds the first play (`Started` and `Release`), or hold the worker through the validity check (`NormalAndReminderLike...`). The mixed-aggregate test was the only one without a hold (task 1.2, fixed). `VoiceMuteAndMicrophoneOptOutMatrix`, `ProbeException...` and the single-item tests queue one item, so one play is the only outcome.
- `Hosts/HookTrayStartTests.cs` `Fakes()`: the fake launcher writes its record to a temporary name and renames it. Atomic already.
- `Setup/PowerShellModuleTests.cs` snapshot read: retries on `IOException`.
- `Hosts/ConsoleTitleProcessTests.cs` `observed` title: `ReadObserved` catches `IOException`.
- `StandIns.WaitFor` flag files (`NativeAgentRelationshipProcessTests`, `NativeOwnedRuntimeProcessTests`, `ProcessTableTests`): the flag content is never read, and the output files they guard are written before the flag.
- `Providers/CodexSharedAccessTests.cs` (concurrent opens, backoff windows): the real short budgets are the subject of the tests; every outcome asserted is a timeout or a count that does not depend on which finishes first. They wait for the stand-in's `Received` before changing behavior.
- Short real-time limits on expected success (ANALYSIS-005): `PresentationSchedulerTests` (5 s for the helper to write its PID inside an 8 s run limit, 5 s for the next launch), `ConsoleTitleProcessTests` (10 s for startup, 3 s for each of two title waits) and `AudioQueueTests` (the `Inactive()` microphone snapshot, accepted by the queue for 1 s). Checked and accepted, unchanged. None is known to have failed in CI, and changing them is outside the observed failures.
- Negative waits (`HookTrayStartTests` 1500 ms and 500 ms delays, `TheOwnedConnectionNeverGoesThroughAProxy` 2.5 s): they can only pass too early, never fail on load.
- Thread-based tests (`DataLockTests`, `RunControlTests`, `ReminderFixtureDriver`, `WindowsUserIdleSourceTests`): each hand-off uses an event, not a delay.
- `IO/LiveSessionColorAllocationTests.cs` `watch.Elapsed < 2 s`: measured 19 to 23 ms in three runs, so the budget has a margin of about 100 times, while the product's identity lock timeout is 5 s. A failure needs a stall of about 100 times, or a real scaling regression, which is what the test guards. Kept: it guards against a scaling regression and no decision is open.
- `Cli/CliTests.cs` and `Setup/PowerShellModuleTests.cs` `WaitForTray` loops: poll for a state with the shared 25 s deadline, not for an outcome that a short delay decides.

## Verification

Load used for each loop (machine with 24 logical processors):

| Loop | Tests | Runs | Failures | Load |
| --- | --- | --- | --- | --- |
| 1 | `CodexSharedRuntimeServiceTests` (before the fix) | 20 | 1 (the sibling test above) | 24 busy loops, normal priority |
| 2 | `CodexSharedRuntimeServiceTests` (before the fix) | 40 | 0 | 12 busy loops, below normal |
| 3 | Fixed tests of tasks 1.1, 1.2 and 2.1 in one filter | 50 | 0 | 12 busy loops, below normal |
| 4 | After the fix: `CodexSharedRuntimeServiceTests` and the tests of loop 3 in one filter | 50 | 0 | 12 busy loops, below normal |

The full Release build, test run and format check ran in a clean worktree at the baseline commit with the diff applied: Release build 0 warnings and 0 errors, `dotnet test` 2003 passed and 0 failed, and `scripts/format.ps1 -Verify` clean. The main checkout is not used for the full run because of an unrelated leftover publish folder and an LF file there.
