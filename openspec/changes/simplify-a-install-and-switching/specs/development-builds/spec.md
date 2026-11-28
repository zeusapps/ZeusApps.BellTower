## ADDED Requirements

### Requirement: Dev installation through the product update path
The repository SHALL provide a dev-install procedure that builds or locates a dev package and installs it with the product's own `bell-tower update --from <package>`, so a dev build and a stable release are installed, verified, activated and reverted by the same transaction. Returning to the stable release SHALL use `bell-tower use <version>`; there SHALL be no separate rollback, finalize or retire step and no monitoring snapshot. The procedure SHALL stop only the verified Bell Tower tray, SHALL NOT stop agent sessions, terminals or provider runtimes, SHALL NOT change the stable launcher or existing payload bytes, and SHALL NOT modify provider configuration unless the user separately runs integration setup. It SHALL behave the same when run from Claude Code or from Codex.

#### Scenario: Switch to a dev build
- **WHEN** a maintainer runs the dev-install procedure for a fresh dev package while Claude Code and Codex sessions are running
- **THEN** the dev payload is added next to the existing payloads and selected, the tray restarts on it, the running sessions continue, and `update --status` reports the dev version as running and selected

#### Scenario: Return to the stable release
- **WHEN** a maintainer runs `bell-tower use <newest installed stable release>` after a dev switch
- **THEN** the stable release is selected again, the tray restarts on it, and the payload and launcher bytes are unchanged

#### Scenario: The dev build never becomes ready
- **WHEN** the tray started on the dev build does not confirm readiness within the transaction's deadline
- **THEN** the selection points back to the version that was selected before, a tray is started on it, and the outcome reports the failure and the restored version

#### Scenario: Same procedure from both clients
- **WHEN** a maintainer follows the `install-dev-build` skill from Claude Code or from Codex while sessions of both providers are running
- **THEN** the same commands run and no session of either provider is stopped or changed

## MODIFIED Requirements

### Requirement: Installation and cleanup preserve hook delivery
Version switches and automatic payload cleanup SHALL NOT hold the launcher gate during tray-stop waits, payload copying, payload hashing, payload enumeration or payload deletion. Short selection-pointer replacement and payload lease acquisition SHALL remain serialized, and payloads leased by running invocations SHALL remain protected. A switch SHALL refuse while another update or switch of the same installation is running. Replacing the stable ingress file SHALL NOT make a hook that is running at that moment fail. Hook deadlines SHALL NOT be increased as a substitute for removing blocking work. The stable launcher and existing payload bytes SHALL remain unchanged.

#### Scenario: Hooks during slow maintenance
- **WHEN** Claude Code and Codex hooks, including mixed simultaneous sessions, fire while a switch stops the tray, replaces the stable ingress and restarts the tray
- **THEN** every hook completes with a neutral response within its budget, every accepted capture is kept, and the restarted tray consumes them

#### Scenario: Pending update during dev operation
- **WHEN** a switch starts while another update or switch of the same installation is still running
- **THEN** it refuses with a reason before stopping the tray or changing the selection

#### Scenario: Packaged fast capture
- **WHEN** both providers use the generated ingress commands from the current dev package on disposable data
- **THEN** they bypass the desktop launcher, return neutral output, preserve every accepted durable capture and complete within three seconds; the packaged hook benchmark records per-provider median/p95/p99/max and enforces its median-below-300-ms target

### Requirement: Dev-build skill parity for Claude Code and Codex
The repository SHALL provide an `install-dev-build` skill with equivalent content for Claude Code and Codex. The skill SHALL cover building, switching to the dev build, verification, and returning to the stable release with `use`. It SHALL state these safety rules:
- Installing or switching on the maintainer's machine needs the user's explicit authorization.
- Agent sessions are never stopped.
- Integration setup with `--apply` runs only on separate request.
- Results, including the version to return to, are reported honestly.

#### Scenario: Skill available in both clients
- **WHEN** a maintainer asks Claude Code or Codex to install the current dev build
- **THEN** each client finds the `install-dev-build` skill, and both copies describe the same procedure and safety rules

#### Scenario: Skill copies stay in sync
- **WHEN** repository validation runs
- **THEN** it fails if the Claude Code and Codex copies of the skill differ in content

## REMOVED Requirements

### Requirement: Retiring dev payloads
**Reason**: Automatic cleanup already removes every version that is not selected, not the newest installed stable release and not leased; a separate manual retire step duplicated that rule (ANALYSIS-004, user decision of 2026-11-28).
**Migration**: None. Older dev builds are removed automatically after the next switch or tray start.

### Requirement: Supported dev installation with rollback
**Reason**: The separate PowerShell switching engine with preflight, rollback, finalize, monitoring snapshots and interrupted-operation recovery duplicates the product's update transaction and protects monitoring state the user accepted may reset (decision of 2026-11-28).
**Migration**: Use "Dev installation through the product update path": `scripts/install-dev.ps1` (now a thin wrapper) or `bell-tower update --from <package>` to install a dev build, and `bell-tower use <version>` to switch back.
