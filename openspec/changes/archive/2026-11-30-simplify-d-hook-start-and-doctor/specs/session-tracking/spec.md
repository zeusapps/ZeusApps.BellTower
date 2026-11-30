## MODIFIED Requirements

### Requirement: Hook tray start from the user's shell
When a hook starts a stopped tray, Bell Tower SHALL create it as a child of the verified desktop shell of the same sign-in session, with no inherited handles, so the tray receives the shell's jobs, token and environment and never the provider's. If no shell can be verified or the shell start fails, it SHALL start nothing, keep the capture queued, and let a later hook try again after the retry interval. There SHALL be no second start route. **Exit** SHALL record the logon session of its own token, and hooks SHALL NOT start a tray while that record matches the hook's own logon session; `bell-tower start` or a new sign-in SHALL clear it. At most one start attempt SHALL be made per retry interval, and the tray-instance mutex SHALL keep a second tray from running. Hooks SHALL NOT start a tray while an update or switch is pending. The behavior SHALL be identical for Claude Code and Codex.

#### Scenario: First hook after a restart
- **WHEN** the first Claude Code or Codex hook after sign-in runs with no tray running and no user stop recorded
- **THEN** exactly one tray starts as a child of the desktop shell, it consumes the queued captures, and doctor records that the hook started it

#### Scenario: Elevated hook
- **WHEN** a hook from an elevated terminal starts the tray
- **THEN** the tray runs with the shell's non-elevated token

#### Scenario: Shell start unavailable
- **WHEN** no desktop shell can be verified or the shell start fails
- **THEN** nothing starts, doctor states why, the capture stays queued, and a hook after the retry interval tries again

#### Scenario: Exit suppresses hook start
- **WHEN** the user chooses Exit in the tray and a Claude Code or Codex hook runs later in the same sign-in
- **THEN** no tray starts until the user runs `bell-tower start` or signs in again

#### Scenario: Exit and hook at different elevation
- **WHEN** Exit and a later Claude Code or Codex hook run at different elevation levels in the same sign-in
- **THEN** the user stop does not match, a hook may start the tray again, and this is a documented known limitation
