> Saved by the orchestrator. Reviewer: code-analyzer subagent (AN-R4); client: Claude Code subagent, auto mode; model: claude-sonnet-5-5 (recorded override: cost-efficient default for a docs-only target). The client refused the reviewer's native write of this report ("Subagents should return findings as text"), so the returned text is saved verbatim below. Known restriction: see docs/agent-workflow.md, Known client restrictions.

# Analysis report: sync-native-session-titles / AN-R4 (light docs-only recheck of ANALYSIS-034)

## Review target

- Reviewer / role: code-analyzer subagent (AN-R4) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code subagent, auto mode (client version not exposed to the subagent) / claude-sonnet-5-5
- Date: 2026-11-30 (UTC)
- Change root / assignment: `openspec/changes/sync-native-session-titles` in the isolated worktree on branch `sync-native-session-titles`; assignment AN-R4 (light docs-only recheck, IDs ANALYSIS-041..ANALYSIS-045 reserved, none needed)
- Task and requirement references: task 5.3 ([tasks](../tasks.md)); design decision 1 ([design](../design.md))
- Scope and relevant neighboring paths: `docs/hook-ingress.md` (lines 3, 61), `docs/session-titles.md` (line 48), `docs/installation.md` (line 7, plus line 11 for regression), `docs/compatibility.md` (line 66), `src/BellTower/Setup/ProviderSettingsEditor.cs` (lines 130-137), `src/BellTower/Diagnostics/CapabilityMatrix.cs` (line 43), `README.md`
- Baseline commit: 71cb926
- Implementation identity (before): `Summary: head=71cb926 baseline=71cb926 files=8 diff=4e5723b994ca untracked=0/e3b0c44298fc` (matches the expected value)
- Before/after identity: after the analysis the same command gave the identical summary line; no unexpected mutation
- Prior reports / rechecked findings: [analysis-003](analysis-003.md), ANALYSIS-034

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Registration source of truth | Read `ProviderSettingsEditor.cs:130-137` | `async` is skipped for `SessionEnd`, and for `provider == "claude" && eventName is "SessionStart" or "UserPromptSubmit"`. The `or` is a pattern combinator inside the `is` pattern, so the exclusion applies to exactly those two Claude events. Codex keeps async for every event except `SessionEnd`; other Claude events stay async | Matches the documented rule |
| `docs/hook-ingress.md:3` | Read | Returns `{}` or, for Claude `SessionStart` and `UserPromptSubmit`, the title the tray published, with a link to session titles. `SessionStart` returns a title only while the snapshot is fresh, otherwise `{}`, which the wording allows | Consistent |
| `docs/hook-ingress.md:61` | Read | "Async is enabled for regular capture hooks, except that Claude `SessionStart` and `UserPromptSubmit` are synchronous ... and SessionEnd uses fast synchronous capture for both providers" | Consistent with the editor |
| `docs/session-titles.md:48` | Read | The last-turn parenthetical now follows "so it appears at the next prompt". The synchronous registration, ~46 ms, re-apply command and `doctor` `out of date` sit in their own sentence, followed by the tray-restart sentence. This is the placement ANALYSIS-034 proposed | Consistent |
| `docs/installation.md:7` | Read | "Regular hooks use async capture; Claude `SessionStart` and `UserPromptSubmit` (which return the session title) and SessionEnd use synchronous capture" | Consistent. `installation.md:11` mentions `async: true` only as an example of an owned-handler edit, still correct |
| Old rule sweep | `git grep -n -i async docs`, `git grep -n -i async README.md`, `git grep -i "all hooks\|every hook\|hooks are async"` | No doc states that all non-`SessionEnd` hooks are async. Remaining hits are the new rule, generic asynchronous uses (tray cache, OpenAI hook delivery, Codex `request_user_input_async`) or historical evidence text. `README.md` has no async mention | No stale statement of the old rule |
| `CapabilityMatrix.cs:43` row | Read, compared with `docs/compatibility.md:66` and the `doctor` message at `HookDeliveryReporter.cs:70` | Row: "hook sessionTitle, sync hooks (~46 ms/prompt), at prompts; re-apply setup on old installs; none on first prompt after tray restart; 2.1.332 headless, min 2.1.152". It states the same facts as the compatibility row (sync registration, ~46 ms, re-apply, first prompt after restart, probe version, minimum version). The `doctor` text ("registered async ... preview setup --clients claude, then add --apply") matches the docs | Consistent. The row is shorter than the compatibility row (for example it omits the 30 s snapshot condition for `SessionStart`); this is the already-recorded QA-032 item and is not raised again |
| Regression | `git status --short`, identity script | Only the files in the identity set and the change folder are modified | No other doc or code touched by this round |

## Findings

**No findings.** ANALYSIS-041..ANALYSIS-045 are unused.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-034 | `head=71cb926 baseline=71cb926 files=8 diff=4e5723b994ca untracked=0/e3b0c44298fc` | `hook-ingress.md:3` and `:61`, `session-titles.md:48` and the extra `installation.md:7` agree with `ProviderSettingsEditor.cs:130-137`; `git grep -n -i async docs` shows no remaining statement of the old rule; the `CapabilityMatrix.cs:43` row agrees with `compatibility.md:66` | verified (the orchestrator owns the ledger status) |

## Assessment and limitations

- Scope: correctness and safety of the doc statements about hook registration only, per the light-review rule. Deferred suggestions (ANALYSIS-031 to 033 and 035, QA-032) were not re-raised.
- Not performed: no build, tests or measurement (docs-only target). The compatibility row's `sessionTitleHooks` claim was checked against the `HookDeliveryReporter.cs` message text only, not by running `doctor`.
- No writes outside this report attempt. No provider settings, data directory or tray touched. The report contains no secrets or personal data.

```
status: done
role / client / model: code-analyzer / Claude Code subagent, auto mode / claude-sonnet-5-5
task / finding IDs: AN-R4 light docs-only recheck; ANALYSIS-034 verified; no new findings (ANALYSIS-041..045 unused)
changed or report paths: none written; the write of D:\Code\ZeusApps.BellTower.wt-sync\openspec\changes\sync-native-session-titles\reports\analysis-004.md was refused by the client, full text inline above (note: the assigned path reports/analysis-004.md maps to the change-root reports folder, since the worktree has no top-level reports directory)
checks: ./scripts/review-identity.ps1 -Baseline 71cb926 -Paths src tests docs README.md -> passed (before and after identical); git grep -n -i async docs -> passed (no stale old-rule statement); source/doc reads of ProviderSettingsEditor.cs:130-137, hook-ingress.md:3/61, session-titles.md:48, installation.md:7/11, CapabilityMatrix.cs:43, compatibility.md:66 -> passed; build/tests/format -> not run (docs-only recheck)
target identity: before head=71cb926 baseline=71cb926 files=8 diff=4e5723b994ca untracked=0/e3b0c44298fc; after head=71cb926 baseline=71cb926 files=8 diff=4e5723b994ca untracked=0/e3b0c44298fc
limitations / decisions needed: report write refused (orchestrator saves inline text); did not run doctor to see the live "out of date" status; deferred suggestions and QA-032 not re-raised
next: orchestrator saves the report and may mark ANALYSIS-034 verified in findings.md
```
