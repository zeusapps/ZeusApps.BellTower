# Brief: quiet-attention-in-place

Every assignment names this file. Where an assignment differs from the brief, the assignment wins.

## Change

- Change root: D:\Code\ZeusApps.BellTower-quiet\openspec\changes\quiet-attention-in-place
- Branch: quiet-attention-in-place
- Worktree: D:\Code\ZeusApps.BellTower-quiet
- Overlay: none
- Base commit: 4a47f879e92e7672e7dc34df8d0fe5910e23a086

## Goal

Completions and questions that arrive while the session's terminal window is in front and the user is active show a chip and pulse without sound. If the episode is still open after the held-back delay (default 5 minutes), the announcement plays then. The behavior is the same for Claude Code and Codex.

## Read first

- Profile: D:\Code\ZeusApps.BellTower-quiet\.agents\profile.md
- Skill: openspec-explore, then this capture (D:\Code\ZeusApps.BellTower\.claude\skills\openspec-explore)
- Planning files: `proposal.md`, `design.md`, `specs/`, `tasks.md` in the change root
- Ledger: `reports/ledger.md` in the change root
- Review settings: groups none; final qa and code-analyzer; fixRounds 2 (default)
- Models: developer sonnet; qa sonnet; code-analyzer sonnet, effort high; overrides ask
- Add-ons on: none

## Task groups

| Group | Code area | Task IDs | Permitted paths |
| --- | --- | --- | --- |
| 1 | Shared policy and settings | 1.1-1.4 | src/BellTower/Core/, tests/BellTower.Tests/Core/ |
| 2 | Host window facts and tray wiring | 2.1-2.3 | src/BellTower/Hosts/, src/BellTower/Tray/ (not Tray/Shell/), tests/BellTower.Tests/Hosts/, tests/BellTower.Tests/Tray/, docs/attention-reminders.md, README.md |
| 3 | Reminders page settings | 3.1-3.2 | src/BellTower/Tray/Shell/, tests/BellTower.Tests/Tray/Shell/, docs/attention-reminders.md, README.md |

Review identity of every run: `pwsh -NoProfile -File D:/Code/ZeusApps.Crew/plugin/bin/review-identity.ps1 -Baseline 4a47f879e92e7672e7dc34df8d0fe5910e23a086 -Paths src,tests,docs,README.md`

## Writes that no specialist makes

- Planning files, task checkboxes and `reports/ledger.md`
- Reports and screenshots that another role owns
- `vscode/`, provider adapters (`src/BellTower/Providers`, `Setup/ProviderSettingsEditor`, `Integration/BellTower.psm1`), the user's install and data folder

## Decisions every specialist needs

- "In place" matches the session's owning window only (VS Code window or Windows Terminal window), not the exact terminal or tab. The user accepted this.
- Only Done and Question are held back. Permission and Error stay immediate.
- The held-back announcement ignores the idle rule and the reminders on/off switch. A pending hold is in memory only, and a tray restart drops it (known limitation).
- An unknown foreground window, owning window or input state means not in place: a failure never hides an alert.
