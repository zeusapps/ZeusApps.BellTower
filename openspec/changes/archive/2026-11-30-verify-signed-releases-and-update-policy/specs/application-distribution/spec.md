## ADDED Requirements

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

## MODIFIED Requirements

### Requirement: Nonblocking stable release discovery
Bell Tower SHALL automatically check the fixed official GitHub release source for strictly newer supported stable versions, independently of session monitoring. Checks sharing a selected data directory SHALL coordinate to attempt at most one automatic request per 24 hours, honor server retry guidance, use bounded requests and cached results, and support disabling automatic checks. The tray SHALL provide a "Check for updates automatically" control that turns the `updates.enabled` setting on and off and keeps other configuration unchanged. Drafts, prereleases, malformed versions, incomplete packages, and incompatible releases SHALL NOT be offered for installation. Requests SHALL NOT transmit session content, project paths, runtime credentials, or private configuration.

#### Scenario: Supported newer version
- **WHEN** a valid newer compatible stable release with all required assets is discovered
- **THEN** the tray presents its version and update availability without interrupting monitoring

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
- **WHEN** the user clears or sets "Check for updates automatically"
- **THEN** `updates.enabled` changes accordingly, other configuration is kept, and discovery follows the new value without a restart
