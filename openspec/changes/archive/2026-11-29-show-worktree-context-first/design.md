# Design

## Context

See `proposal.md` for the motivation. Today's shared presentation code:
- `GitContext.ToString()` (`Core/GitContext.cs`) renders `branch: X  worktree: Y`. Its users:
  - the Claude Code footer chip (`Providers/StatusLine.Render`);
  - the tray strip;
  - the Sessions overview (`Tray/OverviewForm`).
- `SessionPresentation.Title(name, git)` renders `name | branch | worktree: Y` for managed tab titles.
- `SessionPresentation.CodexName(name, git)` renders `name | worktree: Y`, capped at 100 characters, with the worktree capped at 40. The branch is left to Codex's native `git-branch` footer field, which setup enables once in `tui.status_line` (`Setup/CodexFooterSettings`).
- Most callers read the working checkout through `identity.Checkout(session.Directory)`:
  - `StatusLineReader`, `TerminalTitlePump`, `NativeNamePump`, `CodexNameService` and `SessionCatalog`.
  - The exception is the immediate title write in `Hosts/TerminalTitleService.cs:109`, which reads `session.Directory`.

The installed trial on 2026-11-29 (`simplify-c-session-identity`, task 5.3) gave the observed footers quoted in the proposal.

**Precondition:** `simplify-c-session-identity` is archived first. It rewrites the same requirement, and this delta is based on its text.

## Goals / Non-Goals

**Goals:**
- One shared order, worktree before branch, on every surface.
- A Codex name that names the correct branch when the process folder and the working checkout are on different branches.

**Non-Goals:**
- Changing or hiding Codex's native folder and `git-branch` fields per session. Setup configures them globally, so this isn't possible per session.
- Changing how the working checkout is chosen.
- Removing the duplicate when the worktree and branch names are equal. That's rare enough in the user's naming not to warrant a rule.

## Decisions

### 1. Order lives in the two shared renderers

- `GitContext.ToString()` emits `worktree: Y` first, then `branch: X`.
- `SessionPresentation.Title` emits `name | worktree: Y | X`.
- No caller builds its own order, so every surface follows automatically.
- `StripPreview` sample text is updated to match.

Alternative: a per-surface order option. Rejected, because the user wants one order everywhere.

### 2. Codex carries the branch only when the native field is wrong

- `SessionPresentation.CodexName(name, working, process)` takes the Git context of the process folder as well.
- When `working.Branch` differs from `process.Branch`, the suffix becomes ` | worktree: Y | branch: X`. With no linked worktree it is ` | branch: X`. Otherwise the suffix stays ` | worktree: Y`.
- The worktree and the branch are each capped at 40 characters, and the whole suffix is capped at 80 so the name keeps at least 20 characters. The name is shortened first, then the suffix, so the result stays within 100. (The two separators make a 40 + 40 suffix 105 characters, so the per-part caps alone can't hold the limit.)
- The adapter callers (`CodexNameService.Sync` via `NativeNamePump`, and `SessionCatalog`) read the process folder's context through the same `CheckoutCache` or `GitReader` they already use, so there is no new Git command per tick on a cache hit.

The condition compares branches, not paths. Git won't check out one branch in two worktrees, so a different working tree almost always means a different branch. A detached HEAD shows a short commit on both sides and compares the same way. When the branches match, the native field is correct, and adding the branch would only duplicate it.

Alternative: always include the branch in the Codex name. Rejected, because it duplicates the native field for the common case of a session launched in its own worktree, and it uses up the 100-character name budget.

### 3. The first tab-title write reads the working checkout

`TerminalTitleService` uses `identity.Checkout(session.Directory)` like `TerminalTitlePump`. That removes a brief flash of the launch checkout's branch in a worktree session's tab.

## Risks / Trade-offs

- **[Trade-off] The Codex footer still shows two branches when the checkouts differ:** the correct one in the name, and the process folder's in the native field. → Accepted, and documented as a known limitation. The name puts the working branch next to the worktree, so the pair reads correctly.
- **[Risk] Tests and the field-acceptance tool expect the old order.** → Unit tests are updated with the new text. The field-acceptance badge check uses `Contains` for each part, so it is independent of order.
- **[Risk] A long change name loses characters to the branch in the Codex name.** → The name is shortened before the context, which matches today's rule for the worktree.

## Migration Plan

No user action. Presentation updates on the next refresh after the dev build or release is installed.
