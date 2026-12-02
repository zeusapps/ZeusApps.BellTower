# Proposal

## Why

The 0.2.0 release showed three CI gaps:
- **CI met the changes too late.** No change was pushed before release time, so a runner-only test failure blocked the tag.
- **Two Codex shared-runtime tests flake under load.** Validate no longer retries tests, so one flake turns it red.
- **The update test lost its real baseline.** Now that the latest release (0.2.0) equals the version on `main`, Validate's update acceptance silently starts from the current source compiled as fixture 0.1.7 instead of a published release.

## What Changes

- **Branch Validate before merge.** The delegated workflow requires a green Validate run on each change's pushed branch before the orchestrator merges it into `main`. Pushing still needs the user's authorization. A red run goes through finding triage like any other check. The rule applies to Claude Code and Codex orchestrators alike.
- **Published baseline selection.** Validate's update acceptance uses the newest published, non-draft, non-prerelease release whose version is lower than the built version. It no longer looks only at `releases/latest`. The compiled 0.1.7 fixture remains only for a repository with no older published release, and the log says which baseline was used.
- **Deterministic Codex shared-runtime tests.**
  - `AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome` waits for the stand-in's accept count, as its sibling already does.
  - `AConversationTheTrayHomeBackendDoesNotHostIsRefusedAndNeverWritten` no longer races a 2 s test transport budget against a responsive stand-in under load. The stalled-backend tests get a frozen clock and a short budget, and a separate test checks the production budget against the caller timeout.

  Test-only; no product change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `release-readiness`: "Installed-package acceptance" states how the previous public release is chosen as the CI baseline.
- `repository-agent-workflow`: a new requirement that each change's branch passes Validate before it is merged.

## Impact

- `.agents/workflows/openspec-delegation.md` (Commits). Both clients read this one file.
- `.github/workflows/validate.yml` (the "Previous published baseline" step). The Release workflow reuses Validate, so the tag run gets the same selection.
- `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs`.
- `docs/releases.md` or `docs/development.md`, only where they describe the baseline or the merge flow.
- No product code, no user data, no provider settings.

Out of scope:
- `SwitchProcessTests` fails locally when ignored `win-x64` publish output from `package.ps1` is in the build folder. It was seen twice during 0.2.0, and CI is unaffected because it tests before packaging. This stays a known local limitation: run tests before packaging.
