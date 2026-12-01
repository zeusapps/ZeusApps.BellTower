# Design

## Context

- `SessionState.ViewedEpisode` already persists the episode whose timer was hidden. `StateStore.MarkViewed` sets it only when the episode is still current. `NavigationOutcome.ApplyViewed` decides when to set it: on success or a stated permanent limit, and only when `hideTimer` is true.
- `SessionState.RequiresAttention(now)` (confirmed, due, unacknowledged) drives the chip strip, alert sound, `ReminderPolicy`'s active set and `SessionPresentation.GroupOf`. It ignores `ViewedEpisode`. `PossiblyWaiting(now)` (unverified, silent) also feeds Needs you.
- Window navigation calls `TrayApplication.Navigate(key, hideTimer: false)`. Chip clicks pass `true`. `hideTimer` also chooses where the navigation notice is anchored: next to the strip for chips, next to the window otherwise.
- `ReminderPolicy` removes receipts whose episode is no longer in the active set (or the retained set), which also drops their escalation record.

## Goals / Non-Goals

**Goals:**
- One shared notion of "viewed" in Core, used by reminders, escalation and window grouping, the same for both clients.
- Window navigation marks the episode viewed under the same outcome rule as a chip click.

**Non-Goals:**
- Changing the chip strip: viewed chips stay visible, as today.
- Changing the first alert sound: it plays when the wait becomes due, before the user can view it.
- Marking waits viewed from the CLI, or from merely opening a session's details.

## Decisions

### Keep `RequiresAttention`; add `IsViewed`
Add `SessionState.IsViewed => Episode is not null && ViewedEpisode == Episode` in Core. `RequiresAttention` stays as it is, because the chip strip still needs to show viewed waits. The places that must go quiet add `&& !IsViewed`:
- `ReminderPolicy`'s active set. Excluding a viewed episode also drops its receipt and escalation record through the existing cleanup, and since viewed state persists for the episode, nothing reschedules it.
- `SessionPresentation.GroupOf`. A viewed wait (confirmed or unverified) goes to Idle, regardless of foreground activity, as the user asked.
- `SessionPresentation.WaitingSince`. It returns null for a viewed wait, so Needs you ordering and elapsed time ignore it.
- `SessionPresentation.Headline`. For a viewed wait it shows the reason (or the unverified text) without "waiting HH:mm:ss".

*Alternative:* fold viewed into `RequiresAttention`. That would hide viewed chips from the strip and break quick access.

### Navigation source instead of `hideTimer`
Replace the `bool hideTimer` parameter of `TrayApplication.Navigate` and `NavigationOutcome.ApplyViewed` with a small `NavigationSource` enum: `Chip`, `Window`, `Cli`. `Chip` and `Window` mark the episode viewed under the existing outcome rule; `Cli` never does. The notice anchor follows the source: the strip for `Chip`, the window for `Window`. A plain `true` from the window would have anchored the window's notices next to the strip.

## Risks / Trade-offs

- [A user who clicks a chip and then walks away gets no reminder for that wait] → This is the requested behavior. A new episode brings sound back, and the chip stays visible in the strip.
- [Opening a session's details without navigating does not count as viewed] → Intended: only navigation means the user looked at the terminal.

## Migration Plan

None. `ViewedEpisode` is already stored, so an episode viewed before the update becomes quiet after it.
