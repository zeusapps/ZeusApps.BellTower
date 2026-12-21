# Proposal

## Why

When the user clicks a chip to go to a waiting session, the alert for that session keeps playing: the tone runs to its end and the spoken announcement still follows. Starting navigation already shows that the user is attending to the session, so the alert sound for it has no purpose and is a nuisance. Today only a right-click or Dismiss stops it, and those also hide the chip.

## What Changes

- Navigation that the user starts from a chip click, from the chip detail card's Go to session, or from the application window's Sessions page silences the session's current attention episode at the moment it starts. Silencing does not wait for navigation to finish and does not depend on its result.
- A silenced episode's tone or speech that is playing stops, and its queued alert or reminder audio is dropped without playing.
- Silencing affects only the clicked session. Audio for other sessions keeps playing, and in a combined announcement for three or more sessions only the speech stops, while the tone may finish.
- Silencing does not hide the chip, does not acknowledge the episode and does not mark it viewed. The viewed mark, the timer and reminder eligibility keep following the existing navigation result rules.
- A later new episode for the same session is announced normally. Navigation started from the command line does not silence.
- The behavior is the same for Claude Code and Codex sessions, including when both are waiting at once.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `attention-notifications`: adds a requirement that user-started navigation silences the alert audio of that session's current episode.

## Impact

- Tray alert audio validity and the chip and window navigation entry point (`src/BellTower/Tray/TrayApplication.cs`). The audio queue and the Windows audio sink already stop playback when an item is no longer current, so they need no new cancellation mechanism.
- Tests in `tests/BellTower.Tests` for the silencing rule, over both providers.
- No configuration, protocol, setup or provider adapter changes.
