# Proposal

## Why

The attention strip is still a WinForms control painted with GDI+. Every state change is an instant jump. Nothing shows which chip just rang. Branch, worktree and navigation details sit in a long tooltip. When many sessions wait, the strip wraps onto a second line and the `⋮` grip stays alone on the first line. The application window is now WPF, so the strip can be rebuilt with the same toolkit: animated, denser and more informative, while keeping its promise never to take keyboard focus.

## What Changes

- Rebuild the strip (and the navigation notice shown next to it) as WPF windows. They stay topmost and never take focus. They follow the Windows light/dark setting while chips keep each session's accent color.
- The strip never wraps. It stays on one line: a horizontal row by default, or a vertical column chosen on a new Strip settings page. When chips do not fit the screen, they step down through densities: full (name · reason · timer), compact (reason icon, name, short timer), minimal (reason icon, short name). Chips that still do not fit go into a `+N` overflow pill.
- A bell handle replaces the `⋮` grip. It is the drag handle and shows the waiting count. Clicking it collapses the strip to the bell alone or expands it again. The collapsed state persists like the position. New waits keep a collapsed strip collapsed; the bell pulses and its count updates.
- Each chip shows a reason icon (permission, question, finished, needs help) at every density. An unverified chip has a dashed outline and never animates. A viewed wait replaces its timer with a viewed mark.
- Hovering a chip, or the `+N` pill, opens a detail card that does not take focus. It shows client, name, reason, wait time, branch/worktree, reminder count and navigation quality, with Go to session, Dismiss and Open in window actions. This replaces the chip tooltip text.
- Motion marks state changes only: chips enter, leave, resize and reorder smoothly. A one-shot pulse marks a chip when its wait appears and when each reminder fires. Chips at rest stay still. Non-essential motion is off when Windows animation effects are off or in a remote desktop session.
- When chips are added or removed, the strip keeps fixed the screen corner it is nearest to, so it grows away from the screen edge.
- Left-click (navigate) and right-click (dismiss) on a chip are unchanged.
- WPF now loads when the first chip appears instead of only when the window opens. This is accepted.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `attention-notifications`: the strip requirement (one-line layout, densities, overflow, icons, detail card, collapse, orientation, motion), acknowledgment from the detail card, the viewed-wait presentation, and position persistence with corner anchoring and collapse state.
- `app-window`: a Strip settings page with the orientation choice, added to the page list.

## Impact

- `src/BellTower/Tray`: `StripForm`, `ChipControl`, `ChipLayout`, `BufferedFlowLayoutPanel` and `NoticeForm` are replaced by WPF equivalents. `TrayApplication` hosts them and tells the strip which episodes appeared or were reminded on each tick, which drives the pulse. `StripPreview` / the `preview` CLI command render through WPF.
- `src/BellTower/Tray/ChipView.cs` gains reason kind, client, reminder count and viewed fields instead of preformatted tooltip text. `SessionViewFactory.Chips` fills them.
- `src/BellTower/Tray/Shell`: new Strip page view model and view. `AppPage` gains `Strip`.
- `src/BellTower/Core/AppConfig.cs`: strip orientation setting. `StripPosition` (position.json) gains the anchored corner and the collapsed flag; an existing file still reads as a top-left position.
- Tests: `StripRenderingTests` and the strip parts of `UnverifiedChipTests` / `ViewedTimerTests` move to the new fit function and WPF views. The interaction help that was in the tooltip moves to the Strip page. The window-style and notice-placement checks in `ClickReasonTests` and the clamp check in `PolicyTests` move to the WPF equivalents.
- Both clients: the strip is client-agnostic, and the client glyph on the detail card is the only per-client element. Acceptance covers Claude Code, Codex and mixed strips.
