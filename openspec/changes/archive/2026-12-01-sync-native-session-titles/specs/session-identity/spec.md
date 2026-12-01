# Spec Delta

## ADDED Requirements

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
