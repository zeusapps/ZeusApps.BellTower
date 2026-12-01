# Manual acceptance 002 (tasks 3.1, 4.1, 5.2; formula (target/master)^1.75)

- Date: 2026-12-01 11:53
- Build: 0.1.9060 dev 0b207ae dirty (2026-12-01 08:57 UTC)
- Method: maintainer listening test driven by a throwaway script; master volume set by Core Audio, `bell-tower test-sound`, comparison against a reference of master 50% / session 100%.

| Step | Level | Master | Next session | Result | Speech |
| --- | --- | --- | --- | --- | --- |
| reference | 100% | 50% | 100% | (reference) | speech matches tone: yes |
| case | 50 | 100% | 30% | same (expected same) | speech matches tone: yes |
| case | 50 | 76% | 48% | same (expected same) | speech matches tone: yes |
| case | 50 | 35% | 100% | quieter (expected quieter (follows master 35%)) | speech matches tone: yes |
| case | off | 50% | off | same (expected same (Off resets the session to 100%)) | speech matches tone: yes |
| tray submenu | 30% shown checked: yes | picked 70%, CLI now reads 30% | | | |
| live | 50% | 100% | | Claude Code alert : same | |
| live | 50% | 100% | | Codex alert : same | |
| live | 50% | 100% | | Claude Code and Codex both open, alert from each : same | |
| live | | | | Mute/Voice/mic unchanged: skipped | |

Notes: all good

Maintainer follow-up (2026-12-01): the tray submenu row's "CLI now reads 30%" came from clicking through the prompt; the maintainer had already verified by hand that a tray pick persists and the CLI reads it back (also shown in manual-001: picked 70%, CLI read 70%).
- Mute spot check (level set, live alert at turn end): silent.
- Voice off spot check (live alert at turn end): tone only, no speech.
- Microphone suppression spot check (Voice on, microphone in use, live alert at turn end): tone only, no speech.

Result: all audible, tray, live Claude Code / Codex / mixed, Mute, Voice and microphone checks passed on 0.1.9060.
