# Project profile

## Product

Bell Tower is a personal Windows tray app that alerts when Claude Code or Codex needs attention in VS Code terminals or Windows Terminal. One user runs it.

## Commands

- Restore: `dotnet restore --locked-mode`. `vscode/` has no packages to restore.
- Build: `dotnet build -c Release --no-restore`
- Tests: `dotnet test -c Release --no-build --no-restore`
- Interface tests (VS Code extension): `node --test vscode/service.test.js vscode/focus.test.js`
- Format (developer): on a dirty tree run `dotnet format ZeusApps.BellTower.slnx --no-restore --include <your changed files>`. Use `./scripts/format.ps1` (whole solution) only on a clean tree or when the assignment covers the whole solution.
- Format (reviewers): only verify-only commands; reviewers never run the mutating formatter.
  - Whole solution: `./scripts/format.ps1 -Verify`. Use it when the tree is clean or the assignment covers the whole solution.
  - Dirty tree: `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <changed files>` for the files in your review target, so unrelated pending edits do not fail your check. Report any failure outside your target as unrelated; do not fix it.

## Layout

- Product code is under `src/` (`BellTower`, `BellTower.Distribution`, `BellTower.Ingress`, `BellTower.Launcher`, `BellTower.Protocol`); xUnit tests are under `tests/BellTower.Tests`.
- `vscode/`: the VS Code extension. This is an interface. Its tests are in `vscode/*.test.js`.
- Layer responsibilities (`Core`, `IO`, `Providers`, `Sessions`, `Hosts`, `Tray`, `Setup`, `Integration/BellTower.psm1`, `Diagnostics`) and style rules are in [docs/development.md](../docs/development.md). Follow and judge against it; do not restate it. When it changes, check that this file still agrees.
- Claude Code and Codex parity: provider-specific behavior goes only in the provider adapters: `Providers`, `Setup/ProviderSettingsEditor`, `Integration/BellTower.psm1` and `Sessions/*Name*`. Shared policy stays in `Core`. Every product feature or fix supports both clients, as `AGENTS.md` says. Reviewers report a per-provider copy of one policy, and a parity gap with no verified restriction.

## Product rules

- Claude Code and Codex parity, as [AGENTS.md](../AGENTS.md) says: every product feature or fix supports both clients unless a verified hard provider restriction exists. The acceptance of each product change names a matched scenario for Claude Code and for Codex, and the mixed case: sessions of both clients at the same time. Agent sessions that work on Bell Tower keep their own Bell Tower identity and attention state, also while their subagents run. A break of this state is a finding of the change.
- No standing roadmap and no list of ideas. A new idea starts with OpenSpec explore (`/opsx:explore` in Claude Code); the PM offers that instead of noting the idea. For a set of changes that belong together, the user and the PM write a roadmap for that effort, `docs/roadmaps/<effort>.md`, and each step becomes its own change. The next step comes from the open changes (`openspec list`) and the roadmap of the current effort; with neither, the PM asks the user.
- The follow-up list is `docs/follow-ups.md`. When a change closes, the PM adds a section for the change there, with each deferred finding and a link to the ledger.

## Scope of robustness

Bell Tower has one user, who runs dev builds locally and released versions on other machines. Rate findings and fixes by their effect on that use, and prefer the simplest fix.

What is supported:

- The current version and the newest installed stable release side by side, and switching between installed versions, in particular back to the stable release, to troubleshoot. Older dev builds are not kept: a dev-build problem is fixed by installing a new dev build.
- Installing or switching from inside a running Claude Code or Codex session while other sessions keep running. The session that drives the switch must not break, and sessions started before the switch keep alerting.
- A failed switch leaves the previous version selected and running.

What is not supported, so add no code for it and raise no findings about it:

- Monitoring state surviving a switch. A tray may forget live session state and rebuild it from the next hooks and the transcripts. The user's own data (configuration, manual names, pinned colors, setup ownership records) must survive a switch in either direction.
- Producers, record formats or protocol versions older than the installed versions.
- Rollback as a separate transaction, interrupted-switch recovery, and edge cases the user does not hit. A rare or manual-only path gets a one-line known limitation, not code.

## Tests

- Test rules:
  - One test per behavior. Do not test the same policy again through another layer (store, CLI, process).
  - Claude Code and Codex parity is one `[Theory]` over the provider, not twin tests. Add a mixed-provider test only where both clients share state that can interfere.
  - Start real processes only for OS integration (launch, tray start, jobs, pipes). Test policy without processes.
  - No wall-clock budgets: inject a clock or time provider.
  - No tests for removed paths or documented limitations.
  - A review does not request tests for suggestions. A new test needs an acceptance criterion, and a gap in test coverage alone is not a reason for a fix round.
- Functional checks for QA: the checks in `docs/development.md` for the changed area. Use an isolated `--data-dir` or `BELLTOWER_DATA_DIR`, fake providers and silent audio (see Safety). Record a check that needs the live install or a real client session as not performed. The PM asks the user for it at gate B.
- Residue patterns: `TODO(review)`, `FIXME`, `manual test:`, `lorem ipsum`
- Screenshots: none. QA records what it saw in words, and takes a screenshot only when a finding needs one.

## Safety

- Never run `bell-tower setup --desktop --apply`, `exit`, `toggle-voice`, or sound tests against the user's install.
- Never use the default `%LOCALAPPDATA%\ZeusApps.BellTower` data directory; always pass `--data-dir` or set `BELLTOWER_DATA_DIR` to a disposable location.
- Never stop the tray app or the user's agent sessions.
- Never edit provider settings in the user profile (`~/.claude`, `~/.codex`) or other personal configuration.
- Never replay real approvals, play physical audio, or send production messages.
- Use isolated data and settings, fake providers, and silent audio sinks.
- Your inspection must not change or take over the main session's OpenSpec association or selection.
- Fetch current primary library or API documentation through the repository documentation workflow when you depend on it.

## Settings and extensions

```json
{
  "addons": [],
  "platforms": [
    { "name": "Windows", "checks": ["build", "tests", "interface tests", "format check"] }
  ],
  "clients": ["claude-code", "codex"],
  "commits": { "defaultBranch": "main", "ciCheck": "Validate" },
  "skills": [
    { "name": "install-dev-build", "when": "The user wants to try a change before gate B. Installing needs the user's approval." }
  ],
  "review": { "groups": [], "final": ["qa", "code-analyzer"] },
  "models": {
    "developer": "sonnet",
    "qa": "sonnet",
    "code-analyzer": { "model": "sonnet", "effort": "high" },
    "overrides": "ask"
  }
}
```
