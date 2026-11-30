> Saved by the orchestrator. Reviewer: AN-1 (code-analyzer), Claude Code 2.1.332, auto mode subagent, model `claude-opus-5-5`. The client refused the reviewer's single native write attempt; the reviewer did not quote the refusal message. The report below is the reviewer's returned text, verbatim.

# Analysis report: verify-signed-releases-and-update-policy / AN-1

## Review target

- Reviewer / role: code-analyzer subagent (AN-1) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 / subagent, non-interactive / claude-opus-5-5
- Date: 2026-11-30T17:15:33Z
- Change root / assignment: `openspec/changes/verify-signed-releases-and-update-policy` / AN-1
- Task and requirement references: tasks 1.1, 1.2, 2.1, 3.1, 4.1, 4.2 ([tasks](../tasks.md)); requirements "Publisher-signed feed offers" and "Nonblocking stable release discovery" ([spec](../specs/application-distribution/spec.md)); [design](../design.md), [proposal](../proposal.md), [evidence](../evidence/full-run.md)
- Scope and relevant neighboring paths: `.github/workflows/release.yml`, `docs/releases.md`, `docs/installation.md`, `docs/compatibility.md`, `docs/release-signing-key.pub.pem`, `src/BellTower/BellTower.csproj`, `src/BellTower/Updates/ReleaseClient.cs`, `src/BellTower/Updates/ReleaseSignatureVerifier.cs`, `src/BellTower/Tray/TrayApplication.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `tests/BellTower.Tests/Updates/DiscoveryTests.cs`, `tests/BellTower.Tests/Updates/ReleaseSignatureVerifierTests.cs`, `tests/BellTower.Tests/Tray/AutomaticUpdateSettingTests.cs`. Neighbors read: `src/BellTower/Updates/UpdateDiscovery.cs`, `src/BellTower/Updates/ReleaseOffer.cs`, `src/BellTower/Cli/UpdateCommand.cs`, `src/BellTower/IO/ConfigStore.cs`, `tests/BellTower.Tests/IO/StorageTests.cs`
- Baseline commit: `ac87a86` (uncommitted developer handoff on branch `verify-signed-releases-and-update-policy`)
- Implementation identity: `scripts/review-identity.ps1 -Baseline ac87a86 -Paths .github src tests docs openspec/changes/verify-signed-releases-and-update-policy/evidence` before the analysis gave:
  - HEAD `ac87a86a530833db19f1a624690bd22cb4296ccc`
  - manifest: 5 untracked (`docs/release-signing-key.pub.pem`, `evidence/full-run.md`, `ReleaseSignatureVerifier.cs`, `AutomaticUpdateSettingTests.cs`, `ReleaseSignatureVerifierTests.cs`) and 9 modified
  - tracked diff SHA-256 `86ab56717ce760cf76709e5d32634d2f343c278106550880d690d69977a6e91d`
  - summary `head=ac87a86 baseline=ac87a86 files=14 diff=86ab56717ce7 untracked=5/86f2346085eb`
- Before/after identity: after the analysis the same command printed `head=ac87a86 baseline=ac87a86 files=14 diff=86ab56717ce7 untracked=5/86f2346085eb`. It is identical to the before run and to the assignment. No unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| duplication | Read the asset checks in `ReleaseClient.CheckAsync` | The asset-presence predicate is written twice (lines 48-49 and 51-52) | ANALYSIS-001 |
| simplification | Read the verifier and its call site | The verifier uses try / empty catch / throw; the client returns two differently shaped trust errors | ANALYSIS-002 |
| duplication (tests) | Compared `AutomaticUpdateSettingTests` with `StorageTests` | `StorageTests` lines 134-169 already test that `ConfigStore.Update` keeps unknown fields; the new test reaches the tray only through a test-only static helper | ANALYSIS-003 |
| complexity / consistency | Read the tray menu `Opening` handlers | The new item syncs from disk in the update handler; all other checkboxes sync from the cached `config` in the settings handler | ANALYSIS-004 |
| duplication (docs) | Compared `docs/releases.md` with `docs/release-signing-key.pub.pem` | The inline PEM block is a byte copy of the embedded file | ANALYSIS-005 |
| leftovers | `git grep MetadataUrl ac87a86` and the current tree | `ReleaseOffer.MetadataUrl` is unused at baseline and now; `ReleaseClient` derives the descriptor and `.sig` names | ANALYSIS-006 |
| architecture | Read against the `docs/development.md` layers | The verifier sits in `Updates` beside `ReleaseClient`; the tray binds through `ConfigStore` like the other settings; the key is embedded from `docs/` as one source and the workflow reads it through a sparse checkout | No drift. The `../../docs` embed crosses trees but is the accepted single-source design |
| architecture (workflow) | Read the `release.yml` publish step | It fails closed when the secret is missing, signs and then verifies with the repository key, and adds `.sig` to `gh release create`; the validate workflow is untouched | No finding. Two implementations (PowerShell and C#) cannot be avoided across workflow and client |
| parity | Read the changed paths | No provider adapter, hook or per-provider code is touched; the update path and the tray setting are provider-neutral, so Claude Code and Codex share one path | No parity gap and no duplicated per-provider policy |
| performance | Read the code (no measurement) | The verifier imports the PEM on every `Verify`; the client adds one request of at most 1 KB per check; automatic checks run at most once per 24 h | Hypothesis: negligible. No measurement warranted |
| tests (one per behavior) | Read `ReleaseSignatureVerifierTests` and the new `DiscoveryTests` theory | Verifier: one valid case plus one theory (tampered, empty, wrong key). Client: missing asset (owned by the client) and foreign signature (proves the verifier is wired in) | No redundancy beyond ANALYSIS-003 |
| formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <7 changed .cs files>` | exit 0 | passed |

## Findings

### ANALYSIS-001: `.sig` presence check copies the asset-presence predicate

- Severity: suggestion
- Related task / requirement: 1.2; Publisher-signed feed offers
- Locations: `src/BellTower/Updates/ReleaseClient.cs` lines 48-53, at `ac87a86` plus the working tree
- Observation: the rule "exactly one asset with this name and this download URL" appears inside `required.Any(...)` (lines 48-49) and again for `signatureName` (lines 51-52). The separate check is needed, because a missing `.sig` must return a trust error rather than the silent `new()` used for incomplete releases. The predicate itself does not need a second copy.
- Proposed improvement and benefit: add a local function `bool Published(string name) => assets.Count(a => a.GetProperty("name").GetString() == name && a.GetProperty("browser_download_url").GetString() == url + name) == 1;`. Then use `required.Any(name => !Published(name))` and `!Published(signatureName)`. The rule exists once and the code is about two lines shorter.
- Behavior-preservation risks: none, as long as the outcomes stay the same: an incomplete release returns no offer and no error, and a missing `.sig` returns `Error`.
- Evidence type: source observation
- Verification / measurement plan: the existing `DiscoveryTests` (incomplete-release theory and the unsigned case) pass unchanged.
- Relationship: none

### ANALYSIS-002: one trust failure has two shapes, and the verifier uses exceptions for control flow

- Severity: suggestion
- Related task / requirement: 1.1, 1.2; Publisher-signed feed offers ("the check reports a trust error")
- Locations: `src/BellTower/Updates/ReleaseSignatureVerifier.cs` lines 12-24; `src/BellTower/Updates/ReleaseClient.cs` lines 53, 55 and 62-63
- Observation: a missing `.sig` returns `Error: "Release is not signed."` directly. An invalid signature falls through an empty `catch` in the verifier into `throw new InvalidDataException(...)`. The client's broad catch filter then turns that into `"Release check unavailable: Release signature is invalid."`, so a trust failure reads like an availability failure. The verifier's try / empty catch / throw exists only to merge two cases into one exception: `VerifyData` returning `false`, and a malformed key.
- Proposed improvement and benefit: make the verifier return `bool` (`IsValid`). It returns `false` when `VerifyData` returns `false` and when it catches `CryptographicException` or `ArgumentException`. The client then returns `new(Error: "Release signature is invalid.")`, the same shape as the unsigned case. This removes the throw-and-catch round trip, and both errors read as trust errors. The `InvalidDataException` entry in the client's catch filter stays, because the size-limit and metadata checks still need it.
- Behavior-preservation risks: the outcome is unchanged (no offer, `Error` set, cache not validated). `ReleaseSignatureVerifierTests` switch from `Assert.Throws` to `Assert.True` / `Assert.False`, with the same number of tests. Only the error text changes.
- Evidence type: source observation
- Verification / measurement plan: the two verifier tests and the `DiscoveryTests` trust-error theory pass after the change.
- Relationship: none

### ANALYSIS-003: the tray test re-tests `ConfigStore` through a test-only seam

- Severity: suggestion (needs a decision, because task 2.1 asks for this test)
- Related task / requirement: 2.1; Nonblocking stable release discovery, scenario "Toggle from the tray"
- Locations: `src/BellTower/Tray/TrayApplication.cs` line 57 (`internal static void SetAutomaticUpdates`) and line 91; `tests/BellTower.Tests/Tray/AutomaticUpdateSettingTests.cs` (20 lines); existing coverage in `tests/BellTower.Tests/IO/StorageTests.cs` lines 134-169
- Observation: `SetAutomaticUpdates` is the one-liner `configuration.Update(c => c.Updates.Enabled = enabled)`, and it exists only so the test can call it. The test checks that `ConfigStore.Update` sets a field and keeps unknown top-level and nested fields. `StorageTests` already covers that policy (`futureSetting` and nested `reminders.futureReminder`). The test never touches the tray wiring (the `Click` binding or the `Opening` refresh), so it proves nothing about the tray that the store tests do not already prove. Project facts say: "Do not test the same policy again through another layer." `DiscoveryTests` already covers live reload: a disabled config suppresses the hint and the automatic check.
- Proposed improvement and benefit: inline the update in the click handler as Mute and Voice do (`automaticUpdates.Click += (_, _) => configuration.Update(c => c.Updates.Enabled = automaticUpdates.Checked);`) and delete `AutomaticUpdateSettingTests.cs`. This removes one test-only member and one redundant test.
- Behavior-preservation risks: no product behavior changes. What it breaks is the literal wording of task 2.1 ("Test that it flips the setting and keeps other config fields") and the design's Verification bullet. The orchestrator or user has to choose between the plan wording and the one-test-per-behavior rule.
- Evidence type: source observation
- Verification / measurement plan: Release build and the full suite. `StorageTests` and `DiscoveryTests` still cover preservation and the disabled behavior.
- Relationship: none

### ANALYSIS-004: the new checkbox uses a second state-sync mechanism

- Severity: suggestion
- Related task / requirement: 2.1
- Locations: `src/BellTower/Tray/TrayApplication.cs` line 96 (inside the update `Opening` handler, lines 93-99), compared with lines 168-176 (the settings `Opening` handler) and the click handlers at lines 118-122 and 127-131
- Observation: Mute, Voice, microphone-aware voice, native presentation and reminders all set `Checked` from the cached `config` in one `Opening` handler. That cache is refreshed on the tick, and for native presentation and reminders also right after the click. The new item instead reads `config.json` from disk on every menu open (`configuration.Read().Updates.Enabled`), in the separate update handler. That is two rules for one job.
- Proposed improvement and benefit: set `automaticUpdates.Checked = config.Updates.Enabled;` in the settings `Opening` handler, and refresh `config = configuration.Read();` in its click handler, as native presentation does. All checkboxes then sync the same way, and each menu open does one less disk read.
- Behavior-preservation risks: keep the refresh after the click. Without it, reopening the menu before the next tick could show the old value, the same quirk Mute and Voice already have. Discovery reads `ConfigStore` directly and is unaffected.
- Evidence type: source observation
- Verification / measurement plan: inspection only. No new test, because a review does not request tests for suggestions.
- Relationship: independent of ANALYSIS-003. If ANALYSIS-003 is accepted, the inlined click handler can include the refresh.

### ANALYSIS-005: the public key is copied inline in `docs/releases.md`

- Severity: suggestion
- Related task / requirement: 4.1, 3.1
- Locations:
  - `docs/releases.md` lines 45-50 (inline PEM block), line 52 (fingerprint) and line 54 (pending note)
  - `docs/release-signing-key.pub.pem`
  - other pending markers: `src/BellTower/Updates/ReleaseSignatureVerifier.cs` line 9, the `docs/compatibility.md` "Publisher-signed updates" row, and `src/BellTower/Diagnostics/CapabilityMatrix.cs` line 75
- Observation: the code keeps one source for the key: the file, which is embedded in the assembly and read by the workflow. The docs repeat its PEM bytes inline right after linking that file. Replacing the placeholder therefore means changing the file, the inline block and the fingerprint together, and clearing a "pending" marker in four places. A stale inline block would contradict the key the client and workflow actually use. The manual `openssl` check reads the file, not the block.
- Proposed improvement and benefit: drop the inline PEM block and keep the link and the fingerprint. The fingerprint is a short, independent check value, and replacing the key then means editing only the file and one hash. Optionally also drop the code `TODO` in the verifier, which repeats the docs pending note.
- Behavior-preservation risks: none for the product. Readers open the linked file to copy the key; the link sits next to the fingerprint.
- Evidence type: source observation
- Verification / measurement plan: read `docs/releases.md` after the edit. `CapabilityMatrixTests` is unaffected, because it checks the compatibility row, not `releases.md`.
- Relationship: none

### ANALYSIS-006: unused `ReleaseOffer.MetadataUrl` is a second copy of the descriptor-name rule

- Severity: suggestion (pre-existing, neighboring code)
- Related task / requirement: 1.2
- Locations: `src/BellTower/Updates/ReleaseOffer.cs` line 12
- Observation: `MetadataUrl => Url[..^4] + ".release.json"` has no reference in `src`, `tests` or `scripts`, either at baseline `ac87a86` or now. The feed path derives the descriptor and signature names in `ReleaseClient.CheckAsync` (lines 46 and 51). `DistributionJson.Options` serializes read-only properties, so the only effect of `MetadataUrl` is an unused `metadataUrl` field in `updates/release-cache.json`.
- Proposed improvement and benefit: delete the line. This removes one dead member and one copy of the naming rule.
- Behavior-preservation risks: the cache no longer contains `metadataUrl`. Every version deserializes `ReleaseOffer` through its constructor (`Contract`, `ArchiveHash`) and ignores an extra or missing field, so switching versions in either direction is unaffected.
- Evidence type: source observation (`git grep MetadataUrl ac87a86` finds only the definition)
- Verification / measurement plan: Release build and the full suite.
- Relationship: none

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | not applicable (first analysis) |

## Assessment and limitations

The implementation is small and follows the rescoped design:

- built-in `ECDsa`, with no new packages
- one key file that both the client and the workflow use
- a feed-only check that runs before deserialization
- a workflow step that fails closed
- a tray item bound through the existing `ConfigStore`

I found no architectural drift, no parity gap and no performance concern. All six findings are optional suggestions. ANALYSIS-003 needs an orchestrator or user decision, because removing the test conflicts with the literal wording of task 2.1.

Two observations fall outside analyzer scope. They are for QA or orchestrator triage and are not raised as findings:

- `CheckAsync` checks the signature before `UpdateDiscovery` and `UpdateCommand` compare the release with the effective version. While the feed's latest release is the unsigned 0.1.11, a build with this change shows "Release is not signed." from the tray's "Check for updates". `bell-tower update --check` throws `IOException` and exits non-zero instead of reporting "No newer compatible stable release available." This lasts only until the first signed release, and whether it is acceptable is a correctness question.
- `CapabilityMatrix` and `docs/compatibility.md` mark "Publisher-signed updates" as supported. Yet the embedded key is a placeholder whose private key was discarded, and the real workflow run was not performed. Whether that is honest enough is a call for QA and the orchestrator (the placeholder itself was accepted).

Not performed:

- the Release build and the full test suite (developer evidence reports them passed; QA-1 owns functional checks)
- any performance measurement (not warranted at one check per day)
- the real workflow run (the secret is pending)

My one attempt to write the assigned report was refused by the client, so the report text is inline. I made no other writes.
