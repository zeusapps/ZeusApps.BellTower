<!-- Saved by the orchestrator: report returned inline by reviewer AN-R1 (code-analyzer), client Claude Code 2.1.333 (subagent, auto mode), model claude-opus-5-5. Refusal: the client refused the reviewer's write to openspec/changes/rework-notification-strip/reports/analysis-001.md (known restriction, see docs/agent-workflow.md#known-client-restrictions). Text below is verbatim. -->

# Analysis report: rework-notification-strip / AN-R1

## Review target

- Reviewer / role: AN-R1 subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / agent subagent, auto mode / claude-opus-5-5
- Date: 2026-12-01T21:13Z
- Change root / assignment: `openspec/changes/rework-notification-strip` / AN-R1
- Task and requirement references: tasks 1.1-6.1 ([tasks.md](../tasks.md)); design D1-D12 ([design.md](../design.md)); [attention-notifications spec](../specs/attention-notifications/spec.md) (strip density, motion, collapse); [app-window spec](../specs/app-window/spec.md) (Strip page)
- Scope and relevant neighboring paths:
  - `src/BellTower/Tray/{StripViewModel,ChipViewModel,StripFit,StripAnchor,StripText,CardPlacement,NonActivatingWindow,StripWindow.xaml(.cs),ChipElement.xaml(.cs),ChipCardWindow.xaml(.cs),NoticeWindow.xaml(.cs),StripPreview,TrayApplication,SessionViewFactory,ChipView,StripPosition}.cs`
  - `src/BellTower/Tray/Shell/{StripPageViewModel,ShellViewModel}.cs`
  - `src/BellTower/Core/{StripOrientation,AppConfig,SessionPresentation}.cs`
  - `src/BellTower/Tray/TrayHost.cs` (neighbor)
  - the new and changed tests under `tests/BellTower.Tests`
- Baseline commit: 2b13255
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 2b13255 -Paths src tests tools docs README.md` -> `Summary: head=2b13255 baseline=2b13255 files=56 diff=d2781f1af3cc untracked=24/be9137d9d00f` (matches the assignment)
- Before/after identity: the same command after the analysis printed the same summary line. Nothing changed unexpectedly. Build and test output went only to the ignored `bin`/`obj` folders.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Build | `dotnet build -c Release --no-restore` | 0 warnings, 0 errors | passed |
| Tests | `dotnet test -c Release --no-build --no-restore` | 1963/1964 passed. One failure: `PrelaunchPresentationTests.ColorPrecedesTheNativeAgentAndItsFirstHookUsesTheSamePalette(noBackground: True)` with "Bell Tower state is busy." | A single filtered rerun of that class plus `ActualConsumerStartsAndRestartsWithCommittedHealth` passed 4/4. It looks like the unrelated lock-contention timing failure DEV-A recorded, and it is outside this target. |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <44 changed/added .cs files>` | exit 0 | passed. C# only; the formatter does not check XAML. |
| Architecture / layering | Inspection against `docs/development.md` and D1-D3 | The pure parts are fitting (`StripFit`), anchoring (`StripAnchor`), card placement (`CardPlacement`), glyph/color/timer text (`StripText`) and strip state and pulse selection (`StripViewModel`). All are tested without windows. The detail card (`ChipCardWindow`), the notice and the strip all derive from `NonActivatingWindow`, the one no-activate base from D1. The strip has no provider branches; the client appears only as display text from `SessionPresentation.ProviderLabel`. | Conforms. The code-behind animations (DEV-B's deviation from D5's XAML storyboards) are compact (`ChipElement.Timing`, `PulseRing`) and keep the motion-off branch in one place. No finding. |
| Duplication / dead code | `grep` for every new public member and for the removed WinForms names across `src`, `tests`, `tools` | Nothing still refers to `StripForm`, `ChipControl`, `ChipLayout`, `BufferedFlowLayoutPanel` or `NoticeForm`. Leftovers and unused members are in ANALYSIS-005/006. Orientation is applied two ways: ANALYSIS-007. | Findings |
| Performance: per-tick work (250 ms) | Traced `Tick` -> `StripViewModel.Update` -> `PropertyChanged` -> `StripWindow.ModelChanged` / `ChipElement.ChipChanged` in source | Three properties are raised on every tick, and each raise runs `SyncState`. A collapsed bell gets a new brush on each run. Every chip runs a full `Refresh` whenever its timer text changes. WPF caches the `SystemParameters` values read per tick, so those reads cost almost nothing. | ANALYSIS-003, -004 (hypotheses, not measured) |
| Performance: measuring only on `LayoutInvalidated` | Checked `ChipViewModel.Update`'s length check against `StripText.ShortElapsed` | Timer ticks are correctly excluded. The compact timer gains digits at 10 min and 1 h without triggering a re-measure. | ANALYSIS-002 (correctness); ANALYSIS-008 (allocation, hypothesis) |
| Performance: layered-window resize/animation | Traced `ChipElement.AnimateLength` (LayoutTransform) -> `SizeToContent` -> `SizeChanged` -> `Reposition` in source | Length motion relayouts and resizes the layered window on every frame, but only at left/top anchors, as the design's risk note expects. The re-measure in `Reposition`'s `DesiredPixelSize` costs little: WPF skips it when the constraint has not changed. | No finding. Smoothness is for native task 7.3. |
| Exit race (DEV-B CLI note) | Traced the `RefreshOverview` awaits, `TrayHost.Run` and `ExitThreadCore` in source | See ANALYSIS-001 | Finding. Not reproduced at 700 ms (the test file is outside my write scope). |
| Test redundancy | Compared the new and changed tests with project facts | `Wpf.Run` duplicates the STA runner in `AppWindowSmokeTests`. The pulse theory over the client covers no provider-dependent path. Two assertions test unused members (ANALYSIS-006). `StripOrientationConfigTests` and the Strip page settings test overlap only on "vertical persists", and each is required by a task (1.4 and 4.2). | ANALYSIS-009 |
| Parity | Inspection | `ChipViewFactoryTests` is a provider theory, and the card smoke test is a theory over Claude Code and Codex. The strip view model takes no provider input. | No parity gap in scope. Mixed sessions are covered by native task 7.2. |

## Findings

### ANALYSIS-001: The longer CLI test duration hides a tray exit race that a small product fix would remove

- Severity: warning
- Related task / requirement: 4.1, 6.1; DEV-B note on `CliTests.ActualConsumerStartsAndRestartsWithCommittedHealth`
- Locations:
  - `src/BellTower/Tray/TrayApplication.cs:20`, `:211`, `:257-297` (awaits at `:265`, `:266`, `:272`)
  - `src/BellTower/Tray/TrayHost.cs:24-37`
  - `tests/BellTower.Tests/Cli/CliTests.cs:177`
- Observation:
  - **Why it crashes.** `RefreshOverview` is `async void` and starts from the WinForms timer `Tick`, so its awaits capture `WindowsFormsSynchronizationContext`. The message loop can end through `Application.ExitThread` (`--duration-ms`), tray menu Exit, or `exit.request` from a version switch. That disposes the thread's marshaling control. A refresh still in flight then finishes on a pool thread and posts its continuation to that context. The post throws (`BeginInvoke` on a control without a handle) on the pool thread. The process ends with an unhandled exception, a non-zero exit code and stderr output, which matches DEV-B's description.
  - **Why a guard is not enough.** The existing `if (disposed) return;` at `:279` cannot help: the throw happens while the continuation is being posted, before any of its code runs.
  - **Why it shows up now.** The race predates this change, but the change makes it more likely. A tray with a waiting session now shows a WPF window on its first tick (Fluent theme load and first render). That delays the first refresh toward the 700 ms exit.
  - **What the test change does.** Raising the duration to 1500 ms only moves the test out of the race window. User exits and update switches still race. The change also adds about 3 s to the suite (2 providers × 2 restarts × 0.8 s).
  - **The other async paths are already safe.** Chip click, card actions and window actions all start from WPF input, so their continuations go through the WPF dispatcher. `Dispatcher.BeginInvoke` does not throw after the WinForms loop has ended.
  - **Stale comment.** The comment at `:20` ("a tray whose window is never opened never loads WPF, and exits as fast as before") is no longer true: the strip is WPF and is created in the constructor.
- Proposed improvement and benefit: Start the refresh under the WPF dispatcher's synchronization context, so its continuations never touch the WinForms marshaling control. This is about 4 lines in `Tick` at `:211`:
  ```csharp
  var previous = SynchronizationContext.Current;
  SynchronizationContext.SetSynchronizationContext(new System.Windows.Threading.DispatcherSynchronizationContext(strip.Dispatcher));
  try { RefreshOverview(live); } finally { SynchronizationContext.SetSynchronizationContext(previous); }
  ```
  The continuations still run on the same UI thread, now through the dispatcher, just as the `UpdateCheckFailed` and `DisplayChanged` marshaling already does. Restore `--duration-ms` to `700` and fix the comment at `:20`.
  - A broader alternative is replacing the WinForms tick timer with a `DispatcherTimer`. It works too, but unexpected `Tick` exceptions would then go to the dispatcher instead of WinForms `ThreadException`, so it is not the minimal fix.
  - More `disposed` checks alone would not fix it.
- Behavior-preservation risks: The refresh steps still run on the UI thread between the same awaits. Exceptions caught inside `RefreshOverview` behave as before. An exception that escapes the `async void` method would surface through the dispatcher instead of WinForms `ThreadException`; the method already catches the exception types it expects.
- Evidence type: source observation plus the developer's reproduction report. Not reproduced here.
- Verification / measurement plan: Apply the fix with the duration back at 700 ms. Run `dotnet test -c Release --no-build --no-restore --filter FullyQualifiedName~ActualConsumerStartsAndRestartsWithCommittedHealth` once, then the full suite once.
- Relationship: none

### ANALYSIS-002: The compact timer can get longer without a re-fit, so the measured lengths go stale

- Severity: warning
- Related task / requirement: 1.2, 2.1, 3.2; D2 ("timer text uses tabular digits so ticks never change lengths"); strip density requirement
- Locations:
  - `src/BellTower/Tray/ChipViewModel.cs:69-74` (`Update` length check)
  - `src/BellTower/Tray/StripText.cs:35-45` (`ShortElapsed`)
  - `src/BellTower/Tray/ChipElement.xaml.cs:154-155` (the measuring copy uses `Tabular(ShortElapsed(...))`)
- Observation:
  - Full density shows `HH:MM:SS`, which never changes width.
  - Compact shows `ShortElapsed`, which drops the leading zero hours and the minutes' leading zero: `9:59` becomes `10:00`, and `59:59` becomes `1:00:00`.
  - The measuring copy turns digits into 8 but keeps the digit count, so its length is only right for the digit count at measuring time.
  - `ChipViewModel.Update` reports a length change only for name, reason text, viewed and unverified. A compact chip that passes 10 minutes or 1 hour gets longer on screen without `LayoutInvalidated`, and the fit stays stale until something else changes.
  - Compact is used exactly when space is tight, so the strip can then run past the working area. `Reposition` then clamps it and rewrites the anchor point.
- Proposed improvement and benefit: Add one term to the length check: `|| StripText.Tabular(StripText.ShortElapsed(view.Elapsed)) != StripText.Tabular(StripText.ShortElapsed(elapsed))`. A re-fit then happens only at the two points where the digit count changes, never on an ordinary tick.
- Behavior-preservation risks: none beyond one extra measure per chip at those two moments.
- Evidence type: source observation
- Verification / measurement plan: an optional view-model check that `00:09:59` -> `00:10:00` raises `LayoutInvalidated` once and `00:10:00` -> `00:10:01` does not. Otherwise cover it in native task 7.2 with a compact strip near the screen width.
- Relationship: none

### ANALYSIS-003: Every tick raises three properties and repaints a collapsed bell, even when nothing changed

- Severity: suggestion
- Related task / requirement: 2.1, 3.2. A cost note; the "a chip at rest SHALL NOT animate" requirement is not violated.
- Locations:
  - `src/BellTower/Tray/StripViewModel.cs:141-144`
  - `src/BellTower/Tray/StripWindow.xaml.cs:193-213` (`ModelChanged`), `:215-251` (`SyncState`), `:222` (`new SolidColorBrush` while collapsed)
- Observation:
  - On every 250 ms tick, `Update` raises `Count`, `OverflowCount`, `MostUrgentReason` and `MostUrgentChip`, whether or not they changed.
  - `ModelChanged` runs `SyncState` for three of them, so `SyncState` runs at least three times per tick. Each run resets text, visibility and four resource references.
  - While collapsed, each run also assigns a new bell brush, which invalidates the bell's rendering. With no chips, each run also invokes `HoverEnded`.
  - Hypothesis: a collapsed, idle strip re-renders its layered window about 4 times per second (software rendering, because of `AllowsTransparency`). The expanded strip does redundant property work 12 times per second.
  - Nothing in production listens to `MostUrgentChip` (ANALYSIS-006).
- Proposed improvement and benefit: Raise these properties only when their value changes (compare with the values before the update, about 6 lines), and drop the `MostUrgentChip` raise. In `SyncState`, skip `BellPaint` when the reason color is unchanged, or keep one frozen brush per reason. An idle tick then does no strip work apart from the chips' timer text.
- Behavior-preservation risks: `SyncState` must still run when the count, overflow or urgent reason changes, and on collection changes. The collection-change path already calls it.
- Evidence type: performance hypothesis. The call chain is observed in source; the render cost is not measured.
- Verification / measurement plan: With an isolated data dir and five fake waiting sessions, sample the tray's `Process.TotalProcessorTime` over 60 s, collapsed and expanded, before and after the change. Alternatively, count `SyncState` calls with a temporary counter. Not performed.
- Relationship: none

### ANALYSIS-004: Each chip rebuilds all its brushes every second just to update its timer

- Severity: suggestion
- Related task / requirement: 3.2, 3.3
- Locations: `src/BellTower/Tray/ChipElement.xaml.cs:83-104` (`ChipChanged` default branch), `:130-158` (`Refresh`), `:160-175` (`DensityChanged`, which repeats the name and timer selection from `Refresh`)
- Observation:
  - Every `ChipViewModel` property change except `PulseToken` and `Viewed` runs the full `Refresh`, and `Elapsed` changes once per second per chip.
  - `Refresh` parses both palette colors, allocates three brushes (two unfrozen), sets a new foreground on seven text blocks, rebuilds the automation name with LINQ and reapplies the density margins.
  - Only `TimeText` and the automation name actually depend on the timer.
  - `DensityChanged` repeats the name and timer text selection, so that rule exists in two places.
- Proposed improvement and benefit: Split `Refresh` into two parts:
  - appearance (palette and unverified: brushes, dash, ring)
  - text (name, reason, timer, automation name, density)

  Run only the text part on an `Elapsed` change, and have `DensityChanged` call the text part instead of repeating it. This removes the duplicated lines and stops the per-second brush allocation and invalidation.
- Behavior-preservation risks: Palette and unverified changes must still repaint. The measuring copy (`measureOnly`) must keep its tabular digits.
- Evidence type: performance hypothesis for the cost; source observation for the duplication.
- Verification / measurement plan: the same bounded CPU sample as ANALYSIS-003. The existing `StripWindowTests` and the preview renders cover regressions.
- Relationship: none

### ANALYSIS-005: Leftovers of the WinForms tooltip: `SessionPresentation.ChipNavigation` and stale comments

- Severity: suggestion
- Related task / requirement: 1.1 (tooltip text dropped), 4.1 (WinForms strip deleted)
- Locations:
  - `src/BellTower/Core/SessionPresentation.cs:100`, `:103-112`
  - `tests/BellTower.Tests/Tray/Shell/SessionPresentationTests.cs:53-62` (the `chip` column and its assertion)
  - `src/BellTower/Tray/TrayApplication.cs:20`
- Observation:
  - `ChipNavigation` existed only for `ChipView.ToolTip`, which this change removed. Its only remaining caller is its own test.
  - The comments at `:100` and `:103` still describe "the chip tooltip".
  - Removing it takes out about 12 product lines and one test column.
  - Note for the orchestrator: the old tooltip's `terminal only` text told the user to run "Developer: Reload Window". `CardNavigation`, which the card now shows, does not. Deleting `ChipNavigation` changes no behavior, because that text can no longer be shown. Whether the card should carry the hint is a product decision.
- Proposed improvement and benefit: Delete `ChipNavigation` and the test's chip column. Update the two comments, and the `TrayApplication.cs:20` comment (also part of ANALYSIS-001).
- Behavior-preservation risks: none; no product caller.
- Evidence type: source observation (`grep` across `src`, `tests`, `tools`)
- Verification / measurement plan: build and test.
- Relationship: none

### ANALYSIS-006: New members that nothing in production uses

- Severity: suggestion
- Related task / requirement: 2.1, 3.1, 3.2, 3.4, 3.5
- Locations:
  - `src/BellTower/Tray/NonActivatingWindow.cs:99`, `:109`: the `OnMessage` virtual is never overridden.
  - `src/BellTower/Tray/StripViewModel.cs:47`: `MostUrgentChip`.
  - `src/BellTower/Tray/StripViewModel.cs:49`: `ToggleCollapsedCommand`. The bell toggles `Collapsed` directly in `StripWindow.BellUp`.
  - `src/BellTower/Tray/NoticeWindow.xaml.cs:20`: `MessageText`.
  - `src/BellTower/Tray/StripWindow.xaml.cs:78`: `Corner`.
  - `src/BellTower/Tray/ChipCardWindow.xaml.cs:92-93`: `Locate`, a one-line forwarder to `CardPlacement.Place`; the tests do not use it.
  - `src/BellTower/Tray/StripText.cs:9-11`: `IconFonts`, `Bell`, `Viewed`. The XAML hard-codes the same font list and glyphs (`StripWindow.xaml:26`, `ChipElement.xaml:22`, `:28`), so the same values live in two places.
  - `tests/BellTower.Tests/Tray/StripViewModelTests.cs:87-89`: assertions on `MostUrgentChip` and `ToggleCollapsedCommand`.
- Observation: about 15 product lines and 2 test assertions exist only for themselves or for their tests.
- Proposed improvement and benefit:
  - Delete the unused members.
  - Fold the `OnMessage` hook into `WindowProc` (return `IntPtr.Zero`).
  - Call `CardPlacement.Place` directly.
  - Drop the three `StripText` constants and keep the XAML values (or bind the XAML to them with `x:Static`; one source is enough).
  - Drop the two test assertions. `AnUnverifiedChipNeverPulsesAndCollapsedPulsesTheBellInstead` still covers collapse.
- Behavior-preservation risks: none; nothing in production references them.
- Evidence type: source observation (`grep`)
- Verification / measurement plan: build and test.
- Relationship: ANALYSIS-003 (the `MostUrgentChip` raise)

### ANALYSIS-007: Orientation is applied in two different ways

- Severity: suggestion
- Related task / requirement: 3.2, D9
- Locations:
  - `src/BellTower/Tray/StripWindow.xaml.cs:23-29` (`AxisConverter`), `:172`, `:191` (`ApplyOrientation` sets `Layout.Orientation` in code)
  - `src/BellTower/Tray/StripWindow.xaml:8`, `:34` (the items panel binds through the converter)
- Observation: Code-behind sets the outer `Layout` panel's orientation on every relayout. The items panel binds the same model property through `AxisConverter`. These are two mechanisms for one rule.
- Proposed improvement and benefit: Bind `Layout`'s `Orientation` with the same converter in XAML, and delete `ApplyOrientation` and its call. This saves about 3 lines and leaves one source for the axis. `Axis()` keeps reading `model.Orientation` for measuring.
- Behavior-preservation risks: The binding updates synchronously when `Orientation` is raised, which in `Update` happens before `LayoutInvalidated`. The measuring copies do not depend on the panel orientation.
- Evidence type: source observation
- Verification / measurement plan: `TheStripRendersAtEachDensityAndOverflowInBothOrientations`, which asserts chip order along the axis.
- Relationship: none

### ANALYSIS-008: Each re-fit creates three throwaway chip controls per chip

- Severity: suggestion
- Related task / requirement: 3.2, D2
- Locations: `src/BellTower/Tray/StripWindow.xaml.cs:127-160` (`MeasureLengths`, `Length`, `Measure`); `src/BellTower/Tray/ChipElement.xaml.cs:54-59` (`ForMeasure`)
- Observation:
  - Every `LayoutInvalidated` (membership, order, text, viewed or orientation change) calls `ChipElement.ForMeasure` three times per active chip.
  - Each call creates a new `UserControl` with `InitializeComponent`, allocates brushes, runs a regex replace, and adds and removes the control on `Scratch`.
  - Hypothesis: with about 7 chips that is 21 controls, a few milliseconds of UI-thread time per re-fit. Re-fits are rare, so this is low priority.
- Proposed improvement and benefit: Keep three measuring elements on `Scratch`, one per density, and set their `DataContext` per chip. The results are the same, and a re-fit no longer creates controls.
- Behavior-preservation risks: The measuring copies must stay `measureOnly` (no subscription, tabular digits). `Attach` already handles a replaced `DataContext` without subscribing when `measureOnly` is set.
- Evidence type: performance hypothesis
- Verification / measurement plan: Only if this is taken: time `Relayout` with a `Stopwatch` over 20 re-fits of `StripPreview.SampleChips(7)` in a throwaway local run, before and after. Not performed.
- Relationship: none

### ANALYSIS-009: Small test duplication

- Severity: suggestion
- Related task / requirement: 2.2, 3.1-3.5 (test hygiene per project facts)
- Locations:
  - `tests/BellTower.Tests/Testing/Wpf.cs` and `tests/BellTower.Tests/Tray/Shell/AppWindowSmokeTests.cs:25-56`: a second hand-written STA runner.
  - `tests/BellTower.Tests/Tray/StripViewModelTests.cs:92-109`: a `[Theory]` over the client.
- Observation:
  - `AppWindowSmokeTests` still has its own STA thread with catch and rethrow, which is exactly what the new `Wpf.Run` does.
  - The pulse theory runs the same `StripViewModel` path twice. The view model never reads `Client`, so both cases test one behavior.
  - Project facts ask for provider theories only where behavior depends on the provider, and for one test per behavior.
- Proposed improvement and benefit:
  - Have `AppWindowSmokeTests` use `Wpf.Run`. This removes about 12 lines and one copy of the timeout and rethrow logic.
  - Make the pulse test a `[Fact]` with one Claude Code chip and one Codex chip. It keeps the mixed-client data and runs once.
- Behavior-preservation risks: none for the product. `Wpf.Run`'s 60 s join replaces the smoke test's 30 s.
- Evidence type: source observation
- Verification / measurement plan: test run.
- Relationship: ANALYSIS-006 (the two assertions on unused members)

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | n/a |

## Assessment and limitations

- **Covered.** Source and tests for tasks 1.1-6.1 at the stated identity, checked for duplication, simplification and dead code; architecture (pure policy versus WPF code-behind, the shared no-activate base, `docs/development.md` layering); per-tick and measuring performance; and test redundancy. The layering conforms: policy that can be pure is pure and tested without windows, and all three windows share `NonActivatingWindow`. The WinForms strip is gone apart from the leftovers in ANALYSIS-005.
- **DEV-B CLI note.** I recommend the product fix in ANALYSIS-001 (start the overview refresh under the WPF dispatcher's synchronization context) and restoring the 700 ms duration, rather than keeping the test change. Guarding the continuation body alone does not prevent the crash, because the exception is thrown while the continuation is posted to the disposed WinForms marshaling control. Not reproduced: changing the test is outside my write scope.
- **Warnings.** ANALYSIS-001 (the exit race the test change hides) and ANALYSIS-002 (the fit goes stale when the compact timer gains digits). Everything else is a suggestion. All the suggestions remove code; the only code added would be ANALYSIS-002's one-line check and ANALYSIS-001's 4-line context switch.
- **Not measured.** The CPU and render costs in ANALYSIS-003, -004 and -008 are hypotheses with bounded measurement plans. Layered-window smoothness during length motion is for native task 7.3.
- **Full suite.** One failure outside the target (the state-busy timing failure in `PrelaunchPresentationTests`); it passed on a single filtered rerun.
- **Decision for the orchestrator.** Should the card's `terminal only` navigation text get back the "Developer: Reload Window" advice that the removed tooltip had (ANALYSIS-005)?
- **Unexpected writes.** None. The identity before and after matches. The client refused the report write, so this text is returned inline.
