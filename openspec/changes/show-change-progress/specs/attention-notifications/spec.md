## MODIFIED Requirements

### Requirement: Chip detail card
Hovering a chip SHALL open a detail card next to the strip that does not take keyboard focus. The card SHALL show the session's client (Claude Code or Codex), full name, reason, elapsed wait or viewed state, branch and worktree where known, the associated change's progress where the session has progress, reminders played for the episode, and how navigation will reach the session in plain words. Change progress SHALL show "N of M tasks" with a progress bar and the current section while tasks are open, "Planning", "All tasks checked" or "Archived" in those states, and nothing when the session has no progress. An unverified chip's card SHALL state that the wait is unverified and silent. The card SHALL offer Go to session, Dismiss and Open in window; Open in window SHALL show the application window on that session's detail view. Hovering the `+N` element SHALL open a card that lists every hidden chip with the same actions, and each listed session with open tasks SHALL show a short "N/M" count. The card SHALL stay open while the pointer is over the chip or the card and close shortly after the pointer leaves both.

#### Scenario: Inspect a waiting session
- **WHEN** the user hovers a Codex chip whose session is on a known branch and worktree
- **THEN** the card shows Codex, the name, reason, wait time, branch, worktree, reminder count and navigation quality, and the terminal keeps the keyboard

#### Scenario: Card shows change progress
- **WHEN** the user hovers a Claude Code or Codex chip whose session's change has 13 of 20 tasks checked and the next open task is in section "4. Tray integration"
- **THEN** the card shows "13 of 20 tasks", a progress bar at 65% and "4. Tray integration"

#### Scenario: Card without a change
- **WHEN** the user hovers a chip whose session has no progress
- **THEN** the card shows no progress row and no empty space for it

#### Scenario: Reach hidden chips
- **WHEN** the user hovers the `+N` element and chooses Go to session for a listed session
- **THEN** Bell Tower navigates to that session as for a chip click

#### Scenario: Hidden chip progress
- **WHEN** the `+N` card lists a Claude Code session with 13 of 20 tasks checked and a Codex session with no change
- **THEN** the Claude Code entry shows "13/20" and the Codex entry shows no count

#### Scenario: Open in window
- **WHEN** the user chooses Open in window in a chip's card
- **THEN** the application window shows that session's detail view
