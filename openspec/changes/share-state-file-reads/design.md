# Design

## Context

See proposal.md (Why). `AtomicFile.Write` writes a temp file with write-through, then calls `File.Move(temp, path, overwrite: true)`, which is `MoveFileEx` with replace. `AtomicFile.Read` uses `File.ReadAllText`, which opens with `FileShare.Read` only. The hook ingress (`BellTower.Protocol/HookOutput.Title`) already opens the same snapshot with `FileShare.ReadWrite | FileShare.Delete`. The main executable's reader is used by `statusline` for both providers.

A probe during apply (DEV-1, 2026-12-20, .NET 10 on Windows 11) corrected the original assumption:
- `File.Move(..., overwrite: true)` throws `UnauthorizedAccessException` while any handle to the target is open, whatever that handle's share mode is. So the status line reader and the hook ingress reader can each cause the tray failure.
- `File.Replace(temp, path, null)` succeeds while the target is open with `FileShare.ReadWrite | FileShare.Delete`. It fails with a sharing violation (`IOException`) when the target is open with `FileShare.Read` only.

The fix therefore needs both sides: readers that share delete, and a writer that replaces instead of moving.

`RefreshOverview` is `async void` and runs on the WinForms context. Once it has returned at its first `await`, an exception it does not catch is rethrown on that context, where the tick handler's broader catch cannot reach it.

## Goals / Non-Goals

**Goals:**
- A state file can be replaced while a Bell Tower reader has it open.
- No exception from writing a regenerated file escapes the overview refresh.

**Non-Goals:**
- Retrying inside `AtomicFile.Write`. The refresh already runs again within about 2 s, and the snapshot heartbeat and staleness rules already allow a missed write.
- Changing the other direct `File.ReadAllText` users that read files Bell Tower does not replace while running, such as setup files and Git metadata. The readers of files the tray rewrites are in decision 3.
- A global unhandled-exception handler for the tray.

## Decisions

1. **Share delete in `AtomicFile.Read`.** Read through a `FileStream` opened with `FileShare.ReadWrite | FileShare.Delete`, decode as UTF-8 the way `File.ReadAllText` does, and keep the 16 MiB limit check. After a replace, the open handle still reads the old file object, and the next read sees the new one, so each read sees one complete version. This matches `HookOutput`, which already does it.
   *Alternative:* retry the move in the writer. Rejected: that only hides the race, adds delays to the UI thread's refresh, and still fails while a reader stays open.
1a. **Replace, not move, in `AtomicFile.Write`.** When the target exists, swap in the temp file with `File.Replace(temp, path, null, ignoreMetadataErrors: true)`. When it does not exist, keep `File.Move(temp, path, overwrite: true)`. `ReplaceFile` stays atomic for readers, and it works while a reader holds the target with delete sharing. Passing `ignoreMetadataErrors` keeps a failure to copy the old file's attributes from failing a state write. If the target disappears between the existence check and the replace, the resulting exception is the same kind as any other write failure, and the caller already handles it.
   *Alternative:* a POSIX-semantics rename through `SetFileInformationByHandle`. Rejected: it needs P/Invoke for no benefit over `File.Replace`.
2. **Catch `UnauthorizedAccessException` in `RefreshOverview`.** Add it to the existing `IOException or InvalidOperationException` filter, so it logs `overview-refresh-failed` as other I/O failures do. This covers holders outside Bell Tower, such as antivirus or the indexer, which the share mode cannot control.
   *Alternative:* catch inside `IdentityPresentationStore.Save`. Rejected: other awaited steps in the refresh (history, progress) can raise the same exception, and the refresh catch is the one place that sees them all.

3. **One reader for files the tray rewrites** (from the review, approved 2026-12-20). VS Code host registrations and the doctor readers of confirmation evidence and `<provider>-observed.json` also read files that Bell Tower replaces while running, so they switch to `AtomicFile.Read`. The registration-specific reader existed only because `AtomicFile.Read` did not share delete, and it is removed. Its 64 KiB limit becomes the shared 16 MiB limit, which is harmless for a local file Bell Tower writes. `IdentityPresentationStore.Read` also treats `UnauthorizedAccessException` as "no snapshot", as `HookOutput` already does, so a status line falls back to Git rather than failing a render.

## Risks / Trade-offs

- [Known limitation: `File.Replace` fails on a symbolic-link target, where `File.Move` replaced the link with a regular file] → A state or settings file that is a symlink, such as a dotfile-managed provider settings file that setup writes, now makes the write fail with an I/O error. Before, the link was silently replaced. Not handled: the maintainer's provider settings and profiles are regular files (QA-001).

- [A reader may now see a file that was replaced or deleted while it reads] → It reads the old complete content, the same result as reading just before the write. `JsonException` handling is unchanged.
- [`overview-refresh-failed` may be logged once per refresh while an outside program holds the file] → Accepted. This is the existing per-failure behavior of that code, and it is rare and transient.
