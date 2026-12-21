# Attention Notifications

## Purpose

Bring sessions needing input or review to the user's attention through a compact strip and controlled audio while keeping all running sessions available from the tray.

## Requirements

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

### Requirement: Completion and permission grace
Bell Tower SHALL delay completion attention for 20 seconds after eligibility. For both providers, approval-flow starts SHALL be tracked immediately as provisional and SHALL NOT by themselves establish human-wait attention. A current verified human-wait signal SHALL confirm permission eligibility. The shared five-second human-wait grace SHALL account for an already elapsed verified provider notification delay rather than adding another fixed delay; Claude's delayed permission_prompt can therefore be eligible on arrival while Codex's immediately observed approval status retains its confirmed grace. Missing confirmation SHALL report unverified coverage without asserting a human wait. When the current provider mode has no supported confirmation signal for a session, a request still pending after 15 seconds SHALL show a visibly unverified "possibly waiting for approval" chip that plays no sound and is not eligible for reminders or escalation; it SHALL never be presented as a confirmed human wait. Questions and terminal errors SHALL remain immediately actionable. Duplicate observations SHALL NOT extend deadlines and distinct episodes SHALL remain independent.

#### Scenario: A new prompt arrives during grace
- **WHEN** another prompt arrives before the completion grace expires
- **THEN** no completion notification is emitted for the old turn

#### Scenario: Permission is automatically approved
- **WHEN** approval-flow hooks arrive but execution resumes without verified human-wait evidence
- **THEN** neither client emits a human-permission chip, sound, reminder or escalation solely from elapsed hook time

#### Scenario: Permission is required
- **WHEN** a current Codex owning runtime immediately confirms human approval is pending
- **THEN** shared human-wait grace applies with the existing safe native transport and episode isolation

#### Scenario: Delayed human notification
- **WHEN** a current Claude human-prompt notification arrives after its provider delay already satisfies shared grace
- **THEN** it becomes eligible without another fixed debounce

#### Scenario: Native approval verification becomes unavailable
- **WHEN** the current provider mode cannot supply fresh human-wait confirmation
- **THEN** coverage is reported unverified, cached or timing-only evidence is not presented as confirmation, and a hard restriction requires version/mode proof and an honest fallback

#### Scenario: Confirmation after a dismissed unverified chip
- **WHEN** the user dismissed the unverified "possibly waiting for approval" chip and supported human-wait evidence later confirms the same request
- **THEN** the confirmed wait starts a fresh attention episode with normal announcement, and the earlier dismissal does not suppress it

#### Scenario: Claude session without permission prompt notifications
- **WHEN** a Claude approval request stays pending for 15 seconds in a session where no permission_prompt notification has been observed (for example because the provider's permission-prompt notification hooks are disabled)
- **THEN** the same silent unverified chip appears, and diagnostics name the disabled-notification setting as a known way the confirmation signal becomes unavailable

#### Scenario: Codex session without a verified owning runtime
- **WHEN** a Codex approval request stays pending for 15 seconds in a session whose owning runtime is unavailable, unverified or fails its status read
- **THEN** a visibly unverified "possibly waiting for approval" chip appears without sound, reminder or escalation eligibility, and it clears on the request's correlated resolution, stop or end

#### Scenario: A parallel permission request resolves quickly
- **WHEN** one of several approval requests resolves
- **THEN** only its supported correlated wait clears and the other request keeps its own deadline, dismissal and announcement receipts

#### Scenario: A managed Codex command is automatically reviewed or already executing
- **WHEN** the verified owning runtime reports no pending human approval while a hook request is provisional or stale
- **THEN** shared policy suppresses human-permission attention without answering the request or waiting for an unrelated result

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

### Requirement: Silent restoration
Bell Tower SHALL restore already-due attention after a tray restart without playing catch-up sound. A wait that became due while the tray was stopped SHALL also restore silently. If a restored completion or permission grace has not elapsed, Bell Tower SHALL retain its remaining grace.

#### Scenario: A wait becomes due while Bell Tower is stopped
- **WHEN** Bell Tower starts and finds that the persisted wait is already due for a live session
- **THEN** it displays the chip without chime or speech

### Requirement: Serialized chime and voice
For a newly actionable episode observed while Bell Tower is running and unmuted, Bell Tower SHALL play a bundled reason-specific tone and optionally speak the available role, at most four words of session subject, and reason. Defaults SHALL be doorbell for permission, magic ring for questions, interface sound for completion, and fail sound for errors. The app SHALL operate independently of Downloads and retain the PoC's 880 Hz, 400 ms chime as an explicit option. Users SHALL be able to select one copied custom PCM WAV for all reasons; source and normalized files SHALL each fit within 16 MB and last at most 30 seconds. Audio SHALL be serialized. More than two pending session phrases SHALL collapse to one phrase stating the count of sessions waiting and use the highest-priority reason's tone. Unavailable speech SHALL preserve tone-only operation. When microphone-aware suppression is enabled, speech SHALL additionally require a fresh inactive microphone state at playback. Active or unknown state SHALL retain tone-only behavior without altering Voice or replaying speech later. This shared audio policy SHALL apply to both providers and reminder playback.

#### Scenario: Several sessions require attention together
- **WHEN** more than two session phrases are pending
- **THEN** Bell Tower speaks a single count phrase instead of overlapping individual phrases

#### Scenario: A queued wait resolves
- **WHEN** its session no longer requires attention before its audio is played
- **THEN** that stale notification is excluded from playback and the aggregate count

#### Scenario: Microphone blocks aggregate speech
- **WHEN** several eligible alerts are aggregated while microphone usage is active
- **THEN** the highest-priority tone plays under the normal mute rules and the count phrase is withheld

#### Scenario: Best-effort microphone observation
- **WHEN** a complete fresh local observation finds no active shared-mode capture stream
- **THEN** microphone-aware policy may permit speech, while diagnostics disclose that exclusive-mode capture can be missed and RDP or observation failures yield unknown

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

### Requirement: Shared human-wait confirmation policy
Claude and Codex SHALL normalize their supported approval signals into the same provisional, confirmed, resolved and unverified states. Provider adapters SHALL retain exact attachment/turn targeting and evidence freshness. Observations and snapshots SHALL be read only in the shape the running version writes; observations from older hook images and wait snapshots written by other versions SHALL NOT be re-derived or migrated, and historical timing-only behavior SHALL NOT be kept as an exception to the shared feature.

#### Scenario: Matched approval lifecycle
- **WHEN** equivalent confirmed human waits and automatically resolved requests occur in both clients
- **THEN** the shared policy produces equivalent actionable outcomes with only evidenced source-timing differences

#### Scenario: Late confirmation
- **WHEN** a prompt notification or runtime result arrives after the supported wait or turn resolved
- **THEN** it does not recreate the old episode

#### Scenario: Restart
- **WHEN** confirmed attention is restored after a tray restart of the same version
- **THEN** each provider restores it silently without inventing a new wait

### Requirement: Question-tool approval flows remain question waits
For both providers, an approval-flow or human-prompt signal correlated to a pending question-tool wait SHALL keep that wait a question and MAY confirm it; it SHALL NOT replace it with human-permission attention or restart its timing, announcement or dismissal receipts. Correlation SHALL use supported operation IDs, tool name plus input fingerprint, or prompt/turn scope. When a question wait and an uncorrelated permission request are both pending in the same scope, an unattributed prompt notification SHALL be recorded as ambiguous and SHALL NOT be assigned to either by guess, including by elimination after the question resolves; a permission request relies on its own later human-prompt evidence. A question-tool start that the provider rejects without showing a dialog SHALL clear on the turn's stop without leaving residual attention.

#### Scenario: Claude question dialog
- **WHEN** PreToolUse(AskUserQuestion) is followed by PermissionRequest(AskUserQuestion) without a tool_use_id but with the same input, and later by a permission_prompt notification
- **THEN** exactly one question episode exists, no human-permission chip or sound is emitted, no second announcement occurs, and the correlated PostToolUse clears it

#### Scenario: Codex question dialog
- **WHEN** PreToolUse(request_user_input) arrives with no approval-flow hook
- **THEN** a question episode exists and the correlated PostToolUse clears it

#### Scenario: Question and permission pending together
- **WHEN** a question wait and an uncorrelated permission request are pending in the same scope and an unattributed permission_prompt arrives
- **THEN** the question remains a question, the permission confirmation is recorded as ambiguous, and neither wait is cleared or reassigned

#### Scenario: Question answered while an ambiguous prompt is held
- **WHEN** the question resolves first while a permission request remains pending
- **THEN** the earlier prompt is not credited to the permission request by elimination, and the request becomes confirmed only from its own later human-prompt evidence

#### Scenario: Sequential question and permission dialogs
- **WHEN** Claude presents a question dialog and then, after it resolves, a permission dialog for a tool requested in the same message
- **THEN** the question's own prompt confirms only the question, and the permission is tracked from its own approval-flow start

#### Scenario: Codex question rejected in Default mode
- **WHEN** PreToolUse(request_user_input) is followed by Stop without PostToolUse
- **THEN** the question wait clears at Stop and is not restored, reminded or escalated

#### Scenario: Mixed question and permission sessions
- **WHEN** a Claude question and a Codex permission are pending simultaneously
- **THEN** each keeps its own kind and independent episode

### Requirement: Provider parity for human-wait attention in attention-notifications
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: Provider parity for microphone-aware audio in attention-notifications
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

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
