## ADDED Requirements

### Requirement: Attention in place
When a completion's grace ends, and when a question becomes actionable, Bell Tower SHALL decide whether the user is in place: the session's verified host window (its VS Code window or Windows Terminal window) is the foreground window, and the last keyboard or mouse input is within the recent-input window (default 2 minutes, 1 to 60). The window match SHALL suffice. A session without a verified host window, or an unknown foreground or input state, SHALL NOT be in place.

#### Scenario: Reading a Claude Code answer in place
- **WHEN** a Claude Code session's completion grace ends while its VS Code window is in front and the user moved the mouse 30 seconds ago
- **THEN** its chip appears with a pulse and its timer, no tone or speech plays, and the episode is not marked viewed

#### Scenario: Codex question in place
- **WHEN** a Codex session asks a question while its Windows Terminal window is in front and the user typed a minute ago
- **THEN** its chip appears with a pulse and its timer, no tone or speech plays, and the episode is not marked viewed

#### Scenario: User is in another window
- **WHEN** a session's completion grace ends while another application's window is in front
- **THEN** the completion is announced at once, as before

#### Scenario: User walked away from the terminal
- **WHEN** a session's completion grace ends while its terminal window is in front but the last input was 10 minutes ago
- **THEN** the completion is announced at once, as before

#### Scenario: Another tab of the same Windows Terminal window
- **WHEN** a session's completion grace ends while the user reads another tab of the Windows Terminal window that hosts it, with recent input
- **THEN** the user counts as in place and the first sound is held back

#### Scenario: Permission waits and errors are not held back
- **WHEN** a session needs permission or reports an error while its terminal window is in front with recent input
- **THEN** its alert plays at once, as before

#### Scenario: Session without a verified terminal
- **WHEN** a Codex conversation on the shared backend completes while some terminal window is in front with recent input
- **THEN** the session is not in place and its completion is announced at once

#### Scenario: Mixed sessions
- **WHEN** a Claude Code session completes while its window is in front with recent input, and a Codex session in a window behind it completes at the same time
- **THEN** only the Codex completion is announced, and both chips pulse

### Requirement: Held-back announcement
A held-back episode that is still actionable after the held-back delay (default 5 minutes, 1 to 1440) SHALL be announced, whether or not the user is idle or in place, with its normal tone, speech and mute rules and a chip pulse, also when muted. Navigation that silences it, dismissal and the end of the episode SHALL cancel it. This SHALL apply to Claude Code and Codex alike.

#### Scenario: Missed while working in another session
- **WHEN** a held-back completion is still open five minutes later while the user is typing in another session's terminal
- **THEN** its tone and speech play and its chip pulses

#### Scenario: Still in the same terminal
- **WHEN** a held-back question is still unanswered five minutes later while its terminal window is still in front
- **THEN** its tone and speech play

#### Scenario: The user answers in time
- **WHEN** the user sends a new prompt, or answers the question, before the held-back delay ends
- **THEN** no announcement plays for that episode

#### Scenario: The user clicks the chip
- **WHEN** the user clicks the chip of a held-back episode before the held-back delay ends
- **THEN** no announcement plays for that episode, whatever the navigation result

#### Scenario: Dismissed chip
- **WHEN** the user dismisses the chip of a held-back episode
- **THEN** no announcement plays for that episode

#### Scenario: Tray restart before the announcement
- **WHEN** the tray restarts while a held-back announcement is pending
- **THEN** the wait is restored silently and no held-back announcement plays for it

#### Scenario: Held-back announcement while muted
- **WHEN** audio is muted and a held-back Claude Code or Codex episode reaches its held-back delay
- **THEN** its chip pulses once and no audio plays
