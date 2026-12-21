# Attention reminders

Bell Tower shares reminder policy and settings across Claude Code and Codex. A reminder is eligible only for a current actionable, unacknowledged episode on an attachment whose health is `verified-live`. Permission reminders require the existing supported human-wait confirmation; timing-only and visibly unverified approval requests remain ineligible.

Defaults are enabled, first reminder after five minutes, five minutes of local keyboard/mouse inactivity, ten-minute repeat interval and three reminders per episode. The first timer begins when Bell Tower first observes the actionable episode. Every reminder then requires both its deadline and the current idle threshold. Acknowledging, resolving, ending or replacing an episode cancels later reminders. Temporary loss of attachment verification suspends reminders and candidate exposure while retaining that same episode's ordinal, deadline and opaque receipt identity. Restoring verification resumes saved history and does not create catch-up bursts. Navigating to a wait from its chip or the application window's Go to session marks that episode viewed: its reminders stop and the window lists the session under Idle, while the chip stays in the strip and the episode stays unanswered. A new episode reminds normally. Navigating from the CLI does not mark it viewed.

Open the application window's **Reminders** page to review the enable switch (applied at once) and to save the delay, idle threshold, repeat interval, per-episode cap and escalation ordinal together with the two in-place values described below. The page checks the values before writing and shows the allowed range next to a rejected value. The JSON configuration uses the same names under `reminders`; missing fields use the defaults. Durations accept one minute through 24 hours, the cap accepts one through ten, and the escalation ordinal must be within the cap. An invalid reminder section leaves the last valid configuration in use. Unknown fields are preserved at both config and reminder-setting levels.

Reminders reuse the reason-specific alert tone and serialized queue. Voice reads “Still waiting” followed by the same session subject and reason. Mute, Voice, microphone-aware speech suppression and queue aggregation continue to apply. Suppressed or muted audio is not replayed later, while escalation eligibility is independent of audio playback.

State keeps a separate bounded `reminderReceipts` map keyed by provider-qualified session and opaque attention episode. It records the first observation time, next deadline, last eligible reminder, ordinal and opaque stable receipt ID. The receipt is atomically saved before audio enters the queue. Restart moves an already elapsed deadline into the future; missed reminders are not emitted in a catch-up burst. Disabling then enabling reminders establishes new future deadlines for active episodes.

## Attention in place and the held-back announcement

When a completion's grace ends, or a question becomes actionable, Bell Tower decides whether you are already in place. You are in place when the session's verified host window (its VS Code window or its Windows Terminal window) is the foreground window and the last keyboard or mouse input is within the recent-input window (default 2 minutes, 1 to 60). The window match is enough: another tab of the same Windows Terminal window, or another editor group of the same VS Code window, counts as in place. A session without a verified host window, such as a Codex conversation on the shared backend, an unverified or stale VS Code registration or an unknown host, is never in place, and an unknown foreground window or input state also means not in place, so a failed read never hides an alert.

Only completions and questions are held back. Permission waits and errors always sound at once. An in-place completion or question still shows its chip with a pulse and its timer, but plays no tone or speech, and it is not marked viewed. If the episode is still open after the held-back delay (default 5 minutes, 1 to 1440), Bell Tower announces it then, whether or not you are idle or in place, with the normal tone, speech and mute rules and a chip pulse. When audio is muted the chip pulses and nothing plays. Clicking the chip (whatever the navigation result), dismissing it, answering the question or sending a new prompt, and the end of the episode cancel the announcement. The behavior is the same for Claude Code and Codex.

The Reminders page shows both values under the heading **Attention in place**: the recent-input window (1 to 60 minutes) and the held-back delay (1 to 1440 minutes). They are saved with the other reminder values, a value outside its range shows the allowed range and is not stored, and a saved change applies without restarting the tray. The JSON configuration uses `inPlace.recentInputMinutes` and `inPlace.heldBackDelayMinutes`.

A held-back episode has no reminder receipt until its announcement, so the reminder initial delay counts from the announcement and no reminder plays before or together with it. Later reminders keep the idle threshold, repeat interval and cap. Turning reminders off does not cancel the held-back announcement, because it is an alert and not a reminder. The tray logs one line when an episode is held back, announced or dropped, with the session key and reason.

The pending announcement is kept in memory only. After a tray restart the wait is restored silently and no held-back announcement plays for it (a known limitation); reminders pick it up under their idle rule.

## Escalation candidate record

`StateStore.Escalations(currentSessions, now)` is the candidate query. The caller supplies its current provider projection; the method also reads current persisted ownership and configuration. It returns previously earned candidates only while reminders remain enabled and the episode is currently actionable and verified-live. Reminder eligibility is earned after the configured deadline and idle threshold; a new idle-threshold interval is not required for each candidate query. Codex provisional permission waits require current runtime confirmation. Muting and audio failure do not affect candidates. Temporary loss of verification or confirmation suspends exposure but preserves the durable receipt and its stable identity; resolution, acknowledgment, ending or episode replacement removes it. Diagnostics does not have the live provider projection and reports candidates as unevaluated. The record has protocol version 1:

```json
{
  "protocolVersion": 1,
  "providerSessionKey": "claude:opaque-session-key",
  "episode": "opaque-attention-episode",
  "reason": "Question",
  "waitStartedAt": "2026-01-01T14:00:00Z",
  "reminderOrdinal": 1,
  "eligibleAt": "2026-01-01T14:05:00Z",
  "receiptId": "opaque-stable-receipt"
}
```

The record contains no prompt, command or transcript. It is made available at the configured reminder ordinal even when audio is muted or playback fails. Reminder and escalation candidate tracking perform no network requests.

## Input observation

On Windows, the probe uses `GetLastInputInfo` and the current process session's `WTSQuerySessionInformation(WTSConnectState)` result. A disconnected/inactive session, unavailable API, stale bounded observation or inconsistent tick yields unknown and suppresses automatic reminders. Playback requests a fresh single-flight observation with a fixed wait budget on the probe worker; a background sample taken before that request cannot authorize a reminder, and a timeout yields unknown. The Win32 `dwTime` is a 32-bit system-uptime millisecond tick; elapsed time uses unsigned subtraction from `GetTickCount64`, preserving short legitimate wrap intervals. Durations above half the 32-bit tick range (about 24.8 days) are rejected as ambiguous, including future ticks that would otherwise appear nearly 49.7 days old. This supports the full configured 24-hour threshold and longer ordinary inactivity. Future or stale observation timestamps and negative or out-of-range idle durations also yield unknown. These APIs report current interactive-session activity and do not observe other sessions.

## Verification boundary

Deterministic tests use injected time and idle values, synthetic Claude/Codex waits, mixed sessions, silent audio sinks and disposable state directories. They do not generate input, open a microphone, play physical sound or make network requests. Doctor reports the shared settings and current idle-observation status; candidate count is unevaluated because doctor has no current provider projection. Native user acceptance remains part of the integrated release gate.
