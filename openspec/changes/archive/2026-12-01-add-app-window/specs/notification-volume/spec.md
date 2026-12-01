# Spec Delta

## MODIFIED Requirements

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
