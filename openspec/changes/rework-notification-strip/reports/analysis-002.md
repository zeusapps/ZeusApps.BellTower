<!-- Saved by the orchestrator: report returned inline by reviewer AN-R2 (code-analyzer), client Claude Code 2.1.333 (subagent, auto mode), model claude-opus-5-5. Refusal: the client refused the reviewer's write to openspec/changes/rework-notification-strip/reports/analysis-002.md (known restriction, see docs/agent-workflow.md#known-client-restrictions). Text below is verbatim. -->

# Analysis report: rework-notification-strip / AN-R2

## Review target

- Reviewer / role: AN-R2 subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / agent subagent, auto mode / claude-opus-5-5
- Date: 2026-12-01T21:34Z
- Change root / assignment: `openspec/changes/rework-notification-strip` / AN-R2 (recheck of ANALYSIS-002 plus regression review of the DEV-FIX1 corrections)
- Task and requirement references: tasks 2.1, 3.2, 4.1, 5.1, 6.1 ([tasks.md](../tasks.md)); D2 ([design.md](../design.md)); strip density requirement ([attention-notifications spec](../specs/attention-notifications/spec.md)); ledger entries ANALYSIS-002, QA-001..QA-004 ([findings.md](findings.md))
- Scope and relevant neighboring paths:
  - `src/BellTower/Tray/ChipViewModel.cs` (`Update` length check)
  - `tests/BellTower.Tests/Tray/StripViewModelTests.cs` (`ACompactTimerGainingADigitInvalidatesTheLayoutButOrdinaryTicksDoNot`)
  - `src/BellTower/Tray/TrayApplication.cs` (`ExitSafeContext`, lazy window creation, `windowsCreated`, the `[MethodImpl(NoInlining)]` helpers, deferred `UpdateCheckFailed`)
  - `src/BellTower/Tray/StripAnchor.cs` (`Inside`) and its two callers in `src/BellTower/Tray/StripWindow.xaml.cs`
  - `src/BellTower/Tray/StripPreview.cs` (`Render` margin)
  - `tests/BellTower.Tests/Tray/StripAnchorTests.cs`, `tests/BellTower.Tests/Cli/CliTests.cs` (duration back at 700 ms)
  - neighbor: `src/BellTower/Tray/StripText.cs` (`ShortElapsed`, `Tabular`)
- Baseline commit: 2b13255
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 2b13255 -Paths src tests tools docs README.md` -> `Summary: head=2b13255 baseline=2b13255 files=55 diff=70cb7ee9b7b4 untracked=24/3e1d48eeca7f` (matches the assignment)
- Before/after identity: the same command after the analysis printed the same summary line. Nothing changed unexpectedly. Build and test output went only to the ignored `bin`/`obj` folders.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md); rechecked ANALYSIS-002

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Build | `dotnet build -c Release --no-restore` | 0 warnings, 0 errors | passed |
| Targeted tests | `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~StripViewModelTests\|FullyQualifiedName~StripAnchorTests\|FullyQualifiedName~ActualConsumerStartsAndRestartsWithCommittedHealth"` | 26/26 passed. The CLI test now runs at 700 ms (`CliTests.cs` has no diff against the baseline). | passed |
| Full suite | `dotnet test -c Release --no-build --no-restore` | 1969/1969 passed | passed (one run) |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <ChipViewModel, TrayApplication, StripAnchor, StripPreview, StripWindow.xaml.cs, StripViewModelTests, StripAnchorTests, CliTests>` | exit 0 | passed (C# only) |
| ANALYSIS-002 fix | Inspection of `ChipViewModel.cs:69-75` against `StripText.ShortElapsed` | The check compares `ShortElapsed(...).Length` of the old and new timer. The compact formats are `m:ss`, `mm:ss`, `h:mm:ss` and `hh:mm:ss`, and each length has exactly one digit and colon layout. Equal length therefore means equal `Tabular` text, which is the measuring copy's input. So the check matches the `Tabular` comparison I proposed and needs no regex. Full density is fixed-width, but the fit uses all three densities, so a re-fit at 10 min and 1 h is also correct when full is shown. A viewed chip gets one harmless extra re-fit at those moments. | Verified. See the Re-verification table. |
| ANALYSIS-002 test | Read the test and compared it with project facts | One `[Fact]` on the public `Update` path. It checks the add, an ordinary tick (09:58 -> 09:59), the 10 min step, a tick after it, and the 1 h step. It is not provider-dependent and duplicates no other test. | Conforms |
| Performance: new length check | Source observation | Each 250 ms tick now builds two short strings and two split arrays per chip. This is negligible next to the per-tick costs already deferred as ANALYSIS-003/004. | No regression |
| Architecture / complexity: `ExitSafeContext` | Traced `Tick` -> `RefreshOverview` awaits -> `ExitSafeContext.Post` -> the inner `WindowsFormsSynchronizationContext`; compared with the AN-R1 proposal | My AN-R1 proposal (`DispatcherSynchronizationContext`) needs a WPF dispatcher on every overview refresh. That would load WPF in an idle tray and undo the QA-002 fix. The developer's wrapper keeps the WinForms context, so the steps still run on the UI thread between the same awaits. It drops only a post that throws because the marshaling control is gone. Re-entering the wrapper inside the posted callback makes every later await of the same refresh go through the guard, which is needed because `WindowsFormsSynchronizationContext` is sealed. The wrapper is private, about 25 lines, and applies only around `RefreshOverview`. The `inner ?? new()` fallback (pool-thread posting) cannot occur in production: `Tick` always runs under the WinForms context (timer) or the WPF context (the `MarkViewed` call after a WPF-started `Navigate`). The other async paths are still the WPF-started ones described in AN-R1. | Justified by the lazy-WPF constraint. No finding. |
| Architecture / complexity: lazy windows | Inspection of `TrayApplication.cs:18-22`, `:125-172`, `:236`, `:471-505` | WPF types appear only in the four `NoInlining` helpers, `EnsureStrip` (called only from `UpdateStrip`), `Navigate` and `RaiseWindow`. `Navigate` and `RaiseWindow` run only after WPF is already loaded (chip click, app window). `windowsCreated` mirrors the window fields, so it is a second source of truth, but it has three readers and the stated reason (keeping WPF types out of `Tick`, `DisplayChanged` and `ExitThreadCore`). Nothing enforces this rule at compile time; a later edit to `Tick` that names `strip` would quietly bring back QA-002. Whether WPF stays unloaded is QA's recheck. | Acceptable. No finding. See the note on `ExitThreadCore` in the assessment. |
| Simplification: `UpdateCheckFailed` | Diff against the baseline | The pool-thread callback now only stores the message (`Volatile.Write`), and `Tick` shows it via `Interlocked.Exchange`. This replaces the baseline's `BeginInvoke` plus handle and disposed guards with two lines and needs no window. The cost is a delay of up to 250 ms, and two failures within one tick show only the last. | Simpler than before. No finding. |
| Duplication: `StripAnchor.Inside` | Inspection of `StripAnchor.cs:33-36`, `StripWindow.xaml.cs:186`, `:312`, `StripAnchorTests.cs:46-57` | Pure 3-line rule, one `[Theory]` over the four corners. The expression `Screen.FromPoint(StripAnchor.Inside(anchor, corner)).WorkingArea` appears at both callers. The two lookup sites existed before the correction, and the correction changed both consistently. | No regression |
| Complexity: preview margin | Inspection of `StripPreview.cs` `Render` | The bitmap size now adds the root's margin on each axis. The change is one expression and adds no new mechanism. | No regression |
| Parity | Inspection | None of the corrections branch on the provider. The ANALYSIS-002 test exercises the provider-independent view model. | No parity gap in scope |

## Findings

**No findings.** This is a recheck, so per the role I raise no new suggestions. The corrections bring in no regression in duplication, complexity, architecture or performance.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-002 | `head=2b13255 baseline=2b13255 files=55 diff=70cb7ee9b7b4 untracked=24/3e1d48eeca7f` | `ChipViewModel.Update` (`src/BellTower/Tray/ChipViewModel.cs:71-72`) now reports a length change when the compact timer's character count changes. Inspection shows that equal length equals equal `Tabular` measuring text for every `ShortElapsed` format, so the re-fit happens exactly at 9:59 -> 10:00 and 59:59 -> 1:00:00, and never on an ordinary tick. `StripViewModelTests.ACompactTimerGainingADigitInvalidatesTheLayoutButOrdinaryTicksDoNot` passed (targeted run 26/26, full suite 1969/1969). | verified |

## Assessment and limitations

- **Covered.** The ANALYSIS-002 correction and its test. The DEV-FIX1 changes in `TrayApplication.cs` (`ExitSafeContext`, lazy window creation with `windowsCreated` and the `NoInlining` helpers, the deferred `UpdateCheckFailed`), `StripAnchor.Inside` and its callers, and the `StripPreview` margin. These were reviewed for regressions in duplication, complexity, architecture and performance only. Whether the QA findings are now correct is left to QA-R2.
- **Design choice on QA-001/ANALYSIS-001.** I accept the developer's `ExitSafeContext` over my AN-R1 proposal. The `DispatcherSynchronizationContext` I proposed would have loaded WPF on every overview refresh and broken the QA-002 fix. The wrapper is the smallest option that keeps both the UI-thread steps and the lazy WPF load.
- **Note for the orchestrator (no finding; it predates this change).** `ExitThreadCore` guards the strip windows with `windowsCreated` and `CloseWindows`, but in the same method it still calls `window?.Exit()` on the WPF-typed `AppWindow` field (`TrayApplication.cs:501`, unchanged from the baseline). By the reasoning in the comment at `:21`, compiling `ExitThreadCore` resolves `AppWindow`, so an idle tray probably loads WPF when it exits anyway, as it did on the baseline. This affects only exit time, not idle memory. If QA-R2's exit-time measurements show it matters, the one-line remedy is to move `window?.Exit()` into `CloseWindows` and set the flag in `RaiseWindow`. This is a hypothesis and was not measured.
- **Not measured.** No CPU, memory or timing measurements were taken. Whether WPF stays unloaded when idle and whether the exit is clean belong to QA-R2's recheck.
- **Unexpected writes.** None. The identity before and after matches. The client refused the report write, so this text is returned inline.
