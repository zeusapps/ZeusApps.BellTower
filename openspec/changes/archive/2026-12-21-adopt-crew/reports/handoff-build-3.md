# Handoff: build 3 (group 4, tasks 4.1 to 4.4)

Result: done. `crew check` on Bell Tower: "crew check: no problems."

- 4.1: deleted `.agents/roles/` (4 files), `.agents/templates/` (3), `.agents/workflows/` (1), `.claude/agents/` (3), `.codex/agents/` (3). Each file: hash at `93af759` = manifest = `before-crew/` copy. The working copies differ only by CRLF checkout. `install-dev-build` folders: no change in `git status`.
- 4.2: copied `docs/agent-workflow.md` and `docs/development.md` as bytes from `93af759` into `before-crew/docs/`; two rows added to the manifest. Deleted `docs/agent-workflow.md`. In `docs/development.md` line 5, the link now points to `../AGENTS.md`.
- Link search (excluding `docs/handoffs/`, `before-crew/`, `openspec/changes/archive/`, tracked and untracked files): no other hit outside this change's own planning and report files (brief, design, proposal, tasks, comparison, ledger, handoffs). I changed none of them. `artifacts/dev-builds/` (ignored build output) also holds old copies; not touched.
- 4.3: added `skillsScope: project` to `openspec/config.yaml`. Dry run: 45 changes, all inside the repository, no workflow skill deleted (only the 12 `/opsx` command files). `openspec update` (telemetry off) ran: OpenSpec 1.13.1 to 2.4.1 for Claude Code and Codex. `.claude/commands/` is gone. The 12 workflow skills are present, plus a new `openspec` router skill in `.agents/skills/` and `.claude/skills/`. A second dry run lists no change.
- 4.4: `crew migrate` ran on the three changes. Each has `reports/ledger.md` in format 1, and `reports/findings.md` is removed.
  - reassert-session-background: 13 runs, 7 findings. Not read: 'User decisions'; 'Orchestrator notes (paused 2026-12-08, usage limit)'; 'Live investigation (2026-12-19, orchestrator, read-only)'; 'Completion assessment (2026-12-19)'; 'Installed check, task 3.2 (in progress, 2026-12-19)'; finding status "duplicate of ANALYSIS-040" shortened to "duplicate".
  - release-0-2-2: 6 runs, 3 findings. Not read: 'User decisions'; 'Completion assessment'.
  - share-state-file-reads: 7 runs, 4 findings. Not read: 'User decisions'; 'Completion assessment'; statuses "deferred (known limitation in design.md)" and "duplicate of ANALYSIS-001" shortened to first word.
  - I did not edit the ledgers further.
- Not done: no commit, no tick; the brief's identity command output is below.
