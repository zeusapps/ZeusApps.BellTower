# Live acceptance: add-app-window (partial)

- Date: 2026-12-01
- Build: dev 0.1.9062 (commit 0e5fa81 plus the uncommitted change tree), installed with the user's authorization through `scripts/install-dev.ps1 -Action Switch`. Result: `monitoring-restored`; agent sessions preserved. Return target: stable 0.1.11.
- Performed by: the maintainer, in their own desktop session

## Results reported by the maintainer

| Check | Result |
| --- | --- |
| Overall look and usability of the new window | Much better than the former Sessions grid |
| Go to session (session selection) from the window | Works |
| Grouping into Needs you and Idle | Works |
| Typing / Tab / Enter / Escape, theme switch, second-monitor DPI, minimum-width wrapping, native-title section per client, tray Mute vs Sound page, draft kept during refresh, CLI volume shown on Sound page | Not tested yet |

## Observation that leads to a follow-up change

Reminder sounds keep playing for a session after its chip was clicked and its timer hidden, and the window keeps that session under Needs you. The maintainer wants a viewed wait to count as handled: no further reminder sounds for that episode, and the session shown under Idle (or Working) while its chip stays in the strip. Navigation started from the window should count as viewed too. This is the same for Claude Code and Codex. The current behavior matches the existing specs: reminders use `RequiresAttention`, which ignores `ViewedEpisode`, and the window copies the chip rule. The maintainer decided on 2026-12-01 to handle this as a follow-up change, not in add-app-window.
