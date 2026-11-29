# Tasks

Read first: `proposal.md`, `design.md`, the delta spec and `.agents/roles/project-facts.md` ("Scope of robustness" and "Tests"). Before starting, check that `simplify-c-session-identity` is archived on the base branch (`openspec/changes/simplify-c-session-identity` no longer exists). If it isn't, stop and report.

## 1. Shared order

- [x] 1.1 Put the worktree before the branch in `GitContext.ToString` and `SessionPresentation.Title`, and update `StripPreview` (design decision 1). Verify with one theory over Claude Code and Codex that the footer chip, the strip, the overview and the tab title render `worktree: Y` before the branch, and that a session with no linked worktree shows only the branch.
- [x] 1.2 Make the immediate tab-title write in `TerminalTitleService` read the working checkout (design decision 3). Verify with a test that a session whose working checkout is a worktree gets that worktree's context in its first title write.

## 2. Codex working branch

- [x] 2.1 Extend `SessionPresentation.CodexName` with the process folder's Git context. Pass it from `CodexNameService` and `SessionCatalog` through the existing checkout cache or reader (design decision 2). Verify with tests:
  - different branches give `name | worktree: Y | branch: X`;
  - the same branch keeps `name | worktree: Y`;
  - a working checkout without a linked worktree on a different branch gives `name | branch: X`;
  - the result stays within 100 characters with a long name, worktree and branch;
  - the stored name and the association are unchanged.

## 3. Docs

- [x] 3.1 Update `docs/session-identity.md` (the order, and the Codex branch rule) and `docs/compatibility.md` (the Codex footer row, plus a known limitation: Codex's native folder and `git-branch` fields describe the process folder). Verify that both providers are named and that the examples use the new order.

## 4. Acceptance

- [x] 4.1 Run the Release build, the full .NET suite, the VS Code tests, format verification and `openspec validate show-worktree-context-first --strict`, and record the results.
- [x] 4.2 One QA review and one code-analyzer review of the stable implementation target. Fix blocking findings, and record suggestions as deferred.
- [x] 4.3 Installed check with the user's explicit authorization, on a dev build of this change. Start a Claude Code session and a Codex session in the main checkout, then have each work in its own worktree on a change.
  - Confirm that each chip and tab title shows the worktree before the branch.
  - Confirm that the Codex name shows its worktree's branch.

  Record the result, or "Not performed".

  Result (2026-11-29, dev build 0.1.9056): Claude Code passed, observed by the user. Codex: not performed; the user limited the check to Claude Code because no Codex usage was available. Codex remains unverified in an installed session.
