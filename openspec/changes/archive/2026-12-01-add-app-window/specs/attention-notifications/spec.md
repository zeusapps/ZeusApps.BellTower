# Spec Delta

## MODIFIED Requirements

### Requirement: Tray controls and running overview
The tray SHALL provide a short menu with Open Bell Tower, Mute, Test sound and Exit, and, while a compatible update is available, an item naming that version that opens the application window's Updates page. Open Bell Tower and a double-click on the tray icon SHALL open the application window, whose Sessions page is the overview of all live tracked sessions with identity, provider, activity, attention, and available navigation. Voice and the other alert settings SHALL be available in the application window. Mute SHALL silence all alert audio while retaining visual alerts. Mute and Voice preferences SHALL persist and reload live, and the tray menu and the application window SHALL show the same Mute state. Disabling voice SHALL retain chimes when unmuted.

#### Scenario: Voice is disabled
- **WHEN** the live voice preference changes to false
- **THEN** subsequent notifications use chime only and visual alerts continue

#### Scenario: The overview opens
- **WHEN** the user opens the all-session overview from the tray
- **THEN** the application window shows working and waiting sessions with branch/worktree context where available

#### Scenario: Mute from the tray
- **WHEN** the user checks Mute in the tray menu
- **THEN** alert audio is silenced, visual alerts continue, and the Sound page shows Mute as on
