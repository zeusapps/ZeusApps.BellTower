# Full run (tasks 2.1, 3.2, 5.1), after fix round 1

Run from the worktree root on the uncommitted working tree based on `d358079`. Paths are repository-relative. Nothing here used the real data directory, the real installation, provider settings or the user's tray.

| Check | Result |
| --- | --- |
| `dotnet build -c Release --no-restore` | passed, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build --no-restore` | passed, 1835 of 1835 |
| `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~HookTrayStartTests"`, three runs in a row | passed 38 of 38 each time (about 11 s each) |
| `node --test vscode/service.test.js vscode/focus.test.js` | passed, 39 of 39 |
| `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <changed .cs files>` | passed, no changes |
| `openspec validate simplify-d-hook-start-and-doctor --strict` | passed (`Change 'simplify-d-hook-start-and-doctor' is valid`) |

Notes on the test run:

- The first full run after the fixes failed `ConfirmationCoverageTests.AFreshDataDirectoryReportsConfiguredNotObservedForBothProviders` (it read the doctor field `verifiedVersionModes`, removed under ANALYSIS-009; the two assertions are gone) and once `CodexPermissionTests.AConsumedStaleStatusCannotConfirmAnAbaPermissionSetOrSuppressFreshEvidence(causal: True)`. The second is a load-sensitive test in code this change does not touch; it passed in the class run and in the next full run (1835 of 1835).
- The hook start tests (`HookTrayStartTests`) start the stand-in launcher through the real ingress and the desktop shell of the machine, so they ran with a desktop session. `QA-001`: the stand-in now exits when it does not create the tray-instance mutex, as a real second tray does, so the concurrency test counts exactly the tray that holds the mutex.
- `LeftoverTaskRemovalTests` never touches the real Task Scheduler for the setup path: the production removal action runs a stand-in `.cmd` executable in place of PowerShell. The unregister script test runs the real script in Windows PowerShell with `Get-ScheduledTask` replaced by a stub function; its final folder step (`Schedule.Service` connect, then `DeleteFolder` of the test folder `BellTowerTest-DEV060`) does reach the machine's Task Scheduler API, inside a `try` that ignores every failure, and it names only that test folder.

## Task 2.1: doctor capability section

`bell-tower doctor --data-dir <disposable temp directory>` with a freshly created empty directory (Release build of this tree, after the fixes):

- `capabilityMatrix.rows`: 61 rows, 34 surfaces, each `(surface, provider)` pair exactly once (no duplicate: `desktop.history` no longer carries its own rows), each a `(surface, provider, state, reason)` with the state one of `supported`, `unverified`, `restricted` or `unfinished`. Claude Code has no row for a surface it lacks (the doc row says why).
- Longest line in the `capabilityMatrix` section of the indented JSON: 120 characters; longest `reason`: 102 characters.
- Longest line in the whole doctor output: 200 characters (569 lines in total). The static fields that repeated a matrix row are dropped (`codex.nameSynchronization`, `codex.attachment`, `nativeSessions.codexPlainDefault.supported` and `.unfinished`, `desktop.attachmentHealth`, `desktop.selectionCoverage`, `desktop.checkout`, `desktop.history.capabilities`, and the `verifiedVersionModes` of the confirmation coverage); the computed fields stay. Nothing in `vscode/`, `scripts/` or `tools/` reads a removed field (the harness reads only `trayRunning`). The provider versions stay in the one pair of constants `CapabilityMatrix.ClaudeVersion` and `CodexVersion`, which the matrix reasons and the doctor header use.
- Every one of the 34 surfaces is a row of `docs/compatibility.md` (`| <surface> |`); `CapabilityMatrixTests.EverySurfaceIsARowOfTheCompatibilityDocumentWithTheSameStates` also checks that each provider cell leads with the state doctor prints.
- New in this change: the surface `Hook start of a stopped tray` (both providers `supported`) and its doc row, and the state `unfinished` (Claude native chat-name write, Claude native-name read, Codex shared conversations not yet reached, Codex plain default navigation/title/color, Codex explicit native name tier, publisher-signed updates), which the doc rows now lead with.

## Task 3.2: harness

- `dotnet tools/BellTower.FieldAcceptance/bin/Release/net10.0-windows/BellTower.FieldAcceptance.dll --list` prints `five-conversations` and `packaged-hook-benchmark`.
- The harness unit tests (`FieldAcceptance` namespace of `tests/BellTower.Tests`) are part of the 1861 passing tests.
- Not performed: a full `scripts/field-acceptance.ps1` run (it installs a candidate package under disposable roots and drives real processes). The harness code that changed (`Program.cs` run control, cleanup now inline in the `finally` block, the process-only `LeftoverSweep`) is covered only by compilation and the unit tests above.

## Not performed

- The installed check of task 5.3 (needs the user's authorization and the user's installation).
- The reviews of task 5.2 (this is the output of fix round 1; the findings are awaiting independent verification).

## DEV-3 (final fix round)

ANALYSIS-003 (raw TAB bytes in `HookTrayStart.cs` literals restored to the `\t` escape), ANALYSIS-022 (form-feed byte in the `LeftoverSweep.cs` doc comment restored to the `artifacts\field-acceptance` path), ANALYSIS-021 (`docs/development.md` names `tools/BellTower.FieldAcceptance/Scenarios/HookTiming.cs`), ANALYSIS-009 (`CaptureHealthReporter` uses `CapabilityMatrix.CodexVersion`) and ANALYSIS-010 (`LeftoverTaskRemovalTests` class comment matches the Schedule.Service note above). Control-byte scan over the changed `.cs` and `.md` files is clean.

## DEV-4 (last tiny fix)

- ANALYSIS-021: `docs/distribution-validation.md` now names `tools/BellTower.FieldAcceptance/Scenarios/HookTiming.cs`; `grep -rn "tools/Shared" docs src tests tools scripts` prints nothing.
- QA-031: `ConcurrentHooksOfBothProvidersLeaveOneTrayRunning` polls (50 ms steps, `StandIns.Deadline` as a hang guard only) until 12 captures exist and exactly one fake is alive, then asserts the single tray and the capture count. The first attempt (captures only) failed because the fake had not started yet; waiting for the alive count fixed it.
- Release build 0 warnings; `HookTrayStartTests` 38/38 three runs in a row; full suite 1835/1835; `openspec validate --strict` valid. Verify-only format reports only ENDOFLINE (LF checkout vs CRLF editorconfig, same as the baseline file).
