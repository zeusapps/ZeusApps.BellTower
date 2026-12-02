> Saved by the orchestrator. Reviewer: AN-R1 code-analyzer, Claude Code 2.1.334, subagent in auto mode, model claude-opus-5-5. The client refused the reviewer's native write to this path, and the report was returned as text and saved verbatim below.

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.334 / claude-opus-5-5
task / finding IDs: AN-R1, tasks 1.1-1.3, 2.1, 3.1-3.2, 4.1-4.2, 5.1, 6.1 / ANALYSIS-001, ANALYSIS-002 (both suggestion)
changed or report paths: none written. The write to openspec/changes/show-change-progress/reports/analysis-001.md was refused; the full report text is below.
checks: dotnet build -c Release --no-restore -> passed (up to date, 0 warnings, 0 errors); dotnet test -c Release --no-build --no-restore --filter (ChangeProgress, ChipViewFactoryTests, SessionsViewModelTests, StripViewModelTests, ShellViewModelTests) -> passed (34/34); dotnet format --verify-no-changes --include <changed .cs files> -> passed; full test suite -> not run (only the progress-related filter); timing of the refresh pass -> not run (performance statements are hypotheses)
target identity: before head=10f2d7c baseline=10f2d7c files=27 diff=88a1dcdaf996 untracked=6/e86e52f4e08d; after the same line, matching
limitations / decisions needed: The report write was refused once and not retried, so the orchestrator needs to save the text below. No visual, native or Fluent brush-key runtime checks (QA and tasks 7.1-7.2 own them). No decisions needed.
next: The orchestrator saves the report, then triages ANALYSIS-001 and ANALYSIS-002 (both can be deferred).
```

# Analysis report: show-change-progress / round 1

## Review target

- Reviewer / role: AN-R1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334, subagent (code-analyzer role), auto mode / claude-opus-5-5
- Date: 2026-12-02T09:45Z (start)
- Change root / assignment: `openspec/changes/show-change-progress` / AN-R1
- Task and requirement references: tasks 1.1-1.3, 2.1, 3.1-3.2, 4.1-4.2, 5.1, 6.1 ([tasks.md](../tasks.md)); design D1-D7 ([design.md](../design.md)); [session-identity](../specs/session-identity/spec.md) "OpenSpec change progress", [attention-notifications](../specs/attention-notifications/spec.md) "Chip detail card", [app-window](../specs/app-window/spec.md) "Session cards", "Session detail view", "Navigation pane presentation"
- Scope and relevant neighboring paths: `src/BellTower/Core/ChangeProgress.cs`, `src/BellTower/Core/SessionPresentation.cs`, `src/BellTower/Sessions/ChangeProgressReader.cs`, `src/BellTower/Tray/ProgressDisplay.cs`, `src/BellTower/Tray/TrayApplication.cs` (`RefreshOverview`, `Chips` call), `src/BellTower/Tray/SessionViewFactory.cs`, `ChipView.cs`, `ChipViewModel.cs`, `SessionCard.cs`, `StripPreview.cs`, `ChipCardWindow.xaml`, `Shell/ProgressRow.xaml`, `Shell/SessionsPage.xaml`, `Shell/SessionDetailView.xaml`, `Shell/AppWindow.xaml`, `Shell/PageViewModel.cs`, `Shell/SessionCardViewModel.cs`, `Shell/SessionDetailViewModel.cs`, the new and modified tests, `README.md`, `docs/architecture.md`. Neighbors: `Core/WorkClassifier.cs`, `Sessions/IdentityResolver.cs`, `Tray/Shell/ObservableObject.cs`, `docs/development.md`.
- Baseline commit: 10f2d7c
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 10f2d7c -Paths src tests README.md docs` -> HEAD 10f2d7c72952e2dbe973cace989fa7a0ab3ceb09; manifest 27 entries (6 untracked, 21 modified, matching the hand-off list); tracked diff SHA-256 88a1dcdaf996d4ef5d4ffcf06c8c4c20dd08987e557c98292cd5d9ef7ab5b984; untracked hashes: ChangeProgress.cs b47b688c..., ChangeProgressReader.cs dca21bac..., ProgressDisplay.cs 4d57c923..., ProgressRow.xaml 783cb9e0..., ChangeProgressTests.cs 27077098..., ChangeProgressReaderTests.cs f5ec4b2d...; summary `head=10f2d7c baseline=10f2d7c files=27 diff=88a1dcdaf996 untracked=6/e86e52f4e08d`
- Before/after identity: after the analysis the same command printed `head=10f2d7c baseline=10f2d7c files=27 diff=88a1dcdaf996 untracked=6/e86e52f4e08d`. Identical to the before line and to the hand-off; no unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Duplication: wording/policy | Inspection; grep for `ProgressText`/`ProgressShort`/`ProgressFraction`/`ProgressDisplay` | Wording exists once in `SessionPresentation` (Core). Its only production consumer is `ProgressDisplay.From`, which all three view models (`ChipViewModel`, `SessionCardViewModel`, `SessionDetailViewModel`) call. No provider branch anywhere in the progress path; the reader takes `SessionIdentity` only. | No drift possible between surfaces; no per-provider policy. The bar/section visibility rule lives in `ProgressDisplay.From` (Tray) next to the wording in Core; one chain, so no finding. |
| Duplication: change-name rule | grep `IsChangeName`, `openspec", "changes"` across `src` | `ChangeProgressReader.Read` has its own path-safety guard while `WorkClassifier.IsChangeName` is the canonical change-name rule used by the providers | ANALYSIS-001 (suggestion) |
| Duplication: XAML | Inspection of `ChipCardWindow.xaml` and `Shell/ProgressRow.xaml` | The 4 px `ProgressBar` with its `ShowsBar` style trigger is written twice; the rest of the chip row differs legitimately (icon row, `HeaderBrush`, card text styles) | ANALYSIS-002 (suggestion). `ProgressRow.xaml` is correctly shared by the Sessions card and the detail view's Identity section. |
| Simplification / leftovers | Inspection of the diff | No leftovers, no version branches, no safeguards beyond the accepted deviations. The `readText` seam is accepted. | No further finding |
| Architecture (docs/development.md) | Layer check | Pure parser and value type in Core (no disk), the disk reader with caches in Sessions, projection (`ProgressDisplay`, `SessionViewFactory`) in Tray. `PageViewModel.Glyph` sits next to `Title` and follows the existing pattern. | Conforms |
| Performance: 2 s pass | Inspection, cost model (hypothesis, not measured) | For each live session with a work subject: up to 3 `Directory.Exists`, 1 `FileInfo` stat, and a read and parse only when write time or size changed. The archive is enumerated only when no root has the active folder, then at most once per root per 30 s. A session without a subject returns before any I/O. The archive `Regex` is constructed once per such call. | Hypothesis: well below a millisecond per session per pass on a local disk; no finding. A bounded check, if ever wanted, is a stopwatch around `progressReader.Read` in a disposable run with 10 sessions. Not performed. |
| Cache correctness and bounds | Inspection | The `files` cache is keyed by full path (case-insensitive) and holds (write time, length, value), with insertion-order eviction at 128. On an I/O failure it returns the last cached value for the path, or None. The `archives` cache is keyed by root and holds 30 s entries; at capacity it evicts even when the key already exists (same pattern as `IdentityResolver.Toplevel`). | Correct for the spec. The extra eviction cannot be reached with one user's roots (far fewer than 128); no finding. After a change is archived, the row can be hidden for up to 30 s if another session has already cached that root's archive list (design-accepted cache life). |
| Root order | Inspection plus reader test | `[WorkingCheckout, SelectionRoot, LaunchDirectory ?? sessionDirectory]` de-duplicated by `CheckoutPolicy.SamePath`. Every root is checked for the active folder before any archive lookup, which matches the spec's "no lookup location has the change in `openspec/changes/`". | Correct |
| Threads | Inspection of `RefreshOverview` and the `refreshing` guard | The reader runs inside `Task.Run`, one at a time, because `RefreshOverview` is guarded by `refreshing` and awaits each session in turn. The `progress` dictionary is written after the awaits, on the UI context, and read by `Chips` on the UI thread. The identity comes from `identities.Get` after `IdentityResolver.RefreshAsync` (and after `claudeNames.Prepare` for Claude), so `WorkingCheckout` is current. | Correct. One extra thread-pool hop per session per pass (hypothesis: negligible). |
| Notification churn | `ObservableObject.Set` uses `EqualityComparer<T>.Default`; `ProgressDisplay` is a record | An unchanged progress raises no `PropertyChanged` on any of the three view models. Progress is not part of the chip key, episode or order. | Matches D4 and the "Task checked while waiting" scenario |
| Growth | grep `contexts` in `TrayApplication` | The `progress` dictionary, like the existing `contexts`, is never pruned of ended sessions | Existing pattern with tiny entries; the tray restarts on update. No finding. |
| Tests | Inspection; `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~ChangeProgress\|FullyQualifiedName~ChipViewFactoryTests\|FullyQualifiedName~SessionsViewModelTests\|FullyQualifiedName~StripViewModelTests\|FullyQualifiedName~ShellViewModelTests"` | 34 passed, 0 failed. Parity is covered by provider theories in the factory, strip and Sessions tests. The reader and parser tests are provider-free, which fits a provider-free API. No twin tests. `StripWindowTests.Bars` copies the existing `TextBlocks` visual-tree walk (about 15 lines, test-only). | No redundant behavior tests. The test-helper copy is below the finding threshold. |
| Build / format | `dotnet build -c Release --no-restore` (up to date, 0 warnings, 0 errors); `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <changed .cs files>` | exit 0 | Passed. XAML is not covered by the formatter. |
| Docs | Read the `README.md` and `docs/architecture.md` diffs | Consistent with the implementation | No finding |

## Findings

### ANALYSIS-001: Reuse the canonical change-name rule in `ChangeProgressReader`

- Severity: suggestion
- Related task / requirement: 1.2; session-identity "OpenSpec change progress"
- Locations: `src/BellTower/Sessions/ChangeProgressReader.cs:22` (guard), `:36` (archive regex built with `Regex.Escape`); canonical rule `src/BellTower/Core/WorkClassifier.cs:10` and `:48-49` (`\A[a-z0-9]+(?:-[a-z0-9]+)*\z`), already used by `Providers/OpenSpecSelectionReader.cs:113,148` and `WorkClassifier.ChangeFromPath`
- Observation: The reader adds a second, ad hoc rule for what a change name may be: `IndexOfAny(['/', Path.DirectorySeparatorChar, ':'])` plus `"."`/`".."`. Every other place that turns a name into an `openspec/changes/<name>` path uses `WorkClassifier.IsChangeName`. A free-text pinned change (`SessionDetailViewModel.DraftChange` is not validated) therefore goes through a different gate here than elsewhere.
- Proposed improvement and benefit: Replace the guard with `!WorkClassifier.IsChangeName(change)` (one line). This keeps one rule. It also makes `Regex.Escape` unnecessary, because a valid name has no regex metacharacters, and stops file-system probes for pinned free text that cannot be an OpenSpec change. The accepted deviation (unsafe names read as None) still holds, because the canonical rule rejects every name the current guard rejects.
- Behavior-preservation risks: A pinned change with upper-case letters or underscores now reads as None, where today it can match a folder case-insensitively. OpenSpec change folders are kebab-case, so this does not affect real use. A pin named exactly `archive` still matches the archive folder and shows Planning, with or without this change; nobody pins that name, so no code is needed.
- Evidence type: source observation
- Verification / measurement plan: The existing `ChangeProgressReaderTests` keep passing. No new test is needed for a suggestion.
- Relationship: none

### ANALYSIS-002: The progress bar block is duplicated between the chip card and `ProgressRow.xaml`

- Severity: suggestion
- Related task / requirement: 3.1, 4.1; D6
- Locations: `src/BellTower/Tray/ChipCardWindow.xaml:125-136` (inside the progress `IconRow` starting at line 120); `src/BellTower/Tray/Shell/ProgressRow.xaml:7-18`
- Observation: Both files declare the same `ProgressBar` (`Minimum=0`, `Maximum=1`, `Height=4`, `MinHeight=4`, `Margin=0,4,0,0`, `Value` bound to `Progress.Fraction`). Each copy collapses through its own inline `Style BasedOn="{StaticResource {x:Type ProgressBar}}"` with a `DataTrigger` on `Progress.ShowsBar` (about 11 lines each). The rest of the chip row differs for good reasons (icon row, `HeaderBrush` foreground, card text styles) and should stay separate.
- Proposed improvement and benefit: Collapse the bar with `Visibility="{Binding Progress.ShowsBar, Converter={StaticResource Visible}}"`. `SessionsPage` and `SessionDetailView` already declare a `BooleanToVisibilityConverter`; the chip card would add one, or the converter can be declared inside `ProgressRow.xaml`. This removes both inline styles, and therefore the need for `BasedOn`, because the implicit Fluent `ProgressBar` style then applies unchanged. Optionally, one keyed `ProgressBar` style in `ProgressRow.xaml`, merged into `ChipCardWindow`, could hold the shared geometry, so the bar height and margin are defined once.
- Behavior-preservation risks: The bar must keep the implicit Fluent template; a converter binding keeps it. The chip card window lives in `BellTower.Tray`, not `Shell`, so merging `ProgressRow.xaml` there needs a pack URI. If that is unwanted, use the converter only and keep the geometry duplicated.
- Evidence type: source observation
- Verification / measurement plan: The existing `StripWindowTests` card smoke test (bar visible for open tasks, collapsed for a chip without progress) and a look at the preview PNGs from task 3.2.
- Relationship: none

## Re-verification

None. This is the first round.

## Assessment and limitations

- Scope covered: every file in the review target plus the neighbors listed above. The implementation meets the analysis focus. Progress wording and state are defined once and shared by all four surfaces through `ProgressDisplay.From`. There is no per-provider policy, and parity is exercised by provider theories. Layering follows `docs/development.md`. The 2 s pass adds only metadata calls unless `tasks.md` changed. The cache, the root order and the UI-thread/`Task.Run` split are correct.
- Both findings are deferrable suggestions; there are no warnings or critical findings.
- Clients: the analysis is static and provider-neutral. Claude Code and Codex share every code path inspected, and the filtered test run covered both providers' theories.
- Not performed: no timing of the refresh pass was measured, so performance statements are hypotheses. No visual or native checks were made (QA and tasks 7.1-7.2 own them). Whether the Fluent brush keys (D7) exist was not checked at runtime. The full test suite was not run; only the progress-related filter was.
- Writes: none by this analyzer (the report write was refused); only normal ignored build/test outputs. Identity before and after: `files=27 diff=88a1dcdaf996 untracked=6/e86e52f4e08d`.
- Decisions needed: none. Triage of ANALYSIS-001 and ANALYSIS-002 is the orchestrator's.
