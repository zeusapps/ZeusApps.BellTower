# Tasks

Groups run in order. Group 2 ended at the user's decisions of 2026-12-20; they added `.claude/settings.json`, `docs/agent-workflow.md`, `docs/development.md` and the retired spec to the plan. Group 2 ends at a user decision; no file outside the change folder changes before it. QA and the code analyzer review the finished change.

## 1. Safety net

- [x] 1.1 Copy every file that this change replaces or deletes into `before-crew/<original path>` in the change folder, and write `before-crew/manifest.md` (path, SHA-256, commit `93af759`; generated OpenSpec skills listed, not copied), as design decision 1 says. Verify: each hash in the manifest equals the hash of the file at `93af759` (`git show 93af759:<path>`); no file outside the change folder changed.

## 2. Comparison

- [ ] 2.1 Compare each local agent file with its Crew counterpart and write `reports/comparison.md`, as design decision 2 says. Verify: every file of the design's Context table is covered; each row has an ID, the local text with file and lines, Crew's text or "none", a proposed category and, for a Bell Tower rule, the proposed text and its place.
- [ ] 2.2 (PM) Show the comparison to the user and record each decision in the ledger's User decisions. Verify: every row has a decision.

## 3. Profile and rules

- [ ] 3.1 Write `.agents/profile.md` from Crew's profile template, `project-facts.md` and the decided rules, with the settings of design decision 3; add a project add-on only where decision 3 says. Verify: `crew check` reports no error for the profile or the add-on; each decided Bell Tower rule is in the place the decision names.
- [ ] 3.2 Add `.claude/settings.json` with `{ "outputStyle": "crew:PM" }` (design decision 4). Verify: the file parses as JSON and holds only that key.
- [ ] 3.3 Rewrite the "Delegated OpenSpec workflow" section of `AGENTS.md` as design decision 4 says; keep the parity section byte for byte. Verify: `git diff` shows no change in the parity section.

## 4. Removal and OpenSpec

- [ ] 4.1 Delete the local roles, agents, templates and workflow file (design decision 5). Verify: each deleted file is in `before-crew/` with a matching hash; `.agents/skills/install-dev-build/` is unchanged.
- [ ] 4.2 Copy `docs/agent-workflow.md` and `docs/development.md` from `93af759` into `before-crew/` and add them to the manifest; delete `docs/agent-workflow.md`; point the link in `docs/development.md` to `AGENTS.md`. Verify: no file outside `docs/handoffs/`, `before-crew/` and the archive links to a removed file.
- [ ] 4.3 Add `skillsScope: project` to `openspec/config.yaml` and run `openspec update`. Verify: `.claude/commands/opsx/` is gone; `openspec update --dry-run --json` lists no change; the six workflow skills that Crew uses are present.
- [ ] 4.4 Run `crew migrate` on the three open changes. Verify: each has `reports/ledger.md` in format 1, and the "Not read" line of each run is in the handoff.
- [ ] 4.5 (PM) Fill the Now block and the User decisions of each migrated ledger from its "Before format 1" text, and add a History entry for the migration. Verify: no migrated ledger has an empty Now block.

## 5. Crew on this machine

- [ ] 5.1 (PM, with the user's approval) Install Crew's `crew` and `opsx` plugins in Claude Code and Crew's Codex files, as design decision 6 says. Verify: `claude plugin list` shows both plugins; `~/.crew` holds the kit; the user sees the three `crew:` roles in `/agents` in a new Claude Code session in Bell Tower.

## 6. Close

- [ ] 6.1 (PM) `crew check` on Bell Tower reports no error and no warning. Verify: the output is in the ledger.
- [ ] 6.2 (PM) `openspec validate adopt-crew --strict` passes, and the delta removes all 13 requirements of `repository-agent-workflow`. Verify: the output is in the ledger.
- [ ] 6.3 (PM) Update Crew's `docs/roadmap.md`: step 5 in progress, the adoption merged. Verify: the Status row says so.
