# Session identity

Bell Tower gives every Claude Code and Codex conversation one identity: a name, a working checkout and a color palette. The badge, terminal tab title, tray chip, Sessions page card, speech and (for Codex) the provider's own chat name are all rendered from that single record, so they agree. The policy is shared; only the adapters that read provider events and write provider names differ. This page replaces the earlier status-driven selection described in [session titles](session-titles.md) (which still documents Codex name transport).

## What decides the name

The first match wins:

1. **Bell Tower title.** A name you set (`rename --name`, or the Name field in a session's details). Clearing it reveals the next tier.
2. **Verified native user title.** A chat name you set in the provider. Claude: only `custom-title` transcript records (a `/rename`) count, and not Bell Tower's own and not one you released with **Use Bell Tower name**; a generated `ai-title` never counts. Codex: the shipped pause-only policy applies (an externally set thread name pauses Bell Tower's writes and is never overwritten), but it is not promoted to a user title because whether it was typed by you or generated is unverified.
3. **Subject.** Bell Tower has no session role. The subject is, in order:
   1. a pinned change (`rename --change`),
   2. **active work**, the change the conversation is actually working on,
   3. the **automatic subject**: the one change whose name matches the current branch, otherwise a ticket id found in the branch or worktree name, otherwise the branch,
   4. the launch directory name.

A saved `Change` is either a pin (`rename --change`) or a launch value, or nothing. A stored change without one of those origins, such as an automatic selection written by a build before 0.1.9, is ignored and dropped; the next work evidence sets the subject. Fields of earlier builds that no longer exist (fork fields, the history floor, the legacy selection markers, the role and a `retained` checkout source) are ignored on read and dropped on the next save; other unknown fields are preserved.

Spoken and chip text come from the same record: hyphens, underscores and colons become spaces and at most four subject words are spoken before the reason (`ttyd download chips, needs permission`).

Legacy role inputs are accepted and ignored so existing scripts keep working: the `Start-ClaudeCodePM/Dev/QA/APM` and `Start-CodexPM/Dev/QA/APM` shortcuts launch normally, `launch --role` and `rename --role` are hidden deprecated options, and `BELLTOWER_ROLE` is not read by hooks, ingress or capture consumption. A `Role` value already saved in an identity file is ignored and dropped on the next save. A legacy badge title such as `PM: subject` is imported as the manual title as-is.

### Evidence for active work

Active work is a successful, main-session, non-archive operation on one change, normalized by one classifier for both clients:

| Evidence | Claude Code | Codex |
| --- | --- | --- |
| Edit of a file under `openspec/changes/<name>/` | `Write`, `Edit`, `MultiEdit`, `NotebookEdit` | `apply_patch` (patch text in `tool_input.command`) |
| Literal `openspec new change <name>` | `Bash`, `PowerShell` | `exec_command` |
| Workflow skill with a literal change argument | `Skill` | not available (see [limits](#provider-limits)) |

Rules that apply to both:

- Only the main agent counts. Subagent events (`agent_id`) never change the association.
- A failed, interrupted or ambiguous operation is not evidence. A patch touching several changes is ambiguous.
- Shell evidence uses a bounded grammar: an optional `pwsh`/`powershell -Command` wrapper, at most one literal `cd`/`Set-Location` joined with `&&` or `;`, and at most one terminal filter pipe or one redirection. Variables, substitution, subshells, `||`, several `cd`s and other chains are rejected. `new change` additionally needs its `Created change '...'` marker (or, for redirected output, a scaffold created within ten minutes) at the `cd` root.
- **Inspection never renames.** `openspec status`, `instructions`, `show`, `list`, reads, searches and the explore/explain skills do not select a change. They can only fill an association that is still empty (weak evidence) and are replaced by real work. Inspecting change B while working on change A leaves A, live and during history recovery.
- The newest real work wins: later real work replaces earlier real work. A branch switch only refreshes the displayed Git context and never clears work, so after finishing one change the chip keeps showing it until the next real work selects another. Pins, the native title and the palette are unaffected.

## History recovery

When Bell Tower first sees an old conversation, or after a restart, it recovers the same evidence from the provider's transcript:

- Read-only, incremental and bounded: 256 KiB per tick across a backward cursor (older history, newest first) and a tail cursor (new growth), partial last lines deferred, oversized records skipped. Idle conversations cost one small read.
- Weak evidence (explore/explain) never ends the backward walk, so older real work is still recovered. History never overrides newer live work, and older history never overrides newer history, so after a monitoring reset the newest strong evidence rebuilds the change.
- A forked conversation (Claude Code `forkSession`, Codex `fork`) is a new conversation for both clients, with its own identity and palette and nothing inherited. Its transcript starts with the parent's copied records, which the normal rules read as its own when they carry the fork's session id, so it usually shows the parent's change (records that keep the parent's id are ignored, interactive Claude `--fork-session` and `/branch` are unverified, and Codex rests on a synthetic fixture); a Claude fork's native title such as `<title> (fork)` counts like any other custom title.
- Only derived values are stored (title, change, root, offsets and at most 64 pending call/result receipts). Transcript text is never copied. A rewrite, truncation, `/clear` or a new transcript path restarts the derived state; pins and palette are kept. Records that carry another session id are ignored.
- Claude: `custom-title` records and `tool_use` / `tool_result` pairs. Codex: `exec_command` and freeform `apply_patch` call/result pairs (a patch counts only with the exact `Exit code: 0 ... Success. Updated the following files:` result).
- Doctor prints the exact verified and unverified history capabilities (`History` field).

## Working checkout

The launch directory, the planning root or store (where change folders live) and the working checkout (where Git branch and worktree are read) are kept separately, with provenance. The checkout is chosen in this order:

1. a checkout you attached (`rename --checkout PATH`, the Checkout field in a session's details; stored as the worktree root, must be an existing Git directory),
2. the hook `cwd` of the main agent, only when it is one of the launch repository's listed worktrees (a `cwd` in an unrelated repository is ignored; attach it explicitly instead),
3. a unique work mapping, preferring the worktree named after the ticket,
4. the launch directory.

A branch switch only refreshes the displayed branch and does not by itself move the checkout (see the known limitation in the compatibility notes): with worktrees the checkout comes from the provider `cwd` or the worktree that holds the change, and in the main checkout it stays the launch checkout.

An ambiguous mapping stays visibly ambiguous until you attach a checkout; `rename --checkout ""` (or Clear checkout) clears it. An external planning store never becomes Git context or process ownership, and the working checkout never changes which terminal the conversation owns.

## Git context order

For both Claude Code and Codex the worktree comes before the branch on every surface, read from the working checkout: the badge and chip `worktree: DEP-7070  branch: DEP-7070-login`, the strip and the Sessions page the same, and the managed tab title `fix-login | worktree: DEP-7070 | DEP-7070-login` (including its first write). A checkout that is not a linked worktree shows only the branch. Bell Tower can set none of Codex's native footer fields per session, so a Codex session whose working checkout is on a different branch from its process folder (started in the main checkout, working in a worktree) carries the working branch in its synchronized name: `fix-login | worktree: DEP-7070 | branch: DEP-7070-login`. On the same branch the name stays `fix-login | worktree: DEP-7070`, because the native `git-branch` field is already right. The worktree and the branch are each capped at 40 characters, the whole suffix at 80, and the name is shortened first so the result stays within 100. The stored name and association are unchanged. Claude Code needs no such rule because its whole chip is rendered from the working checkout.

## Color and reset

- Each new conversation gets a palette from an ordered series of twelve perceptually spaced colors (a very dark background of chroma 0.05 whose lightness alternates between 0.22 and 0.27 on neighbouring hues so adjacent backgrounds stay visibly different, a brighter accent of the same hue and a black or white foreground; accent text contrast at least 4.5:1, background against the terminal text at least 7:1). The allocation is one shared policy for Claude Code and Codex, managed and native sessions, Windows Terminal and VS Code, and runs under the identity lock so concurrent sessions do not collide. It takes the first series color that no live session uses. Live means a session the monitoring state does not mark ended (one whose attachment is unavailable counts only while it was observed in the last hour), an identity registered in the last hour that the state does not list yet, and a launch palette that is not yet consumed, is within the 24 hours a launch can still be adopted and whose recorded shell is still running; ended sessions and older saved identities never block a color. Accents within an OKLab distance of 0.04 count as the same color, so a custom hex accent blocks the series color it is near. When all twelve are in use, the color with the fewest live accents within that distance is chosen, then the one farthest (OKLab distance) from every live accent, then the earliest in the series, so colors repeat only beyond twelve concurrent sessions and repeats spread: the thirteenth session takes the first color again, the fourteenth the second, and no color is shared three times before every color is shared twice. Resumed conversations, restarts and metadata refreshes keep their palette, and palettes saved by earlier builds are never rewritten.
- `rename --color <name|#RRGGBB|random>` sets or releases a color; an explicit named or hex color is applied exactly and pinned even when close to another session's. `random` (or releasing the color) and `rename --reset` (or Reset pins in a session's details) pick a series color that no other live session uses, never the session's own current color, or the farthest one when all are in use. Reset also clears the title, change, checkout and color pins. It keeps native titles, live work evidence and provider ownership.
- None of these edits touch wait state: attention episodes, acknowledgments, viewed timers and sound receipts are unchanged.

## Native chat names

- **Codex** (shipped, unchanged). With synchronization enabled, Bell Tower writes the resolved name into the Codex thread name through the dedicated authenticated runtime of new managed local sessions or, as a non-owning observer, an existing shared backend of the resolved Codex home; `--no-daemon`, remote sessions and shared conversations the shared access does not yet reach (task 4.2) report `unavailable`. Fork and delegated threads are refused by a conservative policy until the task 6.1 probe, and an elevated backend is not observed. The first time, an existing non-empty native name is treated as yours and synchronization pauses (`paused: native chat name was set outside Bell Tower`) until you take ownership. A name Bell Tower is about to write is recorded before the write, so its own name is never read back as an override. Work happens only when the desired name changes, every 10 seconds to verify, when you ask for ownership, or after a backoff (2, 5, 15, 30, 60 seconds). `native-sync --mode enable|disable` and the Sessions buttons control it.
- **Claude Code.** Bell Tower reads the native `/resume` title from `custom-title` records (see precedence above) and writes it under the same policy as Codex, through the documented hook `sessionTitle` output (Claude Code 2.1.152 or later). The tray records the intended name and publishes it in the session's presentation snapshot, and the hook ingress returns it at every user prompt, and at `SessionStart` (`startup`, `resume`) only when the tray is running and refreshed the session within the last 30 s, otherwise the hook prints `{}` and the title lands at the next prompt; it never edits a transcript, bundles a runtime or types into the terminal. A stale, missing or unreadable snapshot yields neutral `{}` output and the prompt proceeds. The name therefore lands at the next of those events: a change first selected in a final reply, before the session is closed, is not applied (known limitation), and a fork is named at its first prompt. A read-back `custom-title` equal to one of the last four published names confirms the write (`pending: applies at the next prompt` becomes `synchronized`); any other `custom-title` (a `/rename`, or a title that existed at the first evaluation) becomes the native user title and pauses writes until **Use Bell Tower name**. A `/rename` to exactly a recently published name counts as Bell Tower's own, which is harmless. Known limitation: a `/rename` followed by a prompt within about 2 s, before the next tray refresh, can be overwritten by Bell Tower's title. Bell Tower's own surfaces (status line badge, managed tab, chip, speech) show the shared identity.
- **Both clients.** Only a Bell Tower manual name or a change association is written. A directory, branch or ticket fallback is never written (the one exception is the single fallback name that replaces the name a cleared conversation carried over), so a Codex session without a change keeps its current native name and its footer no longer shows the project directory; the chip, the Sessions page and Bell Tower's terminal title still do. The written name carries the same worktree and branch suffix for both clients.
- **Cleared conversations** (both clients). A conversation started with the `clear` session-start source is a new conversation with its own identity. A native name the provider carries over from the cleared conversation (Claude: the `custom-title` records at the head of the new transcript, before its first user message; Codex: a thread name read before the first prompt) is never a user title and never pauses synchronization, whoever set it. It is ignored while it stays unchanged, and Bell Tower replaces it with the new conversation's resolved name, once even with a directory, branch or ticket fallback name. For Claude the name is also delivered by the `sessionTitle` output of the cleared session start when the tray publishes it within a bounded wait of about one second (the capture is queued first, and the tray presents a newly seen session at once), otherwise at the next prompt. Startup, resume and prompts never wait. A different name set later is a user rename and pauses as usual. Known limitation: renaming the cleared conversation to exactly the carried-over name is ignored. Identities recorded by earlier builds are not reclassified; **Use Bell Tower name** releases one that is stuck. Codex carry-over on clear or `/new` is unverified (source inspection only, no native trial).
- **Use Bell Tower name** (`rename --use-bell-tower-name`, Sessions) is shared by both clients. It drops the native user title in favor of the automatic or Bell Tower name, remembering the released title so it is not applied again until a newer, different explicit title appears; for Codex it also takes ownership so the Bell Tower name replaces the provider's name. **Reset pins** deliberately keeps native user titles, so this control is the way back.

## Provider limits

The authoritative, per-surface status is the capability matrix in [compatibility](compatibility.md) and in `doctor`. In short:

- Claude's native title lands only at the next session start, resume or prompt after the name is known (see above); that timing is a documented limitation, not a provider restriction.
- Codex workflow-skill invocation is unverified at 0.164.0: no dedicated hook event exists, but the user prompt and the shell tool payloads were not probed. Until then a skill alone does not associate a Codex conversation; edits, patches and shell creates do. No surface is currently recorded as a proven restriction.
- A Codex thread name is not promoted to a user title: whether it was typed by the user or generated is unverified.
- Codex rollouts at 0.164.0 do not record the native title; it is read through the thread name service for owned runtimes and for a shared backend of the resolved Codex home (see the per-mode rows in [compatibility](compatibility.md)).
- Live trials of badge rendering, tab titles and installed-client behavior are listed as open in [compatibility](compatibility.md); automated tests use fixtures and disposable data.
