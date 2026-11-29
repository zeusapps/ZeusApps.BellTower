## ADDED Requirements

### Requirement: Bounded monitoring state retention
Monitoring state SHALL stay bounded for both providers by retaining a limited number of ended sessions for a limited age, removing the oldest first. For an ended session that has stayed quiet for the settle interval, Bell Tower SHALL keep only what it needs to display it, to keep it ended, and to order observations delivered after its end; it SHALL NOT keep its replay history. Retention SHALL NOT remove a live session, reopen an ended session from a delayed earlier event, or prevent a resumed session from being tracked. A monitoring state file that cannot be read SHALL be replaced by empty state; Bell Tower SHALL NOT keep or restore backup copies of it. A refresh failure SHALL be logged when its reason changes, with a reason of bounded length, and not once per tick. Doctor SHALL report state size, live and ended session counts, and whether refresh is currently failing and since when.

#### Scenario: Ended session is compacted after it settles
- **WHEN** a Claude Code or Codex session ends and no further event for it arrives during the settle interval
- **THEN** its retained record no longer carries replay history, it remains ended, and its displayed identity is unchanged

#### Scenario: Delayed earlier event after compaction
- **WHEN** an event causally earlier than a compacted session's end arrives, for either provider
- **THEN** the session remains ended and no attention is raised

#### Scenario: Resumed session after compaction
- **WHEN** a compacted ended session is resumed by its provider with a later registration
- **THEN** it becomes live and its later events are tracked and ordered as for any live session

#### Scenario: Many ended sessions
- **WHEN** more ended sessions accumulate than the retained count, from either or both providers
- **THEN** the oldest ended sessions are removed and live sessions are unaffected

#### Scenario: Unreadable state file
- **WHEN** the tray starts and `state.json` is corrupt or was written in a shape this version does not read
- **THEN** the tray starts with empty monitoring state, consumes queued captures for both providers, and sessions reappear by their next hooks with their stored names, colors and change associations

#### Scenario: Repeated refresh failure
- **WHEN** the same refresh failure repeats on every tick
- **THEN** it is logged once until its reason changes or refresh succeeds, and doctor reports it as failing since its first occurrence

## REMOVED Requirements

### Requirement: Bounded monitoring state
**Reason**: The 16 MB snapshot budget with re-encoding passes, the refused save and state recovered from earlier versions protect against conditions the single user does not hit; the count and age cap and settled-session compaction already bound the state, and unreadable state may reset (decision of 2026-11-28).
**Migration**: Replaced by "Bounded monitoring state retention". No user action.
