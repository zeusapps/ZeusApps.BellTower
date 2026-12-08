# Proposal

## Why

Validate has had no test retry since `fix-test-tray-leaks-and-timing`. Unrelated tests still fail single CI runs and then pass on a re-run. During the 0.2.1 release on 2026-12-02, four different tests failed in four runs. Two runs, on the release commit and in the release workflow, had to be re-run before 0.2.1 could be published. A red run no longer means a defect, so every failure costs a re-run and a decision, and a real regression could be dismissed as "flaky". The user asked to sort this out (follow-up "Intermittent CI test failures (0.2.1 release)" in `docs/follow-ups.md`).

The failures, from the CI logs:

| Test | Run | Failure | Likely cause |
| --- | --- | --- | --- |
| `ProviderHookProbe.ProbeEndpoint.Stop` (setup probe tests) | 46972660477 | `ObjectDisposedException` while the listener stopped mid-response | Product race, already fixed in `fix-clear-inherited-title` (VALIDATE-001) |
| `PresentationSchedulerTests.TimeoutAndCancellationReapOnlyOwnedHelperAndAllowTheNextLaunch(cancel: True)` | 46976466140 | `IOException`: `owned-pid.txt` in use by another process (line 243) | The test reads the PID file as soon as it exists, while the helper PowerShell is still writing it |
| `AudioQueueTests.RecentInputDuringMixedAggregateToneCancelsReminderAndAggregateSpeechButKeepsOrdinaryTone` | 46983080549, attempt 1 | `Sequence contains more than one element` at `SpeechCancelled.Single()` (line 189) | The queue's worker can start on the first enqueued reminder before the other two items arrive, so it plays twice instead of one aggregate |
| `CodexSharedRuntimeServiceTests.ObserverReadsDiscardPreviewsTurnsAndTokens(owned: False)` | 46980320428, attempt 1 | Status `unavailable: native metadata connection failed` instead of `synchronized` | Unknown. The transport budget in the test is 25 s, so a shorter budget elsewhere, such as the services' 3 s caller tokens, or a stand-in server race is suspected |

## What Changes

- **Fix the three open tests** at their cause, not by longer waits. The PID file is written atomically or read with retry until complete. The audio test controls when the worker starts, so the three items are queued before it runs. For the Codex shared-runtime test, the cause is found first and then fixed.
- **Product decision gate.** If a cause turns out to be product behavior, for example a 3 s service budget that fails a real shared Codex read under load, the fix is a scope decision for the user. It is not absorbed silently. The same rule applies to Claude Code and Codex where the code path is shared.
- **Sweep for the same patterns** in the suite. This covers reading a file that another process writes as soon as it exists, and `Single()` on output from a worker that may start before setup completes. It also covers the known wall-clock candidate in `LiveSessionColorAllocationTests` (`watch.Elapsed < 2 s`) from the 0.1.11 follow-ups. Fix only real instances.
- **Close the follow-up.** Remove the "Intermittent CI test failures" entry and the load-sensitive candidate bullet from `docs/follow-ups.md` once fixed.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. This is test-suite hygiene, and product behavior and requirements are not planned to change. The change sets `skip_specs: true`. If the Codex investigation finds a product cause and the user approves a product fix, the change gets a spec delta for that behavior at that point.

## Impact

- **Tests:** `Hosts/PresentationSchedulerTests.cs`, `Tray/AudioQueueTests.cs`, `Sessions/CodexSharedRuntimeServiceTests.cs`, plus any instances the sweep finds, possibly including `LiveSessionColorAllocationTests.cs`. Test helpers in `Testing/` if a shared helper fits.
- **Product code:** an optional caller-budget constructor parameter on `CodexNameService`, and on `CodexPermissionPump` if its tests share the cause. The default stays 3 s, so behavior does not change (user decision, 2026-12-08, through the decision gate).
- **Docs:** `docs/follow-ups.md`.
- **Both providers:** the Codex test's shared path has a Claude Code counterpart where the code is shared. Fixture changes keep both providers' tests isolated the same way.
