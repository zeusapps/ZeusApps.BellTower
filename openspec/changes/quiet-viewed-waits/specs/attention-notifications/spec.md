# Spec Delta

## MODIFIED Requirements

### Requirement: Viewed wait timer
After successful navigation that the user starts from a chip click or from the application window, Bell Tower SHALL mark the session's current attention episode as viewed, hide that chip's timer and trailing separator, and keep the chip visible with its name and reason while the provider wait stays active. Navigation whose result is a stated permanent navigation limit for that session (no terminal destination exists for it, for example a conversation on the shared Codex backend) SHALL mark the episode viewed in the same way once the reason has been shown, for both Claude Code and Codex. Failed navigation for any other reason, including declined foreground activation, a stale or missing session and a navigator failure, SHALL leave the episode unviewed and the timer visible. The viewed state SHALL persist only for the viewed episode, survive tray restarts, and SHALL NOT apply to a newer wait when an older navigation request completes. CLI navigation SHALL NOT mark an episode viewed.

#### Scenario: A chip opens its terminal
- **WHEN** the user clicks a chip and supported navigation succeeds
- **THEN** the chip remains visible without its timer and the underlying wait remains unresolved

#### Scenario: A chip click shows a permanent navigation limit
- **WHEN** the user clicks the chip of a session that has no terminal destination, such as a shared-backend Codex conversation, and Bell Tower shows the reason
- **THEN** the chip remains visible without its timer and the underlying wait remains unresolved

#### Scenario: A chip click fails for a temporary reason
- **WHEN** the user clicks a chip and navigation fails because Windows declines foreground activation, the session is stale, or the navigator fails
- **THEN** the chip's timer stays visible

#### Scenario: A new wait replaces the viewed episode
- **WHEN** the session starts a new attention episode
- **THEN** the chip displays its timer again

#### Scenario: An older navigation request finishes late
- **WHEN** a navigation request for a previous episode succeeds after a new episode has begun
- **THEN** the newer episode's timer remains visible

#### Scenario: Window navigation marks the wait viewed
- **WHEN** the user chooses Go to session in the application window for a waiting Claude Code or Codex session and navigation succeeds
- **THEN** the episode is viewed, the chip stays visible without its timer, and the other client's sessions keep their own state

#### Scenario: CLI navigation leaves the wait unviewed
- **WHEN** the user navigates to a waiting session with the CLI
- **THEN** the chip keeps its timer and the episode stays unviewed
