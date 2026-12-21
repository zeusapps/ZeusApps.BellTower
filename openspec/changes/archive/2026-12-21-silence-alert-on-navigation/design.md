# Design

## Context

Alert and reminder audio already stop when their item is no longer current. The audio queue passes the sink two checks, one for the whole item set and one for speech, and the Windows audio sink polls them every 20 ms during the tone and every 30 ms during speech, stopping at once when they fail. The tray's alert validity check decides whether an item is current: the session still has the same episode and still requires attention, and for a reminder also the reminder conditions. Acknowledgment makes an item stale, which is why right-click already stops audio.

Chip clicks, the detail card's Go to session and the application window's Sessions page all go through the tray's one navigation entry point, with source `Chip` or `Window`. It waits for navigation and only then marks the episode viewed on success. A viewed episode still requires attention, so its audio stays current. Command-line navigation does not use this entry point.

## Goals / Non-Goals

**Goals:**

- Stop the clicked session's audio within the sink's existing polling interval, without a new cancellation path in the queue or the sink.
- Keep the rule in one place that both providers share.

**Non-Goals:**

- No change to acknowledgment, the viewed mark, reminder scheduling or escalation records.
- No change to Mute, Voice or microphone-aware speech.
- No persistence of the silence mark.

## Decisions

### A per-session silence mark that the alert validity check reads

The tray keeps, for each session key, the episode that the user silenced. The alert validity check treats an alert or reminder item whose session key and episode match a silence mark as not current. The existing polling then stops the playing tone or speech and drops queued items when they are dequeued.

Alternatives considered:

- Reusing the viewed mark. Viewed is set only after a successful navigation, it is persisted, and it has its own meaning for the timer and reminders. Making it the trigger would delay silencing until navigation ends and would not silence a failed click. Rejected.
- A direct "stop now" call on the audio queue. This would need a new cancellation path through the queue and the sink, and it would have to work out which queued items belong to the session anyway. The validity check already does that. Rejected.

### Set the mark before navigation starts

The navigation entry point records the mark for the session's current episode before it awaits navigation, for both of its sources (`Chip` and `Window`). The result of navigation does not change the mark.

### In memory only

The mark lives only in the running tray. A tray restart already restores waits silently and loses the audio queue, so a lost mark cannot cause catch-up sound. The validity check runs on the audio thread and the mark is written on the UI thread, so the mark store must be safe for that access. A mark for an older episode does nothing because the check compares episodes, so no cleanup is needed beyond replacing a session's mark on the next silence.

### Testable rule

The silence rule (record a mark; is an item silenced) sits in a small type that can be tested without a tray, a window or real audio, and the tray's validity check uses it. Tests cover it as one theory over both providers.

## Risks / Trade-offs

- [A combined announcement for three or more sessions keeps its tone after one of them is silenced] → This is the existing rule for combined items: the tone stops only when all items are stale, the speech stops when any one is. Accepted and stated in the spec.
- [A click that fails to navigate silences the episode although the user did not reach the session] → The user's click shows attention, so the whole episode stays silent (user decision). The chip and its timer stay, and its reminders are still scheduled and pulse the chip without sound, so the wait stays visible.
