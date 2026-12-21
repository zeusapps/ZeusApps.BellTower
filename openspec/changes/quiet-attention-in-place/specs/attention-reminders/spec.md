## ADDED Requirements

### Requirement: Reminders after a held-back announcement
For an episode whose first sound was held back in place, the reminder initial delay SHALL count from its held-back announcement, so that no reminder plays before or together with it. Later reminders SHALL keep the idle threshold, repeat interval and cap. Turning reminders off SHALL NOT cancel the held-back announcement. The same SHALL apply to Claude Code and Codex.

#### Scenario: No reminder before the held-back announcement
- **WHEN** a held-back Claude Code completion stays open and the user is away from the computer
- **THEN** the held-back announcement plays after the held-back delay, and the first reminder comes no earlier than the reminder initial delay after it

#### Scenario: Reminders off
- **WHEN** reminders are turned off and a held-back Codex question stays unanswered for the held-back delay
- **THEN** the held-back announcement plays and no reminders follow
