## ADDED Requirements

### Requirement: In-place settings on the Reminders page
The Reminders page SHALL hold the in-place recent-input window (1 to 60 minutes) and the held-back delay (1 to 1440 minutes) under their own heading, with a one-line explanation. A change SHALL persist, keep other configuration unchanged and apply without restarting the tray. A value outside its range SHALL show the allowed range and SHALL NOT be stored.

#### Scenario: Change the in-place settings
- **WHEN** the user sets the recent-input window to 3 minutes and the held-back delay to 10 minutes on the Reminders page
- **THEN** both values are stored, other configuration is unchanged, and the next in-place decision and held-back announcement use them without a restart

#### Scenario: In-place setting out of range
- **WHEN** the user enters a recent-input window of 0 or a held-back delay above 1440 minutes
- **THEN** the page shows the allowed range and does not store the value
