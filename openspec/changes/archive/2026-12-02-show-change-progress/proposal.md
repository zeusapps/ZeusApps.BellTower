# Proposal

## Why

Bell Tower already knows which OpenSpec change each session is working on, but nothing it shows says how far that change has come. The strip's detail card and the Sessions page show the name, branch and worktree. To see whether a waiting session is at the start of a change or near its end, the user has to open `tasks.md`. Separately, the application window's page list sits on the same backdrop as the page content. The selected entry is a full accent block with no surface around it, so it looks detached from the window.

## What Changes

- A session linked to an OpenSpec change shows that change's task progress: "N of M tasks", a progress bar and the name of the section the next open task is in. Bell Tower reads this straight from the change's `tasks.md` and rereads it only when the file changes. It never starts an `openspec` process for this.
- The working checkout's copy of the change is read first, because that is where tasks get checked during implementation. The planning root and the launch directory are fallbacks.
- Progress has named states: no change linked or no change folder found (the row is hidden), a change without `tasks.md` ("Planning"), tasks open (count, bar, section), every task checked ("All tasks checked", never "done"), and a change moved to `archive/` ("Archived").
- The progress row appears on the chip detail card, and a short "13/20" appears on each entry of the `+N` / collapsed-bell list card. It also appears on the Sessions page card and in the session detail view's Identity section.
- The application window puts page content on a raised layer with a card stroke and a rounded top-left corner. The page list stays on the window backdrop. Page list entries use the Windows 11 navigation style: a subtle fill for the selected and hovered entry, a short accent pill at the left edge of the selected entry, 36 to 40 px rows and a Segoe Fluent icon per page. Keyboard navigation of the page list is unchanged.
- Both clients: progress is derived from the shared work association, so Claude Code and Codex sessions show it the same way, in separate and in mixed strips.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-identity`: a new requirement defining how a session's change progress is derived (source copy order, task counting, current section, states and change detection), for both clients.
- `attention-notifications`: the chip detail card and the hidden-chip list show change progress.
- `app-window`: session cards and the detail view show change progress. A new requirement covers how the navigation pane is presented.

## Impact

- `src/BellTower/Core`: a pure `tasks.md` progress parser and a progress value type.
- `src/BellTower/Sessions`: a reader that resolves the change folder (working checkout, then planning root, then launch directory, including `archive/`) and caches by file time and size.
- `src/BellTower/Tray/TrayApplication.cs`: computes progress in the same refresh pass as the Git context and keeps it per session next to `contexts`.
- `src/BellTower/Tray/ChipView.cs`, `SessionViewFactory.cs`, `ChipViewModel.cs`, `ChipCardWindow.xaml`: progress fields and the card row and list count.
- `src/BellTower/Tray/SessionCard.cs`, `Shell/SessionCardViewModel.cs`, `Shell/SessionsPage.xaml`, `Shell/SessionDetailViewModel.cs`, `Shell/SessionDetailView.xaml`: the card and Identity section progress.
- `src/BellTower/Tray/Shell/AppWindow.xaml`, `AppPage.cs` / `PageViewModel.cs`: the content layer, page list item style and page icons.
- `src/BellTower/Tray/StripPreview.cs`: preview data with progress, for screenshots.
- Tests: parser and reader tests in `tests/BellTower.Tests`, plus view-model coverage as provider theories for Claude Code and Codex.
