> **Saved by the orchestrator (fallback).**
> - Reviewer: code-analyzer subagent.
> - Client: Claude Code 2.1.332, native project subagent, auto mode.
> - Model: claude-opus-5-5.
> - The client refused the reviewer's writes of this report and of `evidence/analysis-001-reducer-probes.md`. The exact refusal text was not returned; the restriction is the one documented in [Known client restrictions](../../../../docs/agent-workflow.md#known-client-restrictions).
> - Saved verbatim from the returned text on 2026-11-27. The probe evidence is in the appendix below.

```
status: done
role / client / model: code-analyzer / Claude Code (version 2.1.332 as recorded in the findings ledger; not independently observed), subagent, auto mode / claude-opus-5-5
task / finding IDs: tasks 1.1, 1.2, 2.1, 2.2, 3.1, 4.1, 4.2, 5.1 reviewed; new ANALYSIS-001 to ANALYSIS-006 (3 warnings, 3 suggestions)
changed or report paths: none written. The write of D:\Code\ZeusApps.BellTower\openspec\changes\fix-null-process-hook-identity\reports\analysis-001.md was refused, as was D:\Code\ZeusApps.BellTower\openspec\changes\fix-null-process-hook-identity\evidence\analysis-001-reducer-probes.md. The report text is inline below, with the probe evidence in its appendix.
checks: dotnet build -c Release --no-restore -> passed (0 warnings, 0 errors); dotnet test -c Release --no-build --no-restore --filter Placeholder|CapabilityMatrix|FaultInjection -> passed (130/130); dotnet format --verify-no-changes --include <the 21 changed and untracked .cs files> -> passed; disposable reducer probes outside the repository -> ran (results in the appendix); full suite -> not run (the developer ran it; proportional scope); field-acceptance harness -> not run (QA owns it); node tests -> not run (vscode/ unchanged)
target identity: before head=b187a3f baseline=b187a3f files=25 diff=07fc9657fa2b untracked=5/9594d2f9a421 (19:53:58Z, then re-run on resume at 20:06:40Z, identical); after the same summary (20:07:50Z). It matches the expected summary, with no unexpected mutation.
limitations / decisions needed: the report write was refused and the report text is inline for the orchestrator to save. Decisions needed: ANALYSIS-001 (rebinding rule for a resume hook that cannot identify the agent process); ANALYSIS-002 (correct the rollback claim, and whether a wait lost on rollback is acceptable); ANALYSIS-003 (amend the spec or schedule a follow-up for the Claude exception kept by amended decision 1).
next: orchestrator triage. ANALYSIS-001 to -003 go to the developer or the planning artifacts. QA's faults-and-rollback run should check the rollback expectation in ANALYSIS-002.
```

---

# Analysis report: fix-null-process-hook-identity / analysis-001 (implementation 002)

## Review target

- **Reviewer / role:** code-analyzer subagent / code-analyzer
- **Client / version / mode / model:** Claude Code, subagent in auto mode; version 2.1.332 as recorded in the findings ledger, not independently observed; resolved model `claude-opus-5-5`
- **Date:** 2026-11-27, 19:53Z to 20:08Z UTC (interrupted by a usage limit, then resumed)
- **Change root / assignment:** `openspec/changes/fix-null-process-hook-identity`, assignment ANALYSIS-001
- **Task and requirement references:** tasks 1.1, 1.2, 2.1, 2.2, 3.1, 4.1, 4.2, 5.1; spec requirements "Conversation and running attachment identity" and "Recoverable attachment health" (`specs/session-tracking/spec.md`); design decisions 1 (amended 2026-11-27) to 4
- **Scope and relevant neighbouring paths:** the 25 manifest paths under `src`, `tests`, `tools` and `docs`. Neighbours read:
  - `src/BellTower/Core/CausalSessionReducer.cs`
  - `src/BellTower/Core/AttachmentEvidence.cs`
  - `src/BellTower/IO/AttachmentStore.cs` (`Adopt`)
  - `src/BellTower/Core/ConversationLifecycle.cs`
  - `src/BellTower/Hosts/NavigationReasons.cs`
  - `src/BellTower/Sessions/CodexRuntimeOpener.cs`
  - `tools/BellTower.FieldAcceptance/Harness/LossPredicates.cs`
  - `v0.1.9` and `v0.1.11`: `NativeAdoption`, `HookIngestor`, `BellTower.Ingress/Program.cs`
- **Baseline commit:** `b187a3f` (branch `fix-null-process-hook-identity`)
- **Implementation identity (before):**
  - Command: `./scripts/review-identity.ps1 -Baseline b187a3f -Paths src tests tools docs`
  - HEAD `b187a3f8e388`; 20 modified and 5 untracked files
  - Tracked diff SHA-256 `07fc9657fa2b7261acdf350ade82973233694c18e390171093003d3b27762506`
  - Untracked hashes: `CaptureAdoption.cs` 8c894124…, `PlaceholderBindingTests.cs` 77ae2af4…, `PlaceholderDiagnosticsTests.cs` 823fa212…, `PlaceholderAdoptionTests.cs` 7a62395b…, `PlaceholderClassificationTests.cs` cd9cf9d7…
  - Summary: `head=b187a3f baseline=b187a3f files=25 diff=07fc9657fa2b untracked=5/9594d2f9a421`, at 19:53:58Z and again at 20:06:40Z on resume
- **Before/after identity:** after the analysis (20:07:50Z) the summary is the same line. No difference. No repository writes: only Release build outputs, which are ignored.
- **Prior reports / rechecked findings:** none. Context read: ANALYSIS-241 and -242 (`archive/2026-11-27-validate-next-release-field-acceptance/reports/analysis-013.md`), ANALYSIS-265 (`analysis-014.md`), `evidence/implementation-001.md`, `evidence/implementation-002.md`.

## Analysis performed

**1. Policy in one place (architecture and duplication).** Covers Claude and Codex.
- Method: read `CaptureAdoption.cs`, the `CaptureConsumer` and `HookIngestor` diffs, and `NativeAdoption.IsPlaceholder` and `VariesPerHook`.
- Evidence: both ingestion paths call only `Adopt`, then `Mark`, then `Identify`. They differ only in where the launch name and change come from (envelope or environment) and in the `Consume` arguments. `IsPlaceholder` has no provider branch: it uses identifier shape, ownership and mode. The provider difference comes only through `Apply`'s `MayShareBackend`, which turns a Codex capture into the shared shape. The reducer holds the binding table.
- Outcome: one shared policy with no duplicated per-provider policy. A minor point: `HookIngestor` now also forces `Ownership = "shared-runtime"` for captures that are not direct. Every such outcome already comes from `Shared()`, so this changes nothing (source observation).

**2. Trust model.** Covers Claude and Codex.
- Method: traced `Promote`, `IsPlaceholder`, `AttachmentStore.Adopt` and `Reconcile`, then the `launch` and `supersedes` computation, for these cases: nested agent, inherited variable in a shared backend, reused PID, 32-hex launch id against a random id.
- Codex: an inherited `att-` capture with no process fails closed to the shared shape and becomes a placeholder. A nested agent with a process fails `Reconcile` and gets `OwnId`, or stays on the placeholder. A shared backend has no process, so it never sets `Supersedes`. A reused PID is rejected by `ProcessIdentity` equality, which includes creation time.
- 32-hex ids: a launch id carries ownership `managed` and an old-image GUID carries `observed`, so they are told apart correctly.
- Claude: a capture with no process and an inherited variable is direct on the variable alone. See ANALYSIS-003.

**3. Upgrade correctness and replay.** Covers Claude and Codex.
- Method: read `SessionReducer.ApplyUnordered` and `CausalSessionReducer.Apply`, then ran probes 1 and 2 (appendix).
- Late, ended and replayed observations are deterministic, because the fields are stored on the observation. A proven shared-backend binding is not upgraded: `Merge` never replaces a learned `SharedBackend` mode with Unknown.
- Probes found two gaps: the resume path (ANALYSIS-001) and rollback replay (ANALYSIS-002).
- Developer limitation 3 (an old 0.1.9 record with no mode reads as a placeholder): low risk. 0.1.9 sent every plain Codex conversation to `codex-session-<hash>` (`v0.1.9:src/BellTower/Providers/HookIngestor.cs:16-25`). The mode is learned from the next hook. A real shared backend's hooks carry no process, so they never set `Supersedes`. Until the mode is learned, doctor may label such a record a placeholder.

**4. Identity presentation.** Covers Claude and Codex.
- Method: read the `IdentityStore` diff, `IdentityControls`, `SessionIdentity` and `CaptureAdoption.Identify`.
- The pending mark is checked and cleared under the identity lock, so the presentation is applied once. A second concurrent hook sees the mark already cleared. The guards (manual name, change origin, `PaletteOrigin == derived`) match design decision 3. An identity without a palette origin keeps its palette. Reset clears the mark.
- The lock order (identity, then presentation) is unchanged from the baseline.
- The accepted deviation for conversations open from 0.1.11 is implemented as recorded. See also ANALYSIS-006.

**5. Compatibility.**
- Method: compared the diff with `v0.1.11`; checked `JsonExtensionData` on `Observation` and `SessionIdentity`.
- All new fields are optional and additive, both types carry extension data in 0.1.11, there is no protocol version change, and no existing record is rewritten. New placeholder records are new files.
- The rollback claim is not accurate for causal sessions (ANALYSIS-002).
- A narrow case, not a finding: an identity created while pending, then rolled back to 0.1.11, then recoloured there, keeps the stale origin `derived`. A later upgrade after rolling forward could replace that colour.

**6. Harness and docs.** Covers Claude, Codex and mixed sessions.
- Method: read the `FaultGroupRun` and `ProviderModel` diffs, `LossPredicates`, and the docs and capability-matrix diffs.
- The expected-failure removals are honest and stricter:
  - ghost-plain now requires that the session is on `SharedId`;
  - heal requires the session on `conv.Attachment` with the operation present.
- The `rollback/` expectations are unchanged. They still pass only because of ANALYSIS-002 (hypothesis, consistent with the DEV-001 run).
- The candidate `wait-plain` flip in the harness was not run; QA's run verifies it.
- The matrix and doctor text match the code: a Bell Tower Claude launch is not a placeholder, and the doctor label `placeholder: agent process not yet identified` is separate from the shared-runtime wording.

**7. Complexity, performance and dead code.**
- Method: source inspection of the per-hook path, plus a grep for uses of the removed or kept harness members.
- Findings: ANALYSIS-004 and -005. No measurements were taken.

## Findings

### ANALYSIS-001: a resume hook that cannot identify the agent process revives the old run's ended attachment, so the resumed run's events are dropped

- **Severity:** warning
- **Related task / requirement:** tasks 2.1 and 2.2. The requirement "Conversation and running attachment identity": every process-less capture resolves to the placeholder, and a later identified hook upgrades. The design 2 table row "direct, then placeholder".
- **Locations:**
  - `src/BellTower/Core/SessionReducer.cs:37-65`: the `observation.Placeholder != true` branch at line 43 lets every placeholder event through, including `Register`.
  - `src/BellTower/Providers/CaptureAdoption.cs:37-45`: `Supersedes` names only the session-derived placeholder.
- **Observation:** a conversation runs on direct attachment D1 and ends. It is resumed, and the resume hook cannot identify the agent process, so that hook is a placeholder Register. Instead of rebinding, the Register is delivered to D1:
  - it revives D1 (`Ended=false`) with the old run's turn, operations and approval revision;
  - the session stays bound to D1.

  The resumed run's identified hooks then carry D2 with `Supersedes = P`. The session is bound to D1, not P, so the upgrade does not match, and each event is dropped by the old rule. This is the ANALYSIS-265 failure, now on the resume path, for both providers. Before this change the same input stalled as well (0.1.11 rebound to the shared id or GUID, then dropped D2), so it is not a regression. But the fix does not cover it, and the revived old state is new behaviour.
  - Probe 1: for Claude and Codex, unordered and causal, the result was `attachment=<provider>-100-200 ended=False turn=t1 waits=0` after the resumed run's Prompt, ToolStart and Permission.
  - No test covers an ended direct session followed by a placeholder Register: `PlaceholderBindingTests` covers only an ended placeholder session.
- **Proposed improvement and benefit:** apply the "deliver to current attachment" row only when the Register would not have rebound under today's rule. That is, when the session is not ended and `RegistrationSource` is not `resume`. Otherwise apply today's registration to the placeholder: rebind and clear state. The next identified hook then upgrades from P as designed. This closes the resume gap with one condition in the shared reducer, for both providers.
- **Behaviour-preservation risks:**
  - A process-less same-run Claude `SessionStart` (`compact` or `clear`) must still be delivered without clearing waits.
  - Replay of old observations (null fields) must keep the earlier rule.
  - The causal reducer re-sorts the journal, so the rule must not depend on arrival order.
- **Evidence type:** probe and source observation.
- **Verification plan:** add `PlaceholderBindingTests` cases for both providers, unordered and causal: ended direct session, then resume placeholder Register, then a direct D2 event with Supersedes P, which should upgrade and show the wait. Add a same-run compact or clear case that keeps the wait. Add one `PlaceholderAdoptionTests` case through each ingestion path.
- **Relationship:** the same defect class as ANALYSIS-265, -241 and -242.

### ANALYSIS-002: rolling back to 0.1.11 or 0.1.9 undoes an upgrade within the causal replay window; the stated rollback behaviour is inaccurate

- **Severity:** warning
- **Related task / requirement:** tasks 4.2 and 5.1; the design Migration Plan; the spec scenario "Replay of older observations".
- **Locations:**
  - `design.md`, Migration Plan: "A session already upgraded keeps its direct `AttachmentId`, which 0.1.11 handles normally".
  - `src/BellTower/Core/CausalSessionReducer.cs:44-52`: every apply replays the whole journal window from the checkpoint.
  - The pending release-notes text in `evidence/implementation-001.md`; `docs/compatibility.md`; `docs/distribution-validation.md` (rollback paragraph).
- **Observation:** live captures carry `IngressAt`, so their sessions are causal. An older reader keeps `Placeholder` and `SupersedesAttachmentId` only as extension data and applies the earlier rule. On the first event after a rollback it replays the window (up to 256 events) and re-derives the binding.
  - The upgraded session returns to the placeholder.
  - Waits and operations created after the upgrade disappear, including a permission prompt that the candidate was showing.
  - Later direct hooks are dropped.
  - Probe 2: after the upgrade, `attachment=<provider>-100-200 waits=1`. After applying one more event under the earlier rule, `attachment=<provider>-session-… waits=0 ops=` (empty), for both providers.

  The docs mention only the plain `codex --no-daemon` loss under a rolled-back 0.1.9. This probably also explains why the harness `rollback/…/wait-plain` expected failure still "passes" even though the candidate had upgraded that session (hypothesis).
- **Proposed improvement and benefit:** correct the Migration Plan, the compatibility and release-notes text and the rollback limitation. They should say that after a manual rollback, an upgraded conversation whose upgrade is still inside the replay window returns to the 0.1.11 behaviour (later events ignored, a wait shown before the rollback cleared) until it registers again. Recovery: resume or restart. Whether to also change behaviour is a user decision. Writing the upgrade into the journal in a form old readers apply would need a protocol change, which this change excludes.
- **Behaviour-preservation risks:** documentation only, unless a behaviour change is chosen.
- **Evidence type:** probe (the earlier rule simulated through the current code with null fields, not a 0.1.11 binary run) and source observation.
- **Verification plan:** QA's `faults-and-rollback` run can confirm it from the rollback-phase state of an upgraded `heal` or `wait-plain` conversation. No new harness work is required.
- **Relationship:** none.

### ANALYSIS-003: for Claude Code an inherited launch identifier still gives direct ownership without process proof, which contradicts the spec delta

- **Severity:** warning
- **Related task / requirement:** task 1.1 and amended design decision 1. The spec, "Recoverable attachment health": "an inherited launch identifier SHALL NOT, without process proof, count as evidence that a conversation belongs to a direct client. The behavior SHALL be the same for Claude Code and Codex."
- **Locations:**
  - `src/BellTower/Core/NativeAdoption.cs:101-105`: a Claude Unknown capture is direct.
  - `src/BellTower/Core/NativeAdoption.cs:144-147`: a managed 32-hex id is not a placeholder.
  - `src/BellTower/Providers/CaptureAdoption.cs:36-45`.
  - `src/BellTower/Core/NativeAdoption.cs:230-255`: `Reconcile`, the branch for captures that are not provisional.
- **Observation:** a Claude capture with no process and an inherited `BELLTOWER_ATTACHMENT` stays on `att-…`, is marked `launch`, and creates the identity with `BELLTOWER_NAME` and `BELLTOWER_CHANGE`. No proof is involved.
  - Consider a nested Claude agent (another conversation that inherited the variable) whose first hook cannot identify its process. It takes the launcher's attachment and name.
  - Its later identified hooks are re-identified by `Reconcile` to `OwnId`. No placeholder record exists, so `Supersedes` is null, and they are dropped: the same stall as ANALYSIS-265.
  - Codex handles the same case through the placeholder.

  The behaviour comes from 0.1.11, and amended decision 1 keeps it on purpose (launch palette and ending with the launch shell). But the spec sentence and "the same for Claude Code and Codex" were not amended. Under AGENTS.md this is an unexplained parity gap in the trust model.
- **Proposed improvement and benefit:** decision for the orchestrator.
  - Either amend the spec sentence to scope out the managed Claude capture without a process, and record the nested-Claude consequence as a known limitation in the capability matrix with a follow-up.
  - Or add a bounded rule: when `Reconcile` re-identifies a managed capture to its `OwnId`, and the session is bound to the inherited identifier, which had no process when the session bound to it, treat that as an upgrade. This needs care so the launched agent itself is never moved away from it.
- **Behaviour-preservation risks:** "Temporary capture failure", "Verified shell exits" and the pre-launch palette tests must stay unchanged.
- **Evidence type:** source observation. How often nested process-less Claude hooks happen is a hypothesis.
- **Verification plan:** a `PlaceholderAdoptionTests` case: a Claude launch record with a live process, then a nested Claude session whose first hook has no process and inherits `att-`, then an identified nested hook. Assert the documented outcome.
- **Relationship:** the ANALYSIS-265 class; design decision 1 (amended).

### ANALYSIS-004: per-hook cost added in ingestion, permanent for conversations that ever had a placeholder

- **Severity:** suggestion
- **Related task / requirement:** tasks 1.1 and 3.1.
- **Locations:**
  - `src/BellTower/Providers/CaptureAdoption.cs:38-45`: `attachments.Get(SharedId)` on every hook that has a process.
  - `src/BellTower/Providers/CaptureAdoption.cs:69-72`.
  - `src/BellTower/IO/IdentityStore.cs:20-45`.
- **Observation:**
  - Every hook that has a process does one extra read of an attachment record.
  - The placeholder record is never removed (design decision 4) and stays a placeholder. So for such a conversation, every later direct hook carries `Supersedes`, and `Identify` calls `ApplyLaunchAtUpgrade`, which takes the identity `DataLock` a second time and re-reads the identity file. After the first call it returns `false`.
  - The field is also journalled on every observation.
- **Proposed improvement and benefit:** call `ApplyLaunchAtUpgrade` only when the identity returned by `Get` has `LaunchPresentationPending == true`. `Get` already read it under the lock, and `ApplyLaunchAtUpgrade` re-checks under its own lock. This removes the second lock and read for every hook after the upgrade. The `Get(SharedId)` read is needed for the upgrade and is small.
- **Behaviour-preservation risks:** "once" semantics: keep the re-check under the lock.
- **Evidence type:** performance hypothesis, not measured.
- **Measurement plan:** in a disposable `--data-dir`, time 200 `HookIngestor.Ingest` calls for a conversation with and without a placeholder record, by Stopwatch around the call, three runs, median.
- **Relationship:** none.

### ANALYSIS-005: dead or vestigial code after the change

- **Severity:** suggestion
- **Related task / requirement:** task 5.1.
- **Locations:**
  - `tools/BellTower.FieldAcceptance/Harness/LossPredicates.cs:18` (`FreshIdLoss`): no harness use; only `tests/BellTower.Tests/FieldAcceptance/FaultInjectionTests.cs:375-383` uses it.
  - `tools/BellTower.FieldAcceptance/Harness/ProviderModel.cs:43,192,223` (`UnclassifiedStartupFailsClosed`): no scenario reads it any more; only `FaultInjectionTests.cs:223-226` asserts it.
  - `src/BellTower/IO/IdentityStore.cs:20`: the `bool` return of `ApplyLaunchAtUpgrade` is unused.
  - `src/BellTower/Core/NativeAdoption.cs:153-154`: `AsPlaceholder` re-checks `IsPlaceholder`, which its only caller has just checked.
- **Proposed improvement and benefit:**
  - Remove `FreshIdLoss` and its test.
  - Remove `UnclassifiedStartupFailsClosed`, or keep it with its adapter-fact test only if a planned check uses it.
  - Make the return value `void`.
  - These are small reductions in surface.
- **Behaviour-preservation risks:** none. These are harness and test members only, plus an internal signature.
- **Evidence type:** source observation (grep).
- **Verification plan:** build, then run the FaultInjection tests.
- **Relationship:** developer note 5 in implementation-001.

### ANALYSIS-006: the launch palette is not consumed when the identity is not pending, which contradicts the doc comment

- **Severity:** suggestion
- **Related task / requirement:** task 3.1; the accepted deviation in design decision 3.
- **Locations:**
  - `src/BellTower/IO/IdentityStore.cs:15-29`: the comment says "The launch palette is consumed whenever a launch upgrades", but the method returns before `launchPalette?.Invoke()` when the identity is not pending.
  - `docs/architecture.md` (identity paragraph): unconsumed launch palettes count as in use for 24 hours while their shell is live.
- **Observation:** a Codex conversation open from 0.1.11 has an identity without the mark. When it is upgraded by its launch, the palette is never consumed, so it keeps reserving a colour while its shell lives. 0.1.11 behaved the same for fail-closed launches.
- **Proposed improvement and benefit:** consume and discard the palette when `adopted.Launch` and `Supersedes` are set but nothing is pending, or correct the comment.
- **Behaviour-preservation risks:** the palette must not be applied to that identity, because of the accepted deviation.
- **Evidence type:** source observation.
- **Verification plan:** a `PlaceholderAdoptionTests` case: a pre-existing identity without the mark, then a Codex launch upgrade. Assert the palette is unchanged and the launch presentation record is consumed.
- **Relationship:** none.

## Re-verification

None assigned.

## Assessment and limitations

**Answers to the focus questions:**
- **Question 1 (Claude and Codex):** yes. There is one shared step (`CaptureAdoption`) plus the reducer table, and the provider difference comes only through `MayShareBackend` in `Apply`.
- **Question 2:**
  - Codex: no path gives ownership, presentation or a destination without `Reconcile` proof.
  - Claude: the managed capture without a process is the exception kept by decision 1, and the spec does not reflect it (ANALYSIS-003).
  - A reused PID and the comparison between a 32-hex launch id and a random id are handled correctly.
- **Question 3:** state is kept on upgrade. Late and ended ordering and journal replay are deterministic, and a proven shared backend is never upgraded. Developer limitation 3 is low risk. The open gaps are the resume path (ANALYSIS-001) and rollback replay (ANALYSIS-002).
- **Question 4:** the pending mark is applied once under the lock with correct guards. The deviation for conversations open from 0.1.11 is as recorded. ANALYSIS-006 is minor.
- **Question 5:** the changes are additive with no protocol change and no rewritten records, but the rollback claim is inaccurate (ANALYSIS-002).
- **Question 6:** the expected-failure removals are honest, and the matrix and doctor text match the code. The candidate `wait-plain` flip is unverified until QA's run.
- **Question 7:** ANALYSIS-004 and -005.

**Not performed:**
- Performance measurements: ANALYSIS-004 is a hypothesis with a measurement plan.
- The field-acceptance harness (QA owns it), the full suite and the installed check (task 6.3).

**Probes:** disposable console project outside the repository (`<scratchpad>/probe`), referencing the Release `bell-tower.dll` and `BellTower.Protocol.dll` of this target. Nothing in the repository was written.

**Report write:** both the report write and the evidence write were refused by the client. The probe evidence is in the appendix. The orchestrator owns triage and ledger status.

### Appendix: probe evidence (intended for `evidence/analysis-001-reducer-probes.md`)

Both probes call the public `SessionReducer.Apply` with hand-built `Observation` values shaped as `CaptureAdoption.Mark` produces them.

**Probe 1 (ANALYSIS-001).** Run for each provider, unordered and causal (`IngressAt = At`):
1. `Register` (startup) on `D1 = <provider>-100-200` (`Placeholder=false`).
2. `Prompt` (turn `t1`).
3. `End`.
4. `Register` (resume) on `P = SharedId(provider, conv)` (`Placeholder=true`, no turn).
5. `Prompt`, `ToolStart` and `Permission` (turn `t2`) on `D2 = <provider>-300-400` (`Placeholder=false`, `SupersedesAttachmentId=P`).

Output:
```
P1 resume claude causal=False: attachment=claude-100-200 ended=False turn=t1 waits=0
P1 resume claude causal=True: attachment=claude-100-200 ended=False turn=t1 waits=0
P1 resume codex causal=False: attachment=codex-100-200 ended=False turn=t1 waits=0
P1 resume codex causal=True: attachment=codex-100-200 ended=False turn=t1 waits=0
```

**Probe 2 (ANALYSIS-002).** Run causal, for each provider:
1. `Register` and `Prompt` on P (`Placeholder=true`).
2. `ToolStart` and `Permission` on direct D (`Supersedes=P`).
3. Then the stored `CausalEvents` are given null `Placeholder` and `SupersedesAttachmentId`, which is the earlier reader's rule.
4. Then one more direct `ToolStart` with null fields is applied.

Output:
```
P2 candidate claude: attachment=claude-100-200 waits=1 journal=4
P2 after rollback-rule event claude: attachment=claude-session-2ec3e47dcf05a139d895b271 waits=0 ops=
P2 candidate codex: attachment=codex-100-200 waits=1 journal=4
P2 after rollback-rule event codex: attachment=codex-session-2ec3e47dcf05a139d895b271 waits=0 ops=
```

This simulates the earlier rule through the current code. It is not a run of the 0.1.11 binary.
