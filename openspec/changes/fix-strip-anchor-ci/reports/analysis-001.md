<!--
Saved by the orchestrator from the reviewer's returned text (write fallback).
Reviewer: code-analyzer subagent; client: Claude Code 2.1.334; mode: subagent, auto mode; model: claude-opus-5-5.
Refusal message: the client says subagents return findings as text (native write of reports/analysis-001.md refused).
-->

# Analysis report: fix-strip-anchor-ci / ANALYSIS-R1

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334 / subagent, auto mode / claude-opus-5-5
- Date: 2026-12-02T11:41:56Z (start), 2026-12-02T11:47Z (end)
- Change root / assignment: `openspec/changes/fix-strip-anchor-ci` in worktree `../ZeusApps.BellTower-stripfix` / ANALYSIS-R1
- Task and requirement references: tasks 1.1, 2.1, 2.2 (reviewed under 3.1); [proposal](../proposal.md), [design](../design.md), [tasks](../tasks.md), [diagnosis](../evidence/diagnosis-001.md); `attention-notifications` requirement "Position persistence and display recovery", scenario "Strip near the right edge grows"
- Scope and relevant neighboring paths: `tests/BellTower.Tests/Tray/StripWindowTests.cs`, `tests/BellTower.Tests/Tray/AudioQueueTests.cs`, `evidence/diagnosis-001.md`; neighbors read: `src/BellTower/Tray/StripWindow.xaml.cs` (`Relayout`, `WorkingLength`, `Reposition`, `SyncState`), `src/BellTower/Tray/NonActivatingWindow.cs` (`DesiredPixelSize`, `PixelBounds`, `MoveTo`, `Present`), `src/BellTower/Tray/StripFit.cs`, `src/BellTower/Tray/StripViewModel.cs` (`Fit`, `Count`), `src/BellTower/Tray/ChipElement.xaml`, `src/BellTower/Tray/AudioQueue.cs`, `tests/BellTower.Tests/Testing/StandIns.cs`
- Baseline commit: `fd9689a`
- Implementation identity (before):
  - HEAD `fd9689a21bdae6191d0a17809267b63118022cbb`, baseline `fd9689a21bdae6191d0a17809267b63118022cbb`
  - Manifest: `? openspec/changes/fix-strip-anchor-ci/evidence/diagnosis-001.md`, `M tests/BellTower.Tests/Tray/AudioQueueTests.cs`, `M tests/BellTower.Tests/Tray/StripWindowTests.cs`
  - Tracked diff SHA-256 `3d76d24b8333bbf925114b8076ef8d421c2e589f44b570f6ea00caaee88bd74c`; untracked `38552534be47e648917909d2c34352c42840d90eaa56e4c2d7ba072df10a5ebe  evidence/diagnosis-001.md`
  - `Summary: head=fd9689a baseline=fd9689a files=3 diff=3d76d24b8333 untracked=1/82b69c0aafd9`
- Before/after identity: after the analysis the same command printed `Summary: head=fd9689a baseline=fd9689a files=3 diff=3d76d24b8333 untracked=1/82b69c0aafd9`. It matches the before line, so nothing changed. No files were written: the report write was refused and the text was returned inline.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Diagnosis: cause | Compared the evidence numbers with the Win32 contract. Primary doc: `GetSystemMetrics`, `SM_CXMAXTRACK`/`SM_CYMAXTRACK` ("default maximum width of a window ... This metric refers to the entire desktop") | The 12-chip row at 96 DPI caps 1998 px to 1727 px and moves the right edge by exactly 271 px. For CI, the hosted runner's 1024 px screen plus a 20 px frame gives 1044, and 1235 - 1044 = 191, which is the observed drift. It failed the same way on both attempts, which points to a fixed limit and not to timing. | Sound. The runner's screen width is inferred, not measured, as the evidence says. Also see ANALYSIS-004 about the coordinate space of the local numbers. |
| Diagnosis: does the product prevent it? (both orientations, any scaling) | Read `StripWindow.Relayout`/`WorkingLength`, `StripFit.Fit`, `NonActivatingWindow.DesiredPixelSize` at `fd9689a` | Along the strip's axis, `Fit` keeps `handle + chips <= (WorkingArea - 20 px) / PixelScale - chrome` (DIPs), so the window is `ceil(DIP * scale) <= WorkingArea - 19 px`. That stays below the cap at any scale, because the cap is at least the screen size, which is at least the working area. Vertical strips use `area.Height`, horizontal strips use `area.Width`. Across the axis the strip is bounded by the chip content (`NameText MaxWidth=240`). The cap covers the whole desktop, so a strip fitted to any monitor's working area also stays below it on multi-monitor setups. | Sound for both orientations and all scalings. One exception is not raised under the robustness scope: Fit's overflow branch on a working area smaller than the handle plus the +N element. A transient during chip exit animations on a strip that already fills the screen is a hypothesis only and was not measured. |
| Test: strip (simplicity, path) | Read `StripWindow.SyncState`, then traced `model.Update` through `ChipsChanged` and `SyncState` | `SyncState` calls `Present()` as soon as `Count > 0`. The sibling theory asserts `IsVisible` and never calls `Present()`. | The explicit `Present()` does nothing (ANALYSIS-001). The poll loop and the screen-width guard go beyond what the measured cause needs (ANALYSIS-002). |
| Test: strip (hides regressions?) | Inspection of `SettleToContent` | The loop waits for the window size to match the desired size, not for the corner to be right. The corner assertions stay exact (`Right`/`Bottom == -19000`) after both placements. | It does not hide corner drift. It is not a wall-clock budget: it is a bounded wait with `StandIns.Deadline`, the same as `StandIns.WaitFor`. The 1 to 2 chip growth still covers the scenario. |
| Test: audio (determinism) | Read `AudioQueue.Run` | The worker calls `valid(item)` inside the drain loop. The test's `valid` blocks on `allQueued`, which is set only after all three enqueues. When it is released, the same loop dequeues the remaining two items, so the batch is always 3 and plays as one aggregate. No product change. | Deterministic and the smallest available seam. One coupling: it relies on validation happening during the drain. If that moves, the race comes back as flakiness, not as a false pass. Acceptable. |
| Test: audio sibling | Read the code and timed the run (below) | `MixedClaudeAndCodexAggregateUsesTheSameMicrophonePolicy` has the same items, microphone state, defaults and assertions as the theory case `reminderLike: false`. Its `Sink.Release` is never set. | Duplicate. It has the same race but cannot fail from it, and it costs 3 s per run (ANALYSIS-003). |
| Parity | Inspection | Strip placement and the audio queue are shared code. The strip test uses `SampleChips` (Claude Code and Codex chips), and the audio tests mix `claude:` and `codex:` keys. | No provider-specific logic. Both clients are covered by the same tests. No parity gap. |
| Checks | `dotnet test tests/BellTower.Tests -c Release --no-build --no-restore --filter "FullyQualifiedName~StripWindowTests\|FullyQualifiedName~AudioQueueTests"` (build output newer than both sources) | 55 passed, 0 failed, 7 s | Passed at local 150 % scaling only. The 100 % (96 DPI) case was not reproduced here (see the diagnosis). |
| Checks | Same filter for the three affected tests with a normal-verbosity logger | Strip test 455 ms; theory 14 ms / 2 ms; `MixedClaudeAndCodexAggregateUsesTheSameMicrophonePolicy` **3 s** | Measured. Supports ANALYSIS-003. |
| Checks | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <two test files>` | exit 0 | Passed. |

## Findings

No critical findings and no acceptance-breaking warnings. All four findings are suggestions.

### ANALYSIS-001: `strip.Present()` in the strip test does nothing; the design's premise is wrong

- Severity: suggestion
- Related task / requirement: 2.1; design "Context" bullet 2, decision 2
- Locations: `tests/BellTower.Tests/Tray/StripWindowTests.cs:86`; `src/BellTower/Tray/StripWindow.xaml.cs:241-249` at `fd9689a`
- Observation: `model.Update(SampleChips(1), ...)` inserts a chip. That raises `ChipsChanged`, which calls `SyncState`, which runs `Reposition(); Present();` because `!IsVisible && model.Count > 0`. So the window is already shown when the test calls `strip.Present()`, and `Present()` returns at once because of `if (!IsVisible)`. The original test therefore already tested a shown window. The design's "The failing test never shows the window" is wrong, and the diagnosis's "hidden" rows cannot happen with this test's setup.
- Proposed improvement and benefit: remove the line (1 line). The test then no longer suggests that it moved to a different path.
- Behavior-preservation risks: none. The window is shown by the product path either way.
- Evidence type: source observation, consistent with the sibling theory asserting `IsVisible` without `Present()`.
- Verification / measurement plan: run `ABottomRightAnchoredStripKeepsItsCornerWhenChipsAreAdded` once without the line.
- Relationship: none

### ANALYSIS-002: `SettleToContent` polls and guards more than the measured cause needs

- Severity: suggestion
- Related task / requirement: 2.1
- Locations: `tests/BellTower.Tests/Tray/StripWindowTests.cs:98-111`
- Observation: the evidence shows a fixed size cap, not a timing problem. CI drifted by exactly the cap amount on both attempts, and the single `ContextIdle` placement passed locally every time. The 13-line helper adds two things on top of that. A deadline poll loop waits for a resize that has already finished after one `ContextIdle`, because WPF resizes and raises `SizeChanged` (which calls `Reposition`) within the same layout pass. Two assertions also guard the same cap: `width < VirtualScreen.Width` (a proxy) and `Assert.Equal(DesiredPixelSize(), PixelBounds().Size)` (the exact condition, covering both axes). The helper is not a wall-clock budget and it does not hide corner drift.
- Proposed improvement and benefit: keep the original `strip.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle)` after each `Clamp()`, and replace the helper with one `Assert.Equal(strip.DesiredPixelSize(), strip.PixelBounds().Size)` before each corner assertion. If the cap is ever hit, the failure message then shows both sizes (for example 1235 against 1044) immediately instead of after a 25 s wait. This removes about 12 lines and one mechanism.
- Behavior-preservation risks: if a future WPF version deferred the HWND resize past `ContextIdle`, the size assertion would fail explicitly instead of waiting. That would be visible, not silent.
- Evidence type: source observation plus the diagnosis numbers. Settling within one `ContextIdle` was not measured separately at 96 DPI.
- Verification / measurement plan: one run of the strip test at local scaling, plus the CI Validate run (task 3.2), which provides the 100 % case.
- Relationship: none

### ANALYSIS-003: The sibling `MixedClaudeAndCodexAggregateUsesTheSameMicrophonePolicy` duplicates the theory, can pass without aggregating and costs 3 s

- Severity: suggestion (it does not fail CI, so it does not block acceptance)
- Related task / requirement: 2.2; project test rule "one test per behavior"
- Locations: `tests/BellTower.Tests/Tray/AudioQueueTests.cs:394-407`, compared with `:409-430`
- Observation: the sibling enqueues the same three mixed `claude:`/`codex:` items with an active microphone and default `AppConfig`, and makes the same two assertions as `NormalAndReminderLikeMixedProviderAggregatesUseSharedPolicy(reminderLike: false)`. It has the same race, but in a form that cannot fail. Its `Sink.Release` is never set, so if the worker takes item one alone, the first `Play` (phrase `null` under the active microphone, one reason) blocks, and both assertions still pass without any aggregate. Because `Release` is never set, the sink also blocks the worker until `AudioQueue.Dispose` gives up after `Join(3000)`. Measured duration: 3 s, against 2-14 ms for the theory cases.
- Proposed improvement and benefit: delete the sibling (14 lines including the attribute). The now-deterministic theory case `false` covers the same behavior. This saves 3 s per test run and removes a test that can pass without testing aggregation. It is a small deletion in a file this change already edits, so it can be folded in without a separate round if the orchestrator wishes.
- Behavior-preservation risks: none. No other assertion depends on it.
- Evidence type: measured result (duration) and source observation (duplicate and masked race).
- Verification / measurement plan: run `AudioQueueTests` once after the deletion.
- Relationship: none

### ANALYSIS-004: The diagnosis evidence mixes coordinate spaces in its local metrics

- Severity: suggestion
- Related task / requirement: 1.1
- Locations: `openspec/changes/fix-strip-anchor-ci/evidence/diagnosis-001.md`, "Method" (last sentence) and the first table row
- Observation: "Method" gives the default context as system-aware 150 % with "screen 1707 px wide, maximum tracking width 1727". In the same context the table records a 4-chip window of 1853 px that was not capped. Both can only be true if 1707/1727 were measured in the DPI-unaware (virtualized) context, where 2560 / 1.5 = 1707. As written, the evidence contradicts its own cap at 150 %. This does not undermine the cause, because the 96 DPI 12-chip row reproduces the cap in a consistent space.
- Proposed improvement and benefit: state that 1707/1727 are the unaware-context values (or give the system-aware values), so the evidence agrees with itself.
- Behavior-preservation risks: none (evidence only).
- Evidence type: source observation (internal arithmetic consistency)
- Verification / measurement plan: reread. No new measurement is needed.
- Relationship: none

## Re-verification

None (first round).

## Assessment and limitations

- Diagnosis: sound. A Windows size limit explains the exact CI drift (191 px), the deterministic repeat and the local pass. That limit is the maximum tracking size, which per the documentation covers the whole desktop. Before the window is sized, the product's `Relayout` fits the strip to `(working area - 20 px) / scale` along its axis, for horizontal (width) and vertical (height) strips and at any scaling. It cannot ask for a window at the cap. Classifying the problem as test-only is correct, and no product change is warranted. Both clients share this path, so there is no parity gap.
- Test changes: both are correct and deterministic, and neither weakens the corner assertion. The strip test is more complex than needed (ANALYSIS-001, ANALYSIS-002). The audio gate is the minimal seam. The pre-existing sibling audio test duplicates the fixed theory and is the only real cleanup opportunity (ANALYSIS-003).
- Severity gate: nothing is critical or acceptance-breaking, so no fix round is required. ANALYSIS-001 to ANALYSIS-003 are optional deletions that make the code simpler (about 27 lines in total). ANALYSIS-004 is evidence-only.
- Not performed: a 96 DPI local run (that needs the diagnostic setup the developer removed; the CI Validate run in task 3.2 is the acceptance check for 100 %); a measurement of the runner's screen width; a measurement of the transient-during-exit-animation hypothesis (out of scope for robustness).
- Unexpected writes: none. The client refused the report write, so the text is returned inline for the orchestrator to save. Identity is unchanged before and after.
