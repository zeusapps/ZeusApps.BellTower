# Spec Delta

## MODIFIED Requirements

### Requirement: Attention-only nonactivating strip
Bell Tower SHALL show one chip per actionable, unacknowledged session in a topmost strip that never takes keyboard focus, including when it appears, changes, is clicked, hovered or dragged, and when its detail card or navigation notice appears. Each chip SHALL show the shared session's accent, a reason icon distinct for permission, question, finished and needs-help waits, and, at full density, the session name, the reason text and the elapsed wait time in HH:mm:ss separated by centered dots. Elapsed time SHALL measure waiting for the displayed reason, including completion grace. The strip SHALL lay out on a single line in the configured orientation and SHALL NOT wrap onto a second line. A bell handle SHALL lead the strip, show the number of chips and serve as the drag handle. The strip SHALL follow the Windows light or dark app setting while chips keep their session accent colors. Branch, worktree and navigation details SHALL be available in the chip's detail card and the application window. The same strip, icons and behavior SHALL apply to Claude Code and Codex sessions, including mixed strips.

#### Scenario: Working and waiting sessions coexist
- **WHEN** one session is working and another has an actionable wait
- **THEN** only the waiting session appears in the strip and displaying it preserves the user's current keyboard focus

#### Scenario: Reason is recognizable from the icon
- **WHEN** a Claude Code session needs permission and a Codex session has a question
- **THEN** their chips show different reason icons, and each icon matches the one used for that reason in every density

#### Scenario: Interacting with the strip keeps focus
- **WHEN** the user hovers, drags or clicks the bell or a chip while typing in a terminal
- **THEN** the terminal keeps the keyboard unless a chip click navigates to another terminal

### Requirement: Per-episode acknowledgment
Right-clicking a chip, or choosing Dismiss in its detail card, SHALL acknowledge only its current attention episode and hide that chip. A later resolved-then-new wait or a distinct new blocker at the displayed attention priority SHALL create a fresh episode. Metadata refreshes and duplicate observations of the same wait SHALL NOT resurrect an acknowledged episode.

#### Scenario: An acknowledged wait is observed again
- **WHEN** repeated events or a name refresh describe the same unresolved wait
- **THEN** its chip remains dismissed

#### Scenario: The session needs attention again
- **WHEN** the acknowledged wait resolves and a new wait subsequently starts
- **THEN** a fresh chip is eligible under the applicable timing rule

#### Scenario: Dismiss from the detail card
- **WHEN** the user chooses Dismiss in a chip's detail card
- **THEN** only that chip's current episode is acknowledged, exactly as for a right-click

### Requirement: Position persistence and display recovery
The strip SHALL support dragging by its bell handle and persist its position and its collapsed state. When the strip's size changes, it SHALL keep fixed the corner nearest to the corresponding corner of its display's working area, so it grows away from the nearest screen edges. The strip SHALL stay reachable after display bounds change, including remote-desktop resizing. A position saved before this change SHALL be read as the strip's top-left corner.

#### Scenario: A saved position is off-screen
- **WHEN** Bell Tower restores a position outside current display bounds
- **THEN** it places the strip within a visible display area without taking keyboard focus

#### Scenario: Strip near the right edge grows
- **WHEN** the strip sits against the right edge of the screen and another chip appears
- **THEN** its right edge stays in place and the strip extends to the left

#### Scenario: Restart keeps position and collapse
- **WHEN** the user collapsed the strip, moved it, and Bell Tower restarts
- **THEN** the strip reappears collapsed at the same anchored corner

### Requirement: Viewed wait timer
After successful navigation that the user starts from a chip click, from a chip's detail card or from the application window, Bell Tower SHALL mark the session's current attention episode as viewed, replace that chip's timer with a viewed mark, and keep the chip visible with its reason while the provider wait stays active. Navigation whose result is a stated permanent navigation limit for that session (no terminal destination exists for it, for example a conversation on the shared Codex backend) SHALL mark the episode viewed in the same way once the reason has been shown, for both Claude Code and Codex. Failed navigation for any other reason, including declined foreground activation, a stale or missing session and a navigator failure, SHALL leave the episode unviewed and the timer visible. The viewed state SHALL persist only for the viewed episode, survive tray restarts, and SHALL NOT apply to a newer wait when an older navigation request completes. CLI navigation SHALL NOT mark an episode viewed.

#### Scenario: A chip opens its terminal
- **WHEN** the user clicks a chip and supported navigation succeeds
- **THEN** the chip remains visible with a viewed mark instead of its timer and the underlying wait remains unresolved

#### Scenario: A chip click shows a permanent navigation limit
- **WHEN** the user clicks the chip of a session that has no terminal destination, such as a shared-backend Codex conversation, and Bell Tower shows the reason
- **THEN** the chip remains visible with a viewed mark instead of its timer and the underlying wait remains unresolved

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
- **THEN** the episode is viewed, the chip stays visible with a viewed mark instead of its timer, and the other client's sessions keep their own state

#### Scenario: Detail card navigation marks the wait viewed
- **WHEN** the user chooses Go to session in a chip's detail card and navigation succeeds
- **THEN** the episode is viewed exactly as for a chip click

#### Scenario: CLI navigation leaves the wait unviewed
- **WHEN** the user navigates to a waiting session with the CLI
- **THEN** the chip keeps its timer and the episode stays unviewed

## ADDED Requirements

### Requirement: Strip density and overflow
When the chips at full density do not fit the available length of the strip's display working area along its orientation, the strip SHALL use the densest-needed level of: full, compact (reason icon, name and timer without leading zero hours), and minimal (reason icon and shortened name). Every chip in the strip SHALL use the same density. Chips that do not fit at minimal density SHALL be replaced, from the end of the order, by a `+N` overflow element stating how many chips are hidden. Chips SHALL be ordered by longest wait first, and the density SHALL return to a less dense level as soon as the chips fit again.

#### Scenario: Many waits fit by shrinking
- **WHEN** more chips are waiting than fit at full density in a horizontal strip but all fit at compact density
- **THEN** all chips show at compact density on one line and none are hidden

#### Scenario: Too many waits for minimal density
- **WHEN** more chips are waiting than fit at minimal density
- **THEN** the strip shows as many minimal chips as fit followed by a `+N` element counting the rest

#### Scenario: Waits resolve
- **WHEN** enough chips are dismissed or resolved that the rest fit at full density
- **THEN** the strip returns to full density and the `+N` element disappears

### Requirement: Chip detail card
Hovering a chip SHALL open a detail card next to the strip that does not take keyboard focus. The card SHALL show the session's client (Claude Code or Codex), full name, reason, elapsed wait or viewed state, branch and worktree where known, reminders played for the episode, and how navigation will reach the session in plain words. An unverified chip's card SHALL state that the wait is unverified and silent. The card SHALL offer Go to session, Dismiss and Open in window; Open in window SHALL show the application window on that session's detail view. Hovering the `+N` element SHALL open a card that lists every hidden chip with the same actions. The card SHALL stay open while the pointer is over the chip or the card and close shortly after the pointer leaves both.

#### Scenario: Inspect a waiting session
- **WHEN** the user hovers a Codex chip whose session is on a known branch and worktree
- **THEN** the card shows Codex, the name, reason, wait time, branch, worktree, reminder count and navigation quality, and the terminal keeps the keyboard

#### Scenario: Reach hidden chips
- **WHEN** the user hovers the `+N` element and chooses Go to session for a listed session
- **THEN** Bell Tower navigates to that session as for a chip click

#### Scenario: Open in window
- **WHEN** the user chooses Open in window in a chip's card
- **THEN** the application window shows that session's detail view

### Requirement: Strip collapse
Clicking the bell handle SHALL collapse the strip to the bell with its count, and clicking it again SHALL expand it. While collapsed, the bell SHALL show the reason color of the most urgent waiting chip, and new waits SHALL keep the strip collapsed, update the count and pulse the bell. Hovering the collapsed bell SHALL open a card listing all waiting chips with the detail card's actions. A click that drags the strip SHALL NOT toggle collapse.

#### Scenario: Collapse and expand
- **WHEN** the user clicks the bell of an expanded strip and then clicks it again
- **THEN** the strip collapses to the bell with its count, then expands to the same chips

#### Scenario: New wait while collapsed
- **WHEN** a new Claude Code wait is announced while the strip is collapsed
- **THEN** the strip stays collapsed, the count increases and the bell pulses

### Requirement: Strip orientation
The strip SHALL support horizontal and vertical orientation, with horizontal as the default. Density, overflow, collapse, the detail card and corner anchoring SHALL apply in both orientations, measured along the configured axis. Changing the orientation SHALL apply immediately without restarting the tray.

#### Scenario: Switch to vertical
- **WHEN** the user selects vertical orientation while chips are shown
- **THEN** the strip immediately stacks the bell and chips in a single column and keeps its anchored corner

### Requirement: Strip motion
The strip SHALL animate state changes only: chips entering, leaving, changing size or density, and reordering; the strip resizing; and collapse and expand. A one-shot pulse SHALL mark a chip, or the collapsed bell, when a new attention episode appears and when a reminder for that episode is issued, whether or not audio is muted; a wait restored silently after a tray restart SHALL appear without a pulse. A chip at rest SHALL NOT animate. An unverified chip SHALL never pulse. When Windows animation effects are turned off, or Bell Tower runs in a remote desktop session, the strip SHALL apply the same changes without animation and without pulses other than a static highlight. Animation SHALL NOT delay a chip's click, dismissal or navigation.

#### Scenario: Which chip rang
- **WHEN** a Codex permission wait appears, or a reminder for it is issued, while a Claude Code question chip is also shown
- **THEN** only the Codex chip pulses

#### Scenario: Waiting chip stays still
- **WHEN** a chip has been waiting for several minutes with no reminder
- **THEN** it shows no ongoing animation and only its timer changes

#### Scenario: Animations disabled
- **WHEN** Windows animation effects are off and a chip is dismissed
- **THEN** the chip is removed and the strip resizes immediately without animation
