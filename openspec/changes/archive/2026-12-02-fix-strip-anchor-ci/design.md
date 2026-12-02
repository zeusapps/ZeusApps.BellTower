# Design

## Context

- `StripWindow.Reposition` places the window from `DesiredPixelSize()`. That measures the content with infinite space and scales it by the window's DPI. The method runs on `SizeChanged`, from `Restore` and from `Clamp`. `MoveTo` moves the window with `SetWindowPos(..., SWP_NOSIZE)`, so it never resizes it. `PixelBounds()` reads the real window rectangle with `GetWindowRect`.
- *Corrected 2026-12-02 (ANALYSIS-001): the product shows the strip as soon as a chip exists (`SyncState`), so the test window was shown too. The cause was the Windows maximum tracking size (see `evidence/diagnosis-001.md`).* Original premise: the failing test never shows the window. It calls `Restore`, `Update`, `Clamp` and then waits for `ContextIdle`. The product shows the strip with `Present()`, and its `SizeChanged` handler places the window again after every resize.
- The 191 px error has the size of the extra chips' width. The likely explanation is a window placed for the new desired width while its rectangle still has the old width, or the reverse. Which one, and whether it also happens in a shown window at 100 % scaling, is unknown.
- Local machine: 150 % scaling (144 DPI). The runner is assumed to be at 100 % (96 DPI). The diagnosis must confirm that.

## Goals / Non-Goals

**Goals:** a diagnosis grounded in measurements on a shown and on a hidden window at 100 % scaling, the smallest fix that matches the cause, and two deterministic tests.

**Non-Goals:** changing the anchoring rules, the animations or the strip layout; changing the user's display scaling or personal configuration; retrying flaky tests in CI.

## Decisions

1. **Reproduce at 100 % without touching the user's display settings.** Use a test-process method that runs the window at 96 DPI. For example, set the process or thread DPI awareness context to unaware or system-aware at 96 DPI for a diagnostic run (`SetThreadDpiAwarenessContext` before creating the window), or read the runner's DPI in a temporary diagnostic test. If 100 % cannot be reproduced locally, the fallback is a diagnostic commit on the fix branch that logs `PixelScale`, `DesiredPixelSize` and `PixelBounds` at each step. Pushing it needs the user's authorization. The diagnostic code is removed before merge.
2. **The cause decides the fix.**
   - A shown window at 100 % keeps its corner after layout settles: the test is wrong. The test then shows the window with `Present()`, which is the product path. It waits until the window's size matches the new content, bounded by a deadline rather than a single `ContextIdle`, and asserts the corner. The `ClampToScreen = false` offset placement stays.
   - A shown window at 100 % drifts: the product is wrong. `Reposition` must place the window from the size Windows applies, for example from the `SizeChanged` arguments or the window's rectangle when they are available, instead of only from the desired measurement. The regression test runs at both scalings.
3. **Audio test.** Queue all three items before the worker can take one. Use an existing gate if `AudioQueue` has one (inspect the constructor and the sink contract). Otherwise block the sink on its first `Play` and check that the aggregate is the first and only play once all three are queued. Product code changes only if no deterministic test is possible otherwise. That is reported as a scope question.

## Risks / Trade-offs

- [The 100 % repro is impossible locally] → Use the diagnostic branch push (decision 1) with authorization. No fix is guessed without a measurement.
- [The product fix changes motion or flicker at 150 %] → The regression test runs at both scalings. Manual check of the strip at 150 %: adding chips at the bottom-right of the screen, with a dev build installed by the user.
- [Another load-sensitive test fails in CI] → Record it. Fix it only if it fails twice, as here.
