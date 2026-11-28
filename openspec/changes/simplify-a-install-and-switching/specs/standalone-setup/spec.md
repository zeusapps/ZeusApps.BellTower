## MODIFIED Requirements

### Requirement: App-owned runtime data and compatibility import
Bell Tower SHALL maintain its own configuration, session identity, position and runtime state without requiring storage under an agent's home directory. It SHALL NOT read or import files of the earlier badge tooling.

#### Scenario: Legacy files are absent
- **WHEN** Bell Tower starts without any earlier configuration or badge files
- **THEN** it creates usable app-owned defaults and operates normally

#### Scenario: Legacy badge metadata is imported
- **WHEN** badge files of the earlier tooling exist on the machine
- **THEN** Bell Tower ignores them and operates on its own data

### Requirement: Direct capability-aware provider hooks
Setup for either provider SHALL generate direct fast hooks without the heavy PowerShell/launcher chain, preserving Unicode and quoted paths. Each generated hook command SHALL name one stable ingress path in the selected data directory, so the command text does not change when the selected version changes; updates and switches replace the file at that path with the selected version's ingress. If a verified provider restriction makes a replaced file at an unchanged path untrusted, the hooks SHALL instead name the installation's stable launcher, which dispatches to the selected version's ingress, for both providers alike. Each generated command SHALL be valid in the shell that the provider actually uses to run hooks for the targeted version and platform, or SHALL use a shell-independent form the provider supports; the shell SHALL be established by evidence, not assumed. Setup SHALL verify each generated command by running it through that real provider hook shell against the packaged ingress before reporting the integration as installed, and SHALL report a failure instead of installing a command that cannot run. Async SHALL be enabled where supported; a verified restriction SHALL use an adapter with the same durable-delivery and latency goals. Unrelated settings and safe runtime ownership SHALL be preserved.

#### Scenario: Claude setup preview
- **WHEN** the user previews setup for either client
- **THEN** the planned hook commands invoke the ingress at the stable path directly, with asynchronous execution where supported

#### Scenario: Codex fast setup
- **WHEN** setup targets Codex
- **THEN** the same fast durable capture feature is installed through its verified adapter, preserving unrelated runtime settings

#### Scenario: Provider runs hooks through PowerShell
- **WHEN** the provider runs hook commands through PowerShell and the selected data path contains spaces, apostrophes and Unicode
- **THEN** the generated command parses and delivers a durable capture through that shell for both clients

#### Scenario: Generated command cannot run in the provider shell
- **WHEN** the setup verification through the provider's real hook shell produces no durable capture or a shell error
- **THEN** setup reports the failure with a sanitized category and does not report the integration as installed

#### Scenario: Update without a setup rerun
- **WHEN** an update or switch activates another version after setup was applied once
- **THEN** the hook commands in the Claude Code and Codex settings are unchanged, Codex does not ask for the hooks to be trusted again, and the next hook of every session runs the newly selected version's ingress

#### Scenario: Baseline-adjusted hook runtime comparison
- **WHEN** the benchmark compares either provider's generated hook with `echo 1` through the same provider shell, environment, sample count and concurrency
- **THEN** it reports arithmetic mean full-hook elapsed time, arithmetic mean baseline elapsed time and their difference as estimated Bell Tower added runtime, applying the below-300 ms overhead comparison to that difference while retaining raw distributions, the three-second raw-duration guard and durable capture/replay checks
- **AND** a failed baseline or hook command cannot produce a passing comparison, negative estimates remain visible, and historical raw-median results are not relabeled as adjusted-mean measurements

## REMOVED Requirements

### Requirement: Legacy badge format compatibility
**Reason**: The explicit import from the earlier badge tooling is no longer used; the single user's data lives in Bell Tower's own stores (decision of 2026-11-28).
**Migration**: None. Names and colors are set in Bell Tower directly.
