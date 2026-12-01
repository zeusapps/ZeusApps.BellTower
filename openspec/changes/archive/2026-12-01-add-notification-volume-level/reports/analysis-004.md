> Saved by the orchestrator (Claude Code). Reviewer: code-analyzer AN-4, Claude Code (version not exposed), subagent light review, claude-sonnet-5-5 (recorded cost-efficient override for a text-only target). The client refused the reviewer's own write with the message "Subagents should return findings as text"; the returned text follows verbatim.

# Analysis report: add-notification-volume-level / AN-4 (light review of DEV-4, ANALYSIS-031 recheck)

## Review target

- Reviewer / role: code-analyzer (AN-4) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not exposed to the agent) / subagent, light review (text-only target) / claude-sonnet-5-5 (cost-efficient override recorded by the orchestrator)
- Date: 2026-12-01
- Change root / assignment: openspec/changes/add-notification-volume-level / AN-4
- Task and requirement references: tasks 2.1, 5.1; ANALYSIS-031 ([analysis-003](analysis-003.md)); DEV-4 in [findings](findings.md)
- Scope and relevant neighboring paths: `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `docs/compatibility.md`, `src/BellTower/Core/NotificationVolume.cs` (comment only), `README.md`, `src/BellTower/Diagnostics/DiagnosticsReporter.cs` (scope text), `tests/BellTower.Tests/Diagnostics/CapabilityMatrixTests.cs` (read), evidence/manual-002.md and evidence/probe-002.md
- Baseline commit: 0b207ae
- Implementation identity (before): `head=0b207ae baseline=0b207ae files=15 diff=7634e4ef3924 untracked=4/47c68770d2d2`; tracked diff SHA-256 7634e4ef39245d2378d47cd3eb0ec30225ccfefb523bf6d75888dcb5cbb062be; untracked: VolumeCommand.cs 146a9bad..., NotificationVolume.cs 150c384c..., WindowsVolume.cs e7b3e8bf..., NotificationVolumeTests.cs d08abc10...
- Before/after identity: the same command after the analysis printed the identical summary line (`diff=7634e4ef3924 untracked=4/47c68770d2d2`); no unexpected mutation
- Prior reports / rechecked findings: [analysis-001](analysis-001.md), [analysis-002](analysis-002.md), [analysis-003](analysis-003.md); recheck of ANALYSIS-031

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Capability matrix row | Read the diff of `CapabilityMatrix.cs` and `CapabilityMatrixTests.cs` | `.. Same("Notification volume", Supported, ...)` gives one claude and one codex row. The reason is 176 characters, under the test limit of 200. Both provider cells of the compatibility row start with the word "supported", which is the state the doc-sync test compares. The surface name matches the compatibility row name exactly. | Correct; no state mismatch. No new test is needed. |
| Compatibility row vs evidence | Read the row against `evidence/manual-002.md` and `evidence/probe-002.md` | manual-002 lists the 0.1.9060 cases the row claims: audible levels, Off, speech matching the tone, tray submenu, live Claude Code, Codex and mixed alerts, and the Mute, Voice and microphone spot checks (the table row "skipped" is closed by the follow-up notes in the same file). Slope check for "about slider^1.745 across 10% to 95%": 10% gives ln(0.0183)/ln(0.1) = 1.74, 50% gives 1.746, 95% gives 1.75, consistent with the sweep table. | The claims match the evidence. The 1.745 fit is derived in the doc, not printed in probe-002, which holds the raw sweep; acceptable. |
| ANALYSIS-031 recheck | Read the `NotificationVolume.cs` comment and the compatibility row paths | Code comment now reads `(add-notification-volume-level evidence/probe-002.md)`. The compatibility row names `openspec/changes/add-notification-volume-level/evidence/probe-002.md` and `.../evidence/manual-002.md`; both files exist at those paths today. | Findable now (see Re-verification). One archive-time residual, ANALYSIS-041. |
| Duplication of the accuracy statement | Compared the `README.md` Notification volume paragraph, the `DiagnosticsReporter.cs` scope constant, the `CapabilityMatrix.cs` reason and the `docs/compatibility.md` row | All four say the same: the level is matched to the measured Windows volume curve and is approximate where a device's curve differs. README and the doctor scope also share the master-never-changed, mid-alert-change and tone-loudness caveats. The Off/restart limitation has the same meaning in README, the doctor Off branch and the compatibility row. The formula `min(1, (target/master)^1.75)` appears only in code and the compatibility row. | Consistent; no contradiction. The repetition is by design (user, doctor, matrix, evidence), so no finding. |
| Safety and hygiene | Read the added text for secrets and machine information | Only repository-relative paths, versions and the role word "maintainer". No user names, home paths or hosts. | Passed. |
| Not performed | Build, tests, format, audio | Text-only target; functional checks belong to QA. No audio played and no system volume changed. | not performed |

## Findings

### ANALYSIS-041: The evidence references break when the change is archived

- Severity: suggestion
- Related task / requirement: 5.1; ANALYSIS-031
- Locations: `docs/compatibility.md:88` (three references: `openspec/changes/add-notification-volume-level/evidence/manual-002.md` twice and `.../evidence/probe-002.md` once); `src/BellTower/Core/NotificationVolume.cs:6` (`add-notification-volume-level evidence/probe-002.md`, not a full path). For the expected form see the archived links in other rows of `docs/compatibility.md` (for example `openspec/changes/archive/2026-10-28-fix-codex-hook-command-shell/evidence/...`).
- Observation: the paths are correct while the change is active. After `opsx:archive` the files move to `openspec/changes/archive/<date>-add-notification-volume-level/evidence/`, so the three compatibility references and the code comment stop resolving. The comment also lacks the `openspec/changes/` prefix, so it cannot be opened as a path even now (it can still be found by the change name).
- Proposed improvement and benefit: make the archive step rewrite the four references to the dated archive path, as the other rows do. Optionally write the comment as the full repository-relative path. A future reader can then open the curve data when a device sounds wrong.
- Behavior-preservation risks: none; comment and documentation only. The `EverySurfaceIsARow...` test reads the row name and the leading state word only, so a path edit does not affect it.
- Evidence type: source observation
- Verification / measurement plan: after archive, check each of the four paths from a clean checkout (`Test-Path`).
- Relationship: narrows ANALYSIS-031. The DEV-4 fix resolved the findability gap, and only the archive move remains.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-031 | `diff=7634e4ef3924 untracked=4/47c68770d2d2` | The comment names the change; the compatibility row uses repository-relative paths and both evidence files exist there. Both are findable from `src/` and `docs/` today. The archive-time update that analysis-003 deferred is not done and cannot be done before archive (see ANALYSIS-041). | verified for the present state; the archive follow-up is carried by ANALYSIS-041 (closure is the orchestrator's) |

## Assessment and limitations

- This was a correctness and safety review of text and one data row only, with no architecture review. The matrix state, the compatibility row, the evidence it cites and the four accuracy statements are consistent. There is no parity gap: both providers carry a Supported row backed by manual-002 (Claude Code, Codex and mixed sessions).
- The manual acceptance was run on a dirty 0.1.9060 build; later changes were text only, so I treated it as applying to the reviewed code. I did not diff the build against this target.
- Not performed: build, tests, format verification, audio or system volume checks.
- Unexpected writes: none; the target identity is unchanged.
- Decision needed: none. Triage ANALYSIS-041 as an archive-step item.
