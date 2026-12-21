# Handoff: build 2 (group 3, tasks 3.1 to 3.3)

Status: done.

- 3.1: `.agents/profile.md` written from Crew's template. Sections are in template order. It holds the "Moves to the profile" facts (Bell Tower wording kept), CMP-002 (Layout), CMP-003 and CMP-004 (Product rules), CMP-007 to CMP-009 (Tests), CMP-010 (Commands), and the settings of design decision 3. It has no hygiene section (CMP-011) and no review-identity entry (CMP-016). No add-on was needed.
- 3.2: `.claude/settings.json` holds only `{ "outputStyle": "crew:PM" }`.
- 3.3: "Delegated OpenSpec workflow" in `AGENTS.md` is now three lines, with the `crew-pm` Codex line. The parity section is unchanged. The `git diff` for the file touches only the workflow section.
- Check: `crew.ps1 check` reports no error or warning about the profile or its settings. Expected errors (8): `.claude/agents/{code-analyzer,developer,qa}.md`, `.codex/agents/{code-analyzer,developer,qa}.toml`, `.agents/templates/{analysis-report,qa-report}.md` (Crew names). Expected warnings: 3 open-change ledgers not migrated, `skillsScope: project` missing, OpenSpec skills version 1.13.1. All belong to group 4.
- Note: I wrote the "Interface tests" entry as "in `vscode`" while the command keeps its repository-root paths.
- Not done by design: no commit, no checkbox.
