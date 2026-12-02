## MODIFIED Requirements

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

## ADDED Requirements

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
