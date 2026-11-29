> Saved by the orchestrator. Reviewer: AN-1 code-analyzer; client: Claude Code 2.1.332 (subagent, auto mode); model: claude-opus-5-5. The client refused the reviewer's native report write (the restriction documented in docs/agent-workflow.md, Known client restrictions); the reviewer did not retry and returned this text inline. Text below is verbatim.

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.332 (subagent, auto mode) / claude-opus-5-5
task / finding IDs: tasks 1.1, 1.2, 2.1, 3.1, 4.1 / ANALYSIS-001, ANALYSIS-002 (both suggestions, not blocking)
changed or report paths: none written (write refused); report text inline below for openspec/changes/show-worktree-context-first/reports/analysis-001.md
checks: inspection of diff and neighbors -> done; Git read timing loop (disposable temp dir) -> measured ~141 ms per 4-command read in repo, ~41 ms for one failing rev-parse outside a repo; build/test/format -> not run (evidence/full-run.md already records passes on this identity; avoided bin/obj contention with QA-1 in the shared checkout)
target identity: before head=64c7aa5 baseline=64c7aa5 files=15 diff=8e9730df1f18 untracked=1/cba04921f27b; after same (match, no mutation)
limitations / decisions needed: the client refused the report write and the report text is inline; the orchestrator triages ANALYSIS-001/002 (fix now or defer); performance savings are hypotheses, not measured end to end
next: orchestrator saves the report, records the findings in the ledger and triages them
```

---

# Analysis report: show-worktree-context-first / round 1

## Review target

- Reviewer / role: AN-1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 (subagent, auto mode) / `claude-opus-5-5`
- Date: 2026-11-29T20:45:40Z
- Change root / assignment: `openspec/changes/show-worktree-context-first` in checkout `ZeusApps.BellTower-worktrees/show-worktree-context-first` / AN-1
- Task and requirement references: tasks 1.1, 1.2, 2.1, 3.1, 4.1 ([tasks.md](../tasks.md)); requirement "Git branch and worktree context" ([delta spec](../specs/session-identity/spec.md)); [design.md](../design.md) decisions 1 to 3
- Scope and relevant neighboring paths: the 15 manifest files; neighbors `src/BellTower/IO/GitReader.cs`, `src/BellTower/IO/CheckoutCache.cs`, `src/BellTower/Tray/TrayApplication.cs` (cache wiring), `src/BellTower/Cli/NativeSyncCommand.cs`, `src/BellTower/Cli/ListCommand.cs`, `src/BellTower/Cli/PrepareSessionCommand.cs`, `src/BellTower/Hosts/TerminalTitlePump.cs`, `tests/BellTower.Tests/Testing/TestWorkspace.cs`, and the existing `CodexNameService.Sync` callers in `tests/` (`CodexNameTests`, `NativeNameTests`, `CodexSharedRuntimeServiceTests`, `NativeOwnedRuntimeProcessTests`)
- Baseline commit: `64c7aa5`
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline 64c7aa5 -Paths src tests docs openspec/changes/show-worktree-context-first/evidence`: HEAD `64c7aa5cb2b6...`, 14 modified tracked files plus untracked `evidence/full-run.md` (`29c911b79a02...`), tracked diff SHA-256 `8e9730df1f18edc4...`. Summary: `head=64c7aa5 baseline=64c7aa5 files=15 diff=8e9730df1f18 untracked=1/cba04921f27b`
- Before/after identity: after the analysis the same command printed `head=64c7aa5 baseline=64c7aa5 files=15 diff=8e9730df1f18 untracked=1/cba04921f27b`. It matches, and the analyzer wrote nothing; the report write was refused and the text was returned inline. `design.md` is modified in the working tree but is outside the identity paths; the ledger records it as the developer's decision-2 note
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Duplication: shared order | Inspection of `git diff 64c7aa5 -- src` and grep for other context-order builders | Order exists only in `GitContext.ToString` (`src/BellTower/Core/GitContext.cs:5-9`) and `SessionPresentation.Title` (`src/BellTower/Core/SessionPresentation.cs:24-29`). `StripPreview` is sample text only. No caller assembles its own order | Matches acceptance. No finding |
| Duplication: Codex branch rule | Inspection of `SessionPresentation.CodexName` and its 3 callers | The branch comparison lives once, in `CodexName` (`SessionPresentation.cs:10-22`). The pairing "working = `identity.Checkout(session.Directory)`, process = `session.Directory`" is repeated at `CodexNameService.cs:39-40`, `NativeNamePump.cs:51-52` and `SessionCatalog.cs:32` | The rule itself is not duplicated. The repeated pairing is folded into ANALYSIS-001 |
| Provider parity | Inspection of callers and docs diff | Order change and the working-checkout first title write (`TerminalTitleService.cs:109`) apply to both providers; `TerminalTitleTests.TheFirstTitleWriteCarriesTheWorkingCheckoutsContext` is a provider theory. The Codex-only branch suffix answers a Codex-only restriction: the native `git-branch` field is enabled globally in `tui.status_line`. It is documented in `docs/compatibility.md` (footer row and known limitation) and `docs/session-identity.md`. Claude's chip is rendered from the working checkout, so it needs no equivalent | No unexplained parity gap. The exception is limited to the native Codex name. No finding |
| Architecture | Judged against `docs/development.md` layer rules | `CodexName` (pre-existing) is Codex-named presentation text in `Core`. It does no IO and has no provider JSON, so it stays within the `Core` rule ("identity text"). Git reads stay in `IO`/`Sessions`/`Hosts` callers | Acceptable per design decision 2. No finding |
| Complexity / simplification | Inspection of `CodexName` caps | Two-level cap: 40 per part, 80 for the suffix, 100 overall. The per-part caps keep at least 16 branch characters visible when the worktree is long, because `13 + 40 + 11 = 64 < 80`. The suffix cap keeps the name at 20 or more characters. Each constant is needed for a documented guarantee | No removable branch. No finding |
| Simplification: leftovers / old producers | Inspection of the diff | No leftover of the old order, no version branches, no new safeguards | Nothing to remove |
| Performance: tray pump | Inspection of `NativeNamePump.RunAsync`, `CheckoutCache`, `TrayApplication.cs:28-74` | The pump reads both contexts through the shared tray `CheckoutCache` (5 s TTL, key normalized by full path). The process folder key is shared by every Codex session launched there and by sessions working there. Extra Git work happens only when the folders differ: at most one uncached read per distinct process folder per 5 s, usually the one main checkout | Meets "no new Git command per tick on cache hit". No finding |
| Performance: `CodexNameService.Sync` default and `SessionCatalog.List` | Inspection; timing of the 4 `GitReader.ReadUncached` commands in this checkout (`git rev-parse --show-toplevel`, `symbolic-ref`, `--absolute-git-dir`, `--git-common-dir`, 10 iterations) | Measured 141 ms on average per 4-command read inside a repo and 41 ms for one failing `rev-parse` outside a repo (one machine, disposable timing loop, not a benchmark). Both call sites use two separate `new GitReader()` instances, so the per-instance cache never shares a result | Yes, the default adds one uncached read. See ANALYSIS-001 (production CLI paths) and ANALYSIS-002 (tests) |
| Tests | Inspection of the test diff and `Sync` call sites | One theory for the Codex branch rule (`PresentationTests`), one limit test, and one integration test for the default wiring, stored name and association (`CodexNameTests`). The integration test repeats the "different branch" case from the theory, but it is the only test of the `Sync` default wiring and of the "stored name and association unchanged" criterion in task 2.1 | No redundant test to remove. The pump's process-folder argument has no direct test (a coverage gap, not a finding per project facts) |
| Build / test / format | Not run | `evidence/full-run.md` records build, 1906/1906 tests, VS Code tests, `format.ps1 -Verify` and strict validate passing on this identity | Not rerun, to avoid contending with QA-1 for `bin/obj` in the shared checkout. This review is inspection only |

## Findings

### ANALYSIS-001: Sync-path Codex name reads use two cache-less `GitReader` instances, doubling Git children in `list` and `native-sync`

- Severity: suggestion
- Related task / requirement: 2.1; design decision 2 ("no new Git command per tick on a cache hit")
- Locations: `src/BellTower/Sessions/SessionCatalog.cs:32`; `src/BellTower/Sessions/CodexNameService.cs:39-40`; neighbor `src/BellTower/IO/GitReader.cs:8-23` (per-instance cache keyed by the raw directory string)
- Observation: both call sites now evaluate `new GitReader().Read(identity.Checkout(session.Directory))` and `new GitReader().Read(session.Directory)`. Each `GitReader` is new, so neither read can hit a cache. This is true even in the common case where the working checkout equals the process folder (a session launched in the folder it works in). Before the change these paths ran one 4-command read per Codex session. They now run two. `SessionCatalog.List` serves `bell-tower list` (once per Codex session per call) and `CodexNameService.Sync` without arguments serves `bell-tower native-sync` (`NativeSyncCommand.cs:28`). Neither is on the tray tick. The pairing rule (working = `Checkout(dir)`, process = `dir`) is also written out separately at these two sites and in `NativeNamePump.cs:51-52`.
- Proposed improvement and benefit: use one `GitReader` for both reads at each site, for example `var git = new GitReader();` in `List` (shared across sessions) and in `Sync`. When the two paths are equal strings, the second read is a cache hit, which restores the pre-change cost in the common case. Optionally, put the pairing in one place, for example a `static string CodexNameService.Desired(SessionIdentity identity, string directory, Func<string, GitContext> read)` used by `Sync` and `SessionCatalog`. The async pump keeps its own two `ReadAsync` calls. A change of about 3 to 6 lines; no behavior change.
- Behavior-preservation risks: none for the output. `GitReader`'s cache is 5 s and per instance, so sharing it within one CLI invocation cannot serve stale data across invocations. The cache key is not normalized, so `identity.Checkout` values that differ only by a trailing separator still miss. That is harmless.
- Evidence type: source observation, plus a measured per-read cost of about 141 ms (4 Git children, one machine). The saving per Codex session per `list` call is a performance hypothesis derived from it, not measured end to end.
- Verification / measurement plan: optional. Count `GitReader.ChildLaunchCount` for one `List()` over a Codex session whose checkout equals its directory. Expect 4 after the change and 8 now. No new test is required.
- Relationship: none

### ANALYSIS-002: Tests that pass only the working context now spawn real Git children against the developer's own checkout

- Severity: suggestion
- Related task / requirement: 2.1; project facts "Tests" (policy without processes)
- Locations: `src/BellTower/Sessions/CodexNameService.cs:20` and `:39-40` (`process ?? new GitReader().Read(session.Directory)`); callers `Sync(<session>, new GitContext())` in `tests/BellTower.Tests/Providers/CodexNameTests.cs` (for example lines 113-225), `tests/BellTower.Tests/Sessions/NativeNameTests.cs:87-107`, `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs:129-231`, `tests/BellTower.Tests/Hosts/NativeOwnedRuntimeProcessTests.cs:230,260`; neighbor `tests/BellTower.Tests/Testing/TestWorkspace.cs:20-22` (roots under `<repo>/artifacts/unit-tests/<guid>`)
- Observation: about 40 existing test calls pass `context` to skip Git and omit the new `process` argument. Each call that reaches `CodexName` (native sync enabled) now runs an uncached `GitReader.Read(session.Directory)`. Test workspaces sit inside the repository checkout (ignored `artifacts/` folder), so `rev-parse --show-toplevel` succeeds and all 4 Git commands run against the developer's own checkout and branch. Results are unchanged today only because every such call passes `new GitContext()` with a null working branch, so the process branch is never compared. In production, half-supplied arguments never occur: the pump passes both and the CLI passes neither. The mixed case exists only for tests.
- Proposed improvement and benefit: make the two contexts travel together, so a caller supplies both or neither. For example `Sync(SessionState session, (GitContext Working, GitContext Process)? git = null)`: the pump passes `(working, process)`, the CLI passes nothing, and tests pass `(new(), new())`. That removes the hidden Git launches from about 40 test calls (an estimated few seconds of serial Git time at about 140 ms each, before xUnit parallelism) and removes the tests' dependency on the reviewer's checkout. A smaller alternative is to change only the tests to pass `new GitContext(), new GitContext()`, but that keeps an API in which half-supplied arguments silently read Git.
- Behavior-preservation risks: signature change limited to `CodexNameService.Sync`, its 2 product callers and the test call sites. No output change.
- Evidence type: source observation. The suite-time cost is a performance hypothesis based on the per-read timing above; it was not measured in the suite.
- Verification / measurement plan: optional. Run the affected test classes before and after with `--logger "console;verbosity=normal"` and compare durations. Alternatively, confirm that no Git child starts by counting through an injected reader. No new test is required.
- Relationship: same root cause as ANALYSIS-001 (`Sync` defaults with fresh readers). The two can be fixed together

## Re-verification

None (first round).

## Assessment and limitations

- Covered: all tasks in the identity scope for both clients. The shared order is in the two shared renderers only. The first tab-title write follows the working checkout for both providers. The Codex branch suffix is one rule in `SessionPresentation.CodexName`, limited to the documented native-field restriction. The tray pump honors the cache requirement. No duplicated per-provider policy and no unexplained parity gap were found. Both findings are suggestions and not blocking.
- Answer to the assignment question: yes, the default `GitReader.Read(session.Directory)` in `CodexNameService.Sync` is uncached work (a fresh `GitReader` each call), as is the matching read in `SessionCatalog.List`. It runs only on the CLI paths (`native-sync`, `list`) and in tests, never on the tray tick.
- Note for QA/orchestrator (correctness, not analyzed further): `PrepareSessionCommand.cs:32` still builds the pre-launch managed title from the launch folder. No session identity exists at that point, so the working checkout is unknowable there. The spec phrase "including the first tab-title write" is met by `TerminalTitleService`, the first write that knows the session.
- Not performed: build, test and format reruns (see the analysis table), the installed check (task 4.3), and end-to-end timing of either hypothesis. Unexpected writes: none. The analyzer's own report write was refused by the client, and the text was returned inline for the orchestrator to save. Identity is unchanged before and after.
