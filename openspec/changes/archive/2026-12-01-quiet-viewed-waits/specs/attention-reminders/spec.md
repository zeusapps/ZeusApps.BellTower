# Spec Delta

## MODIFIED Requirements

### Requirement: Idle-gated reminder eligibility
Bell Tower SHALL provide configurable reminders for unresolved actionable attention that is neither acknowledged nor viewed, using current interactive-session input inactivity. An episode becomes viewed through user-started navigation as defined by the viewed wait timer. Defaults SHALL be enabled with a five-minute initial delay, five-minute idle threshold, ten-minute repeat interval and three reminders per episode. Configuration SHALL reject invalid or unbounded values.

#### Scenario: User away
- **WHEN** a verified live session remains actionable beyond the initial delay and no local input occurs for the idle threshold
- **THEN** one reminder becomes eligible without creating a new provider wait

#### Scenario: Recent input
- **WHEN** the user provides keyboard or mouse input before a reminder deadline
- **THEN** the reminder is withheld until the idle threshold is reached again

#### Scenario: Dismissed episode
- **WHEN** the user acknowledges a chip
- **THEN** no further reminders are scheduled for that episode

#### Scenario: Viewed episode
- **WHEN** the user has navigated to a waiting Claude Code or Codex session from its chip or the application window, and the user is later idle past the reminder deadline
- **THEN** no further reminders are scheduled or played for that episode, while its chip stays visible

#### Scenario: New episode after a viewed one
- **WHEN** a session whose previous episode was viewed starts a new attention episode
- **THEN** reminders for the new episode follow the normal delay, idle threshold and cap

### Requirement: Escalation eligibility interface
The reminder policy SHALL expose a stable per-episode escalation eligibility record after the first eligible reminder by default, independently of audio playback success. It SHALL contain only derived session identity, episode, reason, wait start and reminder ordinal and SHALL be invalidated on resolution, acknowledgment, viewing or loss of live ownership.

#### Scenario: Escalation eligible while audio muted
- **WHEN** an unresolved idle-gated episode reaches its configured escalation threshold while local audio is muted
- **THEN** one eligible escalation record is available without bypassing local mute for sound

#### Scenario: New episode
- **WHEN** the wait resolves and later needs attention again
- **THEN** the new episode has a distinct escalation identity

#### Scenario: Viewed episode
- **WHEN** the user views an episode that has an escalation record
- **THEN** the record is invalidated and no new record is created for that episode
