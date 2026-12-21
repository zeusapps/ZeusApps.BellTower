# Proposal

## Why

When the user is reading a fast answer in the session's own terminal, the completion sound at 20 seconds interrupts the reading. Questions behave the same way: understanding and answering one usually takes longer than a few seconds, and the user is already there. The alert should bring the user back to a session, not disturb a user who is already in it. Because the user works with several sessions at a time, an episode that stays open must still be announced: an unresolved wait means the user missed it.

## What Changes

- When a completion becomes due, or a question arrives, Bell Tower checks whether the user is "in place": the session's host window (its VS Code window or Windows Terminal window) is the foreground window, and the user gave keyboard or mouse input recently.
- In place, the chip appears with its pulse as today, but the first sound is held back. The chip keeps its timer and the episode is not marked viewed.
- If the episode is still open after a delay, the held-back announcement plays then, whether or not the user is idle, with a pulse of the chip. Navigation from Bell Tower, dismissal or the end of the episode cancels it.
- Reminders keep their idle rule. For a held-back episode, their initial delay counts from the held-back announcement, so the two never play together.
- Permission waits and errors keep their current immediate sound. Sessions without a verified terminal window, such as a conversation on the Codex shared backend, are never in place and keep today's behavior.
- Two new settings on the Reminders page: the recent-input window (default 2 minutes) and the held-back delay (default 5 minutes).
- The same behavior for Claude Code and Codex sessions, including both at the same time.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `attention-notifications`: a new rule for completions and questions that arrive while the user is in place; the first sound of such an episode is held back; the held-back announcement pulses the chip.
- `attention-reminders`: reminders of a held-back episode start counting from its held-back announcement.
- `app-window`: the Reminders page holds the two new settings.

## Impact

- Shared alert policy in `src/BellTower/Core` (`AlertPolicy`, configuration in `AppConfig`) and the tray's alert loop in `src/BellTower/Tray/TrayApplication.cs`.
- Foreground window facts from `src/BellTower/Hosts` (`IWindowInspector`) and the existing input-inactivity source (`IUserIdleSource`).
- Reminder scheduling in `src/BellTower/Core/ReminderPolicy.cs`.
- The Reminders page in `src/BellTower/Tray/Shell`.
- No provider adapter changes: the signals come from the terminal host, not from Claude Code or Codex. No change to the VS Code extension.
- User documentation of alerts and reminders.
