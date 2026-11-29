# Proposal

## Why

The user always starts Claude Code and Codex in the main repository folder and then works in a linked worktree. The installed trial of `simplify-c-session-identity` on 2026-11-29 showed two presentation problems:
- **Order.** Context reads `branch: … worktree: …`. Which checkout a session uses is what tells parallel sessions apart, and the branch often repeats the change or worktree name. The user asked for the worktree first.
- **Codex shows the wrong branch.** Codex fills its native footer folder and `git-branch` fields from its own process folder, which stays the main checkout. A Codex session in worktree `provider-home` showed `explore-provider-home | worktree: provider-home · simplify-c-session-identity`: Bell Tower's name named the right worktree, while the native branch field named the main checkout's branch. Claude Code is unaffected, because Bell Tower renders its whole footer chip from the working checkout.

## What Changes

- **Worktree before branch, for both providers.** The shared Git context text becomes `worktree: <name>  branch: <branch>`. It's used by the Claude Code footer chip, the tray strip and the Sessions overview. The managed tab title becomes `<name> | worktree: <name> | <branch>`. The branch label alone is unchanged when there's no linked worktree.
- **Codex: the working branch in the synchronized name when the checkout differs.** When a Codex session's working checkout is on a different branch from its process folder, its synchronized name carries the working branch after the worktree: `<name> | worktree: <worktree> | branch: <branch>`. It stays within the native name limit. When the branches are the same, the native `git-branch` field is already correct, and the name stays `<name> | worktree: <worktree>` (or just the name).
- **Tab title from the working checkout everywhere.** The immediate tab-title write in `TerminalTitleService` reads Git context from the launch folder, while the title pump reads the working checkout. Both will use the working checkout, so a worktree session's tab doesn't briefly show the main checkout.
- **Known limitation:** Codex's native folder and `git-branch` fields keep showing the process folder and its branch. Bell Tower can't set them per session, because setup enables them once for every Codex session in `tui.status_line`. The synchronized name is the fallback that carries the correct context.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-identity`: "Git branch and worktree context". The worktree is shown before the branch, and a Codex session whose working checkout differs from its process folder shows the working branch in its synchronized presentation.

## Impact

- **Dependency:** `simplify-c-session-identity` rewrites the same requirement. It must be archived before this change, and this delta is written against its version.
- **Code (shared):** `src/BellTower/Core/GitContext.cs` (`ToString`), `src/BellTower/Core/SessionPresentation.cs` (`Title`, `CodexName`), `src/BellTower/Hosts/TerminalTitleService.cs` (the checkout read), `src/BellTower/Tray/StripPreview.cs`.
- **Codex adapter:** the callers of `SessionPresentation.CodexName` (`Sessions/CodexNameService.cs`, `Sessions/SessionCatalog.cs`) pass the process folder's Git context, or enough to tell whether the checkouts differ.
- **Tests:** the text expectations in `Core/PresentationTests`, `Providers/CodexNameTests`, `Providers/StatusLineFallbackTests`, `Providers/ProviderTests`, `Sessions/PresentationAgreementTests`, `Tray/StripRenderingTests`, `Hosts/WindowActivationTests` and `FieldAcceptance/SurfaceAndGateTests`.
- **Field acceptance tool:** `FiveConversationsScenario` checks the badge with `Contains`, which is independent of order. Confirm it still passes and leave it unchanged otherwise.
- **Docs:** `docs/session-identity.md` and `docs/compatibility.md` (the Codex footer row and the new known limitation).
- **User-visible:** every chip, strip row, overview row and tab title shows the worktree first. A Codex session started in the main checkout and working in a worktree shows that worktree's branch in its name.
- **Both clients:** the order and the working-checkout rule are shared. Only the Codex name's extra branch is adapter-specific, because only Codex has a native branch field that can't follow the session.
