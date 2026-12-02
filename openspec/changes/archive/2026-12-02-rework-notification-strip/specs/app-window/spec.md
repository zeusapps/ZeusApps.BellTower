# Spec Delta

## MODIFIED Requirements

### Requirement: Single application window with page navigation
Bell Tower SHALL provide one application window with persistent navigation between the pages Sessions, Sound, Reminders, Strip, Terminals, Updates and About. The tray's Open Bell Tower action and a double-click on the tray icon SHALL show the window on the Sessions page and bring it in front of other windows. Opening it again while it is shown SHALL reuse the same window. Closing the window SHALL hide it without stopping monitoring. The window SHALL follow the Windows light or dark app setting. Its title and the About page SHALL show the running version, including the dev-build label and commit for a dev build. Every text field, button and navigation entry SHALL be reachable and operable by keyboard.

#### Scenario: Open from the tray
- **WHEN** the user chooses Open Bell Tower or double-clicks the tray icon
- **THEN** the window appears in front on the Sessions page and accepts keyboard input

#### Scenario: Close keeps monitoring
- **WHEN** the user closes the window
- **THEN** the window hides, the tray, strip, audio and session tracking keep running, and opening it again shows the same window

#### Scenario: Theme follows Windows
- **WHEN** the Windows app mode is dark or light
- **THEN** the window uses the matching theme

### Requirement: Settings pages
The window SHALL provide every Bell Tower setting previously in the tray menu on a labeled page. Sound SHALL hold Mute, Voice, notification volume (Off and 10% to 100% in 10% steps), microphone-aware voice suppression with the current microphone status, and notification tone selection (event tones, classic chime, or a chosen WAV file) with a Test sound action. Reminders SHALL hold reminders on or off and every reminder timing and count setting with their existing limits. Strip SHALL hold the strip orientation (horizontal or vertical) and explain the chip interactions: left-click navigates, right-click dismisses, hover shows details, and the bell collapses or expands the strip. Terminals SHALL hold the native title and color presentation setting with an explanation of which sessions it applies to. Updates SHALL show the running and selected versions, the automatic-check setting, Check for updates and Install update actions, and the last result. About SHALL show the version and the data folder. Each change SHALL persist to the same configuration values as before, keep other configuration unchanged and apply without restarting the tray. Each page SHALL show current values, including changes made through the CLI, whenever it is shown.

#### Scenario: Change volume
- **WHEN** the user selects 50% on the Sound page
- **THEN** the notification volume is stored as 50% and the next alert plays at that level

#### Scenario: CLI change is shown
- **WHEN** the user runs `bell-tower volume off` and then opens the Sound page
- **THEN** the page shows Off

#### Scenario: Reminder setting out of range
- **WHEN** the user enters a reminder value outside its allowed range
- **THEN** the page shows the allowed range and does not store the value

#### Scenario: Change strip orientation
- **WHEN** the user selects vertical on the Strip page
- **THEN** the orientation is stored, other configuration is unchanged, and the running strip becomes a column without a restart
