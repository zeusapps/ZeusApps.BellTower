# Development Builds

## Purpose

Lets maintainers build, install, verify, roll back and retire local development builds on their own versioned Bell Tower installation. Dev builds stay clearly marked, and no dev build blocks a later stable update.

## Requirements

### Requirement: Dev builds are visibly marked
A development package SHALL record that it is a dev build, its source commit, whether the working tree was dirty, its build time and the stable base version it was built from. Every surface that reports the running version SHALL show that it is a dev build together with the commit: the tray icon tooltip, the tray About/Sessions view, `doctor`, `update --status` and the CLI version output. A stable package SHALL NOT carry a dev marker, and its version display SHALL be unchanged.

#### Scenario: Running a dev build
- **WHEN** the selected payload is a dev build made from commit `b74a12b` with a clean tree
- **THEN** the tray tooltip, About view, `doctor`, `update --status` and the version output each show the version with a "dev" label, `b74a12b` and the build time

#### Scenario: Dirty working tree
- **WHEN** a dev package is built from a working tree with uncommitted changes
- **THEN** the dev marker records the tree as dirty, and every version surface shows that alongside the commit

#### Scenario: Stable build
- **WHEN** a stable release package is running
- **THEN** no surface shows a dev label, and the version text matches the release number

### Requirement: Dev versions never collide with stable releases
Dev builds SHALL use the reserved version range in which PATCH is 9000 or higher, within the existing MAJOR.MINOR.PATCH format. Stable packaging SHALL refuse that range. Dev packaging SHALL refuse versions outside it, and it SHALL choose a number that is not already present in the target installation. While a dev build is selected, update discovery and staging SHALL compare stable offers with the dev build's base version instead of its dev number. A stable release newer than that base version SHALL therefore be offered and installable.

#### Scenario: Stable release after a dev build
- **WHEN** a dev build `0.1.9001` with base version `0.1.8` is selected and stable `0.1.9` is published
- **THEN** update discovery offers `0.1.9`, staging does not report it as superseded, and activation selects `0.1.9`

#### Scenario: Stable packaging uses the reserved range
- **WHEN** a stable package is requested with version `0.1.9001`
- **THEN** packaging fails before publishing anything and names the reserved dev range

#### Scenario: Next dev number
- **WHEN** a dev package is requested for an installation that already holds `0.1.9001`
- **THEN** packaging chooses `0.1.9002`, or fails with a clear message if an explicitly requested number is already taken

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

### Requirement: Packaging locates its native toolchain
Stable and dev packaging SHALL locate the installed Visual Studio Build Tools and Windows SDK, including installations outside the default paths, without requiring the maintainer to change PATH. When the toolchain is missing, packaging SHALL fail with a message naming the missing component, and it SHALL never fall back to a managed ingress.

#### Scenario: Build Tools outside the default path
- **WHEN** the Build Tools are installed under a custom directory and `vswhere.exe` is not on PATH
- **THEN** packaging finds the toolchain and links the NativeAOT ingress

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
