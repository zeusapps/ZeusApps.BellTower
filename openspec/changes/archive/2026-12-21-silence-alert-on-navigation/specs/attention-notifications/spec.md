## ADDED Requirements

### Requirement: Navigation silences the session's alert
When the user starts navigation to a session from a chip, its detail card or the application window, Bell Tower SHALL silence that session's current episode as navigation starts, whatever its result: its playing tone or speech SHALL stop and its queued alert and reminder audio SHALL be dropped. Command-line navigation SHALL NOT silence. This SHALL apply equally to Claude Code and Codex sessions.

#### Scenario: Clicking a chip stops its announcement
- **WHEN** a Claude Code session's alert tone or speech is playing and the user clicks its chip
- **THEN** the playing audio stops at once, no speech for that episode follows, and the chip stays visible

#### Scenario: Codex session behaves the same
- **WHEN** a Codex session's alert tone or speech is playing and the user clicks its chip
- **THEN** the playing audio stops at once, no speech for that episode follows, and the chip stays visible

#### Scenario: Queued audio of the clicked session is dropped
- **WHEN** a session's alert is queued behind another session's playing alert and the user clicks the queued session's chip
- **THEN** the queued alert never plays and the other session's alert plays to its end

#### Scenario: Card and window navigation silence too
- **WHEN** the user chooses Go to session in a chip's detail card, or navigates to a waiting session from the application window's Sessions page, while that session's alert is playing
- **THEN** the playing audio stops exactly as for a chip click

#### Scenario: Silenced reminder
- **WHEN** a reminder for a session is playing and the user clicks that session's chip
- **THEN** the reminder audio stops at once

#### Scenario: Command-line navigation
- **WHEN** navigation to a session whose alert is playing is started from the command line
- **THEN** the alert audio is not silenced by that navigation

### Requirement: Silencing is limited to one episode
Silencing SHALL last for the whole episode and SHALL NOT hide the chip, acknowledge it or mark it viewed; the viewed mark, timer and reminder scheduling SHALL keep following the navigation result, but the episode's later reminders SHALL stay silent. Other sessions' audio SHALL keep playing, a combined announcement SHALL lose only its speech, and a later episode of the same session SHALL be announced normally, for both clients and mixed sessions.

#### Scenario: Navigation fails
- **WHEN** the user clicks a chip while its alert is playing and navigation then fails for a temporary reason
- **THEN** the audio has stopped, the chip keeps its timer, the episode stays unviewed, and its later reminders pulse the chip without sound

#### Scenario: Another client's alert keeps playing
- **WHEN** a Codex session's alert is playing, a Claude Code session is also waiting, and the user clicks the Claude Code chip
- **THEN** the Codex alert keeps playing, and the Claude Code episode's alert does not play

#### Scenario: Combined announcement
- **WHEN** a combined announcement for three or more waiting sessions is playing and the user clicks one of their chips
- **THEN** its speech stops while the tone may finish, and the other sessions' chips and episodes are unchanged

#### Scenario: A new episode after silencing
- **WHEN** a silenced episode resolves and the same session starts a new wait
- **THEN** the new episode is announced normally
