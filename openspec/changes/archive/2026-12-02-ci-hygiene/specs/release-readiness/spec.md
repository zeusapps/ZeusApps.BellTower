# Spec Delta

## MODIFIED Requirements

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
