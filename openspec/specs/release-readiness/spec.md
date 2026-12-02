# Release Readiness

## Purpose

Require installed-package evidence for the full next release so isolated component tests cannot conceal the Windows Claude failures reported in 0.1.8 or regressions in work completed after 0.1.9.

## Requirements

### Requirement: Upgrade window before the one-time setup rerun
Before publication, the release SHALL record what a user sees between updating an installed 0.1.11 from its tray or `bell-tower update` and rerunning setup once. In that window the provider hooks still name the 0.1.11 per-hash ingress. The record SHALL come from a probe with isolated data that runs the published 0.1.11 ingress executable with a Claude Code and a Codex hook payload against the 0.2.0 tray. The upgrade section of the notes SHALL state the observed result for each client. That covers whether attention still arrives and which 0.2.0 features stay inactive until the rerun. A failed delivery SHALL be reported to the user as a release decision. It SHALL NOT be treated as passed or silently fixed within this change.

#### Scenario: Hooks on the old ingress after the update
- **WHEN** a 0.2.0 tray runs on isolated data, and the published 0.1.11 ingress executable receives a Claude Code permission hook and a Codex permission hook for that data directory
- **THEN** the probe records for each client whether the 0.2.0 tray shows the wait, and the upgrade section of the notes states that result together with the one-time setup step

#### Scenario: Probe shows lost attention
- **WHEN** the probe shows that a client's hook through the old ingress does not reach the 0.2.0 tray
- **THEN** publication waits for the user's decision, and the notes do not describe the update as safe before the setup rerun

### Requirement: Installed-package acceptance
Release acceptance SHALL exercise the actual packaged hook command and versioned layout against isolated data, an update from the previous public release to the candidate with hook delivery through the stable ingress right after the switch, parallel Claude and Codex sessions sharing a launch directory with distinct working checkouts, matched feature conformance and mixed-provider scenarios. It SHALL include hook latency/durability, metadata recovery, process liveness, foreground navigation, audio/reminders, update hash verification, native session adoption, a conversation whose first hook misses the agent process, the hook-started tray with its user-stop suppression, and recovery of oversized monitoring state. It SHALL NOT require an upgrade without a setup rerun from an older baseline, or rollback fault injection.

#### Scenario: Representative field scenario
- **WHEN** five isolated conversations covering each provider and a mixed-provider run share a main launch checkout but have separate ticket worktrees and historical names
- **THEN** the installed candidate preserves independent identities, context, notifications and navigation through delayed events and tray restart

#### Scenario: Packaged hook benchmark
- **WHEN** the full provider-shell command is benchmarked under representative load
- **THEN** the recorded end-to-end latency and delivered-event counts satisfy the ingress contract rather than only development-executable timings

#### Scenario: Update smoke in CI
- **WHEN** validation installs the previous public release, updates it to the candidate, applies the candidate's setup once, then installs a second package built from the candidate with a higher fixture version through `update --from` without a setup rerun, and fires a Claude Code and a Codex hook right after that switch
- **THEN** each tray becomes ready, the provider hook settings are unchanged by the second switch, both captures are delivered through the second package's ingress at the stable path, and the selection reports the second package

#### Scenario: Previous public release as the CI baseline
- **WHEN** Validate runs for a built version and the repository has published, non-draft, non-prerelease releases
- **THEN** the update acceptance downloads the newest of those whose version is lower than the built version, including when the newest published release has the same version as the build, and the log names the selected release

#### Scenario: No older published release
- **WHEN** no published stable release has a version lower than the built version
- **THEN** the acceptance uses the compiled fixture baseline and the log states that no published baseline was available

### Requirement: Honest silent acceptance evidence
Automated acceptance SHALL use isolated data/settings/transcripts, disposable controlled hosts, silent sinks, fake microphone/idle observations and disposable update fixtures. User-confirmed historical behavior, retained fixture evidence, desktop probes and new live acceptance SHALL be recorded separately; unavailable authenticated or RDP evidence SHALL NOT be represented as passed.

#### Scenario: No external test credentials
- **WHEN** authenticated provider sessions are unavailable
- **THEN** fixture verification proceeds and the remaining live prerequisites are explicitly recorded without reading production secrets or sending alerts

#### Scenario: Candidate publication readiness
- **WHEN** all automated checks pass but a required field acceptance remains unobserved
- **THEN** the release evidence remains incomplete until that acceptance is obtained or the user explicitly revises the release requirement

#### Scenario: Identity changes archived before live acceptance
- **WHEN** the shipped session-title and badge-identity changes are archived with user-approved transfer of their unfinished checks
- **THEN** provider hook captures, the two-session desktop trial and the five-conversation identity/worktree trial remain required and unverified in the release gate until evidence is obtained
- **AND** forks are treated as new conversations for both providers, so no fork-time identity inheritance exists to verify, and the capability matrix states that rule instead of a parity gap

### Requirement: Provider parity for release readiness in release-readiness
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: Release provider capability matrix
The release SHALL include a feature-by-provider-by-mode acceptance matrix with supported, proven-restricted or unfinished/unverified states. Each restriction SHALL cite version-scoped primary evidence or a reproducible probe, its fallback and a regression check. Unimplemented adapters, absent fixtures or historical policy differences SHALL NOT establish a hard restriction. The release gate SHALL reject unexplained parity gaps.

#### Scenario: Only one provider has passed
- **WHEN** Claude feature tests pass but Codex has neither implementation evidence nor a proven restriction
- **THEN** release acceptance remains incomplete for that feature

#### Scenario: Native display limitation
- **WHEN** a supported provider version cannot render a requested native color or widget under a verified contract
- **THEN** only that native surface is marked restricted, while shared identity, controls and other supported displays remain available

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
