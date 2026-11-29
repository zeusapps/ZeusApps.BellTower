# Tasks

Read first: `proposal.md`, `design.md`, the delta specs, and `.agents/roles/project-facts.md` ("Scope of robustness" and "Tests"). This is change 3 of 4. Before starting, check that `simplify-b-compatibility-layers` is implemented on the base branch (`AttachmentEvidence.IsUnusableRevision` no longer exists). If it isn't, stop and report.

## 1. Stored change and legacy fields

- [x] 1.1 Reduce `ChangeOrigin` to `user` and `launch`, remove `ChangeSourceValue` and the legacy role field, and make `WorkSubject` be `PinnedChange ?? ActiveWork`. Update `WorkPolicy.Apply`, `IdentityStore` and `IdentityPresentationStore` (design decision 1). Verify with tests, one theory over Claude Code and Codex:
  - a user pin and a launch change win over work;
  - a stored change with no origin is not shown as a pin;
  - work evidence then sets the change.

## 2. Forks

- [x] 2.1 Remove `IdentityInheritance`, the fork fields in `SessionIdentity` and `HistoryState`, and the fork handling in `IdentityHistoryReader`, including `ForkSuffix` and the fork entries in `Capabilities` (design decision 2). Verify with one theory over the provider that a forked transcript fixture becomes its own session with its own palette, and that it resolves the change of the copied work records.

## 3. Branch switches and checkout

- [x] 3.1 Remove `WorkFloorAt`, `WorkBranch` binding and the branch scope of `WorkClear`. Reduce `ApplyBranch` to observing the branch, and remove the `Retained` tier, `RetainedCheckout`, `Release`, `RetainedLabel`, `RetainedAsync` and the retain decision. Read a stored `retained` source as `launch` (design decision 3). Verify with theories over the provider:
  - a branch switch after work on A keeps A until B's evidence arrives, then shows B;
  - a worktree session keeps its checkout across the switch;
  - recovery after an empty monitoring state picks the newest strong evidence;
  - the checkout order pin > provider cwd > unique work > launch holds.

## 4. Tests and docs

- [x] 4.1 Apply the "Tests" rules to the identity, history, work and checkout tests (design decision 4). Delete the fork, legacy-tier, branch-floor and retained-checkout tests, and merge twins into theories. Verify that the suite passes, and record the line counts before and after for `tests/BellTower.Tests/Sessions`, `Core` and `Providers` in `evidence/test-size.md`.
- [x] 4.2 Update the docs:
  - `docs/session-identity.md`: the work rule, the checkout order, and forks as new conversations;
  - `docs/compatibility.md`: the "Fork, clear and resume" row, the history native-title row, and the two known limitations from the proposal;
  - `docs/follow-ups.md`: delete the entries about forks, ANALYSIS-300 and branch invalidation.

  Verify that the docs name both providers and no longer describe fork inheritance or retained checkouts.

## 5. Acceptance

- [x] 5.1 Run the Release build, the full .NET suite, the VS Code tests, format verification and `openspec validate simplify-c-session-identity --strict`, and record the results.
- [x] 5.2 One QA review and one code-analyzer review of the stable implementation target. Fix blocking findings, and record suggestions as deferred.
- [x] 5.3 Installed check with the user's explicit authorization: run a dev build of this change. In a Claude Code session and a Codex session, each in its own worktree, start with `/opsx:explore`, then propose or apply a change. Confirm that each chip shows its own change and worktree. Record the result, or "Not performed".
