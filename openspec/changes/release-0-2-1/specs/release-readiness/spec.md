# Spec Delta

## ADDED Requirements

### Requirement: Complete 0.2.1 release scope
The 0.2.1 release SHALL include every change archived after the `v0.2.0` tag and SHALL NOT include changes still in progress. Each user-visible change SHALL have a release note entry that states its effect for Claude Code and Codex, and SHALL mark breaking behavior as **BREAKING**. Internal changes (CI, test infrastructure, repository workflow) SHALL NOT need a note entry unless they change observable behavior. No change SHALL be described as shipped while its archive records it as unverified. Such items SHALL appear as known limitations or as unverified rows in the capability matrix. The release SHALL be published with a detached publisher signature over its release descriptor, verifiable with the documented key and command. The version declarations, the tag and the published assets SHALL agree on 0.2.1.

#### Scenario: Release candidate review
- **WHEN** the candidate is assessed for publication
- **THEN** each change archived since the `v0.2.0` tag maps to a release note entry or to a recorded reason it needs none, each known limitation from those changes appears in the notes or the capability matrix, and no change still in progress is described

#### Scenario: Unverified provider behavior
- **WHEN** an archived change records a provider behavior as unverified, such as Codex carrying a thread name over on `/clear` or `/new`
- **THEN** the notes list it as a known limitation that names the affected client, not as shipped behavior

#### Scenario: Signed publication
- **WHEN** the `v0.2.1` release is published
- **THEN** its ZIP, `.sha256`, release descriptor and `.release.json.sig` are present, the signature verifies against the documented public key with the documented openssl command, `--version` through the launcher reports 0.2.1, and `update --check` from an isolated 0.2.0 installation offers 0.2.1 with no signature error

#### Scenario: Validation before the tag
- **WHEN** the release commit is pushed to `main`
- **THEN** the Validate workflow passes, including the packaged update acceptance with the published 0.2.0 package as the baseline, before the `v0.2.1` tag is pushed

## REMOVED Requirements

### Requirement: Complete 0.2.0 release scope
**Reason**: 0.2.0 is published and its scope is recorded in the archived `release-0-2-0` change. The next release's scope replaces it.
**Migration**: The "Complete 0.2.1 release scope" requirement applies the same rule to the changes archived after the `v0.2.0` tag.
