# Handoff build 1 (tasks 1.1-1.4, checks 2.1)

Result: done. Checks pass.

- 1.1 `src/BellTower/Tray/AlertSilence.cs`: thread-safe map of session key to silenced episode. `IsSilenced(AudioItem)` compares key and episode. One provider theory in `tests/BellTower.Tests/Tray/AlertSilenceTests.cs` (claude, codex; alert and reminder; other session, other provider, later episode not silenced).
- 1.2 `TrayApplication.IsCurrentAlert` returns false first when the item is silenced. Audio queue and sink are unchanged.
- 1.3 `Navigate` records the mark for the session's current episode before `await navigation.FocusAsync`, for Chip and Window sources, whatever the result. The CLI does not call `Navigate` (it has `NavigationSource.Cli` in `NavigationOutcome` only). `MarkViewed` code is unchanged.
- 1.4 README.md chip line and docs/installation.md chip click paragraph updated.
- Test helper `UninitializedApplication` in `ReminderPlaybackTests.cs` now sets the new `alertSilence` field (it builds the tray without its constructor).

Checks: restore, build (0 errors), tests 2012 passed, interface tests 39 passed, format verify passed on changed files.
Not run: live audio check (task 2.2, user).
