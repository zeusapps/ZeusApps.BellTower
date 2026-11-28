## MODIFIED Requirements

### Requirement: Explicit update controls and local status
The tray SHALL provide Check for updates and explicit Install update actions. The CLI SHALL provide `bell-tower update --check` for a fresh metadata check without package installation, `bell-tower update` for explicit installation of the newest stable release, `bell-tower update --from <package>` for explicit installation of a local package with its checksum and release descriptor, `bell-tower use <version>` to select any installed version, newer or older, and `bell-tower update --status` for the last local outcome without network access. Background discovery SHALL NOT install updates. Status SHALL distinguish staged, activated, monitoring restored and failed outcomes, state when a failure restored the previously selected version, and report the running and selected versions accurately.

#### Scenario: Check without installing
- **WHEN** the user selects Check for updates or invokes `update --check`
- **THEN** Bell Tower reports current/available versions or a check failure without downloading an application package or changing installed application files

#### Scenario: Inspect an update offline
- **WHEN** the user invokes `update --status` without network access
- **THEN** it reads the installation's recorded outcome and does not interfere with activation or misrepresent staging as completion

#### Scenario: Install a local package
- **WHEN** the user invokes `update --from` with a package whose checksum and release descriptor match it
- **THEN** the package is verified, installed next to the existing payloads, selected and activated through the same transaction as a downloaded release

#### Scenario: Switch to an older installed version
- **WHEN** the user invokes `use <version>` for an installed version older than the selected one
- **THEN** that version is selected and activated, and the newer payload stays installed

### Requirement: Verified recoverable activation
An explicitly initiated update SHALL verify the package checksum, bounded extraction, expected files, version and runtime before activation; a downloaded release SHALL also come from the official release source. Updates and switches SHALL be serialized per installation, and unsupported or unwritable layouts SHALL be rejected. `update` without `--from` SHALL NOT select a version older than or equal to the selected stable base version; `use` and `update --from` select exactly the version the user named. A validation failure SHALL leave the prior selection and installed data unchanged. When the activated tray does not establish readiness, the transaction SHALL select the previously selected version again, start a tray on it, and record the outcome. Switching versions SHALL NOT change or discard the user's configuration, manual names, pinned colors or setup ownership records.

#### Scenario: Bad download or package
- **WHEN** a checksum, archive path, manifest or packaged version check fails
- **THEN** the selected version and user data remain unchanged and the update reports an actionable failure

#### Scenario: Restart verification fails
- **WHEN** the selected new tray cannot establish readiness after activation
- **THEN** the transaction selects the prior version again, starts a tray on it, and records whether that tray became ready

#### Scenario: Concurrent or stale updater
- **WHEN** an update or switch starts while another one of the same installation is running
- **THEN** it reports busy without changing the selection

### Requirement: Session-preserving update completion
An update or switch SHALL require no closure or restart of Claude Code, Codex, VS Code, Windows Terminal or active dedicated runtime managers, and SHALL work when started from inside a running Claude Code or Codex session. It SHALL coordinate a bounded tray shutdown and restart, keep durable hook capture during the monitoring gap, and restart monitoring on the same data directory. Monitoring state MAY be reset by a switch; sessions SHALL reappear from their next hooks and their transcripts with their stored names, colors and change associations. Installation selection and successful monitoring restoration SHALL be reported separately. If no tray was running before a CLI update, successful activation SHALL NOT start one.

#### Scenario: Active sessions during installation
- **WHEN** an update is installed from inside a Claude Code session while other Claude Code and Codex sessions are running
- **THEN** all their processes remain alive, captures queued during the gap are consumed by the restarted tray, and each session appears again by its next hook with its stored name, color and change association

#### Scenario: No running tray
- **WHEN** the CLI installs an update while the tray is stopped
- **THEN** the new version is selected without starting a tray and status describes activation accurately

### Requirement: Integration and data compatibility
Activation SHALL NOT require a shared-state or protocol compatibility contract between installed versions. A tray that cannot read monitoring state written by another version SHALL start with empty monitoring state rather than refuse to activate. The user's configuration, identities and setup ownership records SHALL keep fields they do not understand, so a switch to an older version and back loses none of the user's settings. Every update and switch SHALL install the selected version's ingress at the stable ingress path, so ingress and tray always belong to the same version. Owned shell and extension integration refreshes SHALL preserve unrelated user settings, ownership, selected providers and project registrations; reload-dependent changes SHALL be reported as pending and SHALL NOT trigger editor, shell or agent restarts.

#### Scenario: Existing bridge or shell remains loaded
- **WHEN** an update includes refreshed integration files but the current shell or editor still uses older code
- **THEN** existing sessions keep working and Bell Tower reports which refresh requires a new shell or normal editor reload

#### Scenario: Switch to an older version and back
- **WHEN** the user sets a manual name and a pinned color in a newer version, switches to an older installed version, and switches back
- **THEN** the name and the color are still set, and monitoring works in each version

#### Scenario: Ingress follows the selected version
- **WHEN** a switch activates any version
- **THEN** the file at the stable ingress path is that version's ingress, and the hooks of sessions started before the switch run it from their next event

#### Scenario: Incompatible shared state
- **WHEN** the activated version cannot read the monitoring state written by the previously selected version
- **THEN** activation still succeeds, the tray starts with empty monitoring state, sessions reappear from their next hooks, and the user's configuration, identities and setup ownership are unchanged

### Requirement: Safe cleanup and legacy migration
An installed version SHALL remain available while it is selected, is the newest installed stable release, is the original or target of a running update or switch, or is leased by a running process. Older dev builds and older stable releases SHALL NOT be kept otherwise. Cleanup SHALL coordinate with launching and updates, retry busy files later, and never terminate a process to reclaim a version. Cleanup SHALL remove every other installed version automatically; there SHALL be no separate manual removal step. The first migration from an executable-only installation and any stable-launcher replacement SHALL document required maintenance separately from ordinary payload updates. Unsupported source builds SHALL receive installation guidance instead of automatic replacement.

#### Scenario: Old runtime remains active
- **WHEN** cleanup runs after a new version is selected but the old version still owns a runtime or launch lease
- **THEN** cleanup retains that version and allows the active session to finish naturally

#### Scenario: Unreferenced version
- **WHEN** cleanup runs while dev build 0.1.9042 is selected, dev build 0.1.9041 and stable releases 0.1.10 and 0.1.11 are installed, and none is leased
- **THEN** cleanup removes 0.1.9041 and 0.1.10, and keeps 0.1.9042 and 0.1.11, so `use 0.1.11` still works

#### Scenario: Legacy executable is in use
- **WHEN** initial migration would replace an executable still used by active sessions
- **THEN** migration explains the one-time maintenance requirement instead of terminating those sessions or claiming migration completed
