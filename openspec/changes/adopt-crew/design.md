# Design

## Context

Observed on 2026-12-20 at `93af759` (`main`, clean tree):

| Local file | Lines | Crew counterpart |
| --- | --- | --- |
| `.agents/roles/developer.md`, `qa.md`, `code-analyzer.md` | 37, 40, 48 | `roles/developer.md`, `qa.md`, `code-analyzer.md`, and `roles/contract.md` |
| `.agents/roles/project-facts.md` | 69 | `templates/profile.md` (becomes `.agents/profile.md`) |
| `.agents/workflows/openspec-delegation.md` | 87 | `roles/workflow.md`, `roles/pm.md` |
| `.agents/templates/qa-report.md`, `analysis-report.md`, `findings.md` | 49, 48, 57 | `templates/qa-report.md`, `analysis-report.md`, `ledger.md` |
| `.claude/agents/*.md` (3), `.codex/agents/*.toml` (3) | 6-8 each | Crew's plugin agents and Codex roles (models: developer and QA `sonnet` / `gpt-6-luna`) |
| `AGENTS.md`, "Delegated OpenSpec workflow" | 3 | Crew's how-to, "Start and activate" |

- `AGENTS.md` also holds the Claude Code and Codex parity policy, a product rule of Bell Tower.
- `CLAUDE.local.md` is excluded in `.git/info/exclude`. WorkLog's integration writes it, and it ends with `@AGENTS.md`.
- OpenSpec skills from 1.13.1; `openspec update --dry-run` plans 25 updates, the 8 files of the router skill, and the removal of the 12 `/opsx` command files; it removes no workflow skill.
- `crew check` reports 9 errors: the local roles and templates use Crew's names, and there is no profile.
- Three open changes with older ledgers. `crew migrate`, since the change `migrate-reading`, reads all their run states and statuses (checked on copies).
- The CI check is named `Validate` (`.github/workflows/validate.yml`).
- Crew is not installed on this machine: no `crew` plugin in Claude Code, no `~/.crew`.

## Decisions

### 1. Safety net first

Before any file changes, the PM tags `93af759` as `pre-crew` (a local tag, pushed at gate B with the user's approval). The developer copies every file that this change replaces or deletes into `before-crew/<original path>` in the change folder, and writes `before-crew/manifest.md`: one row for each file, with its path, its SHA-256 hash and the commit `93af759`. Generated OpenSpec skills are listed in the manifest but not copied: OpenSpec rewrites them and the tag holds them. The copy keeps line endings.

### 2. The comparison is a review with the user's decision on each row

The code analyzer compares each local file with its Crew counterpart from the Context table, reading Crew from `D:\Code\ZeusApps.Crew` at `main`. It writes `reports/comparison.md`: one row for each difference that changes what an agent does, with an ID (`CMP-<n>`), the local text (file and lines), Crew's text or "none", and a proposed category:

- **In Crew:** Crew already has the rule, maybe in other words.
- **Bell Tower rule:** specific to Bell Tower; the row gives the proposed text and where it goes (a profile section, or a project add-on).
- **Proposal for Crew:** good for every project; the row says why.
- **Drop:** out of date, or replaced by a later Crew rule; the row says which.

Wording alone, or a rule that Crew states in other words, is not a row. The PM shows the table to the user and records each decision in the User decisions. No file changes before the user has decided every row.

### 3. The profile and the rules

- `.agents/profile.md` comes from `templates/profile.md`. Commands, Layout, Scope of robustness, Tests and Safety come from `project-facts.md`, as the comparison's "Moves to the profile" list says. The decided Bell Tower rules (CMP-002, CMP-003, CMP-004, CMP-007 to CMP-010) go in with the proposed text and in the place that each row names: the parity rule for specialists in Layout, because Crew's specialists do not read Product rules; the parity summary for the PM, the acceptance cases and the follow-up list in Product rules.
- A project add-on is used only when a decided rule applies to some roles and not to others, or is long enough to crowd the profile.
- Settings: `clients` `claude-code` and `codex`; `commits` `defaultBranch` `main` and `ciCheck` `Validate`; `platforms` Windows with the checks of the Commands section; `addons` none; `skills` `install-dev-build` (when the user wants to try a change before gate B; installing needs the user's approval); `review` `{ "groups": [], "final": ["qa", "code-analyzer"] }` with the default 2 fix rounds; `models` developer and QA `sonnet`, code analyzer `sonnet` with effort `high`, `overrides` `ask`. The user decided the settings on 2026-12-20: Bell Tower is a pet project, and the user wants to be thrifty there.
- "Committable content hygiene" from `project-facts.md` is not copied: Crew's role contract holds the same rules (CMP-011).

### 4. AGENTS.md

`AGENTS.md` keeps the parity section unchanged. The "Delegated OpenSpec workflow" section becomes three lines: the PM is Crew's PM, the project facts are in `.agents/profile.md`, and specialists are Crew's roles. Its Codex line is the one Crew's how-to waits for ("the exact line is added when a project adopts Crew"): in Codex, the main agent is the PM and uses the `crew-pm` skill before the first repository work. `CLAUDE.local.md` is not touched.

In Claude Code, a new file `.claude/settings.json` holds `{ "outputStyle": "crew:PM" }` (CMP-001). It is a committed project file, not personal configuration.

### 5. Removal and OpenSpec

- The developer deletes the files of decision 1 with plain file operations, and `docs/agent-workflow.md`, the local how-to of the old workflow. The link to it in `docs/development.md` points to `AGENTS.md` instead. Both files are in `before-crew/`.
- The main spec `repository-agent-workflow` is retired: the change's delta removes its 13 requirements, and `.openspec.yaml` sets `retire_capabilities: true`, so the archive deletes the spec. `docs/handoffs/` keeps its old paths as history.
- `openspec/config.yaml` gets `skillsScope: project`. Then `openspec update` runs in Bell Tower; it removes `.claude/commands/opsx/` and refreshes the skills.
- `crew migrate` runs on each of the three open changes. The PM then fills the Now block and the User decisions of each migrated ledger from its "Before format 1" text, as the ledger format says.

### 6. Crew on this machine

Before group 3, with the user's approval at gate A: `claude plugin marketplace add D:\Code\ZeusApps.Crew`, `claude plugin install crew@crew`, `claude plugin install opsx@crew`, and Crew's `install.ps1` for Codex into the user's home folder. These change personal configuration, so the PM runs them only with that approval. A new Claude Code session in Bell Tower then lists `crew:developer`, `crew:qa`, `crew:code-analyzer` in `/agents`: the user checks it, because a subagent cannot.

### 7. Rollback

`git reset --hard pre-crew` on `main`, or a revert of the merge commit, restores every file. The copies in `before-crew/` stay in the archive of this change for reference. Uninstalling the plugins (`claude plugin uninstall crew@crew`, `opsx@crew`) and deleting `~/.crew`, `~/.codex/agents/crew-*` and `~/.agents/skills/crew-pm` removes Crew from the machine.

## Risks / Trade-offs

- [The comparison misses a rule] → `before-crew/` keeps every original; a gap found later is checked against it and becomes a Bell Tower rule or a Crew proposal.
- [A migrated ledger misleads the next session] → The PM fills each ledger's Now block from the old text before the change is committed; QA reads them.
- [The open changes were planned under the old workflow] → Their planning files do not change; their next session runs under Crew.
- [Two rules that every project needs are missing from Crew (CMP-005, CMP-006)] → Bell Tower states them in its profile now; each becomes its own change in Crew.
- [Crew is a moving target] → The profile names no Crew version; `crew check` and the pin catch drift.
