<!-- Saved by orchestrator: the code-analyzer subagent (Claude Code 2.1.334, subagent, role default mode, claude-opus-5-5) returned this report as text because the client refused its native write. Refusal message: "Subagents should return findings as text, not write report files. Include this content in your final response instead." Known restriction: docs/agent-workflow.md#known-client-restrictions. -->

# Analysis report: rework-notification-strip / AN-R5 (light review of DEV-HINT)

## Review target

- Reviewer / role: AN-R5 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334 / subagent, role default mode / claude-opus-5-5
- Date: 2026-12-02T09:10Z
- Change root / assignment: `openspec/changes/rework-notification-strip` / AN-R5
- Task and requirement references: DEV-HINT (user decision 2026-12-02 in [findings.md](findings.md)); ANALYSIS-005 ([analysis-001](analysis-001.md)), QA-007 ([qa-001](qa-001.md), duplicate of ANALYSIS-005); tasks 1.1, 4.1
- Scope and relevant neighboring paths: `src/BellTower/Core/SessionPresentation.cs`, `tests/BellTower.Tests/Tray/Shell/SessionPresentationTests.cs`; neighbors read for regression and duplication: `src/BellTower/Hosts/VsCodeWindowOwnership.cs`, `src/BellTower/Hosts/VsCodeNavigator.cs`, `src/BellTower/Tray/SessionViewFactory.cs`, `src/BellTower/Tray/ChipCardWindow.xaml`, `src/BellTower/Tray/Shell/SessionsPage.xaml`, `src/BellTower/Tray/Shell/SessionDetailView.xaml`, `src/BellTower/Tray/TrayApplication.cs:18-24`, `docs/installation.md:101`
- Baseline commit: 2b13255 (implementation uncommitted in worktree `rework-notification-strip`)
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 2b13255 -Paths src tests docs README.md` -> `Summary: head=2b13255 baseline=2b13255 files=57 diff=dbbc231ab242 untracked=24/609f4866fed7` (matches the assigned target)
- Before/after identity: after the analysis the same command printed the same summary line. No unexpected mutation.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md) ANALYSIS-005; QA-007 is its duplicate and is covered by this recheck.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Dead code (ANALYSIS-005) | `git diff 2b13255` on both files; `grep -rn "ChipNavigation\|chip tooltip"` over `src`, `tests`, `docs`, `README.md`, `vscode` | `ChipNavigation` is deleted, and the test lost its `chip` column and assertion. No source, test or doc still names `ChipNavigation` or "chip tooltip" (only stale build outputs under `bin`/`obj` match). | Resolved |
| Stale comments (ANALYSIS-005) | Read `SessionPresentation.cs:100` and `TrayApplication.cs:18-24` | `GitLine`'s comment now refers to the detail card, and `CardNavigation`'s comment is unchanged and accurate. The `TrayApplication.cs:20` comment named in ANALYSIS-005 was already rewritten by DEV-FIX1 ("created when the first chip needs them: an idle tray never loads WPF") and matches the lazy window creation. | Resolved |
| Restored hint (user decision) | Compared `CardNavigation("terminal only")` with the baseline `ChipNavigation("terminal only")` | The new sentence is the baseline tooltip advice verbatim, after the card's own first two sentences. | Matches the decision |
| Regression: where the text appears | `grep` for `CardNavigation` callers and `Binding Navigation`/`NavigationText` | Shown in the strip's chip card (`ChipCardWindow.xaml:128`, 340 px wide, `Secondary` style wraps), the Sessions page card (`SessionsPage.xaml:27`, wraps) and the detail view (`SessionDetailView.xaml:115`, wraps). None truncates, so the longer text only adds lines. `StripPreview` uses no `terminal only` sample. | No regression found. The rendered height is QA's to see. |
| Regression: who gets `terminal only` | `grep '"terminal only"'` in `src` | Only `VsCodeNavigator.cs:34`, `:47` produce it, so the VS Code wording never reaches another host. | Correct |
| Duplication with `VsCodeWindowOwnership.cs:35` | Read every `WindowVerdict.Unverified` reason at `:28-50` against the new text | The verdict reasons are per cause and reach the failed-click message and `doctor`. `CardNavigation` is one summary per precision, shown before a click, and must cover every cause because the card does not know which one applies. Its advice agrees with each reason: older bridge -> reload after updating; multiple windows -> Developer: Reload Window; never focused or owner changed -> focus the window. These are two messages for two surfaces, not two copies of one rule, and they do not contradict each other. | No finding |
| Docs agreement | Read `docs/installation.md:101` | The doc says the "chip's detail card, failed-click message and `doctor` tell you to run **Developer: Reload Window**". The card now does so again, so the doc is true again. | Consistent |
| Tests | Read the changed theory | One theory, one row per precision, now including `terminal only`, with one `Contains` assertion each. No other test asserts the old text (`ChipViewFactoryTests.cs:32` uses `unavailable`). No redundancy. | Conforms to project facts |
| Parity | Inspection | `CardNavigation` is shared `Core` policy with no provider input. The VS Code host path that yields `terminal only` is shared by Claude Code and Codex sessions, so both clients get the same text. | No parity gap |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include src/BellTower/Core/SessionPresentation.cs tests/BellTower.Tests/Tray/Shell/SessionPresentationTests.cs` | exit 0 | Passed |
| Build / tests | not run | QA runs the full suite at the same time (assignment). | Not performed |

## Findings

**No findings.** No IDs from ANALYSIS-076..ANALYSIS-085 were used.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-005 (and duplicate QA-007) | files=57 diff=dbbc231ab242 untracked=24/609f4866fed7 | `ChipNavigation` and the test's chip column are gone; grep finds no remaining reference or "chip tooltip" comment in `src`, `tests`, `docs`, `README.md`; the `TrayApplication.cs:20` comment is accurate (fixed earlier by DEV-FIX1); the orchestrator's decision (restore the Reload Window hint on `terminal only`) is in `SessionPresentation.cs:108` and covered by the new theory row. Format verify passed. | verified |

## Assessment and limitations

- **Covered.** DEV-HINT's two files, plus regression checks on every surface that shows `CardNavigation`, the only producer of `terminal only`, the related `VsCodeWindowOwnership` reasons and the installation doc. Both clients share this path.
- **Not performed.** Build and tests, because QA runs the suite at the same time. Rendering of the longer text in the card was not checked visually. The text wraps in every surface, so this is left to QA's screenshots.
- **Out of scope, already tracked.** `ChipView.Details` still carries `git?.ToString()` next to `Branch`/`Worktree`. That is ANALYSIS-048 and was not reopened.
- **Unexpected writes.** None. The client refused the write of this report, so the orchestrator saves it. The identity before and after matches.
- **Decisions needed.** None.
