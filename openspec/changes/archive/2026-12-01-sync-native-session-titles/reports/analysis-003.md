> Saved by the orchestrator. Reviewer: code-analyzer subagent (AN-R3); client: Claude Code 2.1.333, subagent, auto mode; model: claude-opus-5-5. The client refused the reviewer's native write of this report (subagents should return findings as text), so the returned text is saved verbatim below. Known restriction: see docs/agent-workflow.md, Known client restrictions.

# Analysis report: sync-native-session-titles / AN-R3 (after FIX-2)

## Review target

- Reviewer / role: code-analyzer subagent (AN-R3) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / subagent, auto mode / claude-opus-5-5
- Date: 2026-11-30T22:12Z
- Change root / assignment: `openspec/changes/sync-native-session-titles` in the isolated worktree on branch `sync-native-session-titles`; assignment AN-R3 (fix round 2, ACCEPT-001)
- Task and requirement references: tasks 4.4 and 5.3 ([tasks](../tasks.md)); design decision 1, "Synchronous registration for these two events" ([design](../design.md)); spec requirement "Shared native chat-name synchronization" and scenario "Claude hook cannot resolve a name" ([delta spec](../specs/session-identity/spec.md))
- Scope and relevant neighboring paths: `git diff 71cb926` over `src/BellTower/Setup/ProviderSettingsEditor.cs`, `src/BellTower/Diagnostics/HookDeliveryReporter.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `tests/BellTower.Tests/Setup/FastHookSetupTests.cs`, `docs/compatibility.md`, `docs/session-titles.md`. Neighbors read: `src/BellTower.Ingress/Program.cs`, `src/BellTower.Protocol/HookOutput.cs`, `src/BellTower.Protocol/HookTrayStart.cs`, `src/BellTower.Protocol/TrayProcess.cs`, `src/BellTower.Protocol/CaptureSpool.cs`, `src/BellTower/IO/ProcessTable.cs`, `src/BellTower/Hosts/AttachmentCapture.cs`, `docs/hook-ingress.md`, `docs/development.md`
- Baseline commit: 71cb926
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline 71cb926 -Paths src tests docs README.md` -> HEAD 71cb92633d34e3c16ef68e5875ca62b8eb7cb71a; manifest `M docs/compatibility.md`, `M docs/session-titles.md`, `M src/BellTower/Diagnostics/CapabilityMatrix.cs`, `M src/BellTower/Diagnostics/HookDeliveryReporter.cs`, `M src/BellTower/Setup/ProviderSettingsEditor.cs`, `M tests/BellTower.Tests/Setup/FastHookSetupTests.cs`; tracked diff SHA-256 c41be1201259b612e96f87320e80502a602f9151596ead74bb784143daadb81b; no untracked files; `Summary: head=71cb926 baseline=71cb926 files=6 diff=c41be1201259 untracked=0/e3b0c44298fc`
- Before/after identity: after the analysis the same command printed `Summary: head=71cb926 baseline=71cb926 files=6 diff=c41be1201259 untracked=0/e3b0c44298fc`; identical. The only writes were ignored build outputs (`bin/`, `obj/` of the ingress and protocol projects, from the NativeAOT publish below) and disposable timing data outside the repository.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md), [analysis-002](analysis-002.md); no recheck assigned. New IDs ANALYSIS-031..ANALYSIS-035 used; ANALYSIS-036..ANALYSIS-040 unused.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Architecture: where the sync/async rule lives | Read `ProviderSettingsEditor.AddHooks`, `HookOutput.For`, `HookDeliveryReporter`; compared with the layer list in `docs/development.md` | The registration shape (`async`, `timeout`, `shell`) is already decided per provider and event in `ProviderSettingsEditor`, which project facts name as a provider adapter; the doctor check is read-only in `Diagnostics` | The per-event rule belongs in the setup adapter. What does not belong there is a second copy of *which* events carry output: ANALYSIS-031 |
| Duplication | Search for the title event set | `HookOutput.cs:23`, `ProviderSettingsEditor.cs:134`, `HookDeliveryReporter.cs:63` each name `SessionStart`/`UserPromptSubmit` for Claude | ANALYSIS-031 |
| Simplicity (doctor) | Read `HookDeliveryReporter.Provider`, `ConfiguredHooks`, `SessionTitleHookStatus` | The same settings file is read and parsed twice per doctor run, with two walks and two exception paths | ANALYSIS-032 |
| Test redundancy | Read the changed theory and the new fact | `FastHookSetupTests.cs:261-275`, `:277-307` | ANALYSIS-033 (small) |
| Docs consistency | `git grep -i async docs`; read the changed paragraphs | `docs/hook-ingress.md:3` and `:61` still state the pre-change rule; `docs/session-titles.md:48` moved a parenthetical to the wrong sentence | ANALYSIS-034 |
| Performance: synchronous prompt path | NativeAOT publish of the worktree ingress into a scratch folder (`dotnet publish src/BellTower.Ingress -c Release --no-restore -o <scratch>`, with the Visual Studio Installer folder prepended to `PATH` for that command only), then 15 interleaved runs per variant through a PowerShell `Process` with redirected stdin/stdout, disposable `--data-dir`, synthetic Claude `UserPromptSubmit` input | See ANALYSIS-035 table: startup floor ~19 ms median, capture work +~20 ms, spool write and the rest +~33 ms; snapshot read not measurable | Measured on one machine; phase attribution inside the last phase is a hypothesis. No tray could start: the disposable data directory had no launcher record (`hook-start` folder never created) |
| Performance: tray start on the sync path | Source reading of `HookTrayStart.TryStart` and `TrayProcess.Start` | Running tray: one `Mutex.TryOpenExisting`. Stopped tray: at most one `CreateProcess` per 30 s (`AttemptInterval`), `inheritHandles: false`, so the started tray does not hold the hook's stdout pipe open | Keep synchronous; not measured (would start a tray) |
| Parity | Source reading | Codex keeps async for all but `SessionEnd`; its title goes through the runtime write, so no output is consumed from its hooks. The Claude-only sync rule follows a documented provider behavior (async hooks deliver only `additionalContext`/`systemMessage`), not a policy fork | No parity gap; covered by the existing provider theory |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <4 changed C# files>` | exit 0 | passed |
| Focused tests | `dotnet build -c Release --no-restore`; `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~FastHookSetupTests\|FullyQualifiedName~HookDeliveryReporterTests\|FullyQualifiedName~CapabilityMatrix"` | 30 passed, 0 failed | passed (full suite is QA's) |

## Findings

### ANALYSIS-031: The "Claude events that return a title" rule exists in three copies

- Severity: suggestion
- Related task / requirement: 4.2, 4.4; design decision 1
- Locations (at 71cb926 + working tree): `src/BellTower.Protocol/HookOutput.cs:22-23` (`applies = hook == "UserPromptSubmit" || hook == "SessionStart" && ...`), `src/BellTower/Setup/ProviderSettingsEditor.cs:134` (`provider == "claude" && eventName is "SessionStart" or "UserPromptSubmit"`), `src/BellTower/Diagnostics/HookDeliveryReporter.cs:63` (`new[] { "SessionStart", "UserPromptSubmit" }`)
- Observation: the output producer, the registration writer and the doctor each hard-code the same event set. They must change together (for example if fork titling at `SessionStart` or another output event is ever added), and nothing links them; a drift would silently reintroduce ACCEPT-001 (output emitted from an async hook) or a doctor that checks the wrong events.
- Proposed improvement and benefit: keep the per-event async decision in `ProviderSettingsEditor` (correct layer), but take the event set from one place next to the output it describes, for example `public static readonly string[] TitleEvents = ["SessionStart", "UserPromptSubmit"];` (or `bool Emits(string provider, string eventName)`) in `HookOutput`. `HookOutput.For` keeps its runtime `source` filter; the editor uses `provider == "claude" && HookOutput.TitleEvents.Contains(eventName)`; the reporter iterates `HookOutput.TitleEvents`. `BellTower` already references `BellTower.Protocol`. About 3 changed lines, no new type.
- Behavior-preservation risks: none for behavior; the ingress links `BellTower.Protocol`, so the constant is available there too.
- Evidence type: source observation
- Verification / measurement plan: existing `FastHandlersAreAsyncExceptForSessionEnd` theory and the new fact stay green unchanged.
- Relationship: new

### ANALYSIS-032: Doctor parses the Claude settings twice for one report

- Severity: suggestion
- Related task / requirement: 4.4
- Locations: `src/BellTower/Diagnostics/HookDeliveryReporter.cs:30` (`ConfiguredHooks` reads and parses the file), `:47` and `:55-80` (`SessionTitleHookStatus` reads and parses it again, with its own walk and its own catch)
- Observation: two mechanisms for one job. `SessionTitleHookStatus` runs only when `ConfiguredHooks` just parsed the same file successfully (`configuredHooks > 0`), so its `IOException`/`JsonException` branch ("unverified; settings unreadable") is reachable only through a concurrent edit between the two reads, and its missing size guard relies on that gate. About 25 lines.
- Proposed improvement and benefit: compute the title-hook status in the same parse, for example by having `ConfiguredHooks` return the parsed root (or the async owned title-event names) alongside the command list, and drop the second read and catch. Roughly halves the new code and removes one unreachable branch. Doctor-only path; no runtime cost either way.
- Behavior-preservation risks: `LiveOwnedCommands` shares `ConfiguredHooks`; keep its return shape or add a sibling. The doctor field name and texts (`current`, `out of date: ...`) stay as tested.
- Evidence type: source observation
- Verification / measurement plan: the new fact (`out of date` before, `current` after re-apply) and `HookDeliveryReporterTests` stay green.
- Relationship: new; optional, the current code is correct.

### ANALYSIS-033: Small test overlap and a theory name that states the old rule

- Severity: suggestion
- Related task / requirement: 4.4
- Locations: `tests/BellTower.Tests/Setup/FastHookSetupTests.cs:303` (`Stop` is async), already asserted at `:267`; theory name `FastHandlersAreAsyncExceptForSessionEnd` at `:261`
- Observation: the new fact re-asserts that `Stop` stays async after migration, which the provider theory already covers for fresh registrations, and the migration path writes handlers through the same `AddHooks`. The theory name now contradicts the rule its body asserts (Claude `SessionStart`/`UserPromptSubmit` are synchronous). Otherwise the split is lean and matches task 4.4: the theory covers the written registration for both providers, and the one fact covers the doctor status plus the setup preview ("Replace owned SessionStart") of an existing async installation.
- Proposed improvement and benefit: drop line 303 (1 line) and rename the theory, for example `FastHandlerAsyncFlagFollowsTheEventRule`. Removing line 303 breaks nothing: the theory still pins `Stop`.
- Behavior-preservation risks: none.
- Evidence type: source observation
- Verification / measurement plan: the focused test run above.
- Relationship: new

### ANALYSIS-034: Ingress docs still state the async rule this fix replaced, and one limitation moved to the wrong sentence

- Severity: warning
- Related task / requirement: 5.3 ("Verify doc consistency"); design decision 1
- Locations: `docs/hook-ingress.md:61` ("Async is enabled for regular capture hooks. SessionEnd uses fast synchronous capture for both providers."), `docs/hook-ingress.md:3` ("returns `{}` and exits"), `docs/session-titles.md:48`
- Observation: `hook-ingress.md` is the reference for hook registration and output and is not in task 5.3's file list, so it was not updated. Line 61 now contradicts `ProviderSettingsEditor.cs:134` and design decision 1 on exactly the point that caused ACCEPT-001; a later reader could "restore" async from it. Line 3 has been stale since the round that added `sessionTitle`. In `session-titles.md:48` the inserted sentences split the old text, so "(a change first selected in a final reply is not applied before the session is closed)" now follows the tray-restart sentence instead of "so it appears at the next prompt", attaching the last-turn limitation to the wrong cause.
- Proposed improvement and benefit: line 61: state that Claude `SessionStart` and `UserPromptSubmit` are synchronous (they return the session title; see session titles), `SessionEnd` is synchronous for both, all other hooks are async. Line 3: "returns `{}` (or, for Claude, a session title the tray published) and exits". `session-titles.md:48`: move the parenthetical back after "so it appears at the next prompt". Docs only, three sentences.
- Behavior-preservation risks: none.
- Evidence type: source observation
- Verification / measurement plan: `git grep -n -i "async" docs` shows no statement that all non-`SessionEnd` hooks are async.
- Relationship: new; QA may report the same text independently.

### ANALYSIS-035: Per-prompt cost profile of the now-synchronous ingress: nothing to move off the path; the single documented figure understates the spread

- Severity: suggestion
- Related task / requirement: 5.3; design decision 1 (cost bullet); spec "may delay a prompt only within the hook timeout"
- Locations: `src/BellTower.Ingress/Program.cs:36-55` (process table, attachment, envelope, spool write, title read), `:63-68` (output, then `HookTrayStart.TryStart`); `src/BellTower.Protocol/CaptureSpool.cs:13-17` (write-through file plus `Flush(true)`); `src/BellTower/Diagnostics/CapabilityMatrix.cs:43` ("~46 ms/prompt"); `docs/compatibility.md:66`, `docs/session-titles.md:48` ("about 46 ms per prompt")
- Observation (measured, one machine, NativeAOT build of the reviewed worktree, 15 interleaved runs per variant, milliseconds):

  | Variant | What runs | min | median | max |
  | --- | --- | --- | --- | --- |
  | `--protocol-info` | process start and exit only | 15.1 | 18.7 | 83.2 |
  | invalid stdin | start, input parse fails, one rejection slot | 16.3 | 18.6 | 37.7 |
  | spool blocked (a file where `captures-v1` belongs) | start, input, process table, attachment and ancestor identification, envelope; the spool write throws | 35.1 | 38.3 | 41.6 |
  | normal, no snapshot | everything; output `{}` | 43.2 / 42.3 | 75.0 / 71.8 | 84.5 / 77.9 |
  | normal, fresh snapshot | everything; output carries `sessionTitle` | 38.9 | 72.6 | 83.9 |

  (The two "normal, no snapshot" figures come from the two separate runs.) Reading the snapshot adds nothing measurable (title and neutral runs match). The process table plus attachment work is about 20 ms. The step from "blocked" to "normal" (spool write, snapshot read, tray check) is about 33 ms at the median but bimodal (minimum about 42 ms total). A separate isolated write of a 2 KB file showed write-through with flush at 8.1 ms median (max 58.8) against 3.2 ms for a plain write, so the flush explains only part of that step. The rest is a hypothesis (file-system filter or antivirus scanning on file creation), not measured.
- Assessment of the named suspects:
  - Tray start: keep synchronous. With a running tray it is one named-mutex open. With a stopped tray it creates at most one process per 30 s without inheriting handles, so Claude Code's wait on the hook's stdout is not extended (source reading; not measured, because measuring it would start a tray).
  - Process table snapshot: keep. It is about 20 ms measured together with the attachment work, and the capture needs it on every prompt for adoption and work evidence. Moving capture off the prompt path would need a second Claude handler per title event (an async capture plus a sync title-only run). That doubles process starts, adds an ingress mode and changes ownership and doctor. The design accepts the cost and the timeout bounds it, so it is not recommended for a single user.
  - Write-through flush: the only removable cost found. It guards against a captured hook being lost on power loss before the tray consumes it, which is outside the supported robustness scope, but `docs/hook-ingress.md:45-47` documents it as the durability design. Leave it unless the user reports prompt lag; then measure first (below).
- Proposed improvement and benefit: no code change for latency. In `CapabilityMatrix.cs:43`, drop the hard-coded "~46 ms/prompt" (for example "synchronous registration adds one ingress run to each prompt"). The two docs can keep a measured figure but should state it as a range ("about 45-75 ms on the measured machine"), since one machine already shows a 40-85 ms spread. A number in code drifts silently and is not tested.
- Behavior-preservation risks: wording only. The capability matrix test checks rows and statuses; confirm that it does not pin the text.
- Evidence type: measured result (phase totals); performance hypothesis (attribution within the spool-write phase, tray-start cost)
- Verification / measurement plan (only if the user reports lag): on the installed build, time 20 runs of the installed `UserPromptSubmit` command against a disposable data directory, with and without `FileOptions.WriteThrough`/`Flush(true)` in a scratch build. Adopt the change only if the median drops by more than about 10 ms. Use the existing `packaged-hook-benchmark` harness rather than new tooling.
- Relationship: new; complements the cost bullet in design decision 1.

## Re-verification

No recheck assigned.

## Assessment and limitations

- FIX-2 is small and correctly placed. The per-event sync/async rule belongs in `ProviderSettingsEditor` (the provider settings adapter), and the doctor check belongs in read-only `Diagnostics`. The pattern `provider == "claude" && eventName is "SessionStart" or "UserPromptSubmit"` parses as intended (`or` combines the patterns inside `is`). Existing async installations are replaced through the normal owned-handler path ("Replace owned ..."), which needs no migration code. The doctor status is the only transition aid, as the user decided.
- The synchronous path holds nothing that should move off it. The snapshot read costs nothing measurable, the tray start is cheap and does not extend the wait, and the process-table work is needed. ANALYSIS-034 (docs contradicting the fix) is the item most worth taking; ANALYSIS-031 to 033 and 035 are optional cleanups.
- Clients covered: Claude Code (setup registration, doctor, ingress timing with Claude input) and Codex (setup registration unchanged, by the provider theory). There are no mixed-session effects: registration is per provider settings file.
- Measurements came from a scratch NativeAOT build of the reviewed source, launched from PowerShell rather than Claude Code's Git Bash hook runner, on one machine with no load control. They are not the installed build and not an in-agent measurement. The design's figure of 46 ms (installed build) and these medians of 72-75 ms are therefore not directly comparable. The live instance, the user's settings and the default data directory were not touched. No tray was started (the disposable data directory had no launcher record, and its `hook-start` folder was never created).
- Unexpected writes: none in tracked or untracked files. The NativeAOT publish rebuilt ignored `bin/` and `obj/` outputs of `BellTower.Protocol` and `BellTower.Ingress` in the worktree from unchanged sources.

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.333 (subagent, auto mode) / claude-opus-5-5
task / finding IDs: tasks 4.4, 5.3; new ANALYSIS-031, ANALYSIS-032, ANALYSIS-033, ANALYSIS-034 (warning), ANALYSIS-035; ANALYSIS-036..040 unused
changed or report paths: none written. Intended report path: D:\Code\ZeusApps.BellTower.wt-sync\openspec\changes\sync-native-session-titles\reports\analysis-003.md (text inline above)
checks: dotnet format --verify-no-changes --include <4 changed C# files> -> passed; dotnet build -c Release --no-restore -> passed; dotnet test filtered FastHookSetupTests|HookDeliveryReporterTests|CapabilityMatrix -> passed (30/30); NativeAOT scratch publish + ingress timing (15 runs per variant, disposable data dir, no launcher so no tray start) -> measured; full test suite -> not run (QA scope)
target identity: before "Summary: head=71cb926 baseline=71cb926 files=6 diff=c41be1201259 untracked=0/e3b0c44298fc"; after identical
limitations / decisions needed: the client refused the report write, so the report text is inline above for the orchestrator to save. The timings come from a scratch AOT build launched from PowerShell on one machine, not the installed build or an in-agent run; the attribution inside the spool-write phase and the tray-start cost are hypotheses. The publish rebuilt ignored bin/obj outputs in the worktree; no tracked or untracked files changed. Decision for triage: whether to take ANALYSIS-034 (doc contradiction) in this cycle; the others are optional.
next: orchestrator saves the report, then triages ANALYSIS-031..035 together with QA-R3.
```
