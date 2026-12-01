# notification-volume Specification

## Purpose

Let the user choose one notification level so Bell Tower alerts play at that level regardless of the Windows master volume, never louder than the master volume allows and never unmuting the device.

## Requirements

### Requirement: Notification volume setting
Bell Tower SHALL persist a shared notification volume setting with the values Off and 10% to 100% in 10% steps. Off SHALL be the default, including for existing configurations without the setting, and SHALL leave alert loudness exactly as before this feature. The setting SHALL be changeable from the application window's Sound page and from the CLI, and a change SHALL apply from the next playback without restarting the tray.

#### Scenario: Existing configuration
- **WHEN** a configuration written before this feature is loaded
- **THEN** the notification volume is Off and Bell Tower does not change any audio volume

#### Scenario: Tray presets
- **WHEN** the user opens the application window's Sound page
- **THEN** it offers Off and 10% through 100% in 10% steps with the current value selected, and choosing one persists it

#### Scenario: CLI setting
- **WHEN** the user runs `bell-tower volume 50`, `bell-tower volume off` or `bell-tower volume` with no value
- **THEN** the first two persist 50% or Off and the last prints the current value; any other value is rejected with the accepted values and nothing is changed

### Requirement: Level capped by master volume
While a level is set, every alert playback, including its tone, its speech, test sounds and reminders, SHALL be heard as loud as the current default output device would sound with its master volume slider at `min(target, master)`. When the master volume is at or above the target the alert SHALL sound at the target; when below, it SHALL follow the master volume. Bell Tower SHALL never raise, lower or unmute the device master volume. The level SHALL be evaluated against the device and master volume current at the start of each playback; a master change during a playing alert SHALL take effect from the next playback.

#### Scenario: Master above target
- **WHEN** the target is 50% and the master volume is 100% or 76%
- **THEN** the alert sounds as it would with the master volume at 50%

#### Scenario: Master below target
- **WHEN** the target is 50% and the master volume is 35%
- **THEN** the alert sounds at the master volume (35%)

#### Scenario: Device muted
- **WHEN** the default output device is muted
- **THEN** the alert is silent and the device stays muted

#### Scenario: Output device switched
- **WHEN** the default output device changes between two alerts
- **THEN** the next alert uses the new device's master volume

#### Scenario: Versioned update or mixer change
- **WHEN** a Bell Tower update, `bell-tower use` or a Volume Mixer change has reset or moved Bell Tower's per-app volume
- **THEN** the next alert still plays at the configured level

#### Scenario: Volume cannot be read or applied
- **WHEN** the master volume or Bell Tower's session volume cannot be read or set
- **THEN** the alert still plays with whatever volume is in effect, and diagnostics report that the level was not applied and why

### Requirement: Existing audio policy preserved
The notification volume SHALL change loudness only. Mute, Voice, microphone-aware speech suppression, aggregation, cancellation and reminder behavior SHALL be unchanged.

#### Scenario: Muted with a level set
- **WHEN** Mute is on and a level is set
- **THEN** no alert audio plays

#### Scenario: Microphone active with a level set
- **WHEN** microphone-aware suppression removes speech and a level is set
- **THEN** the tone plays at the configured level without speech

### Requirement: Notification volume diagnostics
`doctor` SHALL report the configured notification volume and, when a level is set, the current default output device's master volume and mute state and the session volume the next alert would use, or the reason these cannot be read. It SHALL state that Bell Tower never exceeds or changes the master volume, that a master change during a playing alert applies from the next alert, and that tone files may differ in loudness. A playback that could not apply the level SHALL be recorded in the tray's local log without blocking the alert.

#### Scenario: Doctor with a level set
- **WHEN** the user runs `bell-tower doctor` with a 50% level while the master volume is 80%
- **THEN** the output shows the 50% setting, the 80% master volume and the session volume the next alert would use

#### Scenario: Doctor with Off
- **WHEN** the user runs `bell-tower doctor` with the level Off
- **THEN** the output shows Off and that Bell Tower leaves its volume unchanged

### Requirement: Provider parity for notification volume
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent alerts arrive from Claude Code and Codex sessions, separately or simultaneously
- **THEN** both play at the same configured level with independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded
