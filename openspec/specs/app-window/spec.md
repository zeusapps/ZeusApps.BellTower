# app-window Specification

## Purpose
Give the user one readable Bell Tower window that shows which sessions need them, lets them jump to any session, and holds every Bell Tower setting in labeled pages instead of tray submenus, for Claude Code and Codex alike.

## Requirements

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

### Requirement: Session cards show complete readable content
Each session card SHALL show the session's accent color, its full name, its client (Claude Code or Codex), its attention reason with elapsed wait time or its activity, its branch and worktree where known, its associated change's progress where the session has progress, its working folder and how navigation will reach it. Change progress SHALL use the same wording and states as the chip detail card. All values SHALL use plain-language wording instead of internal state names. Content SHALL wrap within the window width and SHALL NOT be cut off at any supported window size. Each card SHALL offer a Go to session action and an action that opens the session detail view.

#### Scenario: Long values stay readable
- **WHEN** a session has a long name, branch and folder path and the window is at its minimum width
- **THEN** each value is fully readable on the card, wrapping where needed

#### Scenario: Navigation quality in plain words
- **WHEN** a session's navigation reaches only its window and not its tab
- **THEN** the card says that Go to session opens the window only, instead of showing an internal precision value

#### Scenario: Card shows change progress
- **WHEN** a working Claude Code session and a waiting Codex session each have an associated change with open tasks
- **THEN** each card shows its own "N of M tasks", progress bar and current section

### Requirement: Go to session from the window
The Go to session action on a card or in the session detail view, a double-click on a card, and Enter on a focused card SHALL request the same navigation as a chip click, for both Claude Code and Codex. Its outcome SHALL mark the episode viewed under the same rule as a chip click. The outcome of a failed or limited navigation SHALL be shown on the Sessions page or detail view.

#### Scenario: Keyboard navigation
- **WHEN** the user moves focus to a card and presses Enter
- **THEN** Bell Tower navigates to that session's terminal as the navigation policy allows

#### Scenario: Navigation is not possible
- **WHEN** the user chooses Go to session for a shared-backend Codex conversation without a terminal destination
- **THEN** the page states why navigation is not possible, and the episode is viewed as for a chip click that shows a permanent navigation limit

### Requirement: Session detail view
Opening a session's details SHALL replace the session list with a detail view that has a back action to the list. The detail view SHALL show labeled sections: Identity (manual name, pinned change and the associated change's progress where the session has progress), Appearance (current color, a choice of palette colors, random color and reset of pins), Checkout (the resolved checkout, its source, and actions to set a path or use the detected one), Native title (synchronization status and its controls) and Connection (terminal destination, navigation quality and attachment health). Identity, Appearance and Checkout edits SHALL be applied together by one Save action, and a Revert action SHALL discard unsaved edits. Escape or the back action with unsaved edits SHALL ask whether to discard them. Saved values SHALL use the same identity storage and validation as before, and a validation failure SHALL be shown next to the affected field without losing other edits.

#### Scenario: Edit and save
- **WHEN** the user changes the name, pinned change, color and checkout of a session and chooses Save
- **THEN** all four values are stored, the card, chip and terminal presentation use them, and the detail view shows them as saved

#### Scenario: Invalid checkout
- **WHEN** the user saves a checkout path that does not exist
- **THEN** the Checkout section shows the error and the other unsaved edits are kept

#### Scenario: Leave with unsaved edits
- **WHEN** the user has unsaved edits and chooses back
- **THEN** the window asks to discard or keep editing, and nothing is saved without Save

#### Scenario: Progress in the detail view
- **WHEN** the detail view shows a session whose change has every task checked
- **THEN** the Identity section shows "All tasks checked", and a refresh keeps unsaved edits

### Requirement: Session detail parity between clients
The session detail view SHALL show the same sections and the same identity, appearance and checkout controls for Claude Code and Codex sessions. Where a capability is not available for a session's client or mode, the view SHALL keep the section and state the reason in plain words instead of showing disabled controls without explanation. Native-title controls SHALL be offered only where native-name synchronization is supported, and the stated reason SHALL distinguish unfinished support from a session-specific limitation.

#### Scenario: Native title on Codex
- **WHEN** the detail view shows a Codex session with native-name synchronization available
- **THEN** the Native title section shows the current status with actions to use the name in the native chat, pause native names and use the Bell Tower name

#### Scenario: Native title on Claude Code
- **WHEN** the detail view shows a Claude Code session
- **THEN** the Native title section states that writing Claude Code native titles is not supported yet, and the Identity, Appearance, Checkout and Connection sections work the same as for Codex

### Requirement: Live refresh keeps the user's place
The window SHALL refresh session content while shown, at least every 2 seconds. A refresh SHALL keep the scroll position, keyboard focus, the open detail view and any unsaved edits. A session that ends while its detail view is open SHALL show that it ended, keep unsaved edits visible and disable Save and Go to session. A session that changes group SHALL move to its new group without other cards losing focus.

#### Scenario: Editing during refresh
- **WHEN** the user is typing a new name in the detail view and the session's activity changes
- **THEN** the Connection section updates and the typed name stays unchanged and unsaved

#### Scenario: Session ends while viewed
- **WHEN** the session shown in the detail view ends
- **THEN** the view states that the session ended and Save and Go to session are disabled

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

### Requirement: Page-local status messages
Result and error messages SHALL appear on the page that produced them: tone selection on Sound, update checks and installs on Updates, identity saves and navigation outcomes on Sessions or the session detail view. A message for one page SHALL NOT replace a message on another page. A background update failure or a tone selection failure SHALL bring the window forward on the page that shows it, as the shared status did before.

#### Scenario: Update failure
- **WHEN** an update started from the Updates page fails
- **THEN** the Updates page shows the failure and the Sessions page messages are unchanged

### Requirement: Navigation pane presentation
The window's page list SHALL sit on the window backdrop, and page content SHALL sit on a separate raised surface with a visible edge toward the page list, so the selected entry is visually tied to the window. The selected page entry SHALL be marked by a subtle fill and an accent indicator at its leading edge, not by a full accent fill. Each page entry SHALL show an icon and the page title in a row between 36 and 40 device-independent pixels high. Hover, selection, keyboard focus and the light and dark themes SHALL each remain distinguishable.

#### Scenario: Selected page is anchored
- **WHEN** the window shows the Sessions page
- **THEN** the Sessions entry has a subtle fill and an accent indicator at its leading edge, and the page content is on a raised surface separate from the page list

#### Scenario: Keyboard focus is visible
- **WHEN** the user moves keyboard focus through the page list in the light or dark theme
- **THEN** the focused entry is visibly marked and distinct from the selected and hovered entries

#### Scenario: Pages keep their order and titles
- **WHEN** the window opens
- **THEN** the page list shows Sessions, Sound, Reminders, Strip, Terminals, Updates and About in that order, each with an icon

### Requirement: In-place settings on the Reminders page
The Reminders page SHALL hold the in-place recent-input window (1 to 60 minutes) and the held-back delay (1 to 1440 minutes) under their own heading, with a one-line explanation. A change SHALL persist, keep other configuration unchanged and apply without restarting the tray. A value outside its range SHALL show the allowed range and SHALL NOT be stored.

#### Scenario: Change the in-place settings
- **WHEN** the user sets the recent-input window to 3 minutes and the held-back delay to 10 minutes on the Reminders page
- **THEN** both values are stored, other configuration is unchanged, and the next in-place decision and held-back announcement use them without a restart

#### Scenario: In-place setting out of range
- **WHEN** the user enters a recent-input window of 0 or a held-back delay above 1440 minutes
- **THEN** the page shows the allowed range and does not store the value
