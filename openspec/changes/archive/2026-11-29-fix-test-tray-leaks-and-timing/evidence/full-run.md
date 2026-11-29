# Full run

Command: `dotnet build -c Release --no-restore`, then `dotnet test -c Release --no-build --no-restore` (run in a linked git worktree).

## Runs

| Run | Result | Failures and fix |
|---|---|---|
| 1 | 6 failed, 1968 passed | `AudioQueueTests.NativeProbeExceptionReturnsUnknownInsteadOfEscapingDoctor` (the first snapshot reported the bounded wait before the failure settled: now polls with `Deadline`); `CodexSharedRuntimeServiceTests.AStalledSharedBackendIsRecordedOnceAsATimeoutAndBacksOffTheNameService` (the stand-in's accept counter lagged the client timeout: now waits for it); four `CodexNameTests` (the workspace sits inside a linked worktree, so the name gained a `worktree:` suffix: the calls now pass an empty `GitContext`) |
| 2 | 1 failed, 1973 passed | `PrelaunchPresentationTests.ColorPrecedesTheNativeAgentAndItsFirstHookUsesTheSamePalette(noBackground: True)`: a hook reported "state is busy" while the test's tray started with the real provider homes. The test, and the other tests that start bell-tower without a scrubbed environment, now go through `StandIns.ScrubEnvironment` |
| 3 | 1 failed, 1973 passed | `StripRenderingTests.IncreasingTheInheritedFontRefitsTheChipAndItsStrip` (WinForms layout assertion, line 101). Unrelated to timing or processes; passed in 3 isolated runs of its class and in run 4. Not changed |
| 4 | 0 failed, 1974 passed, 0 skipped (1 m 15 s) | none |

Run 4 is the recorded clean run. Runs 2 and 3 were taken after fixes to run 1 and 2 failures, not as retries of a failure.

## Leftover processes after run 4

`bell-tower.exe` processes whose command line names an `artifacts/unit-tests` data dir: 0 (4 `bell-tower` processes existed in total, all on other data dirs).
