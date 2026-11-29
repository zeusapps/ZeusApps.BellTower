# Full run (task 4.1 automated checks)

Baseline `64c7aa5`, uncommitted working tree of the developer handoff. Paths are repository-relative.

| Command | Result |
|---|---|
| `dotnet restore` (fresh worktree had no assets) | restored |
| `dotnet build -c Release --no-restore` | passed, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build --no-restore` | passed: 1906 of 1906 (includes the field-acceptance scenario tests; `FiveConversationsScenario` unchanged) |
| `node --test vscode/service.test.js vscode/focus.test.js` | passed: 39 pass, 0 fail |
| `./scripts/format.ps1 -Verify` | passed (exit 0) |
| `openspec validate show-worktree-context-first --strict` | `Change 'show-worktree-context-first' is valid` |

Observed flaky test: on the first full run `BellTower.Tests.Tray.ReminderPlaybackTests.ActualWindowsSourceAllowsHealthyReminderThroughQueue` timed out once (3 s `TimeoutException`, audio source path, unrelated to this change); it passed on every later run.
Not performed: task 4.2 reviews and 4.3 installed check.

## DEV-2 (ANALYSIS-001, ANALYSIS-002 fix: shared `GitReader` per call, paired contexts in `CodexNameService.Sync`)

| Command | Result |
|---|---|
| `dotnet build -c Release --no-restore` | passed, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build --no-restore` | 1904 of 1906 passed on the single run; `ReminderPlaybackTests.ActualWindowsSourceDuringMixedToneCancelsStaleReminderSpeechAndKeepsOrdinaryTone` failed (audio timing, unrelated). A repeat full run (extra, to identify failures) failed only `CodexSharedRuntimeServiceTests.ForkedOrDelegatedThreadIsRefusedByPolicyWithAnUnverifiedStatusAndNothingIsWritten` (2 s); that test passed when run alone. Both look like load-dependent timing flakes; not caused by the signature change (verify by rerun) |
| `./scripts/format.ps1 -Verify` | passed (exit 0) |

Not run: node tests (`vscode/` unchanged).
