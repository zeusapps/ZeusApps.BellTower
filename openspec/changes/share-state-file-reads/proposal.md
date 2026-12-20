# Proposal

## Why

The installed tray (0.2.9003) showed the WinForms unhandled-exception dialog with `UnauthorizedAccessException: Access to the path is denied` from `AtomicFile.Write`. The call came from `IdentityPresentationStore.Save`, called by `TrayApplication.RefreshOverview`. About every 2 s the tray replaces each session's presentation snapshot (`presentations/<hash>.json`) by renaming a temp file over it. Meanwhile, the `statusline` command of Claude Code or Codex reads the same file through `AtomicFile.Read`, which uses `File.ReadAllText`. That opens the file without delete sharing. On Windows a rename cannot replace a file that another handle holds open without delete sharing, so the rename fails with access denied. `RefreshOverview` is `async void` and catches only `IOException` and `InvalidOperationException`. The exception therefore reaches the message loop instead of the tray's refresh-failure handling. A lost snapshot write does little harm: the next tick rewrites it, and readers fall back to Git. A crash dialog is the wrong outcome.

## What Changes

- Bell Tower's shared state-file reader opens files with read, write and delete sharing, the same as the hook ingress's snapshot reader already does (`HookOutput`). A writer can then replace a state file while a reader has it open. The reader still sees one complete version: the old one or the new one.
- Bell Tower's shared state-file writer swaps the new content in with a file replace when the file exists. A rename cannot replace a file that any reader has open, even one that shares delete; this was found during implementation.
- The tray's overview refresh treats `UnauthorizedAccessException` like an I/O failure. It logs the existing `overview-refresh-failed` code and tries again on the next refresh. Something outside Bell Tower holding a file, such as antivirus or the search indexer, then costs one refresh and never shows a dialog.
- No change to file formats, file locations, what readers can see during a write, provider integration or logging codes.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-tracking`: adds a requirement that local state files can be replaced while another Bell Tower process reads them, and that a failed write to a regenerated file does not interrupt the tray.

## Impact

- Code: `src/BellTower/IO/AtomicFile.cs` (`Read` share mode, `Write` replace) and `src/BellTower/Tray/TrayApplication.cs` (`RefreshOverview` catch).
- Every `AtomicFile.Read` user gets the sharing. That includes config, identities, attachments, launch presentations and the presentation snapshot. Every `AtomicFile.Write` user gets the replace.
- Both providers: the Claude Code and Codex status lines use the same reader, and both providers' sessions use the same tray refresh. Nothing differs by provider.
- Tests: one regression test in `tests/BellTower.Tests/IO/StorageTests.cs`.
