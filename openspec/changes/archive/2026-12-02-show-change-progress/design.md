# Design

## Context

- `SessionIdentity.WorkSubject` (pinned change, otherwise active work) is the session's change for both clients. `WorkingCheckout`, `SelectionRoot` and `LaunchDirectory` are already stored per session.
- `TrayApplication.RefreshOverview` runs at most every 2 s, off the UI thread for I/O. For each live session it calls `IdentityResolver.RefreshAsync` (which updates `WorkingCheckout`) and stores the Git context in `contexts`. Chips (`SessionViewFactory.Chips`) and cards (`SessionViewFactory.Cards`) both read `contexts`.
- The chip card (`ChipCardWindow.xaml`) has a full template for one `ChipViewModel` with collapsible icon rows (`IconRow` style, hidden when `Tag` is empty), and a compact template for `CardList`.
- `AppWindow.xaml` has a 180 px `ListBox` with a transparent background beside a `ContentControl`. Both sit on the window backdrop. Selection uses the WPF Fluent theme's default `ListBoxItem` accent fill.

## Goals / Non-Goals

**Goals:**
- One provider-neutral progress source shared by the strip, the cards and the detail view.
- No extra processes and no file reads on the 2 s pass unless `tasks.md` changed.
- Fluent-consistent navigation built from theme resources, so light and dark both work without hardcoded colors.

**Non-Goals:**
- Showing artifact-level status (proposal, design, specs) beyond "Planning".
- Progress in terminal titles, badges or speech.
- Replacing the `ListBox` with a third-party `NavigationView`.
- Collapsible or resizable navigation pane.

## Decisions

### D1. Parse `tasks.md` directly
`ChangeProgress` (Core) is a record: `State` (None, Planning, InProgress, AllChecked, Archived), `Checked`, `Total`, `Section`. `TaskProgress.Parse(string text)` is pure. It counts lines whose trimmed start matches `- [ ]`, `- [x]`, `- [X]` or the `*` forms, tracks the latest `## ` heading, and records the heading of the first unchecked task. The `## ` text is used as written ("4. Tray integration and settings").

*Alternative:* `openspec instructions apply --json`, which reports progress. Rejected because it would start one process per session every 2 s, and the CLI might not be on `PATH` for the tray.

### D2. Locate the change, working checkout first
`ChangeProgressReader` (Sessions) takes the identity and the session directory. It tries the candidate roots `[WorkingCheckout, SelectionRoot, LaunchDirectory ?? session.Directory]`, de-duplicated by `CheckoutPolicy.SamePath` and skipping nulls. It picks the first that has `openspec/changes/<change>/`. If none has it, it looks for `openspec/changes/archive/*-<change>` in the same order, which gives Archived. If that also fails, the result is None. The archive check enumerates the archive folder at most once per root per 30 s, using the same cache-life idea as `IdentityResolver`, so a long archive list is not walked every pass.

The working checkout comes first because tasks are checked where implementation runs. In a single-checkout setup all three roots are the same folder, so the order changes nothing.

### D3. Cache by write time and size
The reader keeps a cache keyed by the full `tasks.md` path, holding `(LastWriteTimeUtc, Length, ChangeProgress)`. It returns the cached value when both match. An `IOException` or `UnauthorizedAccessException` while reading returns the last cached value for that path, or None if there is none. The cache is bounded to 128 entries, evicting the oldest, like `IdentityResolver`.

### D4. Flow through the existing refresh pass
`RefreshOverview` calls the reader right after `identityResolver.RefreshAsync`, inside the same `Task.Run` scope, and stores the result in a `progress` dictionary next to `contexts`. `SessionViewFactory.Chips` and `Cards` take that dictionary. `ChipView` gains a `ChangeProgress? Progress` field, and `SessionCard` gains the same field. Progress is not part of the strip's episode or ordering keys, so updating it never pulses, re-enters or reorders a chip (spec: Task checked while waiting).

### D5. One presentation helper for wording
`SessionPresentation.ProgressText(ChangeProgress)` returns the row's text: "13 of 20 tasks", "Planning", "All tasks checked", "Archived" or "". `ProgressShort` returns "13/20" only for InProgress. `ProgressFraction` returns 0..1 for the bar. The chip card, list card, session card and detail view all use these, so the wording cannot drift between surfaces.

### D6. Card row layout
A new `IconRow` goes after worktree in the full chip template, using the checklist glyph `&#xE9D5;` (or `&#xE73A;` if that glyph is missing on Windows 10 fonts). It holds three things. The first is the text line. The second is a 4 px `ProgressBar` (min 0, max 1, `Value` bound to the fraction), shown only for InProgress and AllChecked. The third is the section in secondary text, shown only when non-empty. The bar uses the chip's `HeaderBrush` as foreground so it carries the session color. In the compact list template, the short count goes in a right-aligned `TextBlock` on the branch row. The session card (`SessionsPage.xaml`) gets the same row as a reusable `DataTemplate` keyed `ChangeProgressRow`, also used by the detail view's Identity section. Rows collapse through the existing empty-`Tag` trigger.

### D7. Navigation surfaces
In `AppWindow.xaml` the root grid keeps two columns. The `ContentControl` is wrapped in a `Border` with `Background={DynamicResource LayerFillColorDefaultBrush}`, `BorderBrush={DynamicResource CardStrokeColorDefaultBrush}`, `BorderThickness="1,1,0,0"`, `CornerRadius="8,0,0,0"` and `Margin="0,0,0,0"`. The list keeps the backdrop. If those Fluent keys are not defined in the .NET WPF Fluent theme in use, the developer uses the theme's closest layer and stroke brushes and records which keys were used. No literal colors are allowed.

`ListBox.ItemContainerStyle` gets a custom `ListBoxItem` template: a `Grid` with `MinHeight="38"` and `Margin="4,2"` holding a `Border` (`CornerRadius="4"`). Its background is transparent at rest, `SubtleFillColorSecondaryBrush` on hover and `SubtleFillColorTertiaryBrush`-or-secondary when selected. A 3x16 px `Border` (`CornerRadius="1.5"`, `Background={DynamicResource AccentFillColorDefaultBrush}`) sits at the left, vertically centered, and is visible only when selected. The keyboard focus visual uses `FocusVisualStyle` with the theme's focus stroke so focus stays visible apart from selection. `PageViewModel` gains `Glyph` (Segoe Fluent Icons):

| Page | Glyph |
| --- | --- |
| Sessions | `&#xE8A9;` (view all) |
| Sound | `&#xE767;` (volume) |
| Reminders | `&#xEA8F;` (ringer, matching the card) |
| Strip | `&#xE8A0;` (preview) |
| Terminals | `&#xE756;` (command prompt) |
| Updates | `&#xE895;` (sync) |
| About | `&#xE946;` (info) |

The item template is icon (16 px, 12 px gap) plus title at 14 px.

*Alternative:* only give the list a background tint. Rejected in exploration because the full accent block would still look heavy.

## Risks / Trade-offs

- [The worktree copy diverges from the planning root after merge or rebase] → Whichever copy has the change folder first in the order is shown. After merge both are equal. Documented, no reconciliation.
- [`tasks.md` with unusual task syntax such as numbered checkboxes] → Uncounted lines are ignored. An all-ignored file reads as Planning. This is accepted and matches OpenSpec's own `- [ ]` convention.
- [A change name that is a suffix of another archived change, e.g. `x` and `add-x`] → The archive match requires the folder name to end with `-<change>` after the date prefix. It is checked as `YYYY-MM-DD-<change>` exactly, so `2026-12-02-add-x` does not match `x`.
- [Fluent brush keys differ between .NET versions] → D7 fallback, using theme resources only.
- [Archive enumeration on network drives is slow] → It is cached for 30 s and runs only when the active folder is missing.

## Migration Plan

None. No stored data changes. Sessions restart with the new build.
