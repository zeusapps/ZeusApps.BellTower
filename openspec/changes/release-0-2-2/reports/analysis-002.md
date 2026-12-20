# Analysis report: release-0-2-2 / analysis-002

## Review target

- Reviewer / role: ANALYSIS-2 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not exposed to the subagent) / light docs recheck, read-only / claude-sonnet-5-5 (cost-efficient override allowed by the workflow for a docs target)
- Date: 2026-12-20 (UTC)
- Change root / assignment: `openspec/changes/release-0-2-2/` / ANALYSIS-2 (finding IDs ANALYSIS-020 to ANALYSIS-029, none used)
- Task and requirement references: task 1.2; spec scenario "Behavior awaiting its installed check" (`specs/release-readiness/spec.md`)
- Scope and relevant neighboring paths: `docs/release-notes-0.2.2.md` (Known limitations, first bullet; remaining content for regression); neighbors `docs/compatibility.md` (diff) and `openspec/changes/reassert-session-background/reports/findings.md` ("Installed check, task 3.2")
- Baseline commit: e898601 (worktree `D:/Code/ZeusApps.BellTower-release`, branch release-0-2-2)
- Implementation identity (before): `head=e898601 baseline=e898601 files=8 diff=1acac4fa1312 untracked=1/c7bf7e4a4650` (matches the assignment; untracked `docs/release-notes-0.2.2.md` SHA-256 `a959a879...df6`)
- Before/after identity: after = `head=e898601 baseline=e898601 files=8 diff=1acac4fa1312 untracked=1/c7bf7e4a4650`. Identical; no mutation. (The untracked hash differs from ANALYSIS-001's `7e05807373aa`, as expected: the notes were corrected after that report.)
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md), ANALYSIS-001 (ANALYSIS-002 of that report, the optional trim, was not part of this recheck)

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-001 wording | Read Known limitations bullet 1 against the "Installed check, task 3.2" section of the reassert-session-background findings | Bullet now reads: "Background reassertion was observed only for Claude Code in Windows Terminal (a development build). It has not been observed for Codex or in VS Code, and the `title-restored` log entry on exit has not been observed on any client or host." Findings record: the only passed case is Claude Code (adopted direct session) in Windows Terminal on dev 0.2.9003; "Still to do: a Codex session, exit giving `title-restored`, ... VS Code if used". | Matches. The word "neither" is gone, and the `title-restored` claim is explicitly unobserved for every client and host. |
| Agreement with the compatibility matrix | Read the `docs/compatibility.md` diff | Row now says reassertion was "observed in an installed dev build (0.2.9003) only for Claude Code in Windows Terminal; Codex and VS Code are not yet checked", and the Windows Terminal settings reload is unverified. The row's exit-restoration evidence is the older 0.2.0-era 6.1 trial (prior title and color reset), not the `title-restored` log entry, so no contradiction. | Consistent with the bullet. |
| Regression, rest of notes | Read the whole file and compared with my ANALYSIS-001 reading | Title, intro, What is new (dialog fix with `overview-refresh-failed`; background reassertion with the 2-minute interval, manual reset, `-NoBackground`, `title-restored` and the managed-launch exception), Upgrading, bullets 2 to 5 of Known limitations (Windows Terminal reload, manual reset, dialog not seen live, symlinks), Verify the download and links are all as described in ANALYSIS-001; length is 49 lines as before. No earlier text was kept as a file, so this is a comparison against the quoted and described content in ANALYSIS-001, not a byte diff. | No other content change found. Line endings: all 49 lines are CRLF, as in `docs/release-notes-0.2.1.md` (`file` reports CRLF for both). |
| Client coverage | Per-bullet check | Bullet 1 names Claude Code (observed in Windows Terminal), Codex and VS Code (not observed), and "any client or host" for `title-restored`. Both providers are covered, so the parity rule holds. | Covered. |
| Code, performance, architecture | Not applicable | Docs-only target for this recheck. | Not performed. |

## Findings

**No findings.**

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `head=e898601 ... untracked=1/c7bf7e4a4650` | Bullet text read directly and compared with the installed-check record and the compatibility row (table above). | Verified: no longer implies `title-restored` on exit was observed anywhere. The orchestrator owns closing it. |

## Assessment and limitations

ANALYSIS-001 is corrected and the notes agree with the installed-check record and the compatibility matrix. Both clients are covered. The earlier optional trim (ANALYSIS-002 of analysis-001, the repeated manual-reset limitation bullet) is still present; it is a deferred suggestion, outside this recheck, and does not affect correctness. Not performed: the regression comparison is against ANALYSIS-001's description rather than a retained copy, and no code or package checks (QA owns them). No unexpected writes; the only file written is this report.
