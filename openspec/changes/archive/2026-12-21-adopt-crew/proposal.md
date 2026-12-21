# Proposal

## Why

Bell Tower carries its own copy of the delegated workflow: roles, agents for Claude Code and Codex, templates and a workflow file under `.agents/`. Crew, the shared kit, now holds the same workflow with the later improvements (ledger, brief, review and model settings, add-ons, OpenSpec 2). Bell Tower is Crew's pilot (the user's choice, 2026-12-20): it moves to the kit, and a later change in Bell Tower runs from start to finish under Crew.

The user set two conditions for the move (2026-12-20):

- No loss of the flow the user works with: every local agent file is compared with its Crew counterpart, and each difference that matters becomes a rule that the user decides.
- Every file that Crew replaces is kept, for a rollback or as a reference when a gap shows up later.

## What Changes

- A Git tag on the commit before the move, and a copy of every file that the move replaces or deletes in `before-crew/` in this change, with a list of paths, hashes and the source commit.
- A comparison report: each local agent file against its Crew counterpart, one row for each difference that matters, with a proposed category. The user decides each row: already in Crew, a rule for Bell Tower (profile or project add-on), a proposal for Crew, or dropped.
- `.agents/profile.md`, made from `.agents/roles/project-facts.md` and the decided rules, with the settings for Bell Tower, its models among them. A project add-on in `.agents/addons/` when the decided rules need one.
- `AGENTS.md` keeps the parity policy and points to Crew instead of the local workflow file. `.claude/settings.json` selects Crew's PM output style in Claude Code.
- The local roles, agents, templates and workflow file are removed, and so is the local how-to `docs/agent-workflow.md`. Bell Tower's own skill `install-dev-build` stays.
- OpenSpec moves to 2.4.1 with `skillsScope: project`; the old `/opsx` command files go.
- The ledgers of the three open changes move to the ledger format with `crew migrate`.
- `crew check` reports no error and no warning.

## Capabilities

### Removed Capabilities

- `repository-agent-workflow`: its 13 requirements describe the local workflow and contradict Crew's. The capability is retired (the user's decision, 2026-12-20). No product behavior changes.

## Non-goals

- Product code, tests and the release process.
- `CLAUDE.local.md`: WorkLog's integration owns it, and Git does not track it. It keeps `@AGENTS.md`.
- The proposals for Crew: each becomes its own change in Crew.
- The change that runs from start to finish under Crew: chosen after this change is merged.
- Finishing the three open changes.

## Impact

- Removed: `docs/agent-workflow.md`, the main spec `repository-agent-workflow`, `.agents/roles/`, `.agents/templates/`, `.agents/workflows/`, `.claude/agents/`, `.codex/agents/`, `.claude/commands/opsx/`.
- Added: `.agents/profile.md`, `.claude/settings.json`, maybe `.agents/addons/<name>/addon.md`, `openspec/changes/adopt-crew/before-crew/`.
- Changed: `AGENTS.md`, `docs/development.md` (one link), `openspec/config.yaml`, the OpenSpec skills in `.agents/skills/` and `.claude/skills/`, the `reports/` folders of the three open changes.
- On this machine, with the user's approval: Crew's `crew` and `opsx` plugins in Claude Code, and Crew's Codex files in the home folder.
