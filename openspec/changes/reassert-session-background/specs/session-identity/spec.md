## MODIFIED Requirements

### Requirement: Change-driven terminal presentation
Managed terminal presentation SHALL be written when its resolved title, palette or verified destination changes, and SHALL additionally be written again, unchanged, at most once per bounded reassertion interval (default 2 minutes) for each live verified destination that last succeeded, so that a background or title reset outside Bell Tower recovers without a change to the session. Unchanged refresh ticks within that interval SHALL NOT spawn writer or Git child processes, and a reassertion SHALL NOT spawn a Git child. A reassertion SHALL use the same isolated writer and the same destination, ownership and native-presentation checks as any other write, and SHALL apply equally to Claude Code and Codex sessions, to managed and adopted sessions, and to Windows Terminal and VS Code hosts. Failed or unverified destinations SHALL use bounded backoff and diagnostics instead of reassertion, and console attachment SHALL remain isolated from the tray and hook processes. Each time the tray gives back a session's terminal presentation (restoring its title or resetting the background it wrote), including when only some of the session's recorded shells could be given back, it SHALL record a local diagnostic code, without session names, paths or other user content, so that a reset made by the tray can be distinguished from an external one. The reset a managed launch makes in its own shell when it exits is outside this requirement and is not logged.

#### Scenario: Unchanged presentation
- **WHEN** several refresh cycles within one reassertion interval see unchanged identity and a fresh shared checkout cache
- **THEN** no title writer or Git child is launched

#### Scenario: Background reset outside Bell Tower
- **WHEN** a live verified session of either provider, in Windows Terminal or VS Code, keeps an unchanged title and palette and its terminal background is reset by something other than Bell Tower
- **THEN** Bell Tower writes the same presentation again within one reassertion interval and the session's palette background is shown again
- **AND** no Git child is launched for that write

#### Scenario: Simultaneous sessions are reasserted independently
- **WHEN** Claude Code and Codex sessions run at the same time and only one of them loses its background
- **THEN** each destination is reasserted with its own session's palette, and no session's write targets another session's shell

#### Scenario: Dead destination
- **WHEN** a managed attachment cannot be verified across repeated refreshes
- **THEN** no repeated full-rate writer launches or log flood occurs, and no reassertion is attempted outside the existing backoff

#### Scenario: Native presentation switched off
- **WHEN** the native-presentation setting is off or a session no longer qualifies for presentation
- **THEN** no reassertion writes its title or colors, and the existing restoration gives the presentation back

#### Scenario: Presentation given back
- **WHEN** the tray restores a session's title or resets the background it wrote because the session ended, lost its verified destination or stopped qualifying
- **THEN** the local log records a diagnostic code for that restoration, without the session name or any path
- **AND** a restore that gives back only some of the session's shells still records the code

#### Scenario: Title changed
- **WHEN** a live verified session changes its display identity
- **THEN** one isolated bounded write updates its terminal while preserving attention and detach restoration
