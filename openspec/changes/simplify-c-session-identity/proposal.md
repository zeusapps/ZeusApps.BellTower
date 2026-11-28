# Proposal

## Why

Session identity carries three kinds of complexity that the single user doesn't need:
- **Legacy change tiers.** A change chosen by builds before 0.1.9 is kept as weak evidence "for rollback" and reclassified when "an older build after a rollback" rewrites it.
- **Fork inheritance.** A forked conversation proves its parent from the transcript and inherits the parent's name, change and work once, with copied-prefix boundaries and branch-invalidation inheritance.
- **Branch switches inside a session.** A history floor discards evidence from before the switch, and a "retained" checkout with its own persisted token and release rules keeps the worktree after the switch.

The user decided on 2026-11-28:
- Forks are rarely used.
- Automatic change association from history and worktree resolution are important. The user starts a new session per change (explore, then apply), never uses `-Change`, and works on several changes in parallel worktrees.
- Moving to a successor change in the same session should still work, but it's rare.

This is change 3 of 4. It requires `simplify-b-compatibility-layers` to be implemented first, because both changes touch `SessionIdentity`, `IdentityStore` and the reducer's inputs. The decisions are recorded in `docs/handoffs/post-0.1.11-handoff.md`, section F (Area 2), and in `.agents/roles/project-facts.md`, "Scope of robustness".

## What Changes

- **Remove the legacy change tiers.** `legacy-selection`, `legacy-superseded`, the reclassification of a `Change` rewritten by an older build, and `ChangeSourceValue`. A stored change is a user pin, a launch value or nothing; automatic work lives in the work fields. Also remove the unread legacy role field in `SessionIdentity`.
- **Remove fork inheritance.** `IdentityInheritance`, the fork paths of the history reader (`forkedFrom`, `forked_from_id`, the Codex copied-prefix boundary), `ForkParent`, `ForkInheritedFrom`, `ForkBoundaryOffset` and the `(fork)` title rule.
  - A fork becomes an ordinary new conversation, with its own color.
  - Its name follows the normal rules, so a Claude fork's native title such as "`<parent title>` (fork)" is shown as its title.
  - It usually shows the parent's change, because its transcript starts with the parent's copied records and the normal history rules read them.
- **Remove the handling for branch switches inside a session.** The history floor (`WorkFloorAt`), the invalidation of branch-bound work, and the retained checkout (`RetainedAsync`, `RetainedCheckout`, `Release`, the persisted `Retained` source token).
  - The rule becomes: **the newest strong work evidence wins**.
  - A branch switch refreshes the displayed Git context, and doesn't by itself clear the work association or move the checkout.
- **Keep:**
  - work evidence from history and live hooks, with weak and strong tiers;
  - the checkout order: user pin, verified provider cwd, the only worktree that holds the change, launch;
  - recovery of identity from history on registration and resume, which also rebuilds the change after a monitoring-state reset;
  - native titles and the "Use Bell Tower name" control.
- **Tests:** delete the tests of removed code (fork, legacy-tier, branch-floor and retained-checkout tests), and apply the "Tests" rules in `.agents/roles/project-facts.md` to the remaining identity, history and checkout tests.

Known limitations, each a one-line entry in `docs/compatibility.md`:
- If a forked conversation's parent switched branches before the fork, the fork can briefly show an outdated change from the copied history.
- Between finishing one change and first touching the next in the same session, the chip still shows the previous change.

Out of scope: hook tray start and doctor wording (`simplify-d`).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-identity`:
  - identity data from earlier builds is no longer reclassified;
  - Git branch and worktree context has no retained checkout;
  - a branch switch no longer invalidates work evidence (the newest strong evidence wins).
- `release-readiness`: the fork-time identity parity gap is closed by removing fork inheritance for both providers.

## Impact

- **Code:**
  - `src/BellTower/Core`: `ChangeOrigin`, `SessionIdentity`, `IdentityInheritance` (removed), `HistoryState`, `WorkPolicy`, `CheckoutPolicy`;
  - `src/BellTower/Sessions/IdentityHistoryReader.cs` and `IdentityResolver.cs`;
  - `src/BellTower/IO/IdentityStore.cs` and `IdentityPresentationStore.cs`;
  - the `list` output (`CheckoutPolicy.Describe`).
- **Tests:** `IdentityRecoveryPolicyTests` (fork, legacy and branch-floor parts), `IdentityHistoryTests`, `CheckoutResolutionTests`, and the work-evidence tests.
- **Docs:**
  - `docs/session-identity.md`;
  - `docs/compatibility.md`: the "Fork, clear and resume" row, the history native-title row and the two new limitations;
  - `docs/follow-ups.md`: entries about forks and branch invalidation.
- **User-visible:**
  - A stored automatic change from before 0.1.9 is no longer shown; the next work evidence sets the change again.
  - Forks and branch switches behave as described above.
- **Both clients:** every rule is shared. Claude Code and Codex fork paths are removed together, and the tests stay matched.
