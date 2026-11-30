# Proposal

## Why

Starting a stopped tray from a hook is convenient, and the user wants to keep it (decision of 2026-11-28). But it carries a second start route and several safeguards for cases the single user doesn't hit:
- an on-demand scheduled task as a fallback, which setup creates and doctor reports;
- a user-stop record tied to the linked UAC token;
- the tray checking its own job and recording a refusal;
- bucketed attempt locks;
- strict validation of the launcher record.

Separately:
- doctor's output repeats long evidence text from `docs/compatibility.md`, which every change has to keep in sync in code, docs and pinned tests;
- a few dead members remain (ANALYSIS-005 and -006 of `fix-null-process-hook-identity`);
- the field-acceptance harness still has a second hook benchmark, a byte-level snapshot of the real installation, and elaborate Ctrl+C run control;
- some historical handoff docs are stale.

This is change 4 of 4. It requires `simplify-c-session-identity` to be implemented first, because it shortens text that changes B and C have already edited. The decisions are recorded in `docs/handoffs/post-0.1.11-handoff.md`, section F (item 5.6, Area 7 and the rest of Area 6), and in `.agents/roles/project-facts.md`, "Scope of robustness".

## What Changes

- **Hook tray start keeps one route:** the explorer-parent start, with its non-elevated token and its scrubbed environment.
  - **Removed:** the scheduled-task fallback (`HookStartTask`, its route in doctor, and its creation by setup). Setup still deletes a task left by an earlier version.
  - **Removed:** the tray's own job check and its refusal record (`TrayJobGuard`, `tray-job.txt`).
  - **User stop:** becomes the current sign-in's logon session recorded by **Exit**, and is cleared by `bell-tower start` or a new sign-in. There's no linked-token mapping. Known limitation: after **Exit** from an elevated terminal, a later hook may start the tray again.
  - **Attempts:** one `last-attempt` timestamp with a 30-second retry replaces the bucketed lock files. The tray-instance mutex still guarantees one tray.
  - **Launcher record:** accepted when it's an absolute path to an existing `bell-tower.exe`.
- **Doctor reports short facts.**
  - Each capability is `supported`, `unverified`, `restricted` or `unfinished`, with a short reason.
  - The evidence text (versions, fixtures, probes, limitations) lives only in `docs/compatibility.md`.
  - This applies to `CapabilityMatrix`, `IdentityHistoryReader.Capabilities` and the descriptive paragraphs in `DiagnosticsReporter`, and to the tests that pin that text.
- **Dead code:**
  - remove `LossPredicates.FreshIdLoss` and `ProviderModel.UnclassifiedStartupFailsClosed`, which are used only by their own tests;
  - remove the unused `bool` return of `IdentityStore.ApplyLaunchAtUpgrade` and the repeated check in `NativeAdoption.AsPlaceholder`;
  - use `IdentityPath` in the three places that build the identity path themselves.
- **Harness:**
  - Remove `tools/BellTower.Ingress.Bench`; the `packaged-hook-benchmark` scenario stays.
  - Remove `ProductionSnapshot` and its tests; `ProductionGuard` and `LeftoverSweep` stay.
  - Simplify the run control: Ctrl+C stops the run and cleans up the instances.
- **Docs:**
  - delete `docs/handoffs/next-release-plan.md` and `docs/handoffs/claude-field-reports-0.1.8.md`;
  - remove the 0.1.8 history from `docs/distribution-validation.md`;
  - delete `docs/follow-ups.md` entries whose code is gone;
  - update `docs/hook-ingress.md` for the single start route.
- **Tests:** delete the tests of removed code, and apply the "Tests" rules in `.agents/roles/project-facts.md` to the remaining hook-start and diagnostics tests.

Out of scope: `ProviderHookProbe`. The `standalone-setup` spec requires setup to verify each hook command through the provider's real hook shell, and the probe is how it does that.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-tracking`: "Hook tray start from the user's shell" loses the scheduled-task fallback and the tray's job check, and its user stop is simplified.

## Impact

- **Code:**
  - `src/BellTower.Protocol`: `HookTrayStart`, `HookStartTask` (removed), `TrayProcess`, `DesktopShell` (unchanged apart from callers);
  - `src/BellTower/Setup`: `HookStartTaskSetup`, reduced to removing a leftover task, and `IntegrationSetup`;
  - `src/BellTower/Tray`: `TrayHost`, and `TrayJobGuard` (removed);
  - `src/BellTower/Diagnostics`: `HookStartReporter`, `CapabilityMatrix`, `DiagnosticsReporter`, and the other reporters with prose;
  - `src/BellTower/Sessions/IdentityHistoryReader.cs` (`Capabilities`);
  - the dead members listed above.
- **Tests:** `HookTrayStartTests`, the diagnostics tests that pin text, `RunControlTests`, `ProductionSnapshotTests`, and the tests of the dead members.
- **Tools:** `tools/BellTower.Ingress.Bench` (removed) and `tools/BellTower.FieldAcceptance` (isolation and run control).
- **Docs:** `docs/hook-ingress.md`, `docs/compatibility.md`, `docs/distribution-validation.md`, `docs/follow-ups.md`, and the two deleted handoffs.
- **User-visible:**
  - If explorer can't be verified, no tray starts until the next hook or a manual start.
  - Doctor's output is shorter.
- **Both clients:** hook start is shared code and behaves identically for Claude Code and Codex.
