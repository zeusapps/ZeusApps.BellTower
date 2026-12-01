# Tasks

## 1. Probe

- [x] 1.1 Run a throwaway probe (not committed as product code) in the tray-like process shape: play a test tone and a SAPI phrase with the process session volume at 0.5 and master 100%, then session 1.0 and master 50%, and compare loopback RMS. Record in `evidence/probe-001.md` which gain formula from design decision 2 matches and whether SAPI speech follows the process session volume (design decision 3). One run per check.
  - 2026-12-01: answered by a silent endpoint dB sweep ([probe-002](evidence/probe-002.md)) instead of loopback RMS: audio-tapered endpoint, formula `(target/master)^1.75`. Speech matched tone loudness in every case of [manual-001](evidence/manual-001.md), so SAPI follows the session; no `SpVoice.Volume`.

## 2. Policy and configuration

- [x] 2.1 Add `AppConfig.NotificationVolume` (`int?`, null = Off, 10..100 step 10; other values read as Off) and a pure `NotificationVolume.SessionLevel(target, master, muted)` using the formula chosen in 1.1. Verify with one theory covering Off, master above/at/below the target, muted and an invalid stored value, plus the existing `ConfigStore` round-trip test for an old configuration without the field.

## 3. Playback

- [x] 3.1 Add the Core Audio helper (default render endpoint master scalar/dB and mute, own default session `ISimpleAudioVolume`), reusing the existing interop declarations where they fit. In `WindowsAudioSink.Play`, before the tone, apply `SessionLevel` when a level is set; do nothing when Off; on failure write one `LocalLog` code and play anyway. If 1.1 showed SAPI uses a separate session, also set `SpVoice.Volume`. Verify by `Test sound` at 50% with master 100%, 76% and 35% on the maintainer's machine, recorded in `evidence/`.

## 4. Controls and diagnostics

- [x] 4.1 Add the tray **Notification volume** submenu (Off, 10%..100%), the current value checked on menu opening, persisting through `ConfigStore`. Verify manually alongside 3.1.
- [x] 4.2 Add `bell-tower volume [off|10..100]` (no argument prints the current value; invalid values are rejected without a change), register it in `CliApplication` and the tray-invocation command list. Verify with one CLI theory for set, print and reject.
- [x] 4.3 Add a `notificationVolume` section to `doctor` (setting, master, mute, next session level or read failure reason, scope text from the spec) and a capability matrix row stating shared Claude Code and Codex support. Verify with one diagnostics test using a fake endpoint reading and the capability matrix test.

## 5. Docs and acceptance

- [x] 5.1 Update `README.md` (tray submenu, CLI, Volume Mixer override, mid-alert limitation) and `docs/compatibility.md` (notification volume row, formula accuracy from 1.1). Verify the links and text match the spec.
- [x] 5.2 Run formatting, the Release build and the full test suite. Live acceptance on a dev build: one Claude Code alert and one Codex alert, including both sessions open at once, play at the configured level with Mute, Voice and microphone suppression unchanged; record in `evidence/`.
