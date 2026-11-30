> Saved by the orchestrator. Reviewer: AN-2 (code-analyzer), Claude Code 2.1.332, auto mode subagent, model `claude-opus-5-5`. The client refused the reviewer's native write with: "Subagents should return findings as text, not write report files". The report below is the reviewer's returned text, verbatim.

# Analysis report: verify-signed-releases-and-update-policy / AN-2

## Review target

- Reviewer / role: code-analyzer subagent (AN-2) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 / subagent, non-interactive / claude-opus-5-5
- Date: 2026-11-30T18:27:14Z
- Change root / assignment: `openspec/changes/verify-signed-releases-and-update-policy` / AN-2 (light recheck of ANALYSIS-001..006 plus regression of the DEV-2 round)
- Task and requirement references: tasks 1.1, 1.2, 2.1, 4.1 ([tasks](../tasks.md)); requirements "Publisher-signed feed offers" and "Nonblocking stable release discovery" ([spec](../specs/application-distribution/spec.md)); [evidence](../evidence/full-run.md)
- Scope and relevant neighboring paths: the 11 files in the DEV-2 handoff:
  - `docs/compatibility.md`, `docs/release-signing-key.pub.pem`, `docs/releases.md`
  - `evidence/full-run.md`
  - `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `src/BellTower/Tray/TrayApplication.cs`
  - `src/BellTower/Updates/ReleaseClient.cs`, `src/BellTower/Updates/ReleaseOffer.cs`, `src/BellTower/Updates/ReleaseSignatureVerifier.cs`
  - `tests/BellTower.Tests/Updates/ReleaseSignatureVerifierTests.cs`, and the deleted `tests/BellTower.Tests/Tray/AutomaticUpdateSettingTests.cs`

  Neighbors read: `.github/workflows/release.yml` (lines 45-58), `src/BellTower/Cli/UpdateCommand.cs` (lines 46-56), and the error consumers at `TrayApplication.cs` line 335 and `UpdateDiscovery.cs` line 50.
- Baseline commit: `2ef5290` (uncommitted DEV-2 handoff on branch `verify-signed-releases-and-update-policy`)
- Implementation identity: `scripts/review-identity.ps1 -Baseline 2ef5290 -Paths src tests docs openspec/changes/verify-signed-releases-and-update-policy/evidence` before the analysis gave:
  - HEAD `2ef5290419b9c3cd17ddb177c6da682ae798445e`
  - manifest: 1 deleted (`AutomaticUpdateSettingTests.cs`), 10 modified, 0 untracked
  - tracked diff SHA-256 `47126a9a2065b780dcb07523be2c8d703e69ebf12be7cd641007dd9e543940ba`
  - summary `head=2ef5290 baseline=2ef5290 files=11 diff=47126a9a2065 untracked=0/e3b0c44298fc`
- Before/after identity: after the analysis the same command printed `head=2ef5290 baseline=2ef5290 files=11 diff=47126a9a2065 untracked=0/e3b0c44298fc`. This is identical to the before run and to the assignment. No unexpected mutation.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md): ANALYSIS-001, ANALYSIS-002, ANALYSIS-003, ANALYSIS-004, ANALYSIS-005, ANALYSIS-006

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| recheck ANALYSIS-001..006 | `git diff 2ef5290 -- src tests docs` and inspection | See Re-verification | all six applied as proposed |
| leftovers | `git grep -n -E 'SetAutomaticUpdates\|MetadataUrl\|metadataUrl\|signatures\.Verify\|placeholder key\|key pending' -- src tests scripts docs .github` | No match in the update path. The only `.Verify(` hits are unrelated (`VsCodeNavigator`, `CodexSharedTransport`, `IngressProvision` and their tests) | none of the removed members, the `TODO` or the pending notes remain |
| regression: error shape | Read `ReleaseClient.cs` lines 48-64 and every `Error` consumer | Both trust failures now return `new(Error: ...)` before deserialization. `InvalidDataException` stays in the catch filter for the size limit and the metadata checks (lines 57 and 60). The consumers: the tray shows `result?.Error` (line 335); `UpdateDiscovery` skips cache validation on any `Error` (line 50); `UpdateCommand` throws `IOException(error)` (line 51). No test asserts the old wording; `DiscoveryTests` lines 52 and 61 check only `NotNull` | no regression; only the message text changed, as AN-1 predicted |
| regression: tray state sync | Read `TrayApplication.cs` lines 89-96, 120-133 and 170-180 | `automaticUpdates` is declared in the same constructor, before the settings `Opening` handler. That handler now sets `Checked` from the cached `config`. The click handler refreshes `config` as native presentation and reminders do. The update `Opening` handler no longer reads from disk | one sync mechanism; no regression |
| regression: key and docs | Recomputed the DER SHA-256 of `docs/release-signing-key.pub.pem` (`ECDsa.ImportFromPem`, then `ExportSubjectPublicKeyInfo`) | `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`, curve `nistP256`. It matches `docs/releases.md`, `evidence/full-run.md` and the ledger entry for the regenerated key | consistent |
| regression: key-change procedure | Compared `docs/releases.md` step 3 with `.github/workflows/release.yml` | Line 53 is the `ImportFromPem` of the repository key file, as the docs quote. The bridging sequence is correct for "a client trusts only the key built into its own version": the new public key goes into the repository so the bridging build trusts it, the old private key signs, the verify step uses the old key temporarily, then both switch | correct |
| regression: capability honesty | Compared the `CapabilityMatrix.cs` line 75 row with the `docs/compatibility.md` row | Both say `unverified` for Claude Code and Codex, with the same reason ("implemented with the release key provisioned; no signed release published yet") | consistent; provider-neutral (one `Same(...)` row), no parity gap |
| regression: known limitation | Compared `docs/releases.md` with `UpdateCommand.cs` lines 49-51 and `TrayApplication.cs` line 335 | Both documented behaviors match the code: "Release is not signed." on Check for updates, and a non-zero exit from `update --check` | accurate |
| tests (one per behavior) | Read `ReleaseSignatureVerifierTests.cs` and the deleted test | Same test count: one valid case plus one theory, now using `Assert.True` and `Assert.False`. The deleted tray test duplicated the preservation coverage in `StorageTests` | no redundancy left |
| parity | Read the changed paths | No provider adapter, hook or per-provider code is touched. Both clients share the update path and the tray setting | no parity gap |
| formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <6 changed .cs files>` | exit 0 | passed |
| build / tests | not run | DEV-2 evidence reports a clean Release build and 1840/1841, with one unrelated timing flake. QA-2 owns functional checks. I did not build, to avoid competing with a concurrent QA build for shared `obj` outputs | not performed (owned by QA-2) |

## Findings

**No findings.** ANALYSIS-021..ANALYSIS-030 are unused.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `diff=47126a9a2065` | `ReleaseClient.cs` line 48 defines the local function `Published(name)` once. Line 49 uses it in `required.Any(name => !Published(name))` and line 52 in `!Published(signatureName)`. Outcomes are unchanged: an incomplete release returns `new()`, and a missing `.sig` returns `Error` | verified |
| ANALYSIS-002 | `diff=47126a9a2065` | `ReleaseSignatureVerifier.IsValid` returns the `VerifyData` result, or `false` on `CryptographicException` or `ArgumentException`, without throwing. `ReleaseClient.cs` lines 55-56 return `new(Error: "Release signature is invalid.")`, the same shape as the unsigned case. `InvalidDataException` stays in the catch filter for the other checks. The verifier tests use `Assert.True` and `Assert.False`, with the same count | verified |
| ANALYSIS-003 | `diff=47126a9a2065` | `SetAutomaticUpdates` is removed and has no remaining references. The click handler calls `configuration.Update(...)` directly. `AutomaticUpdateSettingTests.cs` is deleted. The ledger records that the user accepted this over the original wording of task 2.1 and updated the tasks and design | verified |
| ANALYSIS-004 | `diff=47126a9a2065` | The settings `Opening` handler sets `automaticUpdates.Checked = config.Updates.Enabled;` (line 177). The click handler refreshes `config = configuration.Read();` (line 93). The update `Opening` handler no longer reads from disk on each open | verified |
| ANALYSIS-005 | `diff=47126a9a2065` | The inline PEM block is gone from `docs/releases.md`. The link and the fingerprint remain, and the fingerprint matches the recomputed DER hash. The `TODO` in the verifier and the "pending" wording in the docs and the capability row are removed | verified |
| ANALYSIS-006 | `diff=47126a9a2065` | `ReleaseOffer.MetadataUrl` is removed. No reference to `MetadataUrl` or `metadataUrl` remains in `src`, `tests`, `scripts`, `docs` or `.github` | verified |

## Assessment and limitations

DEV-2 applied all six AN-1 suggestions as proposed. The round's other edits agree with those changes and with each other:

- the regenerated key, whose recomputed fingerprint matches
- the `unverified` capability row, the same in code and docs
- the key-change procedure, with a correct workflow line reference
- the known-limitation note, which matches the code

No regression, leftover, second mechanism or parity gap was introduced.

Not performed:

- the Release build and the test suite (QA-2 owns them; DEV-2 evidence reports them)
- the real workflow run (there is no signed release yet)
- performance measurement (not warranted)

The client refused my single native write of this report, so the orchestrator saves it. I made no other writes. The orchestrator owns ledger status.
