# Comparison: Bell Tower's local workflow and Crew

Task 2.1 of `adopt-crew`. The code analyzer wrote this report. The PM shows it to the user, and the user decides each row (task 2.2).

## Review target

- Reviewer / role: code analyzer (comparison run, not a findings report)
- Client / model: Claude Code, Agent SDK subagent, auto mode / `claude-opus-5-5`; client version not shown to the subagent
- Date: 2026-12-20
- Change root: `openspec/changes/adopt-crew`; brief `brief.md`; design decisions 2, 3 and 4
- Local side: the copies in `before-crew/` (equal to `93af759`). Line numbers below are the lines of those copies.
- Crew side: Crew's repository at `main` (`e5a134d`). Line numbers below are the lines at that commit.
- Identity before: `head=2c6860e baseline=2c6860e files=33 diff=b796ee5edc57 untracked=30/9b5623cca22c`
- Identity after: see the last section

## Summary

18 rows: **In Crew 2 · Bell Tower rule 7 · Proposal for Crew 2 · Drop 7.**

These rows matter most for the user's daily flow:

1. **CMP-001:** in Claude Code, the main session becomes the PM only when the repository's `.claude/settings.json` selects `"outputStyle": "crew:PM"`. The plan does not have this file, and the brief does not permit the path. Without it, a new Claude Code session in Bell Tower is not the PM.
2. **CMP-004:** the Crew PM finds its next step in a roadmap, and copies deferred findings to the project's follow-up list. Bell Tower has no roadmap file. Its follow-up list is `docs/follow-ups.md`. The profile must tell the PM both facts.
3. **CMP-002 and CMP-006:** Crew's developer, QA and code analyzer read only the profile sections "Commands", "Layout", "Scope of robustness", "Tests" and "Safety". Design decision 3 puts the parity summary in "Product rules", which the specialists do not read. The parity rules for specialists must go in "Layout".
4. **CMP-013, CMP-014 and CMP-015:** these rows change the cost of the review loop. Crew's `review` and `models` settings and `overrides: ask` replace them. The last section gives the proposed settings.

## Comparison

Local paths are relative to `before-crew/`. Crew paths are relative to Crew's repository.

| ID | Local text | Crew's text | Category | Proposal, reason or replacement |
| --- | --- | --- | --- | --- |
| CMP-001 | `AGENTS.md` L17: "The main agent is the orchestrator ... read `.agents/workflows/openspec-delegation.md` before repository work" | `docs/how-to.md` L28-31: "The repository selects the PM output style with `"outputStyle": "crew:PM"` in its `.claude/settings.json`" (Codex: `AGENTS.md` starts `crew-pm`) | In Crew | Crew has the rule, but the change does not apply it. Design decision 4 rewrites `AGENTS.md` only. Bell Tower has no `.claude/settings.json`, and group 3's permitted paths do not include it. Add `.claude/settings.json` with `{ "outputStyle": "crew:PM" }` to group 3, and add it to the brief and design decision 4. It is a committed project file, not personal configuration. |
| CMP-002 | `.agents/roles/project-facts.md` L21-23: "Provider-specific behavior belongs in provider adapters ... Reviewers state which client(s) each check covers and flag duplicated per-provider policy and unexplained parity gaps." All three roles read it (`developer.md` L18, `qa.md` L16, `code-analyzer.md` L26: "(commands, layout, parity, safety)") | `roles/developer.md` L24, `roles/qa.md` L20, `roles/code-analyzer.md` L31: the specialists read "Commands", "Layout", "Scope of robustness", "Tests" and "Safety". QA states the client of each check (`qa.md` L20). Design decision 3 puts parity in "Product rules" | Bell Tower rule | Profile "Layout", one new item: "- Claude Code and Codex parity: provider-specific behavior goes only in the provider adapters: `Providers`, `Setup/ProviderSettingsEditor`, `Integration/BellTower.psm1` and `Sessions/*Name*`. Shared policy stays in `Core`. Every product feature or fix supports both clients, as `AGENTS.md` says. Reviewers report a per-provider copy of one policy, and a parity gap with no verified restriction." "Product rules" keeps the summary of design decision 3 for the PM. |
| CMP-003 | `.agents/workflows/openspec-delegation.md` L21: acceptance names "the applicable Claude Code and Codex product cases and concurrent-session cases". L79: concurrent sessions "must keep their own ... Bell Tower identity and attention state" | `roles/workflow.md` L24: "the applicable platform cases, and for AI features the client cases". L126: reports, ledgers and OpenSpec associations only. `templates/qa-report.md` L24 has "concurrent-use" cases, but only when the assignment names them | Bell Tower rule | Profile "Product rules": "- The acceptance of each product change names a matched scenario for Claude Code and for Codex, and the mixed case: sessions of both clients at the same time. Agent sessions that work on Bell Tower keep their own Bell Tower identity and attention state, also while their subagents run. A break of this state is a finding of the change." |
| CMP-004 | No roadmap. `.agents/workflows/openspec-delegation.md` L61: "Record every `suggestion` as a deferred follow-up in the ledger". Bell Tower keeps deferred items in `docs/follow-ups.md` (not one of the compared files) | `roles/pm.md` L11, L18: the roadmap's status column gives the current state. L33: "After closing, plan the next step and stop at gate A". `docs/ledger.md` L117: "The PM copies each one to the project's follow-up list" | Bell Tower rule | Profile "Product rules": "- There is no roadmap file. The user names the next change, and `openspec list` shows the open changes. When no next change is named, the PM asks the user. - The follow-up list is `docs/follow-ups.md`. When a change closes, the PM adds a section for the change there, with each deferred finding and a link to the ledger." Another option: the user starts a short `docs/roadmap.md` (a product file, outside this change). |
| CMP-005 | (CMP-004 shows the gap) | `templates/profile.md` L49-57: "Product rules" asks only where the roadmap is. `docs/ledger.md` L117 and `roles/workflow.md` L134 need "the project's follow-up list", but no profile entry names it | Proposal for Crew | Add a "Follow-up list" item to "Product rules" in the profile template, and say what the PM does when a project has no roadmap. Every project defers findings. When the profile names the list, the close step is the same in every project, and `crew check` can check that the file exists. |
| CMP-006 | `.agents/roles/*.md` (see CMP-002): every specialist read all of `project-facts.md`, the parity section too | `roles/developer.md` L24, `roles/qa.md` L20, `roles/code-analyzer.md` L31 omit "Product rules". `templates/profile.md` L55-57 has product decisions that a developer must follow (the example "No feature may need a network") | Proposal for Crew | Add "Product rules" to the section list of the three specialist roles, or tell profile authors in `templates/profile.md` to put the rules that specialists need in "Layout", "Tests" or "Safety". Every project has product decisions that change code, and now specialists do not read them. |
| CMP-007 | `.agents/roles/qa.md` L19: "Run applicable functional checks from `docs/development.md` and the assignment" | `roles/qa.md` L22: "Run applicable functional checks from the profile's "Commands" and "Tests" sections and the assignment". `templates/profile.md` L74: "Functional checks for QA" | Bell Tower rule | Profile "Tests": "- Functional checks for QA: the checks in `docs/development.md` for the changed area. Use an isolated `--data-dir` or `BELLTOWER_DATA_DIR`, fake providers and silent audio (see Safety). Record a check that needs the live install or a real client session as not performed. The PM asks the user for it at gate B." |
| CMP-008 | `.agents/roles/qa.md` L8: screenshots "with reserved names and scenario context". `.agents/templates/qa-report.md` L24: "omit them when no useful visual scenario applies" | `roles/qa.md` L23: screenshots follow the "Screenshots" item of the profile's "Tests" section. `templates/profile.md` L76 | Bell Tower rule | Profile "Tests": "- Screenshots: none. QA records what it saw in words, and takes a screenshot only when a finding needs one." Reason: QA must not touch the user's tray (Safety), and the project is thrifty. The other option is one screenshot of each changed strip, chip or Sessions page state, from an isolated instance. |
| CMP-009 | none: Bell Tower names no residue patterns | `roles/qa.md` L38: the "Residue" heuristic uses "the residue patterns in the profile's "Tests" section". `templates/profile.md` L75 | Bell Tower rule | Profile "Tests": "- Residue patterns: `TODO(review)`, `FIXME`, `manual test:`, `lorem ipsum`". |
| CMP-010 | `.agents/roles/project-facts.md` L7-14: Build, Test, VS Code extension, Format. No restore command. Every command uses `--no-restore` | `templates/profile.md` L19: "Restore: the command that installs the dependencies". `roles/workflow.md` L34: a second developer works in a new worktree | Bell Tower rule | Profile "Commands": "- Restore: `dotnet restore --locked-mode`. `vscode/` has no packages to restore." It is the command of the `Validate` workflow. Without it, a build with `--no-restore` fails in a new worktree. |
| CMP-011 | `.agents/roles/project-facts.md` L61-69: "Committable content hygiene" (the whole section). Design decision 3: it "goes into Safety" | `roles/contract.md` L42-50: the same rules, word for word, except for the example path. Every Crew role has the contract in its instructions | In Crew | Do not copy the section into "Safety": it would be a second copy of one rule. Change design decision 3 to: "Safety does not copy the hygiene rules. They are in Crew's role contract." Bell Tower has nothing to add to those rules. |
| CMP-012 | `.agents/templates/findings.md` L30-47: a "Finding details and history" block for each finding (required behavior, triage, action, duplicate, deferral, user decision, verification) and a table of its state changes. `.agents/workflows/openspec-delegation.md` L57 | `templates/ledger.md` L34-48 and `docs/ledger.md` L87-113: one Findings table and one dated History. Each History entry names its finding IDs | Drop | Crew's ledger format replaces it (`docs/ledger.md` L87-113). `crew migrate` keeps the old text in "Before format 1" (task 4.3). |
| CMP-013 | `.agents/workflows/openspec-delegation.md` L30: "Every implementation receives both QA and code analysis, even a small documentation or configuration fix". L63, `qa.md` L23, `code-analyzer.md` L31: "light review from both roles" | `roles/workflow.md` L52-53: `groups` and `final`. A group that changes only tests, scripts, configuration or documentation gets one light QA review, and no code analysis. The roles of `final` review the finished change | Drop | The `review` setting replaces it (`roles/workflow.md` L48-56). The last section gives the proposed value. |
| CMP-014 | `.agents/workflows/openspec-delegation.md` L64: "After two fix-and-recheck cycles on one change, stop. Escalate any open findings" | `roles/workflow.md` L109: "After `fixRounds` failed fix rounds on the same finding, stop. Escalate that finding ... Other findings continue." Default 2 (L54) | Drop | `fixRounds` replaces it (`roles/workflow.md` L54, L109). The limit now counts the rounds of each finding, not of the change, so a change can have more rounds than before. `fixRounds` sets the cost. |
| CMP-015 | `.agents/workflows/openspec-delegation.md` L71: the orchestrator may pass "the per-invocation model setting" and record "the model and rationale". It may also run the analyzer on a docs-only target on the cost-efficient model "as a recorded override" | `roles/workflow.md` L64: "Any other model or effort for a run is an override. You never make one on your own judgment ... With `ask` (the default), ask the user before the run" | Drop | `models` with `overrides` replaces it (`roles/workflow.md` L60-66). The docs-only analyzer run on a cheaper model is not needed: under CMP-013, a docs-only group gets no code analysis. Daily flow: the PM now asks the user before any other model. |
| CMP-016 | `.agents/roles/project-facts.md` L14: "Review identity: `./scripts/review-identity.ps1` ..."; `developer.md` L22, `qa.md` L18, `code-analyzer.md` L28 | `roles/contract.md` L33: the kit's `review-identity.ps1`. It is the same script: Crew's copy in the plugin differs only by its "Generated by" line | Drop | The contract replaces the profile entry (`roles/contract.md` L31-36). `scripts/review-identity.ps1` and its tests (`tests/BellTower.Tests/Scripts/ReviewIdentityScriptTests.cs`) stay, because the brief forbids changes to scripts and tests. After the move, no rule uses them. A later change can remove them (about 180 script lines and one test file). |
| CMP-017 | `.agents/workflows/openspec-delegation.md` L53, L87: evidence types "fixtures, installed native trials, and live observations". "Fixture success does not replace native or live acceptance." `qa-report.md` L22: "fixture / installed native / live" | `roles/workflow.md` L98, L134 and `templates/qa-report.md` L22: "automated test / manual trial / live observation". "Automated test success does not replace them where acceptance names them" | Drop | Crew's evidence types replace the local labels (`roles/qa.md` L22). A trial in an installed Claude Code or Codex client is a "manual trial". Its client is still named, because of `roles/qa.md` L20. |
## Matched

Crew has the same rule, in the same or other words:

- Orchestrator owns planning, `tasks.md`, the ledger, commits. Planning stays planning-only. Every implementation edit is delegated (local workflow L7-11; Crew `roles/workflow.md` L7-12).
- Specialists do not read the workflow (local workflow L3; Crew L3).
- One developer writer per scope, isolated checkout for parallel developers (local L29; Crew L34, which also limits it to groups that share no files).
- Reserve reports and IDs before concurrent reviewers; never reuse an ID (local L28; Crew L32).
- Subagents do not orchestrate or select another session's change (local L31; Crew L38).
- Identity rules: exclude tracking edits, never exclude untracked implementation files, older reports are history (local L35-37; Crew L77-79).
- Report fallback when the write fails, and the known Claude Code analyzer refusal (local L51 and `docs/agent-workflow.md` L52-53; Crew L94, `roles/contract.md` L61-63, `docs/how-to.md` L133).
- Immutable rounds; reports with no findings; performance hypotheses not shown as measurements (local L53; Crew L98).
- Severities, states, severity gate, clear-fix routing, recheck scope, escalation, duplicates, deferrals, verification by the reporting role (local L57-67; Crew L102-112).
- Model defaults: Claude Code developer and QA `sonnet`, analyzer `opus` with effort `high`; Codex `gpt-6-luna` and `gpt-6.1-sol` with `high` (local `.claude/agents/*.md` L4-5, `.codex/agents/*.toml` L3-4; Crew `roles/*.md` front matter, `plugin/agents/*.md`). No change of model.
- Codex roles do not honor a per-run override (`docs/agent-workflow.md` L54; Crew `docs/how-to.md` L135-137).
- Do not change `CLAUDE_CODE_SUBAGENT_MODEL`; reports record the resolved model ID (local L71; Crew L116).
- Mixed-client marker, takeover question, no reuse of numbers (local L75-79; Crew L120-126, `roles/pm.md` L18).
- Commits: hygiene check before commit, redaction, change branch, push needs approval, merge only after `Validate` passes (local L83; Crew L130 with `commits.ciCheck` `Validate`).
- Completion evidence, task checkboxes, unverified trials stay unverified (local L87; Crew L134).
- Restriction evidence rule (`AGENTS.md` L10; Crew L96). `AGENTS.md` keeps its parity section.
- Developer ownership, no commit, preserve user edits, cite finding IDs, report checks not run (local `developer.md` L7-21; Crew `roles/developer.md` L15-27, `roles/contract.md` L5-19).
- QA mission, writes, hygiene search patterns, recheck and light-review limits, client recording (local `qa.md` L7-25; Crew `roles/qa.md` L15-28, contract L42-59).
- Analyzer mission and the simplification list, word for word (local `code-analyzer.md` L7-18; Crew `roles/code-analyzer.md` L17-28).
- QA and analysis report templates: same fields, except the identity script name and CMP-017 (local `.agents/templates/`; Crew `templates/qa-report.md`, `templates/analysis-report.md`).
- Ledger blocks Current orchestrator, Summary/Findings, Completion (local `findings.md` L5-12, L22-28, L49-57; Crew `templates/ledger.md` L15-20, L34-42, L56-63).

## New in Crew

The user gets these with no decision. They change the daily flow:

- Gates A and B, and "continue" runs the loop to the next gate (`roles/pm.md` L20-35). Before, the user started each apply.
- The PM launches specialists without a request each time, and never writes code itself (`roles/pm.md` L7).
- The change brief at gate A; task groups that each fit in one usage window; at most four agents at the same time (`roles/workflow.md` L16, L33, L35).
- The ledger's Now block, User decisions and Runs with outcomes and end times (`templates/ledger.md` L7-32).
- Plain words, and handoffs of at most 15 lines (`roles/contract.md` L21-29).
- Git commands that specialists must not run in the shared checkout (`roles/contract.md` L18-19).
- QA heuristic table, six rows in every report (`roles/qa.md` L30-43). For Bell Tower, "Input focus" and "Scope filters" will often be "not applicable".
- Turn limits: developer 150, QA and analyzer 100 (`plugin/agents/*.md`).
- Role names `crew:developer`, `crew:qa`, `crew:code-analyzer` in Claude Code, and user-level `crew-*` roles in Codex, which also load in a repository that Codex does not trust (`docs/how-to.md` L85-88, L141).
- Optional local voice and names for the PM (`roles/pm.md` L48-54).

## Moves to the profile

These facts move with no change (`project-facts.md` lines):

- "Commands": Build (L7); Test as "Tests" (L8); VS Code extension as "Interface tests" (L9); Format (developer) with the dirty-tree form (L10); Format (reviewers), whole solution and dirty tree (L11-13). CMP-010 adds Restore.
- "Layout": L18-19. Mark `vscode/` as an interface, so that the developer runs the interface tests when it changes (before: `developer.md` L20). Name `docs/development.md` as the style and architecture rules. CMP-002 adds the parity item.
- "Scope of robustness": L25-39.
- "Tests", as "Test rules": L43-48. CMP-007, CMP-008 and CMP-009 add the other items.
- "Safety": L52-59.
- "Product rules": the parity summary of design decision 3, plus CMP-003 and CMP-004.
- "Product" is new text. A draft from `README.md`: "Bell Tower is a personal Windows tray app that alerts when Claude Code or Codex needs attention in VS Code terminals or Windows Terminal. One user runs it."
- "Settings and extensions": `clients` `["claude-code", "codex"]`; `commits` `{ "defaultBranch": "main", "ciCheck": "Validate" }`; `platforms` `[{ "name": "Windows", "checks": ["build", "tests", "interface tests", "format check"] }]`; `addons` `[]`; and `skills` `[{ "name": "install-dev-build", "when": "The user wants to try a change before gate B. Installing needs the user's approval." }]`, so that the PM knows the skill at gate B.

## Outside the compared files

The design's Context table does not name these files. They are not rows, but the change leaves them wrong:

- `docs/agent-workflow.md` (54 lines) is the local how-to. It links to the removed files in L7-9, L45 and L53, and `docs/development.md` L5 links to it. The proposal does not remove or change it. Recommendation: remove it in group 4 (copy it to `before-crew/` first), and point `docs/development.md` L5 at `AGENTS.md`.
- `openspec/specs/repository-agent-workflow/spec.md` (222 lines, 13 requirements) describes the local workflow. It names `reports/findings.md`, the light review from both roles, two cycles for each change, and overrides on the orchestrator's own judgment. These rules contradict CMP-012 to CMP-015. The change is `skip_specs`, so the spec stays. Recommendation: the user decides whether this change retires the capability (a delta spec and `retire_capabilities: true`, `roles/pm.md` L31), or whether a follow-up change does it.
- `docs/handoffs/*.md` refer to the old paths. They are history and can stay.

## Proposed settings for Bell Tower

```json
"review": { "groups": [], "final": ["qa", "code-analyzer"] },
"models": { "developer": "sonnet", "qa": "sonnet", "code-analyzer": { "model": "sonnet", "effort": "high" }, "overrides": "ask" }
```

- `review`: no group reviews, so each review runs once on the finished change. This removes the largest repeated cost. Both roles stay in `final`. Bell Tower's history shows that the analyzer finds the overengineering that "Scope of robustness" forbids. Crew's small-product example removes the analyzer, and that would lose those findings. `fixRounds` keeps its default, 2. That is close to the old limit of two cycles that the user knows (CMP-014). Use 1 if an escalation to the user is cheaper for the user than a second round.
- `models`: developer and QA stay on `sonnet`, Crew's default, because `haiku` is too thrifty. The analyzer moves from `opus` to `sonnet` with effort `high`. Its work here is to compare the change with a clear "Scope of robustness" and `docs/development.md`, and `sonnet` at `high` does this for a lower cost. Crew's thrifty example uses effort `medium`; `high` keeps more depth for the one review that the analyzer now makes. With `overrides: "ask"`, the PM can ask for `opus` for one run, for example for a change to the update transaction or the pipes.
- Codex does not apply `models`. Its roles stay on `gpt-6-luna` and `gpt-6.1-sol` (`high`). The PM records this once in the ledger's History (`roles/workflow.md` L66).

## Identity after

- Before: `head=2c6860e baseline=2c6860e files=33 diff=b796ee5edc57 untracked=30/9b5623cca22c`
- After: given in the hand-back. The only expected new path is this report.
