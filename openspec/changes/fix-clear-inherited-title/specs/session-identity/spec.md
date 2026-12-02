# Spec Delta

## ADDED Requirements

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
