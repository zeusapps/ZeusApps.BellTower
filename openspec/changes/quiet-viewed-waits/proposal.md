# Proposal

## Why

Clicking a session's chip hides its timer, but Bell Tower still treats the wait as unattended. Reminder sounds keep repeating while the user is away from the keyboard, and the application window keeps the session under Needs you. Users often leave such sessions in the strip on purpose for quick access, so a wait they have already looked at should go quiet. Found during live acceptance of `add-app-window` on 2026-12-01.

## What Changes

- A wait counts as **seen** after the user navigates to it themselves: a chip click, or Go to session from the application window. Both use the existing rule that a success or a stated permanent navigation limit marks the episode viewed. CLI navigation still does not mark a wait seen.
- A seen episode gets no further attention reminders and no escalation record.
- The application window shows a session with a seen wait under **Idle**, with its reason still visible and no elapsed time. It is no longer listed under Needs you.
- The chip stays in the strip without its timer, so the session remains reachable with one click. Right-click dismiss still removes it.
- A new attention episode starts fresh: timer, alert sound, reminders and Needs you all return.
- Claude Code and Codex behave identically. Mixed simultaneous sessions keep independent seen state.

## Capabilities

### New Capabilities
- None.

### Modified Capabilities
- `attention-notifications`: "Viewed wait timer" now also covers navigation started from the application window, and states that the chip stays visible.
- `attention-reminders`: "Idle-gated reminder eligibility" and "Escalation eligibility interface" exclude seen episodes.
- `app-window`: "Sessions page groups live sessions by what they need" places seen waits under Idle. "Go to session from the window" marks the wait seen instead of leaving chip timers untouched.

## Impact

- Code: `ReminderPolicy` eligibility (active set), `SessionPresentation.GroupOf`/`WaitingSince`/`Headline`, the window's Go to session wiring in `TrayApplication` (`hideTimer: true` semantics for window navigation), and possibly the name `hideTimer` itself.
- Tests: reminder eligibility for a viewed episode, grouping and headline of a viewed wait, and window navigation marking the episode viewed, as Claude Code/Codex theories.
- Docs: `docs/attention-reminders.md` and the README attention section.
- No change to configuration, stored state shape (`ViewedEpisode` already persists), CLI or hooks.
