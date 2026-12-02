# Session titles

> The naming and selection policy on this page is superseded by [session identity](session-identity.md): read-only `status`/`instructions` operations no longer select a change, Claude Code follows the same rules as Codex, and a verified native user title takes precedence over derived names. This page remains the record of the Codex name transport and its trials.

Bell Tower resolves **manual name > session-selected OpenSpec change > project directory**. Two sessions in one repository can select different changes and keep separate titles. Selection updates preserve the palette, wait episode, elapsed time, acknowledgment, and viewed state.

## Normal launch and resume

After desktop setup, open your usual **Codex** terminal profile and use `/resume` as usual. The profile loads the installed launcher automatically, including after a terminal or machine restart. No Bell Tower command or repeated setup is needed for each session. OpenSpec operations performed by the agent select the change; you do not need to run a command yourself to set the title.

Resuming the same conversation restores its saved change, manual override, palette, and native-name ownership. It does not require another OpenSpec selection. Later agent selections update that conversation again. A native name edited outside Bell Tower remains protected across restarts.

An already-running session launched by the older standalone module keeps its original runtime until it exits. Reopening the Codex profile loads the updated integration; resuming an old conversation from there uses its saved identity. Merely using `/resume` inside an old standalone process does not replace that process's runtime.

## Automatic selection

Both providers use the existing main-session `Bash` tool hooks with matching `tool_use_id` values. Recognized literal invocations include:

```text
openspec new change my-change
openspec status --change my-change --json
openspec instructions apply --change=my-change --json
openspec status --change my-change --store my-store --json
```

Ordinary single/double quoting and a leading PowerShell call operator for a literal executable path are supported. Change names are kebab-case. A successful `status` or `instructions` response must be JSON with matching `changeName`, a schema, and an absolute resolved root. For local `new change`, Bell Tower requires the exact success marker and scaffold metadata. Store-based `new change` needs a later JSON `status`/`instructions` operation before it is associated.

Bell Tower ignores failures, listings, capability reads, background-agent selections, missing pre-tool receipts, ambiguous shell programs, substitutions, pipes, and hidden nested orchestration that does not expose a literal underlying command. It never guesses from prompt text, the only active change, or directory modification time. An explicit operation addressing one change counts as selection, including read-only status/instructions requests.

If selection is not observable, associate it through the **Change** field in a session's details (Sessions page) or:

```text
bell-tower rename --session "codex:SESSION_ID" --change "my-change"
```

Set **Name** in a session's details for a manual title, or clear that field to show the latest associated change. Existing launch `-Name`/`-Change` values remain supported; a saved identity wins over stale launch defaults on resume. The planning root/store is saved separately and never becomes the session's Git checkout.

## Branch and worktree

Claude's bundled badge and managed terminal tabs append available branch and linked-worktree context. Bell Tower chips keep the short name; their detail card (hover) and the Sessions page expose the Git details. A linked worktree's readable name is its checkout-root directory name, including when the session is in a subdirectory. Missing Git context is omitted.

Codex's native footer can show `thread-name` and `git-branch` with native styling. Preview `bell-tower setup --clients codex --status-line`, then use the existing explicit setup flow to apply it. Setup preserves existing footer items/order and unrelated settings. Removal restores an unchanged owned value; user edits are retained and reported. A sealed inline `tui` table without a footer key is reported before any write.

Updated local **Start-Codex** launches create one dedicated app-server with a random loopback port and capability-token authentication. Bell Tower updates the exact native thread through its owned runtime. The backend and shell share a verified console; the interactive TUI remains a direct shell child. The runtime ends after that client exits or its shell disappears. Ordinary Bell Tower tray exit/detach management does not stop agents.

Existing sessions and explicit remote connections are unchanged, except that a conversation served by an existing shared backend is read and named as a non-owning observer (see [compatibility](compatibility.md)). An explicit `--no-daemon` agent argument retains standalone operation, whose native name cannot be updated externally. Dedicated-startup failures fall back to standalone tracking. Native executables and the official npm bootstrap are supported; custom shims may require standalone mode.

A pre-existing explicit native name or native `/rename` pauses automatic writes. **Use name in native chat** (or **Use Bell Tower name**) in the session's details explicitly takes ownership/resumes; **Pause native names** disables writes. These switches act on both Claude Code and Codex sessions. Claude Code receives the name through the hook session title at each user prompt (and at start or resume only when the tray's snapshot is under 30 s old), so it appears at the next prompt (a change first selected in a final reply is not applied before the session is closed). The two hooks are registered synchronously (about 46 ms per prompt, typical), because Claude Code drops a title from an async hook; an existing installation must re-apply setup (`bell-tower setup --clients claude`, then `--apply`), and `doctor` reports `out of date` until it does. After a tray restart the first prompt can get no title until the tray republishes the snapshot; Codex is written immediately through its runtime. Only a manual Bell Tower name or a change association is written, never a directory, branch or ticket fallback, so a Codex session without a change keeps its current native name and its footer no longer shows the project directory. A `/rename` to exactly a recently published name counts as Bell Tower's own, and a `/rename` followed by a prompt within about 2 s (before the next tray refresh) can be overwritten by Bell Tower's title. Codex 0.172.0's resume picker lists the thread name (source reading, no live trial). CLI equivalents:

```text
bell-tower native-sync --session "claude:SESSION_ID" --mode enable
bell-tower native-sync --session "codex:SESSION_ID" --mode disable
```

Codex's existing native name may also be a provider-generated title. The name API does not establish its author, so the first-ownership safeguard can preserve such a title too. The current conversation's saved `Show OpenSpec change name` title triggered that safeguard; explicit managed-name ownership replaced it with `follow-openspec-session-titles`, and the successful ownership record is retained across resumes.

`bell-tower list` exposes the derived `nativePresentationName` and actual `nativeNameSynchronization` status. Native names add a readable linked-worktree suffix while branch uses a separate field. Stored manual names/change associations remain clean. No native database/JSONL writes or production terminal-input injection are used.

Isolated native TUI trials verified live switches, native rename pause/resume, two managed sessions in one project, a real linked-worktree label/branch, and backend/shell console membership. They used dummy credentials and explicitly supplied Bell Tower registration/identity inputs without model turns. Authenticated tool-hook captures and the full Claude/VS Code/Windows Terminal matrix remain open.

A separate restart trial closed the native client, opened the installed launcher in a fresh shell/runtime, and used the native `/resume` picker. The saved `restart-retained-change · master` footer returned without a new selection. This used isolated data, explicit fixture metadata, and a disposable user turn directed exclusively to an unreachable loopback model endpoint, which was interrupted; no real model request was made. Automated tests also cover ended/resumed lifecycle registration and continued native-name ownership through a replacement runtime.
