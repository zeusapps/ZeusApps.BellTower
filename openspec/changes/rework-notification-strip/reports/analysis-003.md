<!-- Saved by the orchestrator: report returned inline by reviewer AN-R3 (code-analyzer), client Claude Code 2.1.333 (subagent, auto mode), model claude-opus-5-5. Refusal: the client refused the reviewer's write to openspec/changes/rework-notification-strip/reports/analysis-003.md (known restriction, see docs/agent-workflow.md#known-client-restrictions). Text below is verbatim. -->

# Analysis report: rework-notification-strip / AN-R3 (DEV-CARD light review)

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / subagent, auto mode / claude-opus-5-5
- Date: 2026-12-01T22:20Z
- Change root / assignment: `openspec/changes/rework-notification-strip` / AN-R3 (light review of DEV-CARD)
- Task and requirement references: DEV-CARD, design D8 "Card layout (revised 2026-12-01 ...)", task 3.4
- Scope and relevant neighboring paths: `src/BellTower/Tray/ChipCardWindow.xaml(.cs)`, `ChipView.cs`, `ChipViewModel.cs`, `SessionViewFactory.cs`, `ChipElement.xaml.cs` (`Mix` now internal), `StripPreview.cs`, `tests/BellTower.Tests/Tray/StripWindowTests.cs`. Neighbors read: `StripWindow.xaml(.cs)`, `StripViewModel.cs`, `TrayApplication.cs` (tick), `StripText.cs`, `Core/SessionPresentation.cs`, `Core/GitContext.cs`, `Shell/ObservableObject.cs`, `tests/BellTower.Tests/Sessions/PresentationAgreementTests.cs`.
- Baseline commit: 2b13255
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 2b13255 -Paths src tests tools docs README.md` -> `Summary: head=2b13255 baseline=2b13255 files=55 diff=e3b21d68ce0e untracked=24/706c3e7b6a09` (tracked diff SHA-256 `e3b21d68ce0ef52cbc39aec9c48a6b7e71150e4a31bc57a77f1e02da541ee9b2`; matches the assignment)
- Before/after identity: after the analysis the same command printed the identical summary line. No unexpected mutation.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md), [analysis-002.md](analysis-002.md); no rechecks assigned. ANALYSIS-004 (deferred) is related to ANALYSIS-046 and ANALYSIS-047.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Performance: per-tick cost of the new properties | Traced `TrayApplication.Tick` (250 ms timer) -> `UpdateStrip` -> `StripViewModel.Update` -> `ChipViewModel.Update`/`Apply` -> `PropertyChanged` -> `ChipElement.ChipChanged` and the card bindings | `Apply` allocates two new brushes and raises three computed properties on every call, so five `PropertyChanged` events fire per chip per tick even when nothing changed | ANALYSIS-046 (event count is a source observation; CPU cost is a hypothesis, not measured) |
| Duplication: header colors | Compared `ChipViewModel.Apply` with `ChipElement.Refresh` | The unverified wash (gray, 0.55) and the foreground parse exist in both; the view model calls the view class `ChipElement` for `Parse`/`Mix` | ANALYSIS-047 |
| Duplication: `Details` vs `Branch`/`Worktree` | `grep` for `Details` consumers across `src`, `tests` | The card no longer shows `Details`. Its only product consumer is the chip's automation name. The same git data travels twice, and the sample data already disagree | ANALYSIS-048 |
| Duplication: glyph and headline rules | Compared `ChipViewModel.Glyph`/`Headline` with `StripText.Glyph` and `SessionPresentation.Capitalize` | `Glyph` reuses `StripText.Glyph` (good). `Headline` copies the private `SessionPresentation.Capitalize` | ANALYSIS-049 |
| Duplication: card XAML | Read `ChipCardWindow.xaml` | `ChipActions`/`CompactActions` differ only in button style. The branch/worktree rows appear in both the single and list templates at different sizes, and the viewed glyph is a literal, as in `ChipElement.xaml` and `StripWindow.xaml` | Not raised: the sizes differ by design (D8 compact list). Merging them would need a parameterized style for little gain |
| Responsibilities: view model vs XAML | Inspection | Text rules (`Headline`, `RemindersText`, `Glyph`) sit in the view model and are testable without windows. Visibility is handled by XAML triggers (empty `Tag`, `Viewed`, `Unverified`). That split is sound. The one drift (the view model depends on the `ChipElement` view for colors) is in ANALYSIS-047 | See ANALYSIS-047 |
| Parity | Inspection of `SessionViewFactory.Chips` and the card test | `Client`, `Branch`, `Worktree` and `Reminders` come from shared code with no provider branch. The card test is one theory over both clients | No gap. Covers Claude Code and Codex |
| Test redundancy | Read `StripWindowTests` against project facts | `TheCardShowsTheChipFieldsAndTheListShowsEveryHiddenChip` is a single provider theory covering both card modes, with no twin tests | No finding |
| Checks | `dotnet build -c Release --no-restore`; `dotnet test -c Release --no-build --no-restore --filter StripWindowTests\|ChipViewFactoryTests\|PresentationAgreementTests`; `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <target .cs files>` | Build: 0 warnings, 0 errors. Tests: 14 passed. Format: exit 0 | Passed |

## Findings

### ANALYSIS-046: Every tick, each chip raises five properties and repaints, even when nothing changed

- Severity: warning
- Related task / requirement: DEV-CARD, D8, task 3.4
- Locations: `src/BellTower/Tray/ChipViewModel.cs:101-127` (`Apply`, in particular `:117-126`); consumers `src/BellTower/Tray/ChipElement.xaml.cs:101` (`ChipChanged` default branch -> `Refresh`, `:130-158`) and the `HeaderBrush`/`OnHeaderBrush` bindings in `ChipCardWindow.xaml`
- Observation:
  - `StripViewModel.Update` calls `ChipViewModel.Update` -> `Apply` for every chip on every 250 ms tick (`TrayApplication.cs:236-238`).
  - `Apply` parses both palette colors, then allocates and freezes two new `SolidColorBrush` objects. `ObservableObject.Set` compares brushes by reference, so `HeaderBrush` and `OnHeaderBrush` raise `PropertyChanged` on every call.
  - `Apply` also raises `Headline`, `Glyph` and `RemindersText` unconditionally.
  - That is five events per chip per tick. Each one runs the full `ChipElement.Refresh`, which parses two colors, allocates three brushes, sets seven foregrounds and rebuilds the automation name with LINQ. The result is about 20 full refreshes per chip per second. Before this change it was about 1 (when `Elapsed` changed), which is the cost ANALYSIS-004 already deferred.
  - While a card is open, its header `Border.Background`, the pill border, the dash stroke and the list stripes get a new brush 4 times a second.
- Proposed improvement and benefit (about 10 lines, behavior-preserving):
  - Rebuild the two brushes only when `Palette` or `Unverified` changes. `Palette` is a record, so value equality works; compare it before assigning.
  - Raise `Headline` from the `ReasonText` setter, `Glyph` from the `Reason` setter and `RemindersText` from the `Reminders` setter, like `Name` already raises `ShortName`.
  - Steady-state ticks then raise nothing except `Elapsed` once per second, which brings the cost back to the ANALYSIS-004 baseline.
- Behavior-preservation risks:
  - The constructor path must still set the brushes on the first `Apply`. Today's initial values are `Transparent`/`Black`, so a guard on "palette changed" also fires the first time.
  - An unverified -> verified transition with the same palette must still rebuild the header brush, so the guard needs `Unverified` as well as `Palette`.
- Evidence type: source observation for the event count; performance hypothesis for CPU and redraw cost (the strip is an `AllowsTransparency` layered window, which renders in software per design Risks).
- Verification / measurement plan: optional and bounded. With 4 sample chips on an isolated dev build, compare tray CPU in Task Manager details over 60 s before and after, or count `PropertyChanged` events per `Update` with an existing view-model test fixture in a scratch run (no new test needed). Regressions: the existing `StripWindowTests` and the preview card PNGs.
- Relationship: amplifies the deferred ANALYSIS-004 (same `Refresh` path); ANALYSIS-047 would shrink each `Refresh`.

### ANALYSIS-047: The header color rule exists in both the view model and the chip control, and the view model depends on the control for it

- Severity: suggestion
- Related task / requirement: DEV-CARD, D8, D10
- Locations: `src/BellTower/Tray/ChipViewModel.cs:117-123`; `src/BellTower/Tray/ChipElement.xaml.cs:138-146`, `:272-274` (`Parse`, `Mix`, `Mix` made internal for this change)
- Observation:
  - `ChipViewModel.Apply` computes `Unverified ? Mix(accent, #808080, .55) : accent` and the `Palette.Foreground` brush.
  - `ChipElement.Refresh` computes the same fill and foreground independently.
  - Two copies of the "unverified = accent washed toward gray" rule can drift between the chip and its card header. In addition, the view model now calls static helpers on a view class (`ChipElement.Parse`/`Mix`), which inverts the view-model -> view direction.
- Proposed improvement and benefit:
  - Keep the rule in one place, the view model (`HeaderBrush`, `OnHeaderBrush`, built only on change per ANALYSIS-046), and have `ChipElement` use `chip.HeaderBrush` for `Surface.Background` and `chip.OnHeaderBrush` for the dash and text foregrounds.
  - Move `Parse`/`Mix` to the view model, or a small private color helper there, so `ChipElement` no longer exports them. Only the ring tint (`Mix(accent, White, .35)`) still needs the accent; the view model can expose it as one more brush, or `ChipElement` can keep that single line.
  - Net effect: about 6 lines removed from `Refresh`, one rule instead of two, and no view-model dependency on a control. It also removes most of `Refresh`'s per-call allocation (ANALYSIS-004).
- Behavior-preservation risks: Chips must look the same, including the unverified dash and the ring color. The measuring copies (`ForMeasure`) read the same view model, so the measured lengths do not change. The preview PNGs show any visual regression.
- Evidence type: source observation.
- Verification / measurement plan: compare the preview PNGs (`bell-tower preview <out>.png`, all densities and cards) before and after, and run the existing `StripWindowTests`.
- Relationship: ANALYSIS-004, ANALYSIS-046.

### ANALYSIS-048: `Details` is now a leftover that carries the same git data as `Branch`/`Worktree`

- Severity: suggestion
- Related task / requirement: DEV-CARD, D8
- Locations: `src/BellTower/Tray/ChipView.cs:6` (`Details` parameter); `src/BellTower/Tray/ChipViewModel.cs:59`, `:112`; `src/BellTower/Tray/SessionViewFactory.cs:22`; `src/BellTower/Tray/ChipElement.xaml.cs:156` (only product consumer: the automation name); `src/BellTower/Tray/StripPreview.cs:16-29` (seven sample `Details` strings); `tests/BellTower.Tests/Sessions/PresentationAgreementTests.cs:61`, `:71-72`
- Observation:
  - The redesigned card binds `Branch` and `Worktree` and no longer shows `Details` (`GitContext.ToString()`, "worktree: X  branch: Y"). `ChipView` now carries the same git context twice, in two formats.
  - The sample data already disagree. `codex:ui` has `Details = "branch: feature/strip"` but `Worktree = "strip-ui"`. This is the drift two fields invite.
- Proposed improvement and benefit:
  - Remove `Details` from `ChipView`, `ChipViewModel` and `SessionViewFactory.Chips`, along with the sample strings.
  - Build the chip's automation name from `Branch`/`Worktree` instead.
  - Point the three `PresentationAgreementTests` assertions at `Branch`/`Worktree`.
  - Size: one record parameter, one property and field, one factory argument, seven sample strings, three assertions. That leaves one source for the chip's git context.
- Behavior-preservation risks:
  - The screen-reader name changes wording (for example, it would read the branch and worktree without the "worktree:"/"branch:" labels unless the automation name adds them).
  - `GitContext.ToString`/`SessionPresentation.GitLine` stay, because the Sessions page uses them.
  - `PresentationAgreementTests` checks chip/card agreement. It must still compare the same git values after the switch.
- Evidence type: source observation.
- Verification / measurement plan: build. Run `PresentationAgreementTests`, `ChipViewFactoryTests` and `StripWindowTests`.
- Relationship: none.

### ANALYSIS-049: `ChipViewModel.Headline` copies `SessionPresentation.Capitalize`

- Severity: suggestion
- Related task / requirement: DEV-CARD, D8
- Locations: `src/BellTower/Tray/ChipViewModel.cs:67`; `src/BellTower/Core/SessionPresentation.cs:135`
- Observation: The card headline capitalizes the reason with the same expression as the private `SessionPresentation.Capitalize`, which the Sessions page headline uses on the same `AlertPolicy.ReasonText`. That makes two copies of the "reason as a headline" rule.
- Proposed improvement and benefit: Make `Capitalize` internal (or public) in `SessionPresentation` and call it from `Headline`. That is a one-line change and keeps one rule for both surfaces.
- Behavior-preservation risks: none; identical expression.
- Evidence type: source observation.
- Verification / measurement plan: build. `StripWindowTests` asserts that the headline appears on the card.
- Relationship: none.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| n/a | n/a | No rechecks assigned | not performed |

## Assessment and limitations

- Covered: the DEV-CARD card redesign and its supporting model, factory, preview and test changes at the stated identity, checked for duplication, simplification, responsibility split, per-tick cost and test redundancy. Both clients go through the same code. The card test is one provider theory and has no redundancy.
- Recommendation: ANALYSIS-046 is the only finding worth fixing before release. It is introduced by this change, and the fix is a small guard plus moving three raises. ANALYSIS-047 to -049 are optional cleanups and can go with the deferred ANALYSIS-004.
- Measurements not performed: no CPU or redraw measurement. ANALYSIS-046's cost is a hypothesis; only the event count is observed from source.
- Limitation: the target files are untracked, so DEV-CARD's own delta cannot be separated from earlier rounds by diff. Attribution follows the assignment's list of DEV-CARD additions (`Branch`, `Worktree`, `Headline`, `Glyph`, `RemindersText`, `HeaderBrush`, `OnHeaderBrush`, `Mix` internal).
- No unexpected writes: the report write was refused and nothing else was written. The build and test runs wrote normal ignored outputs. The orchestrator owns triage and ledger status.
