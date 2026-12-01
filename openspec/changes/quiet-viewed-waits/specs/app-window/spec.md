# Spec Delta

## MODIFIED Requirements

### Requirement: Sessions page groups live sessions by what they need
The Sessions page SHALL list every live tracked session as a card in one of three groups, in this order: Needs you, Working and Idle. Needs you SHALL contain sessions with confirmed attention and sessions with an unverified possible wait whose current episode is not viewed, ordered by longest wait first. Working SHALL contain sessions doing foreground or background work. Idle SHALL contain idle sessions, sessions whose terminal connection is unavailable, and sessions whose current wait is viewed. A card for a viewed wait SHALL still state its reason without an elapsed time. Each group SHALL show its count and be hidden when empty. When no session is live, the page SHALL say so. The page SHALL list the same sessions as the chip strip and tracking, for Claude Code and Codex alike.

#### Scenario: Waiting session is listed first
- **WHEN** one Claude Code session waits for permission, one Codex session is working and another session is idle
- **THEN** the waiting session appears under Needs you, the Codex session under Working and the idle session under Idle

#### Scenario: Unverified wait
- **WHEN** a session has a possible wait that no supported signal confirms
- **THEN** its card appears under Needs you and states that the wait is unverified and silent

#### Scenario: No sessions
- **WHEN** no session is live
- **THEN** the page shows an empty-state message instead of empty groups

#### Scenario: Viewed wait moves to Idle
- **WHEN** the user navigates to a waiting Claude Code or Codex session from its chip or the window
- **THEN** its card moves to Idle, still states the reason without an elapsed time, and returns to Needs you when a new episode starts

### Requirement: Go to session from the window
The Go to session action on a card or in the session detail view, a double-click on a card, and Enter on a focused card SHALL request the same navigation as a chip click, for both Claude Code and Codex. Its outcome SHALL mark the episode viewed under the same rule as a chip click. The outcome of a failed or limited navigation SHALL be shown on the Sessions page or detail view.

#### Scenario: Keyboard navigation
- **WHEN** the user moves focus to a card and presses Enter
- **THEN** Bell Tower navigates to that session's terminal as the navigation policy allows

#### Scenario: Navigation is not possible
- **WHEN** the user chooses Go to session for a shared-backend Codex conversation without a terminal destination
- **THEN** the page states why navigation is not possible, and the episode is viewed as for a chip click that shows a permanent navigation limit
