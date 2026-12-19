# Analysis report: reassert-session-background / ANALYSIS-4

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not reported to the subagent) / subagent in auto mode / claude-sonnet-5-5 (model override to sonnet recorded for a docs-only target)
- Date: 2026-12-19 (UTC, time not recorded)
- Change root / assignment: `openspec/changes/reassert-session-background` / ANALYSIS-4 (recheck of ANALYSIS-021 plus regression, light review of a docs-only target)
- Task and requirement references: task 2.1 in [tasks.md](../tasks.md); requirement "Change-driven terminal presentation" in [specs/session-identity/spec.md](../specs/session-identity/spec.md)
- Scope and relevant neighboring paths: `docs/session-identity.md` (line 73), `docs/compatibility.md` (lines added by this change: 35, 81, 123). Code read for verification: `src/BellTower/Core/NativePresentation.cs`, `src/BellTower/Hosts/TerminalPresentationResolver.cs`, `src/BellTower/Hosts/AttachmentCapture.cs`, `src/BellTower/Integration/BellTower.psm1`, `src/BellTower/Hosts/TerminalTitlePump.cs`. The code and test paths of the review target were not re-analyzed.
- Baseline commit: 18e3d1f
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline 18e3d1f -Paths src/BellTower/Hosts/TerminalTitlePump.cs tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs docs/session-identity.md docs/compatibility.md`: HEAD 18e3d1fb7a32fa08760faff3448d2fe0c25116ff; manifest `M docs/compatibility.md`, `M docs/session-identity.md`, `M src/BellTower/Hosts/TerminalTitlePump.cs`, `M tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs`; tracked diff SHA-256 3136089a14212eae61b0b8fc10b78b5a95c23fed05c9ed8a4989897b80c24d87; no untracked files. Summary: `head=18e3d1f baseline=18e3d1f files=4 diff=3136089a1421 untracked=0/e3b0c44298fc`.
- Before/after identity: the same command after the analysis printed `head=18e3d1f baseline=18e3d1f files=4 diff=3136089a1421 untracked=0/e3b0c44298fc`. Identical; no unexpected mutation. The only write is this report.
- Prior reports / rechecked findings: [analysis-002.md](analysis-002.md), ANALYSIS-021.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Docs accuracy: ANALYSIS-021 | Read `docs/session-identity.md:73` against `NativePresentation.GrantsPresentation` and the resolver | `GrantsPresentation` is `enabled && !attachment.ManagedTitle && IsAdoptedDirect(attachment)` (`NativePresentation.cs:24`), so the setting never applies to a managed launch. `TerminalPresentationResolver.Resolve` (`:12-27`) then needs only `ManagedTitle \|\| ManagedBackground` on the stored attachment. A managed launch gets `BELLTOWER_MANAGED_TITLE=1` in a Windows Terminal or VS Code shell (`BellTower.psm1:67`) and `BELLTOWER_MANAGED_BACKGROUND=1` unless `-NoBackground` (`:68-69`); the attachment records both (`AttachmentCapture.cs:127-128`). | The bullet's condition is now "While a session has native title and color presentation". It then states: adopted direct has it while the setting is on, managed has it whatever the setting is, with `-NoBackground` as the managed opt-out. All three statements match the code. |
| Docs accuracy: no new inaccuracy | Sentence-by-sentence check of the bullet | "about every 2 minutes": `TerminalTitlePump.cs:37` default `TimeSpan.FromMinutes(2)`. "same isolated helper and checks, no Git read": the pump writes through the resolver and `sync-title --desired` (checked in analysis-002). "shared pump for Claude Code and Codex, managed and adopted, Windows Terminal and VS Code": resolver accepts hosts `vscode` and `windows-terminal` only, no provider branch. `title-restored` is logged at `TerminalTitlePump.cs:192`. The managed exit reset is not logged, per the user decision in [findings.md](findings.md). | No inaccuracy found. Detail: a managed launch with `-NoBackground` keeps `ManagedTitle`, so its title is still rewritten but no color is written. The bullet's advice (use `-NoBackground` to keep your own color) holds, and the sentence is about the color. Not a defect. |
| Consistency: `docs/compatibility.md` | Diff of the three lines this change added | Line 35 (Session background, managed): "While presentation is on, the background is written again about every 2 minutes (see Title and color below)... for both providers". Line 81 (Title and color, adopted row): same presentation written again about every 2 minutes for both providers and hosts, "a manual reset included while the setting is on (opt out with the setting, or `-NoBackground` for a managed launch)", `title-restored` logged, managed exit reset not logged, reassertion not yet checked in an installed build, Windows Terminal settings reload unverified. Line 123 (adopted-mode bullet): "While it is on" refers to the setting, scoped to adopted sessions. | Consistent with line 73 and the code. Line 81's "while the setting is on" qualifies the adopted case, and the parenthetical names the managed opt-out, so it does not claim that the setting governs managed launches. No contradiction between the three lines and `docs/session-identity.md`. |
| Regression | Identity before and after | Identical summary line (see above). | No unexpected change. Build, test and format not run: docs-only recheck, and the SDK pin noted in analysis-002 still applies. |

## Findings

**No findings.**

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-021 | `docs/session-identity.md:73` at `head=18e3d1f ... diff=3136089a1421` | The old opening condition ("While native title and color presentation is on" together with managed sessions) is gone. The new text separates adopted (setting on) from managed (whatever the setting is, `-NoBackground` opts out), which matches `NativePresentation.GrantsPresentation` (`:24`, false for a `ManagedTitle` attachment) and the `ManagedTitle`/`ManagedBackground` environment flags set by `BellTower.psm1:67-69`. The compatibility lines are consistent with it. | verified (the orchestrator owns the ledger status) |

## Assessment and limitations

ANALYSIS-021 is resolved: the bullet no longer ties managed-session reassertion to the **Title and color native sessions** setting, and the added `docs/compatibility.md` lines agree with it. The bullet and the lines add no new inaccuracy that I found. Per the recheck rules I raised no new suggestions, and ANALYSIS-020, ANALYSIS-022 and ANALYSIS-023 were not re-examined. Not performed: build, test and format checks (docs-only recheck), installed or live checks. Unexpected writes: none.
