# Tasks

## 1. Data and policy

- [x] 1.1 Extend `ChipView` with reason kind, client name, `Viewed`, reminder count and plain-language navigation text, and drop the tooltip text. Fill them in `SessionViewFactory.Chips` (D3). Verify with one provider theory over Claude Code and Codex, and by switching `UnverifiedChipTests` / `ViewedTimerTests` to `Viewed`.
- [x] 1.2 Add `StripFit.Fit` (D2) and verify a theory covering full, compact, minimal, `+N` overflow and the return to full density.
- [x] 1.3 Add `StripAnchor` (nearest corner, growth keeps the corner, clamp) and extend `StripPosition` with `Corner` and `Collapsed` (D6). Verify with tests, including reading a legacy `{X,Y}` file as top-left, and by moving the `PolicyTests` clamp check to `StripAnchor`.
- [x] 1.4 Add `AppConfig.StripOrientation` (horizontal default, string-serialized) and verify a saved config round-trips and an absent key reads as horizontal.

## 2. Strip view model

- [x] 2.1 Implement `StripViewModel` / `ChipViewModel` with in-place keyed updates, ordering, density, overflow, collapse, orientation and the motion flag (D3, D5). Verify that timer-only ticks keep the same item instances and that motion-off removes leaving chips at once.
- [x] 2.2 Implement pulse selection (D4): first update silent, new episode pulses, issued reminder pulses, unverified never, collapsed redirects to the bell. Verify with view-model tests.

## 3. WPF windows

- [x] 3.1 Add `NonActivatingWindow` (D1) and verify a test that its HWND extended styles include no-activate, tool-window and topmost. This replaces the `NoticeForm` style test.
- [x] 3.2 Build the strip window: bell handle with count and the click-versus-drag rule (D7), single-line `ItemsControl` bound to orientation, chip templates for three densities with Fluent glyphs, the unverified dashed style, the viewed mark, `+N`, and theme brushes (D10). Feed measured lengths to `StripFit`. Verify with a smoke test that creates it with sample chips at each density in both orientations.
- [x] 3.3 Add the storyboards (enter, leave, density, reorder, collapse/expand, pulse, viewed mark) and the motion-off static highlight (D5). Verify by rendering the motion-off states in the preview (task 5.1) and by a manual look at motion in task 7.
- [x] 3.4 Build `ChipCardWindow` for a single chip and for a list (`+N`, collapsed bell), with hover open and close timing, placement away from the anchored edge, and Go to session / Dismiss / Open in window (D8). Verify with a placement test and a smoke test that a card for each mode renders its fields for a Claude Code and a Codex chip.
- [x] 3.5 Replace `NoticeForm` with `NoticeWindow` anchored to the clicked chip (D8). Verify by moving the existing lifetime and placement tests from `ClickReasonTests`.

## 4. Tray integration and settings

- [x] 4.1 Wire `TrayApplication` to the new strip: pass chips, pulses, orientation and motion each tick. Route navigate, dismiss and open-in-window, persist position, corner and collapse, and anchor notices to chip rectangles. Delete `StripForm`, `ChipControl`, `ChipLayout`, `BufferedFlowLayoutPanel`, `NoticeForm` and `StripRenderingTests`. Verify that the full build and test suite pass.
- [x] 4.2 Add `AppPage.Strip` and `StripPageViewModel` with the orientation choice and interaction help (D9). Verify with a settings test that orientation persists and other configuration is unchanged, and with the window smoke test listing the new page.
- [x] 4.3 Make Open in window from a card show the Sessions detail view for that key. Verify with a shell view-model test.

## 5. Preview and docs

- [x] 5.1 Port `StripPreview` / `preview` to WPF rendering (D11). Verify that `bell-tower preview <out>.png` writes the full-density PNG plus the compact, minimal/overflow and card PNGs, and inspect them.
- [x] 5.2 Update `README.md`, `docs/architecture.md` and the docs that describe the strip tooltip, grip or wrapping to the new strip. Verify by searching the docs for "tooltip", "grip" and "wrap".

## 6. Automated verification

- [x] 6.1 Run `dotnet build -c Release --no-restore`, `dotnet test -c Release --no-build --no-restore`, the formatter check on changed files and `openspec validate rework-notification-strip --strict`. All must pass.

## 7. Native acceptance

- [x] 7.1 On an isolated dev install, with a Claude Code and a Codex session each waiting in Windows Terminal and in VS Code, check: the terminal keeps the keyboard when chips appear, on hover, on bell click and drag, and on card Dismiss. Left-click navigates and shows the viewed mark. Right-click dismisses. Record the results in the change's evidence.
- [x] 7.2 With enough waiting sessions (mixed clients) to force compact, minimal and `+N`, check: one line in both orientations, `+N` card actions work, collapse and expand persist across a tray restart, a new wait pulses the collapsed bell, and a strip near the right and bottom edges grows away from them. Record the results in the change's evidence.
- [x] 7.3 Check motion: enter, leave, reorder and pulse look smooth. With Windows animation effects off, the changes are instant with a static highlight. Record the results, including a remote desktop session if one is available (otherwise mark it not performed).
