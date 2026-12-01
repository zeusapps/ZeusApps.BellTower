# application-distribution Specification

## Purpose

Distribute verified Windows releases through GitHub and let users activate compatible updates while running agent sessions continue uninterrupted.

## Requirements

### Requirement: Source and versioned release publication
The project SHALL support deliberate source publication to its verified GitHub repository and version-tagged Windows x64 releases. Each release SHALL provide a self-contained application package, its required launcher and integrations, installation/upgrade instructions, version and compatibility metadata, and a SHA-256 checksum. Application operation SHALL NOT create repositories, push source, or publish releases. Published tags SHALL NOT be moved or reused.

#### Scenario: Initial publication
- **WHEN** the maintainer publishes the prepared project to the verified repository
- **THEN** source is pushed without rewriting history or including local runtime data, private settings, generated artifacts, or unintended files from outgoing history

#### Scenario: Windows release download
- **WHEN** a user obtains a supported versioned release
- **THEN** the ZIP and checksum are available together and the package runs without a separately installed .NET runtime

### Requirement: Validation gates for releases
Pushes to the primary branch and pull requests SHALL run Windows validation covering locked dependency restore, Release build, .NET tests, JavaScript bridge tests, formatting verification, packaging, and packaged updater acceptance. A version-tag release SHALL validate the exact tagged commit and publish only after successful validation and agreement between tag, application, extension, and package versions. Failed checks SHALL prevent publication and retain available diagnostic results.

#### Scenario: Valid release tag
- **WHEN** a valid version tag matches all packaged versions and its commit passes required validation
- **THEN** the release workflow publishes that version's ZIP and checksum

#### Scenario: Failing check or mismatched version
- **WHEN** validation fails or any release version differs from its tag
- **THEN** no release is published and the workflow reports the failed gate

### Requirement: Stable entry point and retained running versions
A supported installation SHALL expose a stable command path that selects a complete verified application version for each new invocation. Activating a compatible update SHALL NOT overwrite files used by existing processes. Existing session runtime managers and long-running launch commands SHALL continue using their original version until natural exit, while subsequent ordinary invocations use the selected version. Dispatch SHALL preserve arguments, working directory, applicable environment, standard streams, and exit status.

#### Scenario: New version with an old runtime still running
- **WHEN** a compatible version is activated while an existing dedicated Codex runtime manager remains alive
- **THEN** that manager and its agent session continue unchanged and new ordinary invocations use the activated version

#### Scenario: Invocation during activation
- **WHEN** a command starts while the selected version changes
- **THEN** it runs one complete verified version and never observes a partially installed or missing payload

### Requirement: Nonblocking stable release discovery
Bell Tower SHALL automatically check the fixed official GitHub release source for strictly newer supported stable versions, independently of session monitoring. Checks sharing a selected data directory SHALL coordinate to attempt at most one automatic request per 24 hours, honor server retry guidance, use bounded requests and cached results, and support disabling automatic checks. The application window's Updates page SHALL provide a "Check for updates automatically" control that turns the `updates.enabled` setting on and off and keeps other configuration unchanged. Drafts, prereleases, malformed versions, incomplete packages, and incompatible releases SHALL NOT be offered for installation. Requests SHALL NOT transmit session content, project paths, runtime credentials, or private configuration.

#### Scenario: Supported newer version
- **WHEN** a valid newer compatible stable release with all required assets is discovered
- **THEN** the tray menu and the Updates page present its version and update availability without interrupting monitoring

#### Scenario: Offline or unsuitable release
- **WHEN** GitHub is unavailable or its release is older, equal, invalid, incomplete, or incompatible
- **THEN** monitoring remains responsive and Bell Tower does not offer an unverified installation or report a failed check as successful

#### Scenario: Multiple versions share update state
- **WHEN** old helpers and the current tray use the same update cache
- **THEN** automatic checks remain coordinated and the tray distinguishes its running version from the already selected version instead of repeatedly offering an installed update

#### Scenario: Automatic checks disabled
- **WHEN** automatic checking is disabled
- **THEN** no automatic network checks or automatic update notices occur and an explicit check remains available

#### Scenario: Toggle from the tray
- **WHEN** the user clears or sets "Check for updates automatically" on the Updates page
- **THEN** `updates.enabled` changes accordingly, other configuration is kept, and discovery follows the new value without a restart

### Requirement: Explicit update controls and local status
The application window's Updates page SHALL provide Check for updates and explicit Install update actions and show the result of the last action. The CLI SHALL provide `bell-tower update --check` for a fresh metadata check without package installation, `bell-tower update` for explicit installation of the newest stable release, `bell-tower update --from <package>` for explicit installation of a local package with its checksum and release descriptor, `bell-tower use <version>` to select any installed version, newer or older, and `bell-tower update --status` for the last local outcome without network access. Background discovery SHALL NOT install updates. Status SHALL distinguish staged, activated, monitoring restored and failed outcomes, state when a failure restored the previously selected version, and report the running and selected versions accurately.

#### Scenario: Check without installing
- **WHEN** the user selects Check for updates on the Updates page or invokes `update --check`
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

### Requirement: Publisher-signed feed offers
Each published release SHALL include a detached publisher signature over the exact bytes of its release descriptor, made in the protected publish step with a key that validation never receives. A release SHALL NOT be published without that signature. Before it uses a descriptor from the official feed, Bell Tower SHALL verify the signature against the publisher key built into the running version, and SHALL reject an offer whose signature is missing or invalid without changing the selected version or running sessions. Local package installation (`update --from`) and selecting an installed version (`use`) SHALL NOT require a signature.

#### Scenario: Signed release
- **WHEN** the feed's descriptor carries a valid signature from the built-in key
- **THEN** the offer proceeds through the existing hash, inventory and activation checks

#### Scenario: Missing, tampered or foreign signature
- **WHEN** the signature asset is absent, the descriptor bytes were changed, or another key made the signature
- **THEN** no update is offered, the check reports a trust error, and the selection and running sessions are unchanged

#### Scenario: Local dev package
- **WHEN** the user installs an unsigned local package with `update --from`
- **THEN** it installs as before, verified by its checksum and descriptor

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
