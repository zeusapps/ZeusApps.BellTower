# Tasks

## 1. Progress policy

- [x] 1.1 Add `ChangeProgress` and the pure `TaskProgress.Parse` (D1). Verify with one theory covering `-`/`*` and `x`/`X`/space markers, indented tasks, section from the nearest `##` heading of the first unchecked task, a file without tasks (Planning) and an all-checked file.
- [x] 1.2 Add `ChangeProgressReader` with the root order working checkout → planning root → launch directory, exact `YYYY-MM-DD-<change>` archive matching, the 30 s archive cache and the write-time/size cache with last-good value on read failure (D2, D3). Verify with temp-folder tests: the worktree copy wins over the planning root, a missing `tasks.md` reads as Planning, an archived change reads as Archived (and `add-x` does not match `x`), no folder reads as None, and an unchanged file is not reread.
- [x] 1.3 Add `ProgressText`, `ProgressShort` and `ProgressFraction` to `SessionPresentation` (D5). Verify with one test over all five states.

## 2. Data flow

- [x] 2.1 Compute progress in `TrayApplication.RefreshOverview` after `IdentityResolver.RefreshAsync`, keep it per session next to `contexts`, and pass it through `SessionViewFactory.Chips` / `Cards` into `ChipView`, `ChipViewModel`, `SessionCard` and `SessionCardViewModel` (D4). Verify with one provider theory (Claude Code, Codex) that a chip and a card carry the session's progress, and with a view-model test that a progress-only change keeps the chip instance, episode and order without a pulse.

## 3. Strip card

- [x] 3.1 Add the progress row to the full chip card (text, 4 px bar in the session color, section) and the short count to the compact list template (D6). Verify with the existing card smoke test extended to a Claude Code chip with open tasks, a Codex chip with no change (row collapsed) and a list card with both.
- [x] 3.2 Add progress to `StripPreview` sample data. Verify that `bell-tower preview <out>.png` writes card PNGs showing the progress row and list count, and inspect them.

## 4. Application window

- [x] 4.1 Add the shared `ChangeProgressRow` template to the Sessions card and the detail view's Identity section (D6). Verify with a Sessions view-model test that a refresh updates progress while the detail view keeps unsaved edits.
- [x] 4.2 Put the page content on a raised layer and restyle the page list: item container template with subtle hover/selected fills, an accent pill when selected, a 38 px row, a visible focus style, and `PageViewModel.Glyph` icons (D7). Verify with the window smoke test that every page has a glyph in the specified order, and by screenshots in light and dark themes recorded in the change's evidence.

## 5. Docs

- [x] 5.1 Update `README.md` and `docs/architecture.md` where they describe the detail card, session cards or window navigation. Verify by reading the changed sections.

## 6. Automated verification

- [x] 6.1 Run `dotnet build -c Release --no-restore`, `dotnet test -c Release --no-build --no-restore`, the formatter check on changed files and `openspec validate show-change-progress --strict`. All must pass.

## 7. Native acceptance

- [x] 7.1 On an isolated dev install, with a Claude Code session and a Codex session each linked to a change with open tasks and waiting (one of them working in a linked worktree), check that the chip card, `+N` list, Sessions card and detail view show matching progress. Check that ticking a task in `tasks.md` updates them within a few seconds without re-pulsing the chip, and that the terminal keeps the keyboard on hover. Record the results in the change's evidence.
- [x] 7.2 Check the Planning, All tasks checked and Archived states and a session with no change. Then check the window's page list in light and dark themes for selected, hovered and keyboard-focused entries. Record screenshots in the change's evidence.
