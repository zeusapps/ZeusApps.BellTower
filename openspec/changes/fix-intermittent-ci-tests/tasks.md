# Tasks

## 1. Known failures

- [x] 1.1 Make the `PresentationSchedulerTests` helper write `owned-pid.txt` atomically (design decision 1) for both `cancel` rows. Verify with 50 looped runs under CPU load: no failures.
- [x] 1.2 Gate the `AudioQueueTests` mixed-aggregate test so all three items are queued before the worker plays (design decision 2), with unchanged assertions. Check the neighboring aggregate tests in the same file for the same race. Verify with 50 looped runs under CPU load: no failures.
- [x] 1.3 Investigate `CodexSharedRuntimeServiceTests.ObserverReadsDiscardPreviewsTurnsAndTokens(owned: False)` (design decision 3). Record each `ConnectionFailed` path, the budgets involved and a load reproduction in a report. Then fix the test cause, or stop for the user's decision if the cause is product behavior. Verify with 50 looped runs of the class under CPU load: no failures. If there is no reproduction, the report records that and the added diagnostics.

## 2. Sweep

- [x] 2.1 Sweep the suite for the patterns in design decision 4, including the `LiveSessionColorAllocationTests` wall-clock budget. Fix instances that can race, for Claude Code and Codex tests alike. Verify that a report lists every candidate as fixed or checked with a reason, and that fixed tests pass 50 looped runs under load.

## 3. Close

- [x] 3.1 Remove the "Intermittent CI test failures (0.2.1 release)" entry and the load-sensitive candidate bullet from `docs/follow-ups.md`, keeping any item left unresolved. Verify with a full Release `dotnet test`, `scripts/format.ps1 -Verify`, and a green Validate run on the pushed branch.
