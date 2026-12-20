# Brief: adopt-crew

Every assignment names this file. Where an assignment differs from the brief, the assignment wins.

## Change

- Change root: `D:\Code\ZeusApps.BellTower\openspec\changes\adopt-crew`
- Branch: `change/adopt-crew` in `D:\Code\ZeusApps.BellTower`
- Base commit: `5be0aca` (the plan commit was `2c6860e`); the move starts from `93af759` (tag `pre-crew`)

## Goal

Bell Tower moves from its own copy of the delegated workflow to Crew, with no loss of the user's flow and with every replaced file kept. Crew's roadmap step 5, the pilot.

## Read first

- Profile: none yet; this change writes it. Until then, Bell Tower's facts are in `.agents/roles/project-facts.md`: its Safety and "Committable content hygiene" sections bind every run of this change.
- Crew, the kit: the repository `D:\Code\ZeusApps.Crew` at `main` (read only). Role files `roles/`, contract `roles/contract.md`, templates `templates/`, how-to `docs/how-to.md`. `crew check` and `crew migrate`: `pwsh -NoProfile -File D:\Code\ZeusApps.Crew\scripts\crew.ps1 <check|migrate> <path>`.
- Skill: OpenSpec apply, `.claude/skills/openspec-apply-change/SKILL.md` in Bell Tower
- Planning files: `proposal.md`, `design.md`, `tasks.md`, and the delta `specs/repository-agent-workflow/spec.md` that retires the old workflow's spec, in the change root
- The comparison and the user's decisions: `reports/comparison.md` and the ledger's User decisions
- Ledger: `reports/ledger.md` in the change root
- Review settings for this change: Crew's defaults (QA and the code analyzer; 2 fix rounds). Models: the role defaults. Add-ons on: none. (Bell Tower's own settings, written in group 3, apply to later changes.)

## Task groups

| Group | Code area | Task IDs | Role | Permitted paths in Bell Tower |
| --- | --- | --- | --- | --- |
| 1 | Safety net | 1.1 | developer | `openspec/changes/adopt-crew/before-crew/` |
| 2 | Comparison | 2.1 | code analyzer | `openspec/changes/adopt-crew/reports/comparison.md` |
| 3 | Profile and rules | 3.1-3.3 | developer | `.agents/profile.md`, `.agents/addons/`, `.claude/settings.json`, `AGENTS.md` |
| 4 | Removal and OpenSpec | 4.1-4.4 | developer | the files of design decision 5, `docs/agent-workflow.md`, `docs/development.md`, `openspec/changes/adopt-crew/before-crew/`, `openspec/config.yaml`, the OpenSpec skill folders, `.claude/commands/opsx/`, the `reports/` folders of the three open changes |

Review identity of every run, from the Bell Tower root: `pwsh -NoProfile -File ./scripts/review-identity.ps1 -Baseline <base commit> -Paths .agents .claude .codex AGENTS.md docs openspec`

## Writes that no specialist makes

- Planning files, this brief, task checkboxes and `reports/ledger.md` of this change; the Now block and User decisions of the migrated ledgers
- Git: commits, tags, branches
- Anything in `D:\Code\ZeusApps.Crew`, in the home folder, or in this machine's Claude Code or Codex settings; the plugin and Codex installation is the PM's, with the user's approval
- `CLAUDE.local.md`
- Product code, tests, scripts and `.github/`

## Decisions every specialist needs

- Never run `install.ps1`, `claude plugin` or `openspec init`. Never run `openspec update` outside group 4.
- `python3` can hang on this machine; use `pwsh` or `python`.
