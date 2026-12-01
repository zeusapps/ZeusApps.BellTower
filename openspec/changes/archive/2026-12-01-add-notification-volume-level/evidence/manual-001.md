# Manual acceptance 001 (tasks 1.1, 3.1, 4.1, 5.2)

> Pre-fix round: build used the superseded `target / master` formula (USER-001). Not acceptance of the shipped formula; see manual-002.

- Date: 2026-12-01 09:40
- Build: 0.1.9059 dev 0b207ae dirty (2026-12-01 08:27 UTC)
- Method: maintainer listening test driven by a throwaway script; master volume set by Core Audio, `bell-tower test-sound`, comparison against a reference of master 50% / session 100%.

| Step | Level | Master | Next session | Result | Speech |
| --- | --- | --- | --- | --- | --- |
| reference | 100% | 50% | 100% | (reference) | speech matches tone: yes |
| case | 50 | 100% | 50% | same (expected same) | speech matches tone: yes |
| case | 50 | 76% | 66% | same (expected same) | speech matches tone: yes |
| case | 50 | 35% | 100% | quieter (expected quieter (follows master 35%)) | speech matches tone: yes |
| case | off | 50% | off | louder (expected same (Off resets the session to 100%)) | speech matches tone: yes |
| tray submenu | 30% shown checked: yes | picked 70%, CLI now reads 70% | | | |
| live | 50% | 100% | | Claude Code alert : same | |
| live | 50% | 100% | | Codex alert : same | |
| live | 50% | 100% | | Claude Code and Codex both open, alert from each : same | |
| live | | | | Mute/Voice/mic unchanged: skipped | |

Notes: i tested myself. I believe we get % from master level, not the normalized value
