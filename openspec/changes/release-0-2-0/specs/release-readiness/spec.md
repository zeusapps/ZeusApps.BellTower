# Spec Delta

## ADDED Requirements

### Requirement: Complete 0.2.0 release scope
The 0.2.0 release SHALL include every change archived after the 0.1.11 tag. Each user-visible change SHALL have a release note entry that states its effect for Claude Code and Codex, and SHALL mark breaking behavior as **BREAKING**. Internal changes (test infrastructure, repository workflow verification) SHALL NOT need a note entry unless they change observable behavior. No change SHALL be described as shipped while its archive records it as unverified. Such items SHALL appear as known limitations or as unverified rows in the capability matrix. Publisher signing is in scope for this release. The release SHALL be published with a detached signature over its release descriptor, and the notes SHALL state that 0.1.11 and older clients install it by hash only. The version declarations, the tag and the published assets SHALL agree on 0.2.0.

#### Scenario: Release candidate review
- **WHEN** the candidate is assessed for publication
- **THEN** each change archived since the 0.1.11 tag maps to a release note entry or to a recorded reason it needs none, and each known limitation from those changes appears in the notes or the capability matrix

#### Scenario: Breaking provider behavior
- **WHEN** an archived change removes or alters behavior that a user of one client relied on, such as the Codex project-directory name fallback
- **THEN** the notes mark the entry **BREAKING**, name the affected client and state what the user sees instead

#### Scenario: First signed publication
- **WHEN** the `v0.2.0` release is published
- **THEN** its ZIP, `.sha256`, release descriptor and `.release.json.sig` are present, the signature verifies against the documented public key with the documented openssl command, `--version` through the launcher reports 0.2.0, and `update --check` from an isolated 0.2.0 installation reports no signature error

#### Scenario: Validation before the tag
- **WHEN** the release commit is pushed to `main`
- **THEN** the Validate workflow passes, including the packaged update acceptance with the published 0.1.11 package as the baseline, before the `v0.2.0` tag is pushed

### Requirement: Upgrade window before the one-time setup rerun
Before publication, the release SHALL record what a user sees between updating an installed 0.1.11 from its tray or `bell-tower update` and rerunning setup once. In that window the provider hooks still name the 0.1.11 per-hash ingress. The record SHALL come from a probe with isolated data that runs the published 0.1.11 ingress executable with a Claude Code and a Codex hook payload against the 0.2.0 tray. The upgrade section of the notes SHALL state the observed result for each client. That covers whether attention still arrives and which 0.2.0 features stay inactive until the rerun. A failed delivery SHALL be reported to the user as a release decision. It SHALL NOT be treated as passed or silently fixed within this change.

#### Scenario: Hooks on the old ingress after the update
- **WHEN** a 0.2.0 tray runs on isolated data, and the published 0.1.11 ingress executable receives a Claude Code permission hook and a Codex permission hook for that data directory
- **THEN** the probe records for each client whether the 0.2.0 tray shows the wait, and the upgrade section of the notes states that result together with the one-time setup step

#### Scenario: Probe shows lost attention
- **WHEN** the probe shows that a client's hook through the old ingress does not reach the 0.2.0 tray
- **THEN** publication waits for the user's decision, and the notes do not describe the update as safe before the setup rerun

## REMOVED Requirements

### Requirement: Complete next-release scope
**Reason**: It defined the 0.1.11 release scope, including the deferral of publisher signing and the "hash-verified only" note, which 0.1.11 has published and 0.2.0 supersedes.
**Migration**: The 0.2.0 scope, with signing in scope and verified after publication, is stated in "Complete 0.2.0 release scope". The 0.1.11 decisions stay in the archived `validate-next-release-field-acceptance` change.
