# Tasks

## 1. Placeholder classification

- [x] 1.1 In the shared adoption step that `CaptureConsumer` and `HookIngestor` both call, classify a capture as a placeholder (after promotion and `Reconcile`: no agent process, and evidence mode not `SharedBackend`). Give it the identifier `NativeAdoption.SharedId(provider, sessionId)` for both providers, replacing a random GUID or a shared-shaped identifier (design decision 1). Add the optional placeholder field to `Observation` and set it there. Verify with unit tests over captures from the current producer and from 0.1.11-shaped captures:
  - a Claude plain capture with a GUID and no process;
  - a Codex `Unknown` no-process capture with and without `BELLTOWER_ATTACHMENT`;
  Each yields the same session-derived placeholder identifier on every hook of its conversation. A proven shared-backend capture is not a placeholder. A Claude Bell Tower capture with no process is not a placeholder either (design decision 1, amended 2026-11-27): it keeps its launch identifier, its launch palette and its launch-shell ending, and the existing pre-launch presentation and launch tests pass unchanged with a process-less agent.
- [x] 1.2 In `AttachmentCapture`, use the session-derived identifier instead of `Guid.NewGuid()` when there is no process and no launch identifier. Verify with a test that two process-less captures of one Claude session produce one identifier and one attachment file, and that two sessions produce two.

## 2. Binding rule in the reducer

- [x] 2.1 Implement the binding table of design decision 2 in `SessionReducer.Apply`:
  - placeholder to direct upgrades the session and keeps waits, episode, turn, operations, approval memory and `ApprovalRevision`;
  - direct to placeholder applies the event under the current attachment;
  - a shared backend or a different direct attachment keeps today's rule;
  - an observation without the placeholder field replays with today's rule.

  Verify with Core tests, matched for Claude Code and Codex, covering every row, including:
  - an open permission wait from before the upgrade that is still shown and resolved after it;
  - a late upgrade;
  - an ended session;
  - journal replay of old and new observations giving the same state as the live run.
- [x] 2.2 Verify end to end through both ingestion paths (`CaptureConsumer` with spooled envelopes, and `HookIngestor`) that each spec scenario of "Recoverable attachment health" and "Conversation and running attachment identity" holds for both providers. That includes "Unproven launch evidence" (a nested agent that inherits `att-` upgrades only to its own `OwnId`) and "Mixed providers with process-less starts" (Claude Code and Codex, Bell Tower and plain, at once).

## 3. Launch presentation at upgrade

- [x] 3.1 When a Bell Tower launch upgrades a placeholder session, apply the launch name, change and palette once, under the identity lock, with the guards of design decision 3 (`ManualName` unset, change origin not `user`, palette still the derived one, tracked by the new optional palette-origin marker; an identity without the marker keeps its palette). Verify with tests for Claude Code and Codex:
  - the upgraded session shows the launch name, change and palette;
  - a session the user renamed, or whose change the user set before the upgrade, keeps the user's values;
  - a plain upgrade applies no launch values;
  - a second identified hook does not apply them again.

## 4. Diagnostics and documentation

- [x] 4.1 Make doctor and the session diagnostics describe a placeholder (mode `Unknown`, no process) as "agent process not yet identified", separately from the shared-backend wording. Update the capability matrix entry for the ANALYSIS-265 known regression to the repaired behavior for both providers. Verify with the existing doctor and matrix tests updated for both providers.
- [x] 4.2 Update the docs:
  - `docs/architecture.md`: the identity and adoption description;
  - `docs/distribution-validation.md`: remove the null-process checks from the expected-failure list;
  - `docs/follow-ups.md`: re-scope ANALYSIS-100 as provider home per session, and note ANALYSIS-242 and -265 as resolved by this change;
  - a pending release-notes entry, in the place where unreleased changes are collected (or in the change's evidence if there is none), for whichever release first includes the fix: the fix itself, that an open affected conversation recovers at its next identified hook, and that no setup rerun is needed for this fix.

  Verify that the docs match the implemented rule and name both providers.

## 5. Field acceptance harness

- [x] 5.1 In `tools/BellTower.FieldAcceptance`, change the `faults-and-rollback` heal and ghost-plain checks for the candidate from expected failure to required pass, for Claude Code and Codex. Heal must reach one session with an applied `PreToolUse` and `PermissionRequest` wait from the identified process. Ghost-plain must keep one attachment identifier and one wait. Keep the 0.1.9 phase expectations as they are. Verify by running the `faults-and-rollback` scenario once and recording the result (one run per check).

## 6. Acceptance

- [x] 6.1 Run the Release build, the full .NET suite, format verification and `openspec validate fix-null-process-hook-identity --strict`, and record the results.
- [x] 6.2 One QA review and one code-analyzer review of the stable implementation target. Resolve blocking findings and record suggestions as deferred.
- [x] 6.3 Installed check on a dev build, with user authorization: start a Bell Tower launched Codex conversation and a plain Claude Code conversation at the same time, and use one permission prompt in each to confirm that the waits appear and clear. Record the result, or Not performed. The null-process start itself is only reproducible in the harness, so this check covers regression in the normal path.

  Result (2026-11-28): passed on dev build `0.1.9034` (commit `6033dac` plus the uncommitted implementation). A Bell Tower-launched Codex conversation and a plain Claude Code conversation ran at the same time; each showed its permission wait on its own chip, and each chip cleared after approval. The Codex launch name and color were shown. Installed native trial observed by the user.
