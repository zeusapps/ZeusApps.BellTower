# Diagnosis 001: strip corner drift in CI

Task 1.1. The strip and the audio queue are shared by Claude Code and Codex; the findings apply to both clients and mixed strips.

## Method

A temporary diagnostic test (removed afterwards) set the thread DPI awareness context to unaware (`SetThreadDpiAwarenessContext(-1)`) before creating the WPF window inside `Wpf.Run`. In a fresh test process this makes WPF report `PixelScale` 1.0 (96 DPI). Neither display settings nor personal configuration were touched. Caveat: WPF caches its DPI at first use, so the unaware case only works when it runs first in a process (run alone). Default context at this machine: system-aware, 150 % (144 DPI). The screen width 1707 and maximum tracking width 1727 used below were read in the unaware context (96 DPI, virtualized), where the physical 2560 px screen reads as 1707 px.

## Numbers (bottom-right anchor at -19000,-19000, `ClampToScreen = false`, settled)

| Case | Scale | 2 chips desired / bounds width | 4 chips desired / bounds width | Right, Bottom after growth |
| --- | --- | --- | --- | --- |
| window shown by the product (`SyncState`), 150 % | 1.5 | 1044 / 1044 (ActualWidth 696) | 1853 / 1853 (ActualWidth 1235.3) | -19000, -19000 |
| after an explicit `Present()` (a no-op, already shown), 150 % | 1.5 | 1044 / 1044 | 1853 / 1853 | -19000, -19000 |
| window shown by the product, 96 DPI | 1.0 | 695 / 695 | 1235 / 1235 | -19000, -19000 |
| after an explicit `Present()` (a no-op), 96 DPI | 1.0 | 695 / 695 | 1235 / 1235 | -19000, -19000 |
| 96 DPI, 2 -> 12 chips (wider than screen) | 1.0 | 695 / 695 | 1998 / 1727 | -19271, -19000 |

`SizeToContent` is `WidthAndHeight` throughout; `Width` equals `ActualWidth`.

## Cause

Windows caps a window at the maximum tracking size (screen width plus frame, `SM_CXMAXTRACK`). When the desired width exceeds it, the real window is narrower than `DesiredPixelSize()`. `Reposition` places the window by the desired width, so the right edge ends short by `desired - cap`. The last row reproduces exactly this: 1998 - 1727 = 271, right edge -19271.

CI: 4 chips at 100 % need 1235 px. A 1024 px wide runner screen gives a cap of about 1044, so 1235 - 1044 = 191, matching the observed right edge -19191. (The runner's screen size was not measured; this is inferred from the 191 px match and reproduced mechanically above with a wider-than-screen strip.) At 150 % locally and on a wide screen the cap is never reached, so the test passed.

## Classification: test-only

A strip that fits the screen keeps its corner at 100 % and at 150 %, shown by the product (`SyncState` shows the window as soon as a chip exists, so the earlier "hidden" labels in the first diagnostic were really shown windows). The product never asks for a window wider than the screen: `Relayout` fits the chips to the working area minus the 20 px margin before the window is sized. Only the test, with `AvailableLength = 100000` and 4 chips, requested a width beyond a small screen. No product change.

## Fix

The test now grows from 1 to 2 chips (425 to 695 px at 96 DPI), keeps one `ContextIdle` dispatcher invoke after each `Clamp()`, asserts that the real window size equals `DesiredPixelSize()` (so the cap shows both sizes at once), and keeps the exact Right and Bottom = -19000 assertions. Not reproduced on a 1024 px screen locally; the size assertion makes a future failure explicit.
