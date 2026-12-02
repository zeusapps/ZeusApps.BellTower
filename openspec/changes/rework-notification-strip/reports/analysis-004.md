<!-- Saved by orchestrator: the code-analyzer subagent (Claude Code 2.1.334, subagent, auto mode, claude-opus-5-5) returned this report as text because the client refused its native write to this path. Refusal message: not quoted by the reviewer (reported as "the client refused the write"). Known restriction: docs/agent-workflow.md#known-client-restrictions. -->

# Analysis report: rework-notification-strip / AN-R4 (recheck)

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334 / subagent, auto mode / claude-opus-5-5
- Date: 2026-12-02T09:00:23Z
- Change root / assignment: `openspec/changes/rework-notification-strip` / AN-R4 (light recheck)
- Task and requirement references: DEV-CARD, design D8, task 3.4; fix round DEV-FIX2 / DEV-FIX2b (see [findings.md](findings.md))
- Scope and relevant neighboring paths:
  - `src/BellTower/Tray/ChipViewModel.cs`
  - `src/BellTower/Tray/ChipCardWindow.xaml`, read with `ChipCardWindow.xaml.cs` and `NonActivatingWindow.DesiredPixelSize` for layout
  - `src/BellTower/Tray/ChipElement.xaml.cs` (the `ChipChanged`/`Refresh` consumer)
  - `tests/BellTower.Tests/Tray/StripViewModelTests.cs`
  - `tests/BellTower.Tests/Tray/StripWindowTests.cs`
- Baseline commit: 2b13255
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline 2b13255 -Paths src tests docs README.md` -> `Summary: head=2b13255 baseline=2b13255 files=55 diff=b1b39c527d53 untracked=24/609f4866fed7`. The implementation is uncommitted in the worktree on branch `rework-notification-strip`.
- Before/after identity: after the analysis the same command printed `Summary: head=2b13255 baseline=2b13255 files=55 diff=b1b39c527d53 untracked=24/609f4866fed7`. The two outputs are identical and match the assignment. No unexpected mutation.
- Prior reports / rechecked findings: ANALYSIS-046 from [analysis-003.md](analysis-003.md); regression check of the QA-046 correction from [qa-003.md](qa-003.md)

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Performance (ANALYSIS-046): brush rebuild guard | Source read of `ChipViewModel.Apply` (`ChipViewModel.cs:102-130`) | `paletteChanged = !brushesBuilt \|\| !view.Palette.Equals(palette) \|\| view.Unverified != unverified` is computed before `Palette` and `Unverified` are assigned. The brushes are built and frozen only inside that guard, which also sets `brushesBuilt`. `Palette` is a `sealed record` of three strings (`src/BellTower/Core/Palette.cs:5`), so `Equals` compares by value | Correct. The first `Apply` (constructor) builds the brushes. Unverified -> verified with the same palette rebuilds them. A steady tick does not |
| Performance (ANALYSIS-046): derived properties | Source read of the setters at `ChipViewModel.cs:50,53,61` | `Headline` is raised from the `ReasonText` setter, `Glyph` from `Reason` and `RemindersText` from `Reminders`, each only when `Set` reports a change. `Apply` no longer raises them | Correct. Same pattern as `Name` -> `ShortName` |
| Performance (ANALYSIS-046): steady-state event count | `ObservableObject.Set` uses `EqualityComparer<T>.Default` (`src/BellTower/Tray/Shell/ObservableObject.cs:10-12`); test `TimerTicksAndMetadataChangesKeepItemInstancesAndReorderMovesThem` (`StripViewModelTests.cs:35-38`) | The test subscribes after the first two updates. It asserts that an elapsed-only tick raises exactly `[Elapsed]` | A steady tick raises only `Elapsed`. That runs `ChipElement.ChipChanged` -> `Refresh` once per second, the baseline deferred as ANALYSIS-004. The CPU and redraw benefit is a hypothesis; not measured |
| Regression: `Update` length check | Source read of `ChipViewModel.cs:94-100` | It compares the incoming view with the fields before `Apply`. The fix did not change it | No regression |
| Regression: QA-046 single card layout | Source read of `ChipCardWindow.xaml:19-34,109-129` | `IconRow` is now a `Grid` style with an Auto icon column and a `*` text column. The body `StackPanel` is inside the template's fixed `Width="340"` with margins of 14. The star column therefore gets a finite width, so `TextWrapping=Wrap` takes effect. The `Tag=""` collapse trigger moved unchanged to the `Grid` style. `RowIcon` keeps `Width=22` and `VerticalAlignment=Top`, so the icon stays on the first line of wrapped text | Correct for the single card, for both clients (the template does not depend on the client) |
| Regression: QA-046 list rows | Source read of `ChipCardWindow.xaml:144-191`, `Place` in `ChipCardWindow.xaml.cs` and `NonActivatingWindow.cs:65-76` | The list `ItemsControl` has only `MinWidth="340"`. The window is `SizeToContent="WidthAndHeight"`, and `DesiredPixelSize` measures with infinite width. The star columns therefore size to their content: the branch, worktree, name and headline lines in the list do not wrap, and the list gets wider instead. Before the fix the horizontal `StackPanel` rows behaved the same way | Not a regression: the behavior is unchanged from the reviewed state, and nothing is clipped at the card edge. QA-046's recommendation also named the list rows, so whether that part is required is for QA-R4 or orchestrator triage. Not rendered here |
| Regression: tests | Source read of both test files | `StripViewModelTests` adds the raised-event assertion inside the existing timer test, not as a separate test. The provider `[Theory]` `StripWindowTests.TheCardShowsTheChipFieldsAndTheListShowsEveryHiddenChip` adds a width bound `ActualWidth <= 340 - 28 - 22` and a two-line height check on the navigation text. The height check relies on the sample navigation text being long enough to wrap at about 290 px, which is the QA-046 reproduction case | No redundant test, parity stays a single theory, no wall-clock budget. Acceptable |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include src/BellTower/Tray/ChipViewModel.cs tests/BellTower.Tests/Tray/StripViewModelTests.cs tests/BellTower.Tests/Tray/StripWindowTests.cs` | exit 0 | Passed (C# only; the formatter does not check XAML) |
| Tests | not run | QA runs the suite at the same time. The source read and the existing assertions were enough | Not performed by design |

## Findings

**No findings.** I used none of the reserved IDs ANALYSIS-061..ANALYSIS-075.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-046 | `files=55 diff=b1b39c527d53 untracked=24/609f4866fed7` | Source read of `ChipViewModel.cs:46-130`. The brush guard covers the first `Apply`, a palette change and an `Unverified` change. `Headline`, `Glyph` and `RemindersText` are raised only from their source setters. `StripViewModelTests.cs:35-38` asserts that an elapsed-only tick raises exactly `[Elapsed]`. I did not run the test | verified (source observation). The CPU and redraw benefit remains a hypothesis; not measured |

## Assessment and limitations

- Scope covered: ANALYSIS-046, plus a regression read of the QA-046 card layout change and the two touched test files. This is a recheck, so I raise no new suggestions.
- The ANALYSIS-046 correction matches the proposed fix of about 10 lines that keeps behavior. It also handles both risks named in [analysis-003.md](analysis-003.md): building the brushes on the first apply, and rebuilding them on unverified -> verified.
- QA-046:
  - The single card now wraps.
  - In the list card, rows still size to their content, because the list has no width limit and the window measures with infinite width (`SizeToContent`). This was already the behavior before the fix, so it is not a regression.
  - QA-046's recommendation also mentioned the list rows, so QA-R4 or the orchestrator should decide whether that part is required. For the single user it matters only for unusually long branch or worktree names.
- Measurements not performed: tray CPU or `PropertyChanged` counts on a live dev build. No tests run, since QA owns the suite run. XAML layout was judged from the source, not from a render.
- Unexpected writes: none. The client refused the write of this report.
