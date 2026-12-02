# Design

## Context

See proposal.md for motivation and specs/ for required behavior.

Today `TrayApplication` runs a WinForms message loop with a 250 ms tick. Each tick builds `ChipView` records through `SessionViewFactory.Chips` and passes them to `StripForm.UpdateChips`. `StripForm` is a borderless WinForms form with `WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW`, `TopMost`, and `WM_MOUSEACTIVATE` answered with no-activate. It holds a wrapping `FlowLayoutPanel` with a `⋮` grip and GDI+-painted `ChipControl`s. `NoticeForm` shows navigation reasons. Its comment records why topmost comes from the extended style rather than the `TopMost` property: the property can activate the form. `AppWindow` is already WPF (Fluent, `ThemeMode="System"`) and runs on the same UI thread, created lazily. Config is re-read on every tick, so a config value applies live without extra plumbing.

## Goals / Non-Goals

**Goals:**
- One fitting policy for both orientations, as a pure function that can be tested without windows.
- The strip, card and notice share one no-activate window base, so the focus rules live in one place.
- Motion that degrades to instant changes with no other behavior differences.

**Non-Goals:**
- No change to attention policy, audio, reminders, acknowledgment rules or navigation itself.
- No per-user density setting, theming options or custom icon sets.
- No provider logos or brand assets. The client is named in text.

## Decisions

### D1. Non-activating WPF windows share one base

`NonActivatingWindow : System.Windows.Window` has `WindowStyle=None`, `AllowsTransparency=True`, `Background=Transparent`, `ShowInTaskbar=false`, `ShowActivated=false`, `ResizeMode=NoResize`. In `SourceInitialized` it adds `WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TOPMOST` to the HWND. An `HwndSource` hook answers `WM_MOUSEACTIVATE` with `MA_NOACTIVATE`. The WPF `Topmost` property is never set, for the same reason `NoticeForm` avoids the WinForms one. Placement uses `SetWindowPos(..., SWP_NOACTIVATE)` in device pixels, converted from the window's DPI. The strip, the detail card and the notice derive from this base. Buttons in a non-activated window still receive clicks, so card actions work without focus.

*Alternative:* WPF `Popup` for the card. Rejected: its HWND, activation and DPI placement are less controllable, and it is tied to a placement target inside the strip, which complicates the `+N` and collapsed-bell cards.

### D2. Fitting is a pure function

`StripFit.Fit(IReadOnlyList<ChipLengths> chips, double handle, double overflow, double available) → (Density, int visible)`. `ChipLengths` holds each chip's main-axis length at full, compact and minimal density. The function tries full, compact and minimal in order and returns the first density at which all chips fit. Otherwise it returns minimal with the largest prefix that fits beside a `+N` element. The view gets the lengths by measuring each chip's template at the three densities with `UIElement.Measure`, only when chips or text change, not on timer ticks. Timer text uses tabular digits (`8` placeholders, as `ChipLayout` does today) so ticks never change lengths. `available` is the display working-area length along the axis minus a fixed margin, the same rule as today's `WorkingArea.Width - 20`.

All chips share one density. Mixed densities would make the order hard to read and the fitting harder to predict.

### D3. View model owns state; views only render

`StripViewModel` (in `Tray`, plain C#) holds an `ObservableCollection<ChipViewModel>` keyed by session key, updated in place: add, remove and `Move` for reorder. This lets WPF item containers survive and animate. It also holds `Density`, `VisibleCount`, `OverflowCount`, `Collapsed`, `Orientation`, `MotionEnabled` and the most urgent reason. `Update(chips, pulses, now)` is called from the tick. `ChipViewModel` exposes name, short name, reason kind, reason text, elapsed, viewed, unverified, client, details, reminder count, navigation text and a `PulseToken` that increments to trigger the pulse storyboard. Commands call back into `TrayApplication` for navigate, dismiss and open-in-window.

`ChipView` stops carrying `ToolTip` text. It gains `Reason` (`AttentionReason?`), `Client` (display name), `Viewed` (replaces the empty-`Elapsed` convention), `Reminders` (count of reminders issued for the episode, from `AppState.ReminderReceipts`) and the plain-language navigation text (`SessionPresentation.CardNavigation`). Equality stays record equality, so unchanged ticks are still skipped.

### D4. Pulse source is the tick, not the audio thread

`TrayApplication` already knows which episodes appear on a tick, and which reminders `store.AdvanceReminders` issues. It passes the set of `(key, episode)` to pulse into `StripViewModel.Update`. An episode pulses when its `(key, episode)` was not shown on the previous update, except on the first update after start: silent restoration shows no pulse. Unverified chips are never in the set. When collapsed, any pulse is redirected to the bell.

*Alternative:* an event from `AudioQueue` when playback starts. Rejected: it adds a cross-thread path and couples visuals to mute and voice state. The spec requires the pulse whether or not audio is muted.

### D5. Motion

Storyboards in XAML: enter (fade plus scale along the axis), leave (fade plus collapse of length), density change (fade text out while the length animates), reorder (`TranslateTransform` from the old slot), collapse and expand (chips fold toward the bell), pulse (expanding accent ring plus brief brightness, about 600 ms, one shot), and the viewed mark replacing the timer. Leaving chips stay in the collection in a `Leaving` state until their storyboard completes, then they are removed. Clicks on a leaving chip are ignored.

`MotionEnabled = SystemParameters.ClientAreaAnimation && !SystemParameters.IsRemoteSession`, read on every update. When it is false, the view model sets final states directly and leaving chips are removed at once. The pulse becomes a static accent outline held for about 2 s on the same trigger. No animation repeats while a chip is at rest.

### D6. Corner anchoring and persistence

The window uses `SizeToContent`. On `SizeChanged`, the strip repositions so that its anchored corner stays fixed. The anchor is the corner of the strip nearest the matching corner of its display's working area: left/right by which half holds its horizontal center, top/bottom likewise. It is recomputed when a drag ends. `StripPosition` becomes `StripPosition(int X, int Y, StripCorner Corner = TopLeft, bool Collapsed = false)`. (X, Y) is the anchored corner's point, so an existing `position.json` with only X and Y reads as a top-left position. `ClampPosition` moves to a pure `StripAnchor` helper and keeps its current behavior.

### D7. Bell handle: click versus drag

On left button down, the bell captures the mouse. If movement passes `SystemParameters.MinimumHorizontalDragDistance` / `MinimumVerticalDragDistance`, it releases capture and starts the native move loop (`WM_NCLBUTTONDOWN` with `HTCAPTION`, as today). A button-up without passing the threshold toggles `Collapsed`. Empty strip background also starts a drag. It never toggles.

### D8. Detail card and notice

`ChipCardWindow` (one instance, reused) shows either one chip's details or a list (for `+N` and the collapsed bell). It opens after a short hover delay (about 300 ms) and closes about 400 ms after the pointer leaves both the source element and the card. It is placed on the side away from the strip's anchored edge: below a top-anchored horizontal strip, above a bottom-anchored one, and to the side for a vertical strip. It is clamped to the working area.

Card layout (revised 2026-12-01 after the user's first look: the plain text list did not read at a glance). A header band filled with the session's accent (`Palette.Accent` / `Palette.Foreground`) carries the large reason glyph, the reason as the headline, and the wait time large and right-aligned (the eye glyph with "Viewed" when viewed). Below them it shows the session name and a small client pill (Claude Code / Codex). The body holds icon-led rows in secondary text: branch, worktree, reminders (hidden at 0), and navigation in plain words. Empty rows are hidden. An unverified card has a dashed header in the desaturated accent with a short "Unverified · silent" line. Go to session is the accent (primary) button; Dismiss and Open in window are subtle buttons. In list mode each row has an accent stripe, the reason glyph, the name, and the timer on the right, with compact action buttons.

`NoticeWindow` replaces `NoticeForm` with the same 8 s lifetime and click-to-dismiss. It anchors to the clicked chip's screen rectangle when the click came from a chip or card, and otherwise to the window or strip as today. Its `Place` logic keeps the current tested rules, generalized to any anchor rectangle. While a notice shows, any open card closes.

Open in window calls `shell.Open(AppPage.Sessions)` followed by `SessionsViewModel.OpenDetail(key)` and raises the window. This is the only card action that activates a window, which the user asked for by choosing it.

### D9. Orientation setting and Strip page

`AppConfig.StripOrientation` is an enum serialized as a string (`horizontal` default, `vertical`). `StripPageViewModel : SettingsPageViewModel` follows the `Terminals` page pattern: a radio pair plus the interaction help text that leaves the chip tooltip. `AppPage.Strip` sits between Reminders and Terminals. The tick reads config and passes `Orientation` into `StripViewModel.Update`, so changes apply on the next tick.

### D10. Icons and theme

Glyphs come from the `Segoe Fluent Icons` font, with `Segoe MDL2 Assets` as fallback. Each reason has one glyph used at every density: permission (shield), question (help), finished (check), needs help (warning). The viewed mark is the "view" (eye) glyph and the bell handle uses the ringer glyph. The unverified chip uses a dashed border and desaturated accent with the help glyph. The strip surface and card use theme brushes resolved from the Fluent theme dictionary (`ThemeMode="System"` on these windows). Chips keep `Palette.Accent` / `Palette.Foreground`.

### D11. Preview command

`StripPreview.Save` builds a `StripViewModel` with the sample chips, renders the strip and a sample card with motion off through `RenderTargetBitmap`, and saves PNGs for full, compact and minimal plus `+N`. The `preview` CLI output path keeps its meaning (the full-density strip). The extra densities are written next to it with suffixes.

### D12. Tests

- `StripFit`: one theory over axis-agnostic lengths covering full, compact, minimal, overflow and recovery.
- `StripViewModel`: in-place updates (no replaced item on timer ticks), order, pulse selection (first update silent, new episode pulses, reminder pulses, unverified never), collapse redirect, orientation pass-through, and motion-off immediate removal.
- `StripAnchor`: nearest-corner choice, growth keeps the corner, clamp, and legacy position read.
- `NonActivatingWindow`: extended styles include no-activate, tool-window and topmost. This replaces the `NoticeForm` style test. Notice placement rules move unchanged.
- `ChipView` from `SessionViewFactory`: one provider theory over Claude Code and Codex for client name, viewed flag and reminder count. Existing `UnverifiedChipTests` / `ViewedTimerTests` assertions on `Elapsed == ""` switch to `Viewed`.
- Strip settings page: orientation persists and other config is unchanged (existing settings test pattern).
- The GDI `StripRenderingTests` are removed with the code they test. `AppWindowSmokeTests` gains one smoke test that creates the strip window with sample chips at each density.

Focus behavior and animation feel need native checks (task group 7). The automated tests cover only window styles.

## Risks / Trade-offs

- [WPF `AllowsTransparency` layered windows render in software and resize per frame while sizes animate] → Animations are short and the strip is small. If corner-anchored growth jitters on right- or bottom-anchored strips, animate only element opacity and transforms for those anchors and let length snap. Record that as a known limitation instead of adding a fixed-size track window.
- [A WPF control may still activate the window (e.g. a `Button` taking focus on click)] → `Focusable=false` on strip and card controls, plus the no-activate hook. Native acceptance checks that the terminal keeps focus after click, hover, drag and card actions in Windows Terminal and VS Code.
- [WPF now loads with the first chip, so the tray uses more memory sooner] → Accepted (proposal). Nothing to mitigate.
- [`SystemParameters.IsRemoteSession` misses some remote tools] → Motion is cosmetic. A missed case only costs smoothness.
- [Segoe Fluent Icons is missing on Windows 10] → Fallback to Segoe MDL2 Assets, whose code points for the chosen glyphs match.
- [Hover cards could pop up while the pointer only crosses the strip] → Open delay plus close grace. No card while dragging.

## Migration Plan

`position.json` is read in place: missing `Corner` / `Collapsed` default to top-left and expanded. The new config key defaults to horizontal. Nothing else needs migration. Switching back to an older installed version ignores the new fields.
