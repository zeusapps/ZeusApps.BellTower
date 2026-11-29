# Development conventions

Bell Tower follows WorkLog's small-helper structure: application folders by responsibility, one top-level type per file, and a command class per CLI verb. A small stable launcher and shared distribution-contract library support immutable versioned payloads; xUnit and packaged acceptance projects verify their behavior. WorkLog is a style reference, with no project or runtime dependency.

Repository implementation uses the shared [agent workflow](agent-workflow.md): the main agent plans and orchestrates through OpenSpec, the developer changes implementation, and QA plus the code analyzer independently review and report inside the corresponding change.

## CLI commands

Use `System.CommandLine` 2.0.13, matching WorkLog. `CliApplication` registers commands; command classes declare typed options, validation, and their action. `CommonOptions` owns shared option definitions. The library generates help and handles invalid commands, required options, and typed values. See Microsoft's [parsing and invocation documentation](https://learn.microsoft.com/en-us/dotnet/standard/commandline/how-to-parse-and-invoke).

Commands delegate to application services. Do not add another parser or move service logic into `Program`. `Program` owns UTF-8 console setup, the STA entry point, and top-level error reporting. Keep tray invocation synchronous so WinForms runs on that STA thread.

For `launch`, only Bell Tower's prefix is parsed. Strings after `--` pass directly to `ProcessStartInfo.ArgumentList`, including spaces, option-like values, and literal `@` arguments. Response-file expansion is disabled. Hook invocations have a dedicated failure boundary: malformed input or options produce a sanitized log code and a successful empty JSON response, without provider decisions or raw payload logging.

## Responsibilities and dependencies

- `Core`: session data, the observation reducer, attention policy, identity text, and palette rules. Keep provider JSON, disk access, native windows, and UI controls out of this layer.
- `IO`: local persistence, atomic writes, locking, process inspection, hashes, and read-only Git queries. `StateStore` coordinates replay and state transactions; `StateSnapshotStore` reads/writes snapshots; `AttachmentStore` owns attachment files.
- `Providers`: bounded hook input, normalization, ingestion, and status-line rendering. Adapter output is the provider-neutral `Observation` model.
- `Sessions`: agent launch/lifecycle and session queries/metadata actions, shared by the command layer.
- `Hosts`: attachment capture and terminal navigation. `Navigator` validates process identity and delegates to `ITerminalNavigator`; each host implementation owns its protocol or native window calls.
- `Tray`: UI lifetime, controls, view projection, and audio. `SessionViewFactory` creates presentation records. `AudioQueue` depends on `IAudioSink`; physical playback and silent/test substitutes remain separate.
- `Setup`: plan construction, verified stable ingress provisioning, direct provider hook commands, structural handler ownership and edited-entry migration, and application of file changes. Keep these separate from ordinary startup. A development executable without a package has no ingress and installs no hooks.
- `Integration/BellTower.psm1`: embedded PowerShell support for native session launches. Setup supplies stable executable/data paths and exports the selected provider functions plus legacy aliases. Directory selection, optional background ownership and restoration belong here. Do not replace the direct native invocation with a call to the executable launcher.
- `Diagnostics`: read-only reports of observations and capability limitations.

Add interfaces where there are actual alternate implementations or a replaceable boundary, as with terminal hosts and audio sinks. Do not add base classes or interfaces just to wrap individual concrete services. Small functions and data records do not need inheritance hierarchies.

Managed console-title writes run only in the isolated helper process, with process identity and console-membership checks. Keep that console attachment code out of hooks and the tray process itself. Detachment shares the presentation lock so shell restoration happens after outstanding writes. Desktop setup must preserve unrelated settings and track adopted profiles/settings for conditional restoration; removal ownership is committed after extension actions succeed so failed removals can be retried.

Tab selection also runs in a bounded helper. Resolve a fresh random console marker through UI Automation, preserve the previous title in a finally block, and fall back when the target is not unique. Keep UI Automation separate from selection policy through the replaceable tab source. Never derive tab identity from a saved position or friendly name. Detached tray/helper processes use the executable directory rather than retaining a project as their working directory.

## Development builds

Maintainers try unreleased builds on their own versioned installation with `scripts/package.ps1 -Dev` and `scripts/install-dev.ps1`. The same procedure is available to Claude Code and Codex as the identical `install-dev-build` skill (`.claude/skills/install-dev-build/SKILL.md` and `.agents/skills/install-dev-build/SKILL.md`); a test fails if the two copies differ.

- **Version range.** A dev build is `MAJOR.MINOR.PATCH` with PATCH of 9000 or higher (`ReleaseContract.IsDevVersion`), built from the base version in `Directory.Build.props` (for base `0.1.8`: `0.1.9001`, `0.1.9002`, ...). The format stays the strict three-number form that installed launchers parse, and the version is still the payload folder name. Stable packaging refuses the range.
- **Marker.** `release.json` carries an optional `build` object: `channel` (`dev`), `commit`, `dirty`, `builtAt` and `baseVersion`. The executables carry the informational version `0.1.9001-dev+b74a12b` (`.dirty` appended for a dirty tree). `VersionDisplay` formats one text, `0.1.9001 dev b74a12b (2026-10-24 21:30 UTC)` (`dirty` follows the commit), used by the tray tooltip and menu, the Sessions window title, `doctor` (`version`), `update --status` and `bell-tower --version`. A dev-range payload without the marker reads `dev (unmarked)`. Stable builds show their plain version.
- **Build.** `./scripts/package.ps1 -Dev [-DevVersion 0.1.9005]` writes `artifacts/dev-builds/bell-tower-<version>-win-x64.zip` with its `.sha256` and `.release.json`. The number is the next one above everything in that folder and in the default installation's `versions/` (`-TargetInstallation` overrides the installation). Only the `src`, `tests`, `scripts`, `vscode`, `docs` and top-level build files decide the dirty flag. `-PlanOnly` prints the plan without building. The script finds `vswhere.exe` (Visual Studio Installer folder, or an explicit `-VsWherePath`) and the Windows SDK itself and prepends the installer folder to PATH for its child processes only; a missing toolchain fails with a message naming the Build Tools workload or the Windows SDK, and there is no managed fallback.
- **Updates.** While a dev build is selected, `update --check`, tray discovery and `UpdateTransaction.Stage` compare stable offers with its base version (`Installation.EffectiveVersion`; an unmarked dev-range payload counts as `MAJOR.MINOR.0`). A stable `0.1.9` is therefore offered and installable over dev `0.1.9001`. Published offers in the dev range are rejected. `previous` in `current.json` may name a dev version.
- **Install.** `./scripts/install-dev.ps1` is a thin wrapper over the product's own commands (about 70 lines, no assemblies loaded):
  - `-Action Switch` (default) takes the newest package under `artifacts/dev-builds/` (or `-Package`), requires a marked dev build, refuses a stale build (package commit differs from HEAD, or sources newer than the package; `-AllowStaleBuild` overrides), runs `bell-tower update --from <zip>`, waits for a terminal outcome through `update --status` and prints it. Success is `monitoring-restored` (a tray was running) or `activated`.
  - `-Action Use -Version <v>` runs `bell-tower use <v>`, so a switch back to the stable release is the same transaction in the other direction. There is no rollback, finalize, retire, snapshot or operation record: the tray's automatic cleanup keeps the selected version, the newest installed stable release, the original and target of a running transaction and leased versions, and removes older dev builds and older stable releases.
  - The transaction (shared with release updates) stops only the tray, selects the version, replaces the stable ingress file, restarts the tray and waits for readiness; if the tray does not become ready it selects the previous version again. Claude Code and Codex hooks of sessions that were already running reach the new version's ingress from their next event, and no setup rerun or Codex re-trust is needed once setup has been applied with the stable path. The first switch of an installation whose selected version predates `update --from` cannot use this script, because that version's CLI has no such command.
- **Legacy dev payloads.** The earlier trial payloads `0.1.9` and `0.1.10` have no marker and collide with future stable releases (a stable `0.1.9` fails as already selected or superseded, and a stable `0.1.10` as an existing folder). Automatic cleanup removes them once a newer stable release is installed and they are not selected.

## Formatting and checks

`.editorconfig` defines the whitespace and C# style. C# uses four spaces, file-scoped namespaces, braces for control flow, readable statement blocks, and normal single-line auto-properties. XML project/solution files and JSON use two spaces. Keep statements on separate lines, break up long expressions, and group tests under the area they exercise.

After restoring dependencies:

```powershell
./scripts/format.ps1
./scripts/format.ps1 -Verify
dotnet build -c Release --no-restore
dotnet test -c Release --no-build --no-restore
node --test vscode/service.test.js vscode/focus.test.js
```

The formatting script runs the SDK formatter for C#. Keep XML/JSON readable using their `.editorconfig` indentation settings. Tests use isolated data/configuration and silent audio sinks. Fake agent subprocesses exercise launching without authenticated Claude or Codex sessions. Installed-package field acceptance (a fixture-version candidate, disposable roots and a production-isolation guard) is `scripts/field-acceptance.ps1`; see [distribution validation](distribution-validation.md#installed-field-acceptance-harness). New scenarios take their per-provider behavior (shell, payload, settings path, agent arguments, acceptance) from `Harness/ProviderModel` and avoid provider-name branches, one harness run holds a machine-wide lock at a time, and the harness removes its own leftovers from interrupted or killed runs in a preflight sweep. Hooks in a scenario go through `AgentSession.Hook` (never `Instance.Run`), and the hook timing sampling and statistics live in one shared source, `tools/Shared/HookTiming.cs`, compiled into both the harness and `tools/BellTower.Ingress.Bench`. Scenarios share the conversation fixture (`Harness/ConversationFixture`: ticket worktrees, change folders and the provider-modeled transcript history from `ProviderModel.HistoryRecords`) and read the installed state as raw JSON (`Harness/StateView`). A scenario reports a parity item that is not performed or not finished through `RunContext.Unfinished` (its own counted outcome in the summary, never a pass and not a run failure). Checkout resolution keeps a conversation's uniquely verified working checkout when that same checkout changes branch (`CheckoutPolicy.Retained`, shared by both providers; pins, provider evidence, ambiguity and new work still win). Live hook coverage and desktop focus acceptance remain separate work in the compatibility matrix.
