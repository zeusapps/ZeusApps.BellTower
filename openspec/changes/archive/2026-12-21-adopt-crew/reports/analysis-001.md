# Analysis report: adopt-crew / final review 1

## Review target

- Reviewer / role: code analyzer (run "Analysis 2" of the final review in the ledger) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code, Agent SDK subagent that follows Crew's `plugin/agents/code-analyzer.md`, auto mode / client version not shown to the subagent / `claude-opus-5-5`
- Date: 2026-12-20 21:07 UTC
- Change root / assignment: `openspec/changes/adopt-crew`; final review of tasks 1.1 to 4.5, reserved IDs ANALYSIS-001 to ANALYSIS-020
- Task and requirement references: [tasks.md](../tasks.md) 1.1, 3.1-3.3, 4.1-4.5; [design.md](../design.md) decisions 1, 3, 4, 5; [delta spec](../specs/repository-agent-workflow/spec.md); [comparison.md](comparison.md); the User decisions of [ledger.md](ledger.md)
- Scope and relevant neighboring paths: `.agents/profile.md`, `.claude/settings.json`, `AGENTS.md`, `docs/development.md`, `openspec/config.yaml`, `openspec/changes/adopt-crew/before-crew/`, the delta spec and `.openspec.yaml`, the migrated ledgers of `reassert-session-background`, `release-0-2-2` and `share-state-file-reads`. Neighbors read: `CLAUDE.local.md` (not tracked; structure only), `openspec/specs/repository-agent-workflow/spec.md`, the open changes' `tasks.md` and `design.md`, `docs/follow-ups.md`. Crew read at `main` (`e5a134d`): `roles/pm.md`, `roles/workflow.md`, `roles/developer.md`, `roles/qa.md`, `templates/profile.md`, `docs/ledger.md`, `docs/how-to.md`, `codex/skills/crew-pm/SKILL.md`, `plugin/output-styles/pm.md`.
- Baseline commit: `5be0aca`
- Implementation identity (before): `Summary: head=5be0aca baseline=5be0aca files=79 diff=b14702e8481a untracked=17/7e34299a4c7b` (matches the assignment)
- Before/after identity: after the analysis, before this report: `Summary: head=5be0aca baseline=5be0aca files=80 diff=b14702e8481a untracked=18/018f68a3406d`. The diff hash is the same. The one new untracked file is `openspec/changes/adopt-crew/reports/qa-001.md`, the QA report that the assignment expects. No unexpected mutation.
- Prior reports / rechecked findings: [comparison.md](comparison.md) (a comparison, not a findings report); no rechecks

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Lost rules | Mapped every decided comparison row (CMP-001 to CMP-017) and the "Moves to the profile" list to the profile, `AGENTS.md` and `.claude/settings.json`; read every file in `before-crew/` against Crew's roles | CMP-002 in Layout L26; CMP-003, CMP-004 in Product rules L31-33; CMP-007 to CMP-009 in Tests L60-62; CMP-010 in Commands L11; CMP-011 and CMP-016 not copied; settings L77-96 as decided | Every decided rule is present, with the proposed text, in the decided place. The text that `AGENTS.md` dropped (OpenSpec authorization boundaries, "report the exact limitation" when delegation cannot run) is in Crew `roles/workflow.md` L7-9. One command is wrong (ANALYSIS-001). One Crew PM duty has no home without a roadmap (ANALYSIS-005) |
| Rule placement | Checked which sections each Crew role reads (developer L24, QA L20, analyzer: Commands, Layout, Scope of robustness, Tests, Safety; the PM reads Product rules) | Specialist rules are in Layout, Tests and Safety; PM rules are in Product rules | Correct. The sentence "A break of this state is a finding of the change" (L31) speaks to reviewers in a section that they do not read; the PM carries it through the Acceptance field of each assignment, as the old workflow did (old workflow L21). No finding; CMP-006 covers the general gap |
| Profile validity | `crew.ps1 check .`; section order against `templates/profile.md` | `crew check: no problems.` Sections in template order; settings keys valid | Valid |
| Profile length | Inspection for copies of one rule | Intro L3; Product rules L30 against L31 and `AGENTS.md`; Tests L60 against Safety L71 | ANALYSIS-004 |
| `AGENTS.md` and `CLAUDE.local.md` | `git diff 5be0aca -- AGENTS.md`; structure of `CLAUDE.local.md`; Crew how-to L28-31, L111; `crew-pm` skill; PM output style | Parity section unchanged byte for byte. `CLAUDE.local.md` imports `@AGENTS.md` (L19 of 20, inside the WorkLog block) and is excluded in `.git/info/exclude`; no `CLAUDE.md` exists. The Codex line names the skill that Crew installs as `crew-pm`; the Claude Code line names the file that selects `crew:PM` | Correct for both clients. In Claude Code the import loads the new lines; in Codex `AGENTS.md` is read directly. Subagents read "the main agent" and do not act on it |
| `.claude/settings.json` | Read; `git ls-files --others --exclude-standard` | `{ "outputStyle": "crew:PM" }`, not ignored, so it is committed | Correct |
| Backups (1.1, 4.1, 4.2) | Each manifest row: SHA-256 of `git show 93af759:<path>` against the manifest, and against the copy where one exists (script in a temporary folder outside the repository, deleted after); each deleted path against `before-crew/` | 55 rows, 0 differences; every file deleted since `5be0aca` (except the three old `findings.md`, whose text `crew migrate` keeps) has a copy | Passed |
| Links to removed files | `git grep` for the removed paths and for `reports/findings.md`, outside the archive, `docs/handoffs/` and this change | Only the open changes refer to their own old `reports/findings.md` | See ANALYSIS-002 |
| OpenSpec (4.3) | `crew check` (it runs `openspec update --dry-run --json`) | No problems | Passed |
| Migrated ledgers (4.4, 4.5) | Read each new section against its "Before format 1" text, the change's `tasks.md`, Git history (`8ae4f08` and `b14dc14` are in `93af759`, tag `v0.2.2`) and `docs/ledger.md` | `release-0-2-2`: correct next step. The other two: next step right in outline, with gaps | ANALYSIS-002, ANALYSIS-003 |
| Retired spec | Compared the 13 `### Requirement:` headings of the main spec and the delta, case-sensitive; `openspec validate adopt-crew --strict`; `.openspec.yaml` | 13 and 13, no difference; "Change 'adopt-crew' is valid"; `retire_capabilities: true` | Passed: the delta removes exactly the 13 requirements |
| Change bookkeeping | Read `tasks.md` and the ledger's Runs | ANALYSIS-006 | PM-owned; noted for the close |
| Performance | Not applicable: no product code changed | | Not performed |

## Findings

### ANALYSIS-001: The interface-test command fails in the folder that the profile names

- Severity: warning
- Related task / requirement: 3.1; design decision 3; comparison "Moves to the profile" (VS Code extension as "Interface tests")
- Locations: `.agents/profile.md` L14-15
- Observation: The entry says "Interface tests, in `vscode`:" and gives `node --test vscode/service.test.js vscode/focus.test.js`. Crew's template (L17) says that a command runs from the repository root, "with the folder if it is not the root". So a developer runs the command in `vscode/`, where `vscode/vscode/service.test.js` does not exist (checked: `Test-Path` false). The command works only from the root, as `docs/development.md` L58 gives it. Build 2's handoff noted the mismatch. Crew's developer runs this entry each time `vscode/` changes (Layout L24 marks it an interface), so the check fails or the developer changes the command on its own.
- Proposed improvement and benefit: Remove ", in `vscode`" and keep the root command, for example `- Interface tests: `node --test vscode/service.test.js vscode/focus.test.js`` (one line instead of two). The command then runs as written.
- Behavior-preservation risks: None. `crew check` reads the heading "Interface tests"; keep that word.
- Evidence type: source observation, with a path check
- Verification / measurement plan: Run `crew check .`; read the entry; run the command from the root.
- Relationship: none

### ANALYSIS-002: The `reassert-session-background` ledger leaves out user decisions and the state of task 3.2

- Severity: warning
- Related task / requirement: 4.5 ("Fill the Now block and the User decisions of each migrated ledger from its 'Before format 1' text"); design risk "A migrated ledger misleads the next session"
- Locations: `openspec/changes/reassert-session-background/reports/ledger.md` L7-13 (Now), L22-27 (User decisions), and its old text L104-116, L138, L143, L177-184; `openspec/changes/reassert-session-background/tasks.md` L16; `openspec/changes/reassert-session-background/design.md` L32
- Observation:
  - The old text holds user decisions that User decisions does not: 2026-12-19 "keep dev 0.2.9003 in daily use and report any problems. Task 3.2 stays open, with only the case above verified" (L184); the approval of the SDK pin commit and of its push (L108, L143); the approval of the ANALYSIS-021 fix (L109, L138). The ledger format says that the ledger "keeps every decision" (`docs/ledger.md` L6), and task 4.5 asks for them.
  - The Now block asks the user for "the installed check of task 3.2", but does not say that one case passed (Claude Code in Windows Terminal, L180) and which cases remain (a Codex session, exit giving `title-restored`, saving the Windows Terminal settings unchanged, VS Code if used, L182). The next PM can ask the user to repeat the passed case.
  - "Next: record the user's result for 3.2, then close" leaves out that task 3.2 also asks for a `docs/compatibility.md` wording edit, which is developer work under Crew.
  - `tasks.md` L16 and `design.md` L32 send the reader to `reports/findings.md`, which `crew migrate` removed. The text is now under "Before format 1" of the ledger. The planning files do not change (design risk 3), so only the Now block can tell the next session where it is.
  - The other two ledgers are smaller cases: their push approvals (`share-state-file-reads`: "pushed with the user's approval on 2026-12-20"; `release-0-2-2`: push of `main` and of tag `v0.2.2`) are in the old text and not in User decisions. Their next steps are correct.
- Proposed improvement and benefit: The PM adds the missing User decisions rows (append only), and rewrites the Now block of `reassert-session-background`, for example: "Waiting for the user: the rest of the installed check of task 3.2 on 0.2.2 (passed: Claude Code in Windows Terminal; to do: Codex, exit giving `title-restored`, a settings save in Windows Terminal, VS Code if used). The record and the 2026-12-19 investigation are under 'Before format 1' (the old `reports/findings.md`)." and "Next: record the result; assign the `docs/compatibility.md` wording of task 3.2 to the developer; then close." The next session then starts from the true state.
- Behavior-preservation risks: None; the PM writes only Now (rewritable) and new User decisions rows.
- Evidence type: source observation
- Verification / measurement plan: Read the Now block and User decisions of each migrated ledger against its "Before format 1" text.
- Relationship: none

### ANALYSIS-003: Two migrated ledgers give a stage number that is not the stage

- Severity: suggestion
- Related task / requirement: 4.5
- Locations: `openspec/changes/reassert-session-background/reports/ledger.md` L10; `openspec/changes/share-state-file-reads/reports/ledger.md` L10
- Observation: Both say "Stage: 4. Built, merged and released in 0.2.2". In Crew's loop (`roles/pm.md` L20-29) and in the Now example (`docs/ledger.md` L44), stage 4 is Triage, and both ledgers have no open finding. The open work is acceptance evidence for a change that is already merged: stage 5, Accept. The PM resumes "at the first stage that is not finished", so the number should match.
- Proposed improvement and benefit: Write "Stage: 5. Accept: built, merged and released in 0.2.2; only the installed check (task <n>) is open".
- Behavior-preservation risks: None.
- Evidence type: source observation
- Verification / measurement plan: Read the two Now blocks.
- Relationship: none

### ANALYSIS-004: The profile holds three copies of rules that are already in its readers' instructions

- Severity: suggestion
- Related task / requirement: 3.1; the assignment's question "as short as it can be"
- Locations: `.agents/profile.md` L3, L30-31, L60 and L71
- Observation:
  - L3 repeats Crew's rule for a profile. The PM has it in `roles/pm.md` L14, and the template has it at L5. About 1 line.
  - Product rules L30 repeats `AGENTS.md`, which both clients load into the PM's session (Codex directly, Claude Code through `@AGENTS.md` in `CLAUDE.local.md`). Its clause "with matched Claude and Codex scenarios and mixed simultaneous sessions" is said again in L31 (CMP-003). About 1 line.
  - Tests L60 "Record a check that needs the live install or a real client session as not performed" and Safety L71 "Record a check that needs the live instance as not performed" are one rule in two sections, and Crew's QA role L22 has it too ("mark it not performed").
- Proposed improvement and benefit: Remove L3. Merge L30 into L31, for example "- Claude Code and Codex parity, as [AGENTS.md](../AGENTS.md) says: the acceptance of each product change names a matched scenario ..." (the PM keeps a Product rule to stop on, as `roles/pm.md` L41 needs). Keep the sentence in one of L60 and L71; L60 also says what the PM does at gate B, so keep that one and remove the last sentence of L71. Result: about 3 lines fewer, and one place for each rule.
- Behavior-preservation risks: Keep the word "parity" in Product rules so that the PM's stop rule still applies. The removal of L71's sentence must not remove "Use isolated data and settings, fake providers, and silent audio sinks."
- Evidence type: source observation
- Verification / measurement plan: `crew check .`; read the three sections once more against the comparison rows.
- Relationship: none

### ANALYSIS-005: Without a roadmap, the PM has no place for the user's ideas

- Severity: suggestion
- Related task / requirement: 3.1; CMP-004 (decided), CMP-005 (proposal for Crew)
- Locations: `.agents/profile.md` L32-33; Crew `roles/pm.md` L12
- Observation: Crew's PM gives "an idea ... a recommendation and a place in the roadmap, not an immediate build" and records what the user asks for "in the roadmap or the change". The profile says that there is no roadmap file and names `docs/follow-ups.md` only for deferred findings at close. The PM has no named place for an idea that is not a change yet, so it may stay only in the chat. The old workflow had no such duty, so this is a new Crew duty with no home, not a lost rule.
- Proposed improvement and benefit: Add one clause to L33, for example "An idea that the user does not build now goes there too, under 'Ideas'." Or the user decides another place. One line; the idea survives the session.
- Behavior-preservation risks: None. If the user prefers no ideas list, record that in Product rules instead.
- Evidence type: source observation
- Verification / measurement plan: Read Product rules against `roles/pm.md` L11-12.
- Relationship: belongs with the Crew proposal CMP-005 (the template names the follow-up list)

### ANALYSIS-006: Tasks 2.1 and 2.2 are not ticked, and two runs have the name "Analysis 2"

- Severity: suggestion
- Related task / requirement: 2.1, 2.2, 6.2 (archive)
- Locations: `openspec/changes/adopt-crew/tasks.md` L11-12; `openspec/changes/adopt-crew/reports/ledger.md` L40 and L44
- Observation: The ledger records the comparison (Analysis 2, 20:03) and the user's decision on every row (User decisions, 20:54), but tasks 2.1 and 2.2 are still `- [ ]`. The archive and `openspec` see the change as incomplete. In Runs, the comparison run and this final review run both have the name "Analysis 2"; a History entry or a resume that names "Analysis 2" is not clear.
- Proposed improvement and benefit: The PM ticks 2.1 and 2.2, and names the final review run "Analysis 3" in its state cell or in a History entry (the earlier text stays).
- Behavior-preservation risks: None.
- Evidence type: source observation
- Verification / measurement plan: `openspec list` or the archive skill shows the task count; read Runs.
- Relationship: none

## Re-verification

Not applicable: no recheck in this assignment.

## Assessment and limitations

- Covered: every focus question of the assignment. The decided rules are all in the profile with the decided text and place; nothing from `before-crew/` is lost that Crew does not hold, apart from the gaps in ANALYSIS-001 and ANALYSIS-005. The profile is valid for Crew (`crew check: no problems.`, template order, valid settings) and can be about 4 lines shorter (ANALYSIS-001, ANALYSIS-004). The `AGENTS.md` lines are correct for both clients and work with `CLAUDE.local.md`. The `release-0-2-2` ledger gives a correct next step; the other two need the fixes of ANALYSIS-002 and ANALYSIS-003. The delta removes exactly the 13 requirements, and the change validates with `--strict`.
- Observation, not a finding: Safety L73 ("through the repository documentation workflow") names a workflow that no file in the repository describes. The line came unchanged from `project-facts.md` L59, so this change did not cause it.
- ANALYSIS-002 to ANALYSIS-004 and ANALYSIS-006 are PM writes or small profile edits; ANALYSIS-001 is a one-line profile edit (developer, group 3 path).
- Not performed: no test run (no product code changed); no check in a live Claude Code or Codex session (Crew is not installed yet: group 5). Whether Claude Code subagents load `CLAUDE.local.md` was not checked; the review does not depend on it.
- Unexpected writes: none. This run wrote only this report and a temporary hash script folder outside the repository, which it deleted.
