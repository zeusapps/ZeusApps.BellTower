<!--
Saved by the orchestrator from the reviewer's returned text (write fallback).
Reviewer: code-analyzer subagent; client: Claude Code (R1 recorded 2.1.334); mode: subagent, auto mode; model: claude-opus-5-5.
Refusal message: "Subagents should return findings as text".
-->

# Analysis report: fix-strip-anchor-ci / ANALYSIS-R2 (recheck)

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Date: 2026-12-02T13:56:27Z (start), 2026-12-02T14:00Z (end)
- Change root / assignment: `openspec/changes/fix-strip-anchor-ci` in worktree `../ZeusApps.BellTower-stripfix` / ANALYSIS-R2
- Scope: `tests/BellTower.Tests/Tray/StripWindowTests.cs`, `tests/BellTower.Tests/Tray/AudioQueueTests.cs`, `evidence/diagnosis-001.md`
- Baseline commit: `fd9689a`
- Implementation identity (before and after): `Summary: head=fd9689a baseline=fd9689a files=3 diff=03828b452c06 untracked=1/a3069bb715d2` (tracked diff SHA-256 `03828b452c063738e530ae95a1093d72bf78df3d4b358d3f07b6f419d91b847c`). Unchanged; nothing written.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md): ANALYSIS-001 to ANALYSIS-004

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Recheck ANALYSIS-001 | Diff and a search for `Present()` in `StripWindowTests.cs` | No `strip.Present()` call | Removed |
| Recheck ANALYSIS-002 | Inspection of `StripWindowTests.cs:78-103` | `SettleToContent` is one `ContextIdle` invoke plus `Assert.Equal(strip.DesiredPixelSize(), strip.PixelBounds().Size)`. No deadline loop or `VirtualScreen` guard. Corner assertions are exact (`-19000`) | Done as proposed (a 4-line helper called twice) |
| Recheck ANALYSIS-003 | Diff and a repository-wide search | `MixedClaudeAndCodexAggregateUsesTheSameMicrophonePolicy` is deleted. The theory keeps the `allQueued` gate | Removed. No references left |
| Recheck ANALYSIS-004 | Reread the evidence "Method" and table | 1707/1727 are attributed to the unaware (96 DPI, virtualized) context, which agrees with the uncapped 1853 px row at 150 % | Consistent |
| Regression | Full diff and the other `ContextIdle` uses (lines 62, 205, which predate this change) | No new mechanism or duplication | One leftover sentence in the evidence (ANALYSIS-020) |
| Parity | Inspection | Shared strip and audio code. Tests mix Claude Code and Codex chips and keys | No parity gap |
| Checks | `dotnet test ... --filter "StripWindowTests\|AudioQueueTests"` | 54 passed, about 3 s (R1: 55, about 7 s; the difference is the deleted sibling). Strip test 91 ms | Passed at 150 % only. The 100 % case is for CI (task 3.2) |
| Checks | `dotnet format ... --verify-no-changes --include <two test files>` | exit 0 | Passed |

## Findings

### ANALYSIS-020: The diagnosis "Fix" paragraph still mentions the removed screen-width assertion

- Severity: suggestion (evidence only)
- Related task / requirement: 1.1; a regression from the ANALYSIS-002 correction
- Location: `evidence/diagnosis-001.md:33` (last sentence)
- Observation: "the assertion on screen width makes a future failure explicit". DEV-002 removed that guard, and the size-equality assertion now exposes the cap.
- Proposed improvement: change it to "the size assertion", or drop the clause.
- Behavior-preservation risks: none.
- Evidence type: source observation
- Relationship: leftover of ANALYSIS-002

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `diff=03828b452c06 untracked=1/a3069bb715d2` | No `Present()` in the strip test; test passes | verified |
| ANALYSIS-002 | same | The poll loop and the guard are gone; one `ContextIdle` plus a size assertion per placement; exact corners kept | verified (the evidence leftover is tracked as ANALYSIS-020) |
| ANALYSIS-003 | same | Sibling deleted, no references; 54 tests instead of 55 | verified |
| ANALYSIS-004 | same | "Method" agrees with the table | verified |

## Assessment and limitations

- ANALYSIS-001 to ANALYSIS-004 are addressed, with no new duplication or complexity. The one regression is ANALYSIS-020, which is evidence-only and does not block acceptance.
- Outside the scope: `design.md` (Context bullet 2, decision 2) and `tasks.md` 1.1 still state the premises that turned out wrong. Annotating them is the orchestrator's decision.
- Not performed: a local 96 DPI run (CI task 3.2 covers it).
