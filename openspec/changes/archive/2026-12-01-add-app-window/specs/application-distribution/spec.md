# Spec Delta

## MODIFIED Requirements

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
