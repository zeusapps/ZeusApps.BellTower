> Saved by the orchestrator. Reviewer: AN-R1 code-analyzer; client: Claude Code 2.1.333, delegated code-analyzer subagent (non-interactive); model: claude-opus-5-5. The client refused the reviewer's own report write ("The client refused my write of the report, so the full text is below"). The text below is the returned report, verbatim.

# Analysis report: add-app-window / AN-R1

## Review target

- Reviewer / role: AN-R1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / delegated code-analyzer subagent (non-interactive) / claude-opus-5-5
- Date: 2026-12-01T13:04Z
- Change root / assignment: `openspec/changes/add-app-window` / AN-R1
- Task and requirement references: tasks 1.1, 1.2, 2.1-2.3, 3.1-3.4, 4.1-4.5, 5.1, 5.2, 6.1 ([tasks.md](../tasks.md)); [design.md](../design.md) decisions "WPF window on the WinForms message loop", "Keyed in-place session refresh", "One shared presentation mapping", "Capability-driven native-title row" and "Settings pages over the existing configuration store"; [app-window spec](../specs/app-window/spec.md); developer handoffs [implementation-001](../evidence/implementation-001.md) and [implementation-002](../evidence/implementation-002.md)
- Scope and relevant neighboring paths:
  - Scope: `src/BellTower/Tray/Shell/**`, `src/BellTower/Tray/TrayApplication.cs`, `src/BellTower/Tray/TrayMenu.cs`, `src/BellTower/Tray/SessionCard.cs`, `src/BellTower/Tray/SessionViewFactory.cs`, `src/BellTower/Tray/ChipView.cs`, `src/BellTower/Core/SessionPresentation.cs`, `src/BellTower/Core/NativeNameCapability.cs`, `src/BellTower/BellTower.csproj`, `tests/BellTower.Tests/BellTower.Tests.csproj`, `tests/BellTower.Tests/Tray/Shell/**`.
  - Neighbors read: `src/BellTower/Core/NativeNamePolicy.cs`, `src/BellTower/Sessions/NativeNameControl.cs`, `src/BellTower/Sessions/SessionCatalog.cs`, `src/BellTower/Hosts/NavigationReasons.cs`, `src/BellTower/Diagnostics/DiagnosticsReporter.cs`, `src/BellTower/Tray/TrayHost.cs`, `src/BellTower/Tray/TrayController.cs`, `src/BellTower/Updates/UpdateTransaction.cs` (stop path only), `tests/BellTower.Tests/Updates/DevBuildTests.cs`.
- Baseline commit: 0e5fa81 (branch `add-app-window`, dirty tree)
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 0e5fa81 -Paths src tests docs README.md` before the analysis printed `Summary: head=0e5fa81 baseline=0e5fa81 files=60 diff=f60a2da70400 untracked=35/e321f72d7bc0`, which matches the assignment.
- Before/after identity: the same command after the analysis printed `Summary: head=0e5fa81 baseline=0e5fa81 files=60 diff=f60a2da70400 untracked=35/e321f72d7bc0`. It is identical, so there were no unexpected edits.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Leftovers of removed features | `git diff 0e5fa81`; searches for `Overview`, `ReminderSettingsForm`, `SetStatus`, `tray menu` and `Sessions window` in `src` and `tests` | Nothing references `OverviewForm`, `OverviewRow`, `ReminderSettingsForm` or their tests any more. Two user-visible product strings still point to the tray menu. | ANALYSIS-001. `RefreshOverview`, `nextOverview` and the log code `overview-refresh-failed` are only names. Renaming them would be churn, so there is no finding for them. |
| Duplicated per-provider policy (Claude Code and Codex) | Search for `"codex"`/`"claude"` branches in `src/BellTower`; read `NativeNameCapability`, `NativeNamePolicy` and `NativeNameControl` | `src/BellTower/Tray/**` has no provider branch. Core has two provider branches: `ProviderLabel` and the native-name decision. "Claude Code cannot write native titles" is decided in 3 places. | ANALYSIS-002 |
| Shared presentation (chips and cards) | Read `SessionPresentation`, `SessionViewFactory.Chips`, `ChipView` and `SessionCardViewModel` | Chips do not use `GroupOf` or `WaitingSince`. Chips and cards each have their own table that maps navigation precision to a sentence. | ANALYSIS-003 |
| Simplification of view models | Compared the `{Binding}` paths in the XAML with the view-model members; read `SessionDetailViewModel` | 5 members are neither bound nor tested. The color-error path can never run. Two blocks repeat code. | ANALYSIS-004 |
| Two mechanisms for one job | Read the `TrayApplication` constructor, `Tick` and `SettingsPageViewModel` | The 250 ms tick reads the configuration again anyway. Mute has two separate write paths. | ANALYSIS-005 |
| Lifetime / exit race | Read `RefreshOverview`, `ExitThreadCore`, `TrayHost.Run` and the `UpdateTransaction` stop wait | The race already existed at the baseline. Now it can only happen after the window was opened. The switch waits for the instance mutex. | ANALYSIS-006: a documented limitation is enough; no code. I did not reproduce or measure the crash. |
| Test redundancy against the project test rules | Read every test under `tests/BellTower.Tests/Tray/Shell/` | Two behaviors are tested again through another layer. | ANALYSIS-007. Every other test checks one behavior. Claude Code/Codex parity is a `[Theory]` over the provider. Mixed-provider coverage comes from `CardsAreGroupedOrderedAndCounted` and the window smoke test. |
| Architecture against `docs/development.md` | Inspection | `SessionPresentation` (Core) holds UI wording but no controls, as `CodexName` and `Title` already did. `ISessionActions` and `IUpdateActions` have fakes, so they are a replaceable boundary. `PageViewModel` and `SettingsPageViewModel` share real behavior (status, `OnShown`, read and write). The window is created lazily, there is no `System.Windows.Application` (the smoke test asserts this) and no MVVM package. | No finding |
| Refresh cost (the 2-second refresh now feeds the view models) | Inspected `SessionsViewModel.Apply`, `SessionGroupViewModel.Sync`, `SessionCardViewModel.Update` and `SessionDetailViewModel.Update` | `Set` suppresses unchanged notifications. Untouched cards raise only text that depends on time (`Headline` of waiting cards). `Sync` is O(n²) for a dozen or fewer sessions, plus small LINQ allocations. Nothing is subscribed while the window has never been created. `SessionDetailViewModel.Update` raises `IsDirty`, `CanSave` and 7 `CanExecuteChanged` events on every refresh. | Performance hypothesis only, not measured: the cost is negligible at the expected session count. No finding. |
| csproj | Inspected the diff | `UseWPF`, `NoWarn WPF0001` and the two restored implicit usings are needed in both projects. | No finding |
| Formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <the 37 changed or new .cs files under src and tests>` | Exit code 0 | Passed |
| Build / tests | Not run | QA-R1 runs them on the same identity. | Not performed |

## Findings

### ANALYSIS-001: Product text still points the user to the removed tray-menu setting

- Severity: warning
- Related task / requirement: 5.2, 6.1; app-window "Settings pages"; attention-notifications "Tray controls"
- Locations:
  - `src/BellTower/Hosts/NavigationReasons.cs:27-29` (`WindowOnlyPresentationOff`: "Turn it on in the Bell Tower tray menu, or select the tab manually.")
  - `src/BellTower/Diagnostics/DiagnosticsReporter.cs:136` (`SettingName = "Title and color native sessions (tray menu)"`)
  - Comment only: `src/BellTower/Tray/NoticeForm.cs:4` ("the Sessions window")
- Observation:
  - "Title and color native sessions" moved to the Terminals page (`AppWindow.xaml:78`) and is gone from the tray menu.
  - The navigation notice and the `doctor` output still name the tray menu.
  - Both clients show the notice: Claude Code (direct) and Codex `--no-daemon` sessions in Windows Terminal while presentation is off.
  - The documentation search in task 6.1 covered docs and README, not product strings.
- Proposed improvement and benefit: change the two strings so they name the Terminals page of the Bell Tower window. For example: "Turn it on on the Terminals page of the Bell Tower window, or select the tab manually." and "Title and color native sessions (Terminals page)". Optionally fix the comment as well. It is a two-line change, and the user gets an instruction they can follow.
- Behavior-preservation risks: `ClickReasonTests` compares against the constant, not the literal text, so it needs no change. `SettingName` is display text.
- Evidence type: source observation
- Verification / measurement plan: search `src` for "tray menu" and confirm that every remaining hit is accurate. Run `ClickReasonTests`.
- Relationship: none

### ANALYSIS-002: The native-title capability is decided in three places, not in "one place"

- Severity: warning
- Related task / requirement: 2.2, 3.3, 3.4; design "Capability-driven native-title row"; app-window "Session detail parity between clients"; AGENTS.md parity rule (no duplicated policy)
- Locations:
  - `src/BellTower/Core/NativeNameCapability.cs:8-19`
  - `src/BellTower/Core/NativeNamePolicy.cs:42-46` (`ClaudeWriteStatus`, and `StatusFor` with `provider == "claude"`)
  - `src/BellTower/Sessions/NativeNameControl.cs:12-19` (`SetEnabled` throws for `"claude"`)
  - `src/BellTower/Tray/Shell/SessionDetailViewModel.cs:202-205`
  - `src/BellTower/Tray/Shell/SessionDetailView.xaml`: a hard-coded caption, "This is unfinished work in Bell Tower, not a limit of this session.", shown for every `NativeUnsupported`
- Observation:
  - The design says `sync-native-session-titles` changes the answer "in one place". `NativeNameCapability.For` is actually a third, independent copy of the rule that Codex can write native titles and Claude Code cannot.
  - `NativeNamePolicy.StatusFor` still checks the provider itself. It is used by the CLI `native-sync` and by `SessionCatalog.NativeNameSynchronization`.
  - `NativeNameControl.SetEnabled` also still checks the provider itself.
  - `NativeNameCapability.Status` returns the unsupported reason first, so the Claude branch in `StatusFor` can never run on that path.
  - The ternary on line 204 of the detail view model repeats a decision that `Status` already makes.
  - The view hard-codes "unfinished work" for every unsupported answer.
  - The `_ =>` branch handles a provider that does not exist.
  - Enabling Claude Code native titles would need edits in at least 3 files.
  - `NativeNamePump`'s `"codex"` filter selects the Codex runtime transport. That belongs to the adapter and should stay.
- Proposed improvement and benefit: make `NativeNameCapability.For(provider).Supported` the only decision.
  - `StatusFor` and `SetEnabled` branch on it and keep their current wording and exception.
  - Alternatively, fold `For` into `NativeNamePolicy` and delete the extra class.
  - The detail view uses `NativeStatus = NativeNameCapability.Status(...)`.
  - Drop the `_ =>` branch.
  - This is about 10 lines, and the next change flips one switch.
- Behavior-preservation risks:
  - Keep the `ClaudeWriteStatus` wording on the CLI and diagnostics surfaces.
  - Keep the `NotSupportedException` for Claude Code (`TraySessionActions` catches it).
  - The detail view text must stay "Writing Claude Code native titles is not supported yet", as the spec scenario requires.
- Evidence type: source observation
- Verification / measurement plan: run the existing `NativeTitleControlsFollowTheCapabilityWhileOtherSectionsMatch` theory and the native-name control and CLI tests for both providers. No new test is needed.
- Relationship: none

### ANALYSIS-003: Chips keep their own copy of the Needs-you rule and their own navigation table

- Severity: suggestion
- Related task / requirement: 2.1, 3.1; design "One shared presentation mapping"; app-window "Sessions page ... SHALL list the same sessions as the chip strip"
- Locations:
  - `src/BellTower/Tray/SessionViewFactory.cs:10-17`
  - `src/BellTower/Core/SessionPresentation.cs:47-56` (`GroupOf`, `WaitingSince`) and `:93-112` (`ChipNavigation`, `CardNavigation`)
  - `src/BellTower/Tray/Shell/SessionCardViewModel.cs:109`
- Observation:
  - `Chips` filters on `RequiresAttention(now) || PossiblyWaiting(now)` and picks `UnverifiedSince` or `Since` by hand. This is the same rule as `GroupOf == NeedsYou` plus `WaitingSince`, written again.
  - The card's `Unverified` property is a third copy.
  - The design said chips and cards use the same navigation words. In fact there are two switch tables keyed on the same precision values, and they already differ: the card's "terminal only" text drops the reload advice.
  - A new precision value needs two edits.
- Proposed improvement and benefit:
  - In `Chips`, use `SessionPresentation.WaitingSince(session, now) is { } since` both as the filter and as the start of the elapsed time. That replaces about 3 lines, and the spec's "same sessions" requirement then holds by construction.
  - For navigation, the orchestrator chooses one of two options: one table with the action prefix as a parameter, or a note in design.md that chips and cards use two wordings on purpose.
- Behavior-preservation risks: the chip `Unverified` flag (`!RequiresAttention`) and the `ViewedEpisode` elapsed suppression must not change. The chip tooltip text must stay as it is (task 2.1).
- Evidence type: source observation
- Verification / measurement plan: run the chip tests, `PresentationAgreementTests` and `NavigationIsDescribedInPlainWordsAndTheChipTooltipKeepsItsText`.
- Relationship: ANALYSIS-004 removes the unused card `Unverified`.

### ANALYSIS-004: Session view models have unused members and a path that cannot run

- Severity: suggestion
- Related task / requirement: 3.1, 3.3
- Locations:
  - `src/BellTower/Tray/Shell/SessionCardViewModel.cs:56-60,68-72,105,109` (`Foreground`, `Unverified`)
  - `src/BellTower/Tray/Shell/SessionDetailViewModel.cs`:
    - `:10` (`SwatchViewModel.Foreground`)
    - `:94,100` (`NotEnded`)
    - `:104,195` (`Foreground`)
    - `:161-164`, which copies `MarkSwatches` (`:371-376`)
    - `:172,269-270`, plus the resets in `DraftColor`, `Revert` and `ResetPins` (`ColorError`)
    - `:204` (the ternary from ANALYSIS-002)
  - The `ColorError` TextBlock in `SessionDetailView.xaml`
- Observation:
  - No XAML binding and no test reads the card, detail or swatch `Foreground`, `NotEnded`, or the card's `Unverified`.
  - The draft color can only be a `Palette.Series` accent or `"random"`, and `SessionCatalog.Configure` accepts both. `ColorError` can therefore never be set; it guards a path the user does not hit.
  - The `DraftColor` setter repeats the body of `MarkSwatches`.
- Proposed improvement and benefit: delete the 5 members and the `ColorError` path, and have the setter call `MarkSwatches()`. This removes about 30 lines without changing behavior. Any other `ArgumentException` still goes to `GeneralError`, as it does now.
- Behavior-preservation risks: none for the user.
- Evidence type: source observation (bindings extracted from the 3 XAML files, plus a search of the tests)
- Verification / measurement plan: build, then run `SessionDetailViewModelTests`, `SessionsViewModelTests` and the smoke test.
- Relationship: ANALYSIS-002 (the ternary), ANALYSIS-003 (`Unverified`)

### ANALYSIS-005: The configuration-changed callback duplicates the tick's configuration read, and Mute has two write paths

- Severity: suggestion
- Related task / requirement: 4.1-4.4, 5.1, 5.2; design "Settings pages over the existing configuration store"
- Locations:
  - `src/BellTower/Tray/TrayApplication.cs`:
    - `:23-26` (the 250 ms timer)
    - `:156` (reads the configuration on every tick)
    - `:84-90` (the callback passed to 4 pages)
    - `:93-99` (the tray Mute handler with its own `Update`, a re-read and `PageOf(Sound).OnShown()`)
  - `src/BellTower/Tray/Shell/SettingsPageViewModel.cs:8,25`
  - `src/BellTower/Tray/Shell/SoundViewModel.cs:41-49`
- Observation:
  - The tick already reads the configuration every 250 ms, so the callback only makes a change apply up to 250 ms sooner. In exchange, it is a constructor parameter of 5 classes, and the tests count its calls.
  - Mute is written in two places:
    - The tray handler writes it without the page's error handling, so a store failure is an unhandled exception in a menu click. The baseline already behaved this way.
    - `SoundViewModel.Muted` writes it through `Write`.
- Proposed improvement and benefit:
  - (a) Give the tray Mute one write path through the Sound page, for example a `SoundViewModel.SetMuted(bool)` that reads, writes and reloads. Assigning `sound.Muted` directly is wrong: when the page's cached value is stale (for example after a CLI change), `Set` returns false and nothing is written.
  - (b) Optionally drop the callback. Design.md and task 4.3's test require it, so (b) needs an orchestrator decision and a design edit.
- Behavior-preservation risks: Mute must still agree between the tray and the Sound page (task 5.2). Without the callback, settings take effect at the next tick, within 250 ms.
- Evidence type: source observation
- Verification / measurement plan: run `SettingsViewModelTests` and `TrayMenuTests`, plus the live Mute agreement check from task 5.2.
- Relationship: none

### ANALYSIS-006: Exit race with an in-flight refresh after the window was opened: document it as a known limitation, no code

- Severity: suggestion
- Related task / requirement: 1.2, 5.1; design "WPF window on the WinForms message loop" (lazy creation)
- Locations:
  - `src/BellTower/Tray/TrayApplication.cs:189-197,226-260`: `async void RefreshOverview` resumes on the WinForms context.
  - `src/BellTower/Tray/TrayApplication.cs:366-391`: `ExitThreadCore` cancels, then leaves the loop.
  - `src/BellTower/Tray/TrayHost.cs:11,22-38`: the instance mutex is disposed after `Application.Run`.
  - `src/BellTower/Updates/UpdateTransaction.cs:151-154`: the switch waits until the mutex is gone.
- Observation:
  - Implementation-001 reports that tray shutdown takes about 300 ms longer once WPF is loaded. In that window, a cancelled refresh continuation can post to the destroyed WinForms context, and the process ends with 0xE0434352.
  - The refresh-then-post shape is the same as at the baseline.
  - Because the window is created lazily, only a tray whose window was opened is exposed. In that state, an exit during the refresh part of the 2-second cycle can hit the race.
  - The switch waits for the mutex, which disappears when the process ends, so the switch outcome is not expected to change. It could only be delayed if Windows Error Reporting keeps the process alive. This is a hypothesis; I did not measure it.
- Proposed improvement and benefit: add one known-limitation line to the Risks section of design.md, for example: "after the window was opened, an exit during a refresh can end the tray with an unhandled-exception exit code; monitoring and the switch are unaffected". Write code only if the check below shows that the switch is affected.
- Behavior-preservation risks: none
- Evidence type: the developer's measurement (implementation-001) plus source observation. I did not reproduce or measure the crash or its effect on the switch.
- Verification / measurement plan: in 7.1, open the window, then switch from the dev build to stable and back, twice. Record the switch outcome and whether the Windows Application event log has a .NET Runtime or Application Error entry for the old tray process (redact host details).
- Relationship: none

### ANALYSIS-007: Two behaviors are tested again through another layer

- Severity: suggestion
- Related task / requirement: 2.2, 3.3, 4.5; project-facts "Tests"
- Locations:
  - `tests/BellTower.Tests/Tray/Shell/SessionPresentationTests.cs:48-58` duplicates `tests/BellTower.Tests/Tray/Shell/SessionDetailViewModelTests.cs:105-124`.
  - `tests/BellTower.Tests/Tray/Shell/SettingsViewModelTests.cs:167-178` duplicates `tests/BellTower.Tests/Updates/DevBuildTests.cs:103-105`.
- Observation:
  - The per-provider native-title capability is asserted in Core and again through the detail view model.
  - The About/title theory checks `VersionDisplay.Format` and `VersionDisplay.IsDev` again, which `DevBuildTests` already covers.
- Proposed improvement and benefit: together, these changes remove about 15 test lines.
  - (a) Move the literal reason assertion into the detail theory and delete `NativeTitleSupportComesFromOneCapability`.
  - (b) Reduce the About test to a `[Fact]` that uses a fixed display string and checks `Version` and `WindowTitle`.
- Behavior-preservation risks: task 2.2's provider theory is still the detail theory. Task 4.5 stays covered by `DevBuildTests` plus the title test.
- Evidence type: source observation
- Verification / measurement plan: run the remaining tests. No new tests.
- Relationship: none. Grouping is also asserted in both `SessionsFallIntoTheGroupTheyNeed` and `CardsAreGroupedOrderedAndCounted`. I accepted that overlap because the view-model test needs the groups to check ordering and counts.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | not applicable (first round) |

## Assessment and limitations

- Scope covered: every file in the focus list and the named neighbors, for both Claude Code and Codex. `src/BellTower/Tray/**` has no provider branches. The remaining per-provider decisions are in Core and the Sessions adapters, and ANALYSIS-002 covers their duplication. The implementation follows the binding design decisions:
  - WPF runs on the WinForms STA loop with modeless keyboard interop.
  - The window is created lazily, and there is no `System.Windows.Application`.
  - The view models are plain `INotifyPropertyChanged` classes without a package.
  - The session refresh updates cards by key in place.
  - The detail view keeps draft and live state apart.
  - `SessionPresentation` is shared from Core.
  - The view uses `NativeNameCapability` instead of a provider check.
- Recommendations:
  - Fix in this change: ANALYSIS-001 and ANALYSIS-002.
  - Small simplifications: ANALYSIS-003, ANALYSIS-004, ANALYSIS-005(a) and ANALYSIS-007.
  - Needs a design decision: ANALYSIS-005(b).
  - Needs only a limitation line and a check in 7.1: ANALYSIS-006.
- Measurements not performed: refresh cost and the exit race come from source analysis or developer evidence only. Build and tests were left to QA-R1. Live window behavior needs the user's session (7.1).
- Unexpected writes: none. The identity is identical before and after. The client refused the report write, so this text is returned inline.
- Decisions needed (orchestrator): whether to keep the `ConfigurationChanged` callback (ANALYSIS-005b), and whether chips and cards keep two navigation wordings documented in design.md (ANALYSIS-003).
