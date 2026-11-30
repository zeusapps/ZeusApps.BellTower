> **Fallback save.** Saved verbatim by the orchestrator (Claude Code 2.1.332, session `3196e81a-59d9-4de2-bc31-a263319fca7d`). Reviewer: native `code-analyzer` subagent, Claude Code 2.1.332, auto mode, claude-sonnet-5-5 (recorded docs-only override). Its write to this path was refused with: "Subagents should return findings as text, not write report files. Include this content in your final response instead."

```
status: done
role / client / model: code-analyzer / Claude Code native subagent, auto mode (shell CLI version probe 2.1.332; the process version is not shown) / claude-sonnet-5-5 (your recorded docs-only override)
task / finding IDs: task 1.3 light review (analysis-002) / ANALYSIS-011, ANALYSIS-012, ANALYSIS-013, ANALYSIS-014 (015 to 020 unused)
changed or report paths: none written; the report write was refused and the text is inline below (intended path openspec/changes/verify-codex-repository-subagents/reports/analysis-002.md)
checks: scripts/review-identity.ps1 -> passed (before and after identical); grep for stale "not yet natively verified" comments -> passed; diff read of the five files -> passed; build/test/format -> not run (docs and TOML comment edits only); any Codex run or reading codex-rs role.rs -> not performed (no Codex runtime here)
target identity: before head=7628190 baseline=7628190 files=5 diff=adb5b64eb8d9 untracked=0/e3b0c44298fc; after head=7628190 baseline=7628190 files=5 diff=adb5b64eb8d9 untracked=0/e3b0c44298fc
limitations / decisions needed: report write refused (message above), so you must save the report text verbatim; the 0.172.0 native verification and the role.rs layering claim are taken from your context and the cited docs, not re-derived
next: fix ANALYSIS-011 and ANALYSIS-012 (wording and evidence accuracy) before checking off task 1.3; ANALYSIS-013 and ANALYSIS-014 are optional
```

---

# Analysis report: verify-codex-repository-subagents / analysis-002

## Review target

- Reviewer / role: native code-analyzer subagent / code-analyzer (light docs/config review, correctness and safety only)
- Client / version / mode / model (resolved ID): Claude Code (CLI version probe in the shell reported 2.1.332; the subagent process version is not shown), native subagent, auto mode, claude-sonnet-5-5. This is the orchestrator's recorded docs-only cost-efficient override of the analyzer default (opus, high).
- Date: 2026-11-30T19:20Z
- Change root / assignment: `openspec/changes/verify-codex-repository-subagents` / analysis-002
- Task and requirement references: [task 1.3](../tasks.md), [findings ledger](findings.md)
- Scope and relevant neighboring paths: `.codex/agents/developer.toml`, `.codex/agents/qa.toml`, `.codex/agents/code-analyzer.toml`, `docs/agent-workflow.md`, `.agents/workflows/openspec-delegation.md`; neighbors read: `.claude/agents/*.md` (model keys), `.agents/roles/code-analyzer.md`, `.agents/roles/project-facts.md`, `AGENTS.md` (restriction-evidence rule), archived `add-claude-repository-subagents` reports (qa-005, findings)
- Baseline commit: 7628190
- Implementation identity (before): `head=7628190 baseline=7628190 files=5 diff=adb5b64eb8d9 untracked=0/e3b0c44298fc` (tracked diff SHA-256 `adb5b64eb8d950cbe145e8431780c03bc97868ca12cc738300177478b72fae70`; five files all modified, no untracked)
- Before/after identity: after the analysis the summary line is identical. No unexpected mutation.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md) (not rechecked; this is a new light review of task 1.3)

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Task 1.3 grep check | grep for `not yet`, `Documented, not`, `unverified` over `docs/`, `.agents/`, `.codex/`, `.claude/agents/`, `AGENTS.md` | No "not yet natively verified" comment remains in `.codex/agents/*.toml`; only the generic "anything not yet trialled stays unverified" sentence at `docs/agent-workflow.md:47` remains, which is still correct | Passed |
| TOML correctness | `git diff 7628190` on the three TOML files, read `developer.toml` | Only the comment line is removed in each file; `model`/`model_reasoning_effort` keys and `developer_instructions` unchanged; developer and QA declare no effort | Passed |
| Rule placement | Compared the override rule in `openspec-delegation.md` "Model selection", `docs/agent-workflow.md` "Models" and "Known client restrictions" | Override handling is stated in three places | ANALYSIS-013 |
| Contradiction | Read the Models sentence against the restriction entry scope | Models says Codex roles "always run on their pinned model and effort"; the entry restricts only a role "that pins them" | ANALYSIS-012 |
| Restriction evidence | Read the reviewer-scope wording against archived evidence | qa-005 records a non-attempt, not a refused write | ANALYSIS-011 |
| Restriction completeness | Checked the entry against the AGENTS.md exception rule | Operation, fallback and coverage present; mode and source revision missing | ANALYSIS-014 |
| Safety / hygiene | Read the diff for secrets, personal data, home paths, personal settings | None present; no personal settings touched | Passed |
| Native-role claims | Not performed: no Codex available to this analyzer; the 0.172.0 native verification and the `role.rs` behavior come from the orchestrator's context and `reports/findings.md` | n/a | Limitation |

## Findings

### ANALYSIS-011: Reviewer-scope restriction claims QA refusal evidence that was not an attempted write

- Severity: warning
- Related task / requirement: 1.3 ("Correct the Known client restrictions scope to cover any Claude reviewer"); AGENTS.md restriction-evidence rule
- Locations: `docs/agent-workflow.md:52`; `.agents/workflows/openspec-delegation.md:51` (the "Proven restriction: ... native reviewer (QA and analyzer) report writes" sentence)
- Observation: the entry says an attempt to write the report "is refused with" the exact message, observed "for QA after a session restart in `add-claude-repository-subagents`", and the workflow labels this a "Proven restriction" for QA. The cited archived evidence (`openspec/changes/archive/2026-10-23-add-claude-repository-subagents/reports/qa-005.md`, lines 3 and 4) says the QA subagent "did not attempt the write" and reported that the harness instructs subagents not to write report files. It was a single probe on a haiku override, and no refusal message was captured for QA. The exact-message refusal was observed only for the analyzer (4 of 4 per that change's `analysis-003.md:3`; the entry still says 3 of 3).
- Proposed improvement and benefit: state what was observed per role. Analyzer: write attempt refused with the message. QA: not attempted; the starting instructions told the subagent not to write report files (1 observation, after a restart). Keep the fallback and the any-reviewer scope, since the QA symptom is the same and the fallback is harmless, but do not call the QA refusal a verified refusal. This keeps the restriction record honest as AGENTS.md requires.
- Behavior-preservation risks: none for the workflow. The fallback already works for either case and the scope stays "reviewer". Only the evidence wording changes.
- Evidence type: source observation (archived report text).
- Verification / measurement plan: re-read qa-005 lines 3-4 against the new wording. A new native QA write attempt on Claude Code would settle whether the refusal is real for QA.
- Relationship: new. The "3 of 3" versus "4 of 4" count drift in the same sentence can be fixed here.

### ANALYSIS-012: Models paragraph overstates what Codex pins and contradicts the restriction entry

- Severity: warning
- Related task / requirement: 1.3; 1.2 (developer and QA declare no effort)
- Locations: `docs/agent-workflow.md:28` ("Codex roles always run on their pinned model and effort"); `docs/agent-workflow.md:54` ("of a project role that pins them"); `.agents/workflows/openspec-delegation.md:71` ("Codex pinned roles do not honor it")
- Observation: the same paragraph says developer and QA "declare no effort and inherit the main session's reasoning effort" and then that Codex roles "always run on their pinned model and effort". For developer and QA there is no pinned effort, and the restriction entry limits itself to values the role pins. "Always" also goes beyond the entry's own evidence, which is source plus docs with no runtime trial. An orchestrator reading the Models sentence could skip a legitimate effort override for developer or QA, or read the restriction as proven at runtime.
- Proposed improvement and benefit: replace with a scoped statement, for example "a Codex role's pinned `model` and `model_reasoning_effort` cannot be overridden per assignment (see Known client restrictions)", and keep the "no runtime trial" qualifier in the entry only. One short edit that removes the contradiction.
- Behavior-preservation risks: none. The workflow sentence at line 71 is already accurate ("pinned roles") and needs no change.
- Evidence type: source observation (text of the two sentences). That an unpinned value takes the spawn value is an inference from the cited `role.rs` layering, which this analyzer did not read.
- Verification / measurement plan: re-read the page. If it matters, check `codex-rs/core/src/agent/role.rs` at the 0.172.0 tag for the unpinned case.
- Relationship: new.

### ANALYSIS-013: Override rule is now stated in three places

- Severity: suggestion
- Related task / requirement: 1.3; workflow header ("Each rule lives in one place"); `docs/agent-workflow.md:3` ("the rules live in the files it links")
- Locations: `.agents/workflows/openspec-delegation.md:71` (owner); `docs/agent-workflow.md:28`; `docs/agent-workflow.md:54` (the "Fallback: accept the pinned role default and record that no override was applied; this includes the docs-only analyzer downgrade" clause)
- Observation: how to pass an override, that Codex ignores it, and what to record appears in the owning workflow section, again in the how-to "Models" paragraph, and again as a fallback in the restriction entry. Each copy is about two sentences and must be kept in step by hand; the recent edit already shows drift (ANALYSIS-012).
- Proposed improvement and benefit: in "Models" keep only the defaults and a link to the workflow's Model selection and to the restriction entry. In the restriction entry keep the evidence and a pointer to the fallback. About 1-2 sentences removed from the docs; the workflow stays the single owner.
- Behavior-preservation risks: none; both files are guidance and the workflow section holds the whole rule.
- Evidence type: source observation.
- Verification / measurement plan: grep for "no override was applied" and "per-invocation model" after the edit and confirm one owner.
- Relationship: related to ANALYSIS-012.

### ANALYSIS-014: Codex restriction entry lacks the mode and a pinned source revision

- Severity: suggestion
- Related task / requirement: 1.3; AGENTS.md exception rule (exact operation, provider version and mode, primary documentation or reproducible probe, fallback, regression coverage)
- Locations: `docs/agent-workflow.md:54`
- Observation: the entry names the operation, versions, fallback and regression coverage, but gives no mode (interactive session or non-interactive exec) and no source revision or link for `codex-rs/core/src/agent/role.rs`. The mix "0.164.0 docs and 0.172.0 source" is hard to reproduce without a tag, and the docs link carries no version.
- Proposed improvement and benefit: add the mode and name the source tag (for example `rust-v0.172.0`), as `docs/compatibility.md` already does for 0.164.0. About one clause.
- Behavior-preservation risks: none.
- Evidence type: source observation.
- Verification / measurement plan: check the cited path at the named tag.
- Relationship: new.

## Re-verification

Not applicable. This is a new light review; no existing finding IDs were assigned for recheck.

## Assessment and limitations

- Task 1.3 is substantially met: the stale "Documented, not yet natively verified" comments are removed from all three TOML files, the Models note is updated, and the restriction scope is widened from the analyzer to reviewers. The grep check passes. No safety, secret or personal-data problem was found in the five files.
- Open items are wording and evidence accuracy only: ANALYSIS-011 and ANALYSIS-012 are worth fixing before the task is checked off; ANALYSIS-013 and ANALYSIS-014 are optional. No finding adds code.
- Not performed: any Codex run (no Codex runtime here), reading `role.rs`, build/test/format (docs and TOML comment edits only), and any live-instance check. The 0.172.0 native verification and the "pinned values override spawn values" behavior are taken from the orchestrator's context and `reports/findings.md`, not re-derived.
- The analyzer ran on the orchestrator's recorded docs-only override (claude-sonnet-5-5). Both reviews remain required; triage and ledger status belong to the orchestrator.
- Finding IDs used: ANALYSIS-011 to ANALYSIS-014 (015 to 020 unused).
