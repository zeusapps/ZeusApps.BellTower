## ADDED Requirements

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
