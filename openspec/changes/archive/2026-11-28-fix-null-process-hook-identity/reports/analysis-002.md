> **Saved by the orchestrator (fallback).**
> - Reviewer: code-analyzer subagent.
> - Client: Claude Code 2.1.332, native project subagent, auto mode.
> - Model: claude-opus-5-5.
> - The client refused the reviewer's write of this report. The exact refusal text was not returned; the restriction is the one documented in [Known client restrictions](../../../../docs/agent-workflow.md#known-client-restrictions).
> - Saved verbatim from the returned text on 2026-11-27.

```
status: done
role / client / model: code-analyzer / Claude Code (version 2.1.332 as recorded in the findings ledger; not independently observed), subagent, auto mode / claude-opus-5-5
task / finding IDs: recheck of ANALYSIS-001 (verified), ANALYSIS-002 (verified, docs) and ANALYSIS-003 (verified, docs; wording note); new ANALYSIS-100 (warning) and ANALYSIS-101 (suggestion). ANALYSIS-004 to -006 deferred, not re-raised.
changed or report paths: none written. The write of D:\Code\ZeusApps.BellTower\openspec\changes\fix-null-process-hook-identity\reports\analysis-002.md was refused; the full report is inline below.
checks: dotnet build -c Release --no-restore -> passed; dotnet test -c Release --no-build --no-restore --filter Placeholder|CapabilityMatrix -> passed (117/117); dotnet format --verify-no-changes --include <changed and untracked .cs files> -> passed; disposable reducer probes outside the repository (probe 1 re-run, plus out-of-order, same-run and crashed-run variants) -> ran, results in the appendix; full suite -> not run (the developer ran it); harness -> not run (by instruction)
target identity: before head=6033dac baseline=6033dac files=25 diff=fd20a9bcedde untracked=5/73a7800ea745 (21:02:06Z); after the same summary (21:04:21Z). It matches the expected summary, with no mutation.
limitations / decisions needed: the report write was refused, so the text is inline for the orchestrator to save. ANALYSIS-100 needs an orchestrator-owned edit to spec.md and design.md (the developer does not own them).
next: orchestrator amends the spec requirement prose and the design decision 2 table (ANALYSIS-100); optional one-line wording fix (ANALYSIS-101). No new code findings.
```

---

# Analysis report: fix-null-process-hook-identity / analysis-002 (recheck after fix cycle 1, implementation 003)

## Review target

- **Reviewer / role:** code-analyzer subagent / code-analyzer
- **Client / version / mode / model:** Claude Code, subagent in auto mode; version 2.1.332 as recorded in the ledger, not independently observed; `claude-opus-5-5`
- **Date:** 2026-11-27, 21:02Z to 21:05Z UTC
- **Change root / assignment:** `openspec/changes/fix-null-process-hook-identity`, assignment ANALYSIS-002 (recheck)
- **Task and requirement references:**
  - tasks 2.1, 2.2, 4.1 and 4.2
  - spec requirements "Recoverable attachment health" and "Conversation and running attachment identity"
  - design decisions 1 and 2 and the Migration Plan
  - `evidence/implementation-003.md`
- **Scope:**
  - `src/BellTower/Core/SessionReducer.cs`
  - the new tests in `tests/BellTower.Tests/Core/PlaceholderBindingTests.cs` and `tests/BellTower.Tests/Providers/PlaceholderAdoptionTests.cs`
  - `src/BellTower/Diagnostics/CapabilityMatrix.cs`
  - `docs/compatibility.md` and `docs/follow-ups.md`
  - the change's `design.md` and `specs/session-tracking/spec.md`
  - the release-notes text in `evidence/implementation-003.md`
- **Baseline commit:** `6033dac` (orchestrator docs only on top of `b187a3f`)
- **Implementation identity (before):** `./scripts/review-identity.ps1 -Baseline 6033dac -Paths src tests tools docs` gave `head=6033dac baseline=6033dac files=25 diff=fd20a9bcedde untracked=5/73a7800ea745` (21:02:06Z).
- **Before/after identity:** after the analysis (21:04:21Z) the summary is the same line. No difference.
- **Prior reports / rechecked findings:** `reports/analysis-001.md`, findings ANALYSIS-001, -002 and -003. The new section "Scope of robustness" in `.agents/roles/project-facts.md` was applied.

## Analysis performed

**1. ANALYSIS-001 code.** Covers Claude and Codex.
- Method: read the `SessionReducer.ApplyUnordered` diff and the new tests; re-ran probe 1; added three variants (appendix):
  - identified hooks arriving before the resume registration;
  - a same-run `compact`, `clear` or `startup` registration while a wait is open;
  - a resume after a crashed run, with no `End`.
- Change: one added condition, `Placeholder == true && Kind == Register && (Ended || RegistrationSource == "resume")`, which takes the existing registration rule. There is no provider branch.
- Results:
  - Resume upgrades from the placeholder and shows the wait, for both providers, unordered and causal.
  - Same-run registrations keep the direct attachment and the wait.
  - The crashed-run resume upgrades.
  - In causal order, out-of-order arrival gives the same result.
- Verified.

**2. Causal order and regressions.** Covers Claude and Codex.
- Method: probe variant P1b; source trace of the ordering checks.
- Causal: the journal sort puts the resume registration first, so the result is identical in any arrival order.
- Unordered: if the identified hooks arrive before the resume registration, they are dropped. The unordered path is used only for observations without `IngressAt`, which includes the `bell-tower event` path (`HookIngestor` sets no `IngressAt`). That path runs each hook synchronously, in hook order. This is the same characteristic as any registration on that path, so it is not a regression and is not raised (source observation and probe).
- No other regression found:
  - a late registration (`At < LastObserved`) is still dropped;
  - placeholder events that are not registrations are unchanged;
  - legacy observations with null fields are unchanged.

**3. ANALYSIS-002 docs.**
- Method: read the matrix row (both cells), the `docs/compatibility.md` row, `docs/follow-ups.md:75`, the design Migration Plan and the release-notes text.
- All five sources state the same one-line limitation ("a recently upgraded conversation stops updating until it is resumed or restarted"). The incorrect Migration Plan claim was replaced. One small difference: the design names only 0.1.11, while the others say "0.1.11 or 0.1.9". This is true and not contradictory, so it is not raised.
- Verified.

**4. ANALYSIS-003 docs and spec.**
- Method: read the amended spec paragraph, the matrix Claude cell, compatibility and `follow-ups.md:74`.
- The spec now scopes the ownership rule to captures that fail closed, and names the managed Claude exception. That matches the code (`NativeAdoption.IsPlaceholder` and `Apply`). The limitation line is present in all three places.
- Verified, with a wording note (ANALYSIS-101).

**5. Spec and design agreement with the ANALYSIS-001 fix.**
- Method: compared the spec requirement prose and the design 2 table with the new reducer condition.
- They are out of date (ANALYSIS-100).

## Findings

### ANALYSIS-100: the spec prose and design table still say a process-less capture is always applied to the existing direct attachment

- **Severity:** warning (a normative artifact contradicts the implemented and tested rule)
- **Related task / requirement:** task 2.1; spec "Recoverable attachment health"; design decision 2.
- **Locations:**
  - `openspec/changes/fix-null-process-hook-identity/specs/session-tracking/spec.md`, requirement paragraph 2: "A process-less capture for a conversation already bound to a direct attachment SHALL be applied to that attachment without changing its process, host or presentation."
  - `design.md:57`, table row "direct | placeholder | apply the event under the session's current `AttachmentId`".
- **Observation:** since fix cycle 1, a process-less registration that begins a new run (the session has ended, or the source is `resume`) rebinds to the placeholder and clears state (`src/BellTower/Core/SessionReducer.cs`, second branch). That is the ANALYSIS-001 fix, covered by `AProcessLessResumeRegistrationRebindsAnEndedDirectSession…`. Neither the spec nor the design table states this exception, and no spec scenario covers a resumed conversation whose resume hook misses the process.
- **Proposed improvement:**
  - Add the exception to both places: "except a registration that begins a new run (the session ended, or a resume), which binds to the placeholder like any registration".
  - Optionally add a scenario: a resumed conversation whose resume hook cannot identify the process is upgraded at its next identified hook.
  - Both files are owned by the orchestrator.
- **Behaviour-preservation risks:** none (artifacts only).
- **Evidence type:** source observation.
- **Verification plan:** `openspec validate fix-null-process-hook-identity --strict`, then read the table against `SessionReducer.cs`.
- **Relationship:** follows from ANALYSIS-001.

### ANALYSIS-101: the nested-agent limitation names only a Bell Tower Claude Code session

- **Severity:** suggestion
- **Related task / requirement:** task 4.2; ANALYSIS-003.
- **Locations:**
  - the `CapabilityMatrix.cs` Claude cell ("a nested Claude Code agent started inside a Bell Tower Claude Code session")
  - `docs/compatibility.md` (the same row)
  - `docs/follow-ups.md:74`
  - the release-notes known-limitations line in `evidence/implementation-003.md`
- **Observation:** the condition is a Claude Code hook that inherits `BELLTOWER_ATTACHMENT` and cannot find its process. `BellTower.psm1:40` and `AgentLauncher.cs:33` set that variable for both providers' launches, so a Claude Code agent started inside a Bell Tower Codex session also inherits it. Its capture is direct on the inherited identifier, `NativeAdoption.cs:144-147`, and it takes the launch's identifier, name and change. When the Codex launch record exists, `AttachmentStore.Adopt` returns that other-provider record (`AttachmentStore.cs:63-67`).
- **Proposed improvement:** one-line wording: "a nested Claude Code agent started inside any Bell Tower-launched session (Claude Code or Codex)". No code, as the robustness scope requires.
- **Behaviour-preservation risks:** none.
- **Evidence type:** source observation. The effect in the Codex-launch case is traced, not probed.
- **Verification plan:** read the four lines.
- **Relationship:** ANALYSIS-003.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `diff=fd20a9bcedde untracked=5/73a7800ea745` | Probe 1 re-run, both providers, unordered and causal: the session ends on the resumed run's `D2` with turn `t2` and 1 wait (previously stuck on `D1` with 0 waits). Same-run `compact`, `clear` and `startup`: the session stays on `D1` with its wait. Crashed-run resume: upgrades. Causal out-of-order: identical result. New tests pass (117/117 under the filter). | verified |
| ANALYSIS-002 | same | The matrix (both cells), `docs/compatibility.md`, `docs/follow-ups.md:75`, the design Migration Plan and the release notes agree; the inaccurate claim was removed; no code, per the user decision. | verified |
| ANALYSIS-003 | same | The amended spec paragraph matches the code. The limitation line is in the matrix Claude cell, compatibility and follow-ups. Scope wording: ANALYSIS-101. | verified (wording suggestion ANALYSIS-101) |

## Assessment and limitations

The fix for ANALYSIS-001 is minimal: one condition in shared Core, the same for both providers. It is correct in causal order and keeps same-run registrations. No regression was found. The docs-only resolutions of ANALYSIS-002 and -003 are accurate and consistent.

What remains:
- ANALYSIS-100: the spec prose and design table must catch up with the fix (orchestrator-owned).
- ANALYSIS-101: a one-line wording suggestion.

Per the robustness scope, no update, rollback or legacy-format concerns were raised.

Not run: the harness, the full suite and the installed check. The probes ran in a disposable project outside the repository against this target's Release `bell-tower.dll`. The report write was refused, so this text is inline. The orchestrator owns triage.

### Appendix: probe output (disposable project, `<scratchpad>/probe`)

Sequences:
- **P1:** `Register`, `Prompt` and `End` on D1; then `Register(resume)` on placeholder P (`Placeholder=true`); then `Prompt`, `ToolStart` and `Permission` on D2 with `Supersedes=P`.
- **P1b:** the same, with the D2 events delivered before the resume registration.
- **P3:** D1 with an open wait, then a process-less `Register` with source `compact`, `clear` or `startup`.
- **P4:** D1 with an open wait and no `End`, then the P1 resume sequence.

Output:
```
P1 resume claude causal=False: attachment=claude-300-400 ended=False turn=t2 waits=1
P1b resume out of order claude causal=False: attachment=claude-session-2ec3e47dcf05a139d895b271 ended=False turn= waits=0
P3 same-run compact claude causal=False: attachment=claude-100-200 ended=False turn=t1 waits=1
P3 same-run clear claude causal=False: attachment=claude-100-200 ended=False turn=t1 waits=1
P3 same-run startup claude causal=False: attachment=claude-100-200 ended=False turn=t1 waits=1
P4 crashed-run resume claude causal=False: attachment=claude-300-400 ended=False turn=t2 waits=1
P1 resume claude causal=True: attachment=claude-300-400 ended=False turn=t2 waits=1
P1b resume out of order claude causal=True: attachment=claude-300-400 ended=False turn=t2 waits=1
P3 same-run compact claude causal=True: attachment=claude-100-200 ended=False turn=t1 waits=1
P3 same-run clear claude causal=True: attachment=claude-100-200 ended=False turn=t1 waits=1
P3 same-run startup claude causal=True: attachment=claude-100-200 ended=False turn=t1 waits=1
P4 crashed-run resume claude causal=True: attachment=claude-300-400 ended=False turn=t2 waits=1
P1 resume codex causal=False: attachment=codex-300-400 ended=False turn=t2 waits=1
P1b resume out of order codex causal=False: attachment=codex-session-2ec3e47dcf05a139d895b271 ended=False turn= waits=0
P3 same-run compact codex causal=False: attachment=codex-100-200 ended=False turn=t1 waits=1
P3 same-run clear codex causal=False: attachment=codex-100-200 ended=False turn=t1 waits=1
P3 same-run startup codex causal=False: attachment=codex-100-200 ended=False turn=t1 waits=1
P4 crashed-run resume codex causal=False: attachment=codex-300-400 ended=False turn=t2 waits=1
P1 resume codex causal=True: attachment=codex-300-400 ended=False turn=t2 waits=1
P1b resume out of order codex causal=True: attachment=codex-300-400 ended=False turn=t2 waits=1
P3 same-run compact codex causal=True: attachment=codex-100-200 ended=False turn=t1 waits=1
P3 same-run clear codex causal=True: attachment=codex-100-200 ended=False turn=t1 waits=1
P3 same-run startup codex causal=True: attachment=codex-100-200 ended=False turn=t1 waits=1
P4 crashed-run resume codex causal=True: attachment=codex-300-400 ended=False turn=t2 waits=1
```

P1b unordered is the only non-recovering case. It applies only to the synchronous `bell-tower event` path with an arrival order that path does not produce in practice. It is not raised (see Analysis performed, item 2).
