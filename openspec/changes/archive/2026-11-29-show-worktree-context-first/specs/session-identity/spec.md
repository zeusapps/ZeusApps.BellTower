## MODIFIED Requirements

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
