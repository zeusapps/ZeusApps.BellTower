## MODIFIED Requirements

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

### Requirement: Git branch and worktree context
Bell Tower SHALL expose the current branch for Git sessions, or a short commit identifier for detached HEAD. A session in a linked worktree SHALL additionally expose a readable worktree name. Git context SHALL be supplementary to the session name and SHALL NOT become the stored OpenSpec association or manual name. Managed tab titles and supported in-session presentations SHALL expose branch and linked-worktree context. Codex SHALL use verified native footer fields where available; a linked-worktree label SHALL be included in its synchronized presentation when no dedicated native field is available. Context SHALL describe the verified session checkout, and unavailable context SHALL be omitted. For either provider, an explicitly associated or uniquely verified working checkout SHALL supply displayed branch/worktree context even when the hosting process was launched in the main checkout. The working checkout SHALL be chosen in this order: user pin, verified provider working directory, the only worktree that holds the session's work, launch checkout. Process ownership, launch directory and external planning roots SHALL remain independent. A user SHALL be able to attach or clear a working checkout; absent or ambiguous mappings SHALL be reported without inventing a checkout. A branch change SHALL refresh the displayed context and SHALL NOT by itself move the working checkout.

#### Scenario: A linked worktree is used
- **WHEN** a session runs inside a linked Git worktree
- **THEN** its detailed identity display and tray entry include both branch and worktree name
- **AND** its managed tab title and supported in-session presentation expose the same checkout context

#### Scenario: The checkout changes branch
- **WHEN** the session's checkout changes branch
- **THEN** the displayed Git context refreshes without changing the session's color, stable conversation identity or work association

#### Scenario: The directory is not a Git checkout
- **WHEN** no Git metadata is available
- **THEN** the session remains usable with its name and palette and omits unavailable Git context

#### Scenario: Codex exposes a branch but no native worktree field
- **WHEN** native name synchronization and the branch footer field are supported for a Codex session in a linked worktree
- **THEN** its footer shows the session name, native branch context, and a readable worktree label supplied through the synchronized presentation
- **AND** neither the worktree label nor the branch is appended to the stored OpenSpec association or manual name

#### Scenario: A session reports a different checkout
- **WHEN** supported session metadata establishes that the session now works in a different worktree of its launch repository
- **THEN** subsequent Git context describes that checkout without altering other sessions in the repository
- **AND** a reported directory in an unrelated repository does not change the displayed checkout unless the user attaches it explicitly

#### Scenario: Ticket worktree differs from launch directory
- **WHEN** a conversation launches in D360 but has a verified working checkout D360-worktrees/DEP-7070
- **THEN** its badge, title and details show that checkout's branch and worktree while navigation still targets the original owning terminal

#### Scenario: Verified checkout changes branch after its work is cleared
- **WHEN** a conversation whose working checkout was uniquely verified by its work changes branch in that same checkout
- **THEN** for either provider its badge, title, chip and details keep that checkout and show its new branch and worktree, its work association stays until newer strong work evidence replaces it, and a later user pin or provider evidence still chooses the checkout as before

#### Scenario: Checkout mapping ambiguous
- **WHEN** the same change exists in several candidate worktrees without stronger evidence
- **THEN** the resolver requests explicit checkout association through its controls and retains honest available context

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
