# Spec Delta

## ADDED Requirements

### Requirement: Complete 0.2.2 release scope
The 0.2.2 release SHALL include every change merged into `main` after the `v0.2.1` tag. A merged change that is not yet archived MAY be included only when its sole open task is an installed or field check. Its notes SHALL then describe only behavior that the change's own tests and reviews verified, and SHALL list what is still unobserved as a known limitation. Each user-visible change SHALL have a release note entry that states its effect for Claude Code and Codex, and SHALL mark breaking behavior as **BREAKING**. Internal changes (CI, test infrastructure, build toolchain, repository workflow) SHALL NOT need a note entry unless they change observable behavior. No behavior SHALL be described as shipped while its change records it as unverified. Such items SHALL appear as known limitations or as unverified rows in the capability matrix. The release SHALL be published with a detached publisher signature over its release descriptor, verifiable with the documented key and command. The version declarations, the tag and the published assets SHALL agree on 0.2.2.

#### Scenario: Release candidate review
- **WHEN** the candidate is assessed for publication
- **THEN** each change merged since the `v0.2.1` tag maps to a release note entry or to a recorded reason it needs none, each known limitation from those changes appears in the notes or the capability matrix, and each included change that is not archived has only an installed or field check open

#### Scenario: Behavior awaiting its installed check
- **WHEN** an included change has not yet had its installed check, such as the background reassertion in a Codex session or after a Windows Terminal settings reload
- **THEN** the notes describe the behavior that its tests verified, name the affected clients, and list the unobserved cases as known limitations rather than as shipped behavior

#### Scenario: Signed publication
- **WHEN** the `v0.2.2` release is published
- **THEN** its ZIP, `.sha256`, release descriptor and `.release.json.sig` are present, the signature verifies against the documented public key with the documented openssl command, `--version` through the launcher reports 0.2.2, and `update --check` from an isolated 0.2.1 installation offers 0.2.2 with no signature error

#### Scenario: Validation before the tag
- **WHEN** the release commit is pushed to `main`
- **THEN** the Validate workflow passes, including the packaged update acceptance with the published 0.2.1 package as the baseline, before the `v0.2.2` tag is pushed

## REMOVED Requirements

### Requirement: Complete 0.2.1 release scope
**Reason**: 0.2.1 is published and its scope is recorded in the archived `release-0-2-1` change. The next release's scope replaces it.
**Migration**: The "Complete 0.2.2 release scope" requirement applies the same rule to the changes merged after the `v0.2.1` tag. It allows merged changes whose only open task is an installed check.
