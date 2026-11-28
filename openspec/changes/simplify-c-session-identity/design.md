# Design

## Context

See `proposal.md` for the motivation and the user's workflow. The rules are in `.agents/roles/project-facts.md`, "Scope of robustness" and "Tests". The inventory is in `docs/handoffs/post-0.1.11-handoff.md`, section F, items 2.1 to 2.5.

**Precondition:** `simplify-b-compatibility-layers` is implemented. After it:
- `SessionIdentity` keeps `[JsonExtensionData]`, so unknown stored fields survive;
- monitoring state may reset on a version switch, and history recovery rebuilds the change.

**How identity works, at `main` `1c3c499`:**
- `IdentityHistoryReader` (432 lines) reads provider transcripts with two cursors: a backward walk of older chunks, plus following the tail. It harvests native titles, work calls and their results, and fork evidence.
- `WorkPolicy.Apply` merges `WorkEvidence` into `SessionIdentity`: weak only fills an empty association, strong replaces weak or older strong. History never overrides newer live work, and older history never overrides newer history.
- `IdentityResolver` chooses the checkout through `CheckoutPolicy.Choose`, in the order pin > verified provider cwd > unique work mapping > retained > launch, and applies `CheckoutPolicy.ApplyBranch`. A branch change in the same checkout invalidates branch-bound work and raises `WorkFloorAt`.

**The removed concepts and where they live:**

| Concept | Files |
| --- | --- |
| Legacy change tiers | `Core/ChangeOrigin.cs` (`LegacySelection`, `Superseded`, `Legacy`, `Supersede`, reclassification); `SessionIdentity.cs:11-15,77-80` (`ChangeSourceValue`, the legacy role); `WorkPolicy.cs:21-24,51`; `IO/IdentityStore.cs:73`; `IO/IdentityPresentationStore.cs:23` |
| Fork inheritance | `Core/IdentityInheritance.cs`; `SessionIdentity.cs:39-43`; `HistoryState.cs:31-32`; `Sessions/IdentityHistoryReader.cs` (`ForkSuffix`, `Harvest.ForkParent`, `ForkBoundary`, the first-line proof, the parent lookup at `:114-115`, the fork entries in `Capabilities`) |
| Branch switches inside a session | `SessionIdentity.WorkFloorAt` and `WorkBranch`; `WorkPolicy.cs:16-18` (the floor); `CheckoutPolicy.cs:15-35,72-99` (`Retained`, `RetainedLabel`, `Describe`, `Release`, `ApplyBranch`, `RetainedCheckout`); `Sessions/IdentityResolver.cs:36-38,52-62,68-83` (`RetainedAsync`, the retain decision); the callers of `WorkClear` with a branch scope |

## Goals / Non-Goals

**Goals:** one work rule ("the newest strong evidence wins"), one checkout order without a retained tier, and no fork-specific identity path, for both providers.

**Non-Goals:**
- Changing which tool calls count as work evidence (`OpenSpecSelectionReader`, `WorkClassifier`).
- Changing native titles, "Use Bell Tower name", palettes or presentation.
- Rewriting the history reader's cursor model. It stays, apart from the removed fork paths.

## Decisions

### 1. A stored change is a pin or a launch value

`ChangeOrigin` keeps only `user` and `launch`. Remove:
- `LegacySelection`, `Superseded`, `IsLegacySelection`, `Legacy`, `Supersede` and the classify-once and reclassify logic;
- `ChangeSourceValue`;
- the legacy role field.

`SessionIdentity.WorkSubject` becomes `PinnedChange ?? ActiveWork`. `WorkPolicy.Apply` loses the legacy-selection guard and the `Supersede` call. `IdentityPresentationStore` reports `user`, `launch`, `work` or `fallback`.

A stored `Change` without a recognizable origin, for example written before 0.1.9, is treated as no pin. The next work evidence sets the change.

### 2. A fork is a new conversation

- Delete `IdentityInheritance`, the fork fields and the fork handling of the history reader. That includes the backward search for the first-line `session_meta.forked_from_id` proof, the Claude `forkedFrom` harvesting, the copied-prefix boundary and `ForkSuffix`.
- The reader treats every record of a transcript as that conversation's own. A Claude fork's custom-title record therefore counts as an explicit native title, like any other.
- Remove the fork entries from `IdentityHistoryReader.Capabilities`. (`simplify-d` shortens that text further.)

Alternative considered: keep only the `(fork)` title rule so a fork doesn't show the suffix. Rejected. It's the last piece of fork-specific policy, and the user doesn't fork in practice.

### 3. The newest strong evidence wins, and a branch change only refreshes context

- Remove `WorkFloorAt`, the floor check in `WorkPolicy.Apply` and `WorkBranch` binding.
- `CheckoutPolicy.ApplyBranch` keeps only the branch observation (`ObservedBranch`, for display and ticket matching). It never clears work.
- Remove the `Retained` tier from `CheckoutPolicy.Choose` (pin > verified provider cwd > unique work mapping > launch), along with `RetainedCheckout`, `Release`, `RetainedLabel` and `Describe`'s retained case.
- Remove `IdentityResolver.RetainedAsync` and the retain decision in `RefreshAsync`.
- A stored `CheckoutSource` of `retained` is read as `launch`.
- `WorkClear` keeps the scopes that still have callers, such as an explicit reset and a history rebind to a different transcript. Remove the branch scope.

**Why this is enough for the successor case:** proposing or applying change B creates strong evidence newer than A's, so the association becomes B. The ordering guards between history and live evidence that already exist (by offset and time) keep A from returning after a tray restart.

**What the checkout does after a branch switch:** with worktrees, the checkout comes from the verified provider cwd or the worktree that holds the change, so it's unaffected. In the main checkout, it stays the launch checkout.

### 4. Tests

Apply the "Tests" rules.
- **Delete:**
  - the fork tests in `IdentityRecoveryPolicyTests` (about lines 96-200 and 701-1071 at `1c3c499`);
  - the legacy-tier tests (about 490-700);
  - the branch-floor tests (about 312-430), and the retained-checkout tests in `CheckoutResolutionTests`.
- **Merge** the remaining history, work and checkout tests into one test per behavior, with Claude Code and Codex as theory data.
- **Add** one test per new scenario:
  - a fork is a new session that resolves its change from the copied history;
  - a branch switch keeps A until B's evidence arrives;
  - recovery after a monitoring reset picks the newest strong evidence.

## Risks / Trade-offs

- **[Trade-off] A Claude fork shows "`<parent title>` (fork)" as its name.** → Accepted. The user can rename it.
- **[Trade-off] After a branch switch the chip shows the previous change until new evidence arrives.** → Accepted. One-line limitation.
- **[Risk] A stored pre-0.1.9 automatic `Change` disappears from a long-lived identity.** → The next work evidence restores the association. Doctor's identity source shows `work` or `fallback` honestly.
- **[Risk] Removing the history floor lets old history re-derive a change from before the switch after a restart.** → Only if no newer strong evidence exists. That's the same window as the accepted limitation.

## Migration Plan

No user action. Stored fork fields, `WorkFloorAt`, `ChangeSourceValue`, the legacy role and a `retained` checkout source are ignored on read and dropped on the next save.
