# Brief: silence-alert-on-navigation

Every assignment names this file. Where an assignment differs from the brief, the assignment wins.

## Change

- Change root: D:\Code\ZeusApps.BellTower-silence\openspec\changes\silence-alert-on-navigation
- Branch: change/silence-alert-on-navigation (worktree D:\Code\ZeusApps.BellTower-silence)
- Base commit: b072bdec70452a4e6bc9b051e31643cf0c894af3

## Goal

When the user starts navigation to a session from a chip, its detail card or the application window, the alert sound and speech of that session's current episode stop at once and its queued audio is dropped. Other sessions' audio is unaffected. The chip stays visible.

## Read first

- Profile: D:\Code\ZeusApps.BellTower-silence\.agents\profile.md
- Skill: openspec-explore, then this capture
- Planning files: `proposal.md`, `design.md`, `specs/`, `tasks.md` in the change root
- Ledger: `reports/ledger.md` in the change root
- Review settings: groups none; final `qa` and `code-analyzer`; `fixRounds` 2 (default)
- Models: developer `sonnet`, qa `sonnet`, code-analyzer `sonnet` with effort `high`; overrides: ask
- Add-ons on: none

## Task groups

| Group | Code area | Task IDs | Permitted paths |
| --- | --- | --- | --- |
| 1 | Tray alert audio and navigation | 1.1-1.4 | `src/BellTower/Tray/`, `tests/BellTower.Tests/`, `README.md`, `docs/installation.md` |

Review identity of every run: `pwsh -NoProfile -File D:/Code/ZeusApps.Crew/plugin/bin/review-identity.ps1 -Baseline b072bdec70452a4e6bc9b051e31643cf0c894af3 -Paths src/BellTower/Tray tests/BellTower.Tests README.md docs/installation.md`

## Writes that no specialist makes

- Planning files, task checkboxes and `reports/ledger.md`
- Reports and screenshots that another role owns
- The main checkout `D:\Code\ZeusApps.BellTower`, the user's install and data directory

## Decisions every specialist needs

- Only the navigated session's current episode is silenced; other sessions' audio keeps playing (user decision).
- Silencing starts when navigation starts, not on its result; it is in memory only and does not touch the viewed or acknowledged state.
- Reuse the existing stale-item cancellation of the audio queue and sink; add no new cancellation path there.
