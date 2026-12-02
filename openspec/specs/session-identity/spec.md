# Session Identity

## Purpose

Give every tracked session a recognizable name and color shared by its terminal presentation, attention chip, and tray entry without requiring separate mod tooling.

## Requirements

### Requirement: App-owned names and optional change association
Bell Tower SHALL use one identity policy with per-conversation full title, work association, checkout and palette. Both providers SHALL resolve explicit Bell Tower title, otherwise verified explicit native title, otherwise the automatic subject. Bell Tower SHALL NOT use a session role in names or speech; role launch inputs (role launch shortcuts, `--role`, `BELLTOWER_ROLE`) SHALL be accepted and ignored. Subject SHALL use pinned change, current work, unique branch change, ticket, branch, then directory fallback. Generated or Bell Tower-managed native names SHALL NOT be mistaken for user overrides. Associations SHALL be provider/session-scoped; inspection SHALL NOT replace established work and ambiguous candidates SHALL NOT be chosen arbitrarily. Identity data written by earlier builds SHALL NOT be reclassified or migrated: a stored change is either a user pin or a launch value, and automatic work is recorded only as work evidence. A forked conversation SHALL be treated as a new conversation with its own identity and palette, resolved by the same rules as any other conversation.

#### Scenario: No OpenSpec is present
- **WHEN** a session starts in a project without OpenSpec and has no higher-priority title, ticket or branch fallback under its provider's policy
- **THEN** it receives a usable directory-derived default name that the user can replace

#### Scenario: A user associates a change
- **WHEN** a user explicitly associates a session with an OpenSpec change and has no higher-priority full-title override
- **THEN** the short display name reflects that change

#### Scenario: A conversation selects and switches changes
- **WHEN** eligible successful main-session work or explicit user association selects a change and later selects a different change
- **THEN** that session's association follows each selection and its display name follows the latest selection unless a higher-priority full title is set

#### Scenario: Parallel sessions share a project
- **WHEN** two sessions in the same repository select different changes
- **THEN** each session retains its own association and title without changing the other session

#### Scenario: A manual name overrides automatic selection
- **WHEN** a session without a provider-native custom-title override has a manual name and selects a different change
- **THEN** the association updates while the displayed manual name remains unchanged
- **AND** clearing the manual name reveals the latest selected change

#### Scenario: A session resumes
- **WHEN** an existing session resumes without a new explicit selection
- **THEN** its saved association and manual override are retained

#### Scenario: A Codex profile is reopened and a conversation resumed
- **WHEN** the user opens an installed Codex terminal profile after a session, terminal, or machine restart and resumes a saved conversation
- **THEN** the launcher loads the integration automatically and supported presentations restore that conversation's saved identity without another selection or a user-run Bell Tower command
- **AND** native synchronization retains its saved ownership or paused state in the new owning runtime

#### Scenario: There is no trustworthy selection
- **WHEN** an operation fails, names multiple possible changes, only lists changes or reads a capability, or originates from a background agent
- **THEN** Bell Tower leaves the main session's association unchanged

#### Scenario: Explicit native rename
- **WHEN** verified explicit native-title evidence exists and no Bell Tower title overrides it
- **THEN** the explicit provider-native title wins over automatic subject resolution

#### Scenario: Inspect another change
- **WHEN** a conversation working on change A reads or requests read-only status/instructions for change B
- **THEN** its title and association remain A

#### Scenario: No work association yet
- **WHEN** a successful read-only OpenSpec operation identifies a single change but provides no work evidence or explicit user association
- **THEN** the shared resolver retains its ticket, branch or directory fallback until eligible work or an explicit association is established

#### Scenario: Matched work and inspection policy
- **WHEN** either provider works on A and subsequently inspects B
- **THEN** it retains A under the same shared policy with native presentation supplied through its adapter

#### Scenario: Legacy role input and work subject
- **WHEN** a Claude or Codex session launched through a role shortcut has active change ttyd-download-chips and no title override
- **THEN** its shared title is ttyd-download-chips and its announcements contain no role

#### Scenario: A conversation is forked
- **WHEN** a Claude Code or Codex conversation working on change A is forked
- **THEN** the fork appears as its own session with its own palette, its name follows the normal title rules, and its change is resolved from its own transcript, which normally yields A

### Requirement: Shared readable session palette
Bell Tower SHALL assign each new session a palette from an ordered series of perceptually distinct session colors. Each palette has a dark background, a brighter related chip accent and readable foreground colors. Allocation SHALL consider the sessions that are live now and launch palettes prepared but not yet consumed, not ended sessions. It SHALL choose the first series color that no such session uses. When every series color is in use, it SHALL choose the color used by the fewest of them, then the one whose accent is perceptually farthest from all of them, with a deterministic tie-break. The terminal backgrounds of the series SHALL also be visibly distinct from each other, not only the accents. A session that lost process verification SHALL count only while it was observed recently. Color difference SHALL be measured perceptually, not as raw RGB distance. The same short name and, where custom colors are supported, the same accent SHALL identify the session in Bell Tower and in supported terminal identity displays. Native provider displays that cannot accept the session accent SHALL retain their native styling and SHALL NOT require a patched renderer. Automatic metadata refreshes, Bell Tower restarts and conversation resume SHALL preserve an existing session palette, and existing saved palettes SHALL NOT be rewritten by this rule. Both clients SHALL expose equivalent named/hex/random/reset controls. Proven native styling restrictions SHALL affect only that surface, while shared identity and color controls remain available in Bell Tower and supported displays.

#### Scenario: A new identity is created
- **WHEN** Bell Tower first registers a session without an existing palette
- **THEN** it assigns a series palette with a dark background, a brighter related accent and readable text colors

#### Scenario: Concurrent sessions get distinct colors
- **WHEN** several Claude Code and Codex sessions, managed and native, are live at the same time and fewer of them exist than series colors
- **THEN** every live session has a different series color, regardless of how many ended sessions were saved before

#### Scenario: Ended sessions do not block colors
- **WHEN** many ended sessions hold palettes and a new session starts while only a few sessions are live
- **THEN** the new session receives the first series color not used by a live session or a pending launch

#### Scenario: More live sessions than series colors
- **WHEN** every series color is already in use by a live session or pending launch
- **THEN** the new session receives the series color shared by the fewest live sessions, then the one perceptually farthest from all live accents, then the earliest in series order, so no color is used three times before every color is used twice

#### Scenario: A chip and terminal badge are displayed
- **WHEN** a terminal integration supports the session badge with custom colors
- **THEN** its name chip and Bell Tower's attention chip use the same short name and accent

#### Scenario: Bell Tower restarts
- **WHEN** the same live session is restored
- **THEN** its palette matches its pre-restart palette

#### Scenario: A native Codex footer is displayed
- **WHEN** Codex supports the session name as a native footer item but cannot accept Bell Tower's accent for that item
- **THEN** the footer shows the session's name using native styling and Bell Tower preserves the session palette for its own displays

#### Scenario: Concurrent palette creation
- **WHEN** two sessions from either provider register concurrently with multiple palette choices available
- **THEN** their saved accents are different series colors, and resume preserves them

### Requirement: Git branch and worktree context
Bell Tower SHALL expose the current branch for Git sessions, or a short commit identifier for detached HEAD. A session in a linked worktree SHALL additionally expose a readable worktree name. Wherever both are shown, the worktree SHALL come before the branch, for both providers. Git context SHALL be supplementary to the session name and SHALL NOT become the stored OpenSpec association or manual name. Managed tab titles and supported in-session presentations SHALL expose branch and linked-worktree context. Codex SHALL use verified native footer fields where available; a linked-worktree label SHALL be included in its synchronized presentation when no dedicated native field is available. When a Codex session's working checkout is on a different branch from its process directory, its synchronized presentation SHALL also include the working checkout's branch, because the native branch field describes the process directory. Context SHALL describe the verified session checkout, and unavailable context SHALL be omitted. For either provider, an explicitly associated or uniquely verified working checkout SHALL supply displayed branch/worktree context even when the hosting process was launched in the main checkout. The working checkout SHALL be chosen in this order: user pin, verified provider working directory, the only worktree that holds the session's work, launch checkout. Process ownership, launch directory and external planning roots SHALL remain independent. A user SHALL be able to attach or clear a working checkout; absent or ambiguous mappings SHALL be reported without inventing a checkout. A branch change SHALL refresh the displayed context and SHALL NOT by itself move the working checkout.

#### Scenario: A linked worktree is used
- **WHEN** a session runs inside a linked Git worktree
- **THEN** its detailed identity display and tray entry include the worktree name followed by the branch
- **AND** its managed tab title and supported in-session presentation expose the same checkout context in the same order

#### Scenario: The checkout changes branch
- **WHEN** the session's checkout changes branch
- **THEN** the displayed Git context refreshes without changing the session's color, stable conversation identity or work association

#### Scenario: The directory is not a Git checkout
- **WHEN** no Git metadata is available
- **THEN** the session remains usable with its name and palette and omits unavailable Git context

#### Scenario: Codex exposes a branch but no native worktree field
- **WHEN** native name synchronization and the branch footer field are supported for a Codex session in a linked worktree that is also its process directory
- **THEN** its footer shows the session name, a readable worktree label supplied through the synchronized presentation, and native branch context
- **AND** neither the worktree label nor the branch is appended to the stored OpenSpec association or manual name

#### Scenario: Codex works in a worktree it was not started in
- **WHEN** a Codex session started in the main checkout has a verified working checkout in a linked worktree on a different branch
- **THEN** its synchronized name shows the session name, the worktree label and that worktree's branch, within the native name limit
- **AND** the native folder and branch fields, which describe the process directory, are left as they are
- **AND** a Claude Code session in the same situation shows the worktree and its branch in its footer chip, with no extra rule

#### Scenario: A session reports a different checkout
- **WHEN** supported session metadata establishes that the session now works in a different worktree of its launch repository
- **THEN** subsequent Git context describes that checkout without altering other sessions in the repository
- **AND** a reported directory in an unrelated repository does not change the displayed checkout unless the user attaches it explicitly

#### Scenario: Ticket worktree differs from launch directory
- **WHEN** a conversation launches in D360 but has a verified working checkout D360-worktrees/DEP-7070
- **THEN** its badge, title and details show that checkout's worktree and branch, including the first tab-title write, while navigation still targets the original owning terminal

#### Scenario: Verified checkout changes branch after its work is cleared
- **WHEN** a conversation whose working checkout was uniquely verified by its work changes branch in that same checkout
- **THEN** for either provider its badge, title, chip and details keep that checkout and show its worktree and new branch, its work association stays until newer strong work evidence replaces it, and a later user pin or provider evidence still chooses the checkout as before

#### Scenario: Checkout mapping ambiguous
- **WHEN** the same change exists in several candidate worktrees without stronger evidence
- **THEN** the resolver requests explicit checkout association through its controls and retains honest available context

### Requirement: Metadata updates preserve attention episodes
Bell Tower SHALL propagate name, change association, palette, and Git context updates to supported displays without creating a new attention episode, resetting elapsed wait time, changing acknowledgment or viewed status, or replaying sound. Repeated observations of the same metadata SHALL be idempotent.

#### Scenario: A waiting session is renamed
- **WHEN** the user changes its name while an attention chip is visible
- **THEN** the chip updates in place and preserves its wait time and acknowledgment status

#### Scenario: A waiting session automatically changes title
- **WHEN** its selected change or Git context changes while an attention episode is active
- **THEN** supported displays update while the episode, elapsed wait time, acknowledgment, viewed status, and palette remain unchanged and no sound is replayed

#### Scenario: A selection is delivered more than once
- **WHEN** the same successful selection observation is replayed
- **THEN** the resulting title is unchanged and no redundant provider-name update is required

### Requirement: Bundled and optional terminal presentation
Bell Tower SHALL provide its own identity metadata and bundled presentation integrations. Supported presentations SHALL show the short name with supplementary Git context and apply the session background where the host supports it. For Codex versions with verified native chat-name synchronization and footer support, Bell Tower SHALL present the resolved session name through native footer items and update it when the session's selection or manual override changes. Codex presentation configuration SHALL be opt-in through reversible Bell Tower setup, preserve unrelated settings, and retain user edits on removal. Bell Tower SHALL preserve a user-selected native Codex name when it differs from the last Bell Tower-managed name and report that synchronization is paused. If a provider cannot support an in-session name, live name updates, or host background, Bell Tower SHALL expose the specific limitation and retain tracking, notifications, and identity in its own UI without requiring a patched agent binary.

#### Scenario: No external Claude mod is installed
- **WHEN** Bell Tower's supported Claude integration is installed on a clean setup
- **THEN** identity metadata and the supported presentation work without the user's separate badge mod

#### Scenario: Codex does not support the requested footer
- **WHEN** the installed Codex version has no supported mechanism for the requested native session-name footer
- **THEN** Bell Tower retains the name and palette in its chips and overview, uses only verified supported terminal presentation, and reports the footer limitation

#### Scenario: A supported Codex session selects a change
- **WHEN** a Codex session with native presentation enabled selects a change and has no manual override
- **THEN** its native chat name and footer reflect that change without restarting the session or injecting terminal input

#### Scenario: A live Codex connection cannot receive name updates
- **WHEN** the native name field exists but Bell Tower cannot safely update the owning live session
- **THEN** Bell Tower reports live name synchronization as unavailable, continues other supported identity displays, and does not claim that the live footer was updated

#### Scenario: A user renames the chat in Codex
- **WHEN** the current native name differs from the last name successfully applied by Bell Tower
- **THEN** automatic native-name writes pause and Bell Tower preserves that name until the user explicitly re-enables synchronization

#### Scenario: Presentation setup is removed after user edits
- **WHEN** the user removes Bell Tower presentation setup after modifying its installed footer configuration
- **THEN** removal preserves those edits and unrelated provider configuration and reports any retained customized setting

#### Scenario: A new managed Codex session needs live updates
- **WHEN** the updated launcher starts a supported new local Codex session without an explicit standalone or remote option
- **THEN** it creates a dedicated runtime authenticated with a per-launch capability token on loopback and scopes native-name updates to that session's verified thread
- **AND** the interactive client remains a shell child and the backend shares the verified owning console

#### Scenario: A managed Codex client exits
- **WHEN** the owning interactive client exits or its shell disappears
- **THEN** its dedicated runtime is cleaned up without stopping another session's runtime
- **AND** ordinary Bell Tower tray exit or attachment detachment does not itself stop a native agent

#### Scenario: A standalone or external remote session is used
- **WHEN** the user explicitly selects standalone mode or an external remote runtime, or dedicated startup is unsupported
- **THEN** Bell Tower preserves tracking and the applicable prior launch behavior and reports unavailable native-name synchronization without replacing or stopping an existing runtime

### Requirement: Change-driven terminal presentation
Managed terminal presentation SHALL refresh only when its resolved title, palette or verified destination changes. Unchanged refresh ticks SHALL NOT spawn writer or Git child processes. Failed or unverified destinations SHALL use bounded backoff and diagnostics, and console attachment SHALL remain isolated from the tray and hook processes.

#### Scenario: Unchanged presentation
- **WHEN** several refresh cycles see unchanged identity and a fresh shared checkout cache
- **THEN** no title writer or Git child is launched

#### Scenario: Dead destination
- **WHEN** a managed attachment cannot be verified across repeated refreshes
- **THEN** no repeated full-rate writer launches or log flood occurs

#### Scenario: Title changed
- **WHEN** a live verified session changes its display identity
- **THEN** one isolated bounded write updates its terminal while preserving attention and detach restoration

### Requirement: Provider parity for attachment health and title refresh in session-identity
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: Provider active work evidence
Automatic work associations for both clients SHALL derive from verified successful main-session edits under a non-archive change directory, supported workflow skills naming an existing change, or unambiguous successful work operations. Supported literal shell wrappers, PowerShell calls and bounded pipe/redirection forms SHALL be recognized only with sufficient success and root evidence. Reads, searches, background agents, failed work and ambiguous candidates SHALL NOT select another change. The newest strong work evidence SHALL win, from live hooks or from history; weak evidence SHALL only fill an empty association. A branch change SHALL NOT by itself invalidate work evidence.

#### Scenario: Write or edit change artifact
- **WHEN** a supported edit or patch tool successfully changes a path under openspec/changes/change-a outside archive
- **THEN** the main conversation associates change-a

#### Scenario: Workflow skill
- **WHEN** a verified main-session provider workflow/skill, including supported opsx:* or explain-change forms, successfully addresses an existing literal change folder
- **THEN** the folder becomes eligible work evidence while explain/read-only inspection of another change preserves an established association

#### Scenario: Shell command shapes
- **WHEN** a successful supported work command uses literal cd-and-chain, PowerShell or bounded redirection with independently verified root and result
- **THEN** the resolver recognizes its exact change without evaluating arbitrary shell code

#### Scenario: Ambiguous branch mapping
- **WHEN** several folders match the current branch ticket
- **THEN** the resolver retains a stronger association or reports ambiguity and never chooses arbitrarily

#### Scenario: Branch switches
- **WHEN** the working checkout branch changes after work on change A and the conversation then proposes or applies change B
- **THEN** the association stays A until B's work evidence arrives and then becomes B, for both providers, and explicit title and change pins remain

#### Scenario: Recovery after a monitoring reset
- **WHEN** the tray starts with empty monitoring state while a conversation's transcript records work on A followed by work on B
- **THEN** history recovery associates B, the newest strong evidence, for either provider

### Requirement: Provider conversation identity recovery
On first registration and resume, Bell Tower SHALL recover eligible main-conversation identity using a supported provider history API or bounded verified read-only adapter. Both clients SHALL share recovery/evidence rules, preserve pins, handle partial/rotated/unavailable history and retain only derived metadata and receipts. Native-title provenance and history schemas SHALL be verified. A hard history-access restriction SHALL name its version/mode, proof and honest fallback; absent captures or implementation SHALL remain unfinished work.

#### Scenario: First-install resume
- **WHEN** a conversation predates Bell Tower and its latest eligible work evidence is in older transcript records
- **THEN** background scanning recovers that association without another user command or synthetic lifecycle event

#### Scenario: Unrelated recent read
- **WHEN** the newest transcript call inspects change B while older successful work selected A
- **THEN** recovery retains A

#### Scenario: Interrupted transcript write
- **WHEN** the last transcript line is incomplete
- **THEN** the reader defers that line and continues safely on a later pass

### Requirement: Shared provider presentation controls
Subject, checkout and palette SHALL be stored as distinct metadata and projected consistently into badge, terminal title, chip and speech. Speech SHALL pronounce at most four subject words after replacing hyphens and underscores with spaces. Users SHALL be able to pin or clear a title/change, set a named or hex color, choose random color and reset pins. Choosing random color or resetting SHALL select a series color not used by another live session when one is available, otherwise one chosen by the allocation fallback, and SHALL never return the session's own current color; an explicit named or hex color SHALL be applied as given even if another session uses a similar color.

#### Scenario: Speech formatting
- **WHEN** a session with subject ttyd-download-chips waits for permission
- **THEN** the phrase is ttyd download chips, needs permission

#### Scenario: Reset automatic identity
- **WHEN** the user resets an identity in either integration
- **THEN** title/change/color pins clear, a distinct series palette is selected and automatic evidence is re-resolved without resolving attention

#### Scenario: Random color
- **WHEN** the user chooses random color for a session in either integration while other sessions are live
- **THEN** the session receives a series color that no other live session uses when one is available, and never its own previous color, even when every series color is in use

#### Scenario: Explicit color
- **WHEN** the user sets a named or hex color that is close to another live session's color
- **THEN** that exact color is applied and pinned

#### Scenario: Resume palette
- **WHEN** the same provider conversation resumes
- **THEN** its saved palette and explicit pins remain unless the user resets them

### Requirement: Provider parity for session identity and checkout in session-identity
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: Identity continuity during native adoption
Native adoption, terminal disconnection, runtime reconnection and verified terminal rebinding SHALL preserve the conversation's existing name, palette, change association, native-name ownership controls and attention episode state for both providers. Native-name access and terminal presentation SHALL be evaluated separately. Connection to an existing shared backend SHALL NOT overwrite a native user title or grant permission to decorate an unverified terminal.

#### Scenario: Native conversation is resumed in another terminal
- **WHEN** the same conversation is resumed through the native client in a newly verified terminal
- **THEN** its saved identity and explicit overrides return while its former terminal destination is not reused

#### Scenario: Shared native name access exists without a terminal binding
- **WHEN** a verified runtime supports reading or updating the exact conversation's native name but its terminal is unverified
- **THEN** existing native-name ownership controls remain effective and no terminal color or console-title write is attempted

#### Scenario: Waiting conversation is rebound
- **WHEN** a waiting conversation acquires a new verified terminal destination
- **THEN** its wait time, acknowledgment, viewed state and palette remain unchanged and no duplicate alert is created

### Requirement: Presentation ownership for adopted terminals
Bell Tower SHALL change an adopted terminal's title or colors only when the user's configured presentation policy allows that surface and its destination, write mechanism and restoration behavior are verified. The control for adopted sessions SHALL be one global native-presentation setting that is on by default, can be switched off, keeps an explicitly saved value and applies equally to Claude Code and Codex direct sessions. When the setting is off or the policy does not allow a surface, adoption SHALL track the conversation without acquiring terminal presentation ownership. A conversation on a Codex shared backend SHALL NOT acquire terminal presentation in this change. A supported first-hook presentation SHALL be described as occurring after the first accepted event rather than before native startup. Loss of a verified destination SHALL stop further writes; restoration SHALL NOT write to a reused or unrelated shell. For an adopted direct session the title SHALL be restored to its prior value and a background Bell Tower wrote SHALL be reset to the terminal default rather than restored, because its prior value is not recorded.

#### Scenario: Native presentation default
- **WHEN** no native-presentation value has been saved
- **THEN** the setting is on for both Claude Code and Codex direct sessions, and an explicitly saved off value is kept

#### Scenario: Native presentation is off
- **WHEN** a plain Claude Code or standalone Codex session is adopted and the native-presentation setting is off
- **THEN** Bell Tower tracks and alerts for the session and leaves its terminal title and colors untouched

#### Scenario: Native presentation is on
- **WHEN** the setting is on and an adopted direct session has a verified agent process and shell
- **THEN** Bell Tower applies the session's title and its own identity palette background after the first accepted hook; when the session ends or the setting is switched off it restores the prior title and resets the background it wrote to the terminal default

#### Scenario: Shared-backend Codex with native presentation on
- **WHEN** the setting is on and a conversation runs on a Codex shared backend
- **THEN** no title or color is written and the limitation is reported separately from tracking

#### Scenario: Hook delivery is delayed until the first prompt
- **WHEN** the first accepted hook arrives after the native client has already displayed its initial interface
- **THEN** any permitted decoration begins after adoption and diagnostics do not claim pre-launch coloring

#### Scenario: Simultaneous native sessions are told apart
- **WHEN** the setting is on and two adopted direct sessions of either provider run at the same time
- **THEN** each tab shows its own session's palette background, matching that session's chip and badge

#### Scenario: Restoration target is gone or reused
- **WHEN** a session ends after its recorded shell has exited or its PID was reused by another process
- **THEN** Bell Tower discards the restoration record without writing any title or color

#### Scenario: Existing managed launch has explicit presentation controls
- **WHEN** an existing Bell Tower launch supplies valid title/background ownership and opt-out controls
- **THEN** adoption preserves those controls and existing verified pre-launch and exit restoration behavior

### Requirement: Provider-owned terminal titles
Bell Tower SHALL write its own terminal title for an adopted direct session only when the provider's own terminal title is in effect disabled for that session: the disabling setting is present in the provider's actual settings file, whether Bell Tower's opt-in step or the user set it, and the session started after it took effect. Without that step, the session SHALL keep its color and badge, Bell Tower SHALL write no title, and diagnostics SHALL state that titles are provider-owned. The rule SHALL apply equally to Claude Code and Codex.

#### Scenario: Title step applied
- **WHEN** the user has applied the opt-in title step for a provider and a direct session of that provider is adopted
- **THEN** Bell Tower's session title appears and persists while the session runs

#### Scenario: Title step not applied
- **WHEN** the opt-in title step is not applied for a provider
- **THEN** the session receives color and badge only, and doctor reports the title as provider-owned

#### Scenario: Setting reset or applied while a session runs
- **WHEN** the disabling setting is removed by the user, or applied while a session is already running
- **THEN** Bell Tower writes no title for sessions whose provider still writes its own, reports window-only navigation for them, and titles only sessions started after the setting took effect
- **AND** a removal and re-add made while the tray is not running is not observed, so a session started in that gap may still be titled; this limitation is stated in the installation and compatibility documentation

### Requirement: Shared native chat-name synchronization
Bell Tower SHALL write a session's name into the provider-native chat name for both Claude Code and Codex under one shared policy, using a provider adapter for the write. The written name SHALL be the session's resolved name with the same supplementary worktree and branch context for both providers. A name SHALL be written only when it comes from a Bell Tower manual name or a change association. A directory, branch or ticket fallback SHALL NOT be written, and a session whose name is a native user title SHALL NOT be written. Synchronization SHALL be on by default for new and existing sessions of both providers. Bell Tower SHALL recognize a native name it published as its own and SHALL NOT promote it to a native user title. A native name set outside Bell Tower that differs from every name Bell Tower recently published SHALL pause writes for that session, remain the session's native name, and be reported as paused, until the user explicitly resumes synchronization. The resume and pause controls in the tray and CLI SHALL act on both providers. For Claude Code, Bell Tower SHALL deliver the name through the documented hook session-title output at session start or resume and at each user prompt submission, without editing transcripts, bundling another runtime or injecting terminal input. Bell Tower SHALL report that a Claude name lands only at the next of those events. The hooks that carry the name SHALL be ones Claude Code waits for, so they may delay a prompt only within the hook timeout Bell Tower configures. When the name is unavailable, stale or fails to resolve, the hook SHALL return neutral output and the prompt SHALL proceed. Codex SHALL keep its immediate runtime write and its existing unavailable-mode reporting.

#### Scenario: Change name reaches the native title
- **WHEN** a Claude Code or Codex session with synchronization enabled and no native user title becomes associated with change A
- **THEN** its native chat name becomes A, with worktree and branch context when applicable
- **AND** for Claude Code the name is applied at the next session start, resume or user prompt, and for Codex immediately through its runtime

#### Scenario: Session name comes from a fallback
- **WHEN** a Claude Code or Codex session's resolved name comes from its directory, branch or ticket fallback
- **THEN** Bell Tower writes no native name, and the provider's existing or generated title stays in place

#### Scenario: Manual Bell Tower name
- **WHEN** the user sets a Bell Tower manual name for a Claude Code or Codex session with synchronization enabled
- **THEN** that name is written as the native chat name under the same timing as a change name

#### Scenario: Bell Tower's own name is read back
- **WHEN** the provider later reports a native name equal to one Bell Tower recently published for that session
- **THEN** Bell Tower treats it as its own, keeps following the session's change, and does not record a native user title or pause synchronization

#### Scenario: User renames the chat natively
- **WHEN** the user renames a Claude Code session with `/rename` or a Codex chat natively to a name Bell Tower did not recently publish
- **THEN** writes for that session pause, the user's name stays the native name, and Bell Tower reports synchronization as paused
- **AND** for Claude Code that name becomes the session's native user title in Bell Tower

#### Scenario: Existing native title at first synchronization
- **WHEN** synchronization first evaluates a Claude Code or Codex session that already carries a native name set outside Bell Tower
- **THEN** the session starts paused and its native name is preserved

#### Scenario: User resumes or pauses synchronization
- **WHEN** the user chooses Use name in native chat or Use Bell Tower name, or Pause native names, for a Claude Code or Codex session in the tray or through the CLI
- **THEN** synchronization resumes with Bell Tower taking ownership of the name, or stops, for that session only

#### Scenario: Change selected in a Claude session's last reply
- **WHEN** a Claude Code session first selects a change in its final reply and the user closes it without another prompt
- **THEN** no native title is written for that change, the provider's own title remains in its resume list, and Bell Tower documents this as a known timing limitation

#### Scenario: Claude hook cannot resolve a name
- **WHEN** the tray's published name for a Claude Code session is missing, stale, or cannot be read while a session-start or prompt hook runs
- **THEN** the hook returns neutral output within its configured timeout and the prompt proceeds unchanged

#### Scenario: Mixed simultaneous sessions
- **WHEN** a Claude Code session and a Codex session in the same repository are associated with different changes
- **THEN** each native chat name reflects its own change, and pausing or resuming one does not affect the other

### Requirement: OpenSpec change progress
For a session associated with an OpenSpec change, Bell Tower SHALL derive the change's task progress from the change's `tasks.md` under one shared policy for Claude Code and Codex. The change folder SHALL be looked up in the session's working checkout first, then in the planning root where the change was selected, then in the launch directory, using the first location that has the change. A task SHALL be a list line, ignoring leading whitespace, that starts with `- [ ]`, `- [x]` or `- [X]`, or the same forms with `*` in place of `-`; a checked task is one marked `x` or `X`. The current section SHALL be the text of the nearest preceding `##` heading of the first unchecked task, or empty when that task has no preceding `##` heading. Progress SHALL have exactly one of these states:

- None: the session has no associated change, or no lookup location has the change in `openspec/changes/` or in `openspec/changes/archive/`. Nothing is shown.
- Planning: the change folder exists without a `tasks.md`, or its `tasks.md` has no tasks.
- In progress: at least one task is unchecked. Checked and total counts and the current section are shown.
- All tasks checked: every task is checked. Bell Tower SHALL NOT describe this state as done or complete.
- Archived: no lookup location has the change in `openspec/changes/`, and one has a folder in `openspec/changes/archive/` named with a `YYYY-MM-DD-` date prefix followed by exactly the change name.

Bell Tower SHALL read `tasks.md` again only when its last write time or size changed, and SHALL NOT start an `openspec` process to derive progress. An unreadable file SHALL leave the previously derived progress in place until a read succeeds. Progress SHALL be refreshed on the same pass that refreshes the session's Git context, and SHALL NOT create, reset or reorder an attention episode.

#### Scenario: Progress from the working checkout
- **WHEN** a Claude Code session is associated with change `add-x`, its working checkout is a linked worktree whose `add-x/tasks.md` has 13 of 20 tasks checked, and the planning root's copy has 0 checked
- **THEN** the session's progress is 13 of 20 tasks, with the section of the first unchecked task in the worktree's copy

#### Scenario: Same progress for Codex
- **WHEN** a Codex session is associated with a change whose `tasks.md` has 4 of 9 tasks checked
- **THEN** the session's progress is 4 of 9 tasks, derived the same way as for a Claude Code session

#### Scenario: Change still being planned
- **WHEN** a session's associated change has a proposal but no `tasks.md`
- **THEN** the session's progress state is Planning

#### Scenario: Every task checked
- **WHEN** every task in the change's `tasks.md` is checked
- **THEN** the progress state is All tasks checked and nothing calls the change done

#### Scenario: Change archived
- **WHEN** the session's associated change was moved to `openspec/changes/archive/2026-12-02-<change>`
- **THEN** the progress state is Archived

#### Scenario: No change associated
- **WHEN** a session has no associated change, or its change folder cannot be found anywhere
- **THEN** the session has no progress and no progress element is shown for it

#### Scenario: Task checked while waiting
- **WHEN** a task is checked in `tasks.md` while the session's chip is shown
- **THEN** the progress updates within one refresh pass, and the chip keeps its episode, wait time and position

### Requirement: Cleared conversations do not inherit a native user title

A conversation that a provider starts with the `clear` session-start source SHALL be a new conversation with its own identity for both Claude Code and Codex. A native name that the provider carries over from the cleared conversation SHALL NOT become the new conversation's native user title and SHALL NOT pause native-name synchronization, whoever set that name in the cleared conversation. A carried-over name is the native name that the new conversation already has when it starts, before its first user prompt. Further copies of that name in the same conversation SHALL be ignored for as long as it stays unchanged. A native name different from the carried-over name, set later in the new conversation, SHALL be treated as a user rename under the shared native chat-name synchronization rules. With synchronization enabled, Bell Tower SHALL replace the carried-over name with the new conversation's resolved name. That includes, once, a directory, branch or ticket fallback name, so that the stale name does not remain. For Claude Code the name SHALL also be delivered by the session-title output of the cleared session start. When the tray has not yet published the new conversation's name, that hook SHALL wait for it for a short bounded time, at most about one second and always within the configured hook timeout, before returning neutral output; other session-start sources and prompts SHALL NOT wait. Renaming the new conversation to exactly the carried-over name SHALL be documented as a known limitation. Identities recorded by earlier builds SHALL NOT be reclassified; **Use Bell Tower name** SHALL release them.

#### Scenario: Claude conversation cleared after Bell Tower named it

- **WHEN** a Claude Code conversation named `change-a` by Bell Tower is cleared with `/clear` and the new transcript carries the title `change-a`
- **THEN** the new session has no native user title, synchronization stays enabled and is not reported as paused
- **AND** its name follows the normal subject rules and replaces `change-a` as the session title at the cleared session start, without waiting for a prompt, when the tray publishes it within the bounded wait

#### Scenario: Name not ready within the bounded wait

- **WHEN** the tray has not published a Claude Code conversation's name by the end of the cleared session start's bounded wait
- **THEN** the hook returns neutral output, `/clear` completes, and the name is delivered at the next prompt

#### Scenario: Claude conversation cleared after a user rename

- **WHEN** the user renamed a Claude Code conversation with `/rename` to `my-name` and then clears it with `/clear`
- **THEN** the new conversation does not keep `my-name` as its native user title, and Bell Tower replaces it with the new conversation's resolved name

#### Scenario: Codex conversation cleared

- **WHEN** a Codex conversation that has a native thread name is cleared, or a new thread starts in the same Codex process, and the new conversation starts carrying that name
- **THEN** the same rule applies: no native user title, no pause, and the carried-over name is replaced with the resolved name through the Codex runtime where native-name writes are available

#### Scenario: Carried-over name repeats

- **WHEN** the provider records the carried-over name again later in the cleared conversation
- **THEN** it is still ignored and does not pause synchronization

#### Scenario: Later work in a cleared conversation

- **WHEN** a cleared Claude Code or Codex conversation later works on change B, including a change proposed and applied as a side change
- **THEN** its name, chip, terminal title and native chat name become B

#### Scenario: User renames the cleared conversation

- **WHEN** the user natively renames the cleared conversation to a name that differs from the carried-over name and from the names Bell Tower recently published
- **THEN** synchronization pauses and that name becomes the session's native user title, as for any user rename

#### Scenario: Cleared conversation with only a fallback name

- **WHEN** a cleared Claude Code or Codex conversation has no change association and its name comes from its branch
- **THEN** Bell Tower writes the branch name once in place of the carried-over name and writes no further fallback names

#### Scenario: Mixed simultaneous cleared sessions

- **WHEN** a Claude Code session and a Codex session in the same repository are each cleared and then work on different changes
- **THEN** each session's name follows its own change, and neither session's carried-over name or synchronization state affects the other
