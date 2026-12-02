# Codex shared-runtime flake measurements (tasks 3.1 and 3.2)

Method: `dotnet test -c Release --no-build --filter "FullyQualifiedName~CodexSharedRuntimeServiceTests"` ten times in a row while one busy-loop PowerShell background job per logical processor (24) ran; the jobs were stopped and removed afterwards. The class has 18 tests.

## Before the fix (main at 0c5abba)

- 10 runs under load: 9 passed, 1 failed (run 9, 41 s run instead of about 11 s).
- The failure was `AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome`: `Assert.Equal() Failure`, expected 1, actual 3. The actual value is higher than expected, so it is not the accept count lagging behind (that would read 0). Under load the first refresh (production 3 s transport budget) and the loop around it took long enough that the stand-in-independent 2 s failure backoff window (wall clock, `NativeNameSchedule.BackoffSeconds[0]`) expired before the second refresh, so the pump made new connections.
- `AConversationTheTrayHomeBackendDoesNotHostIsRefusedAndNeverWritten` ("did not answer in time" instead of "rejected the request"): not reproduced. 0 of the 10 class runs above, and 0 of 15 further runs of that test alone under 72 burner jobs (test duration 0.3 to 0.7 s, far below the 2 s budget).

## Fix (test only)

- The two stalled-backend tests build their access with a frozen clock (`StalledAccess`), so the 2 s backoff window cannot expire between two calls on a loaded machine; the second round below also gives them a short explicit transport budget.
- The permission-pump test waits for the stand-in's accept count with `SpinWait.SpinUntil(..., StandIns.Deadline)` before the first accept assertion, as its sibling already did.
- The responsive stand-in tests share one generous transport budget (`Responsive`, `StandIns.Deadline` per phase; DEV-003 merged the earlier `Patient` and `Quick`). The 3 s caller cap in `CodexNameService` is production behavior and is unchanged, so it remains the effective bound for that test. Because the refusal flake did not reproduce, the generous budget is a precaution that could not be shown to change an outcome.
- No timeout assertion changed.

## After the fix

- 10 runs under the same 24-job load: 10 passed (18 of 18 each). Each run took about 5 s, shorter than the 9 to 16 s before, so the machine was probably less busy during this series than during the first; the series is a weaker stress than the one that reproduced the failure. One failure in 10 before the fix is also too rare to prove the fix by count alone; the cause above is deterministic in the fixed tests.

## Second round (DEV-002): removing the wall-clock race from the stalled-backend tests

- A full-suite run after the first fix failed `AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome` at the first `Failures == 1` assertion (actual 0; 1982 of 1983 passed). The shared open budget is 1 s connect plus 1.5 s handshake while the callers' own tokens fire at 3 s, so on a busy machine the caller token can cancel first, and `CodexSharedAccess.OpenAsync` deliberately records no failure for that cancellation.
- Test-only change: `StalledAccess()` now passes a `Stalled` budget of 0.3 s per phase (connect, handshake, read), far under the 3 s caller tokens, with the frozen clock kept. Both stalled-backend tests keep every assertion: timeout status, `Failures == 1`, one accept, and no new connection inside the backoff window.
- The property they relied on timing for is now a deterministic test, `TheConfiguredSharedBudgetIsBelowTheCallersThreeSecondLiteral`: the configured `CodexTransportBudget.Shared` connect plus handshake (2.5 s) is lower than the 3 s caller literal (it does not observe the runtime order). No existing test covered it. The 3 s values are private literals (`CodexNameService.cs` Sync and `CodexPermissionPump.cs` refresh), so the test asserts the literal and its comment names the sources; `src/` is unchanged.

Results, same method (24 busy-loop burner jobs, stopped and removed afterwards; the class now has 19 tests):

- 10 runs under load: 10 passed (19 of 19). Per-run durations: 3, 2, 3, 3, 2, 3, 3, 3, 3, 2 s.
- Comparability: the class now runs in 2 to 3 s because the two stalled tests no longer wait out multi-second budgets, so these durations cannot be compared with the 9 to 16 s of the first series. The burner count and method are identical, but the load level is not independently measured.
- Full suite once, no artificial load: 1984 of 1984 passed.
- `dotnet format --verify-no-changes`: passed.
