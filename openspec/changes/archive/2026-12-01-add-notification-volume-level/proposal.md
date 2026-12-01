# Proposal

## Why

Bell Tower alerts play at whatever the Windows master volume and Bell Tower's Volume Mixer slider happen to be, so a loud system setting makes alerts loud and the mixer slider is lost whenever an update or `bell-tower use` runs the tray from a new versioned path. The user wants to choose one notification level and hear alerts at that level regardless of where the master volume sits, never louder than the master volume allows.

## What Changes

- Add a persisted notification volume level: **Off** (default, today's behavior) or a target from 10% to 100% in 10% steps.
- While a level is set, each alert plays at `min(target, master)` relative to the current default output device: when the master volume is at or above the target the alert is heard at the target; below it, the alert follows the master volume. A muted device stays muted.
- Bell Tower applies its own audio session volume immediately before every playback (tone and speech), so the effect survives versioned updates and Volume Mixer changes; while a level is set, Bell Tower's Volume Mixer slider is overridden at the next alert.
- Tray menu: a **Notification volume** submenu with Off and the ten presets, the current choice checked.
- CLI: `bell-tower volume <off|10..100>` sets the same shared configuration value; with no argument it prints the current setting.
- `doctor` reports the configured level and the last applied session volume or the reason it could not be applied.
- Shared tray policy, so Claude Code and Codex alerts, including mixed simultaneous sessions, behave identically. Mute, Voice, microphone-aware speech suppression, aggregation and reminders are unchanged.
- Out of scope: boosting above the master volume, changing or unmuting the device volume, normalizing loudness between different tone files, and re-applying when the master volume changes during a playing alert.

## Capabilities

### New Capabilities
- `notification-volume`: user-selected notification level applied as `min(target, master)` for alert tones and speech, its tray and CLI controls, diagnostics and provider parity.

### Modified Capabilities
<!-- None: Mute, Voice and microphone-aware speech requirements are unchanged. -->

## Impact

- `src/BellTower/Core/AppConfig.cs`: new optional level setting (absent means Off; existing configurations unaffected).
- `src/BellTower/Tray/WindowsAudioSink.cs` plus a small Core Audio interop helper (default render endpoint volume, own session `ISimpleAudioVolume`).
- `src/BellTower/Tray/TrayApplication.cs`: Notification volume submenu.
- `src/BellTower/Cli`: new `volume` command registered in `CliApplication`.
- `src/BellTower/Diagnostics/DiagnosticsReporter.cs`, capability matrix and tests.
- Docs: `README.md`, `docs/compatibility.md`.
- No provider hook, setup or settings changes; no new dependencies.
