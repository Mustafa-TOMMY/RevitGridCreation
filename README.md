# Grid Manager for Revit

A Revit 2025 add-in that creates and maintains a project's **Grids** and **Levels** from a single Tekla-style coordinate dialog — the way structural engineers coming from Tekla Structures expect to set out a building, instead of drawing each grid line and level by hand.

![Grid Manager dialog](docs/screenshots/dialog.jpg)

## Why

Laying out grids and levels for a multi-story structure by hand in Revit means placing dozens of individual lines and datums, one at a time, and manually fixing their 2D extents in every view so they actually cross each other. Tekla Structures instead lets you type the whole grid as compact coordinate strings. This add-in brings that workflow into Revit: type the axis strings once, click **Apply**, and the whole grid/level system is built — or updated — in the model.

## Features

- **Tekla-style coordinate input** — X and Y grids use *cumulative* notation (`0 6000 1000 8*6000`: an absolute start, then increments, with `N*value` repeating an increment N times); Z levels use *absolute* elevations. Labels (`1 2 3 4…`, `A B C D…`) auto-continue past whatever you type.
- **Full reconciliation, not just creation** — Apply treats the dialog's contents as the source of truth: grids/levels that match are left alone, changed ones are repositioned, and anything no longer listed is removed. No separate create/update/delete modes to pick between.
- **Grids and levels actually intersect** — Revit gives every new grid and level a generic, view-local 2D extent that has nothing to do with the rest of the model, which is why a freshly placed grid often doesn't reach the levels around it. Apply walks every elevation/section view and re-extends each grid and level so the whole set crosses cleanly, matching the reference image from Tekla.
- **One click to get working Floor Plans** — generates a Floor Plan view per level that doesn't already have one, with its View Range widened so the grid lines are actually visible on it (a brand-new plan view's default View Range frequently clips them out).
- **Settings persist with the document** — origin offset and line-extension lengths are saved into the project (Extensible Storage) on Apply and reloaded the next time the dialog opens, instead of resetting to zero.
- **Modeless** — the dialog stays open alongside the Revit window so you can look at the model while adjusting values; running the command again activates the existing window instead of opening a duplicate.
- **Matches Revit's own light/dark theme** — reads `UIThemeManager.CurrentTheme` and swaps in a matching palette, with the dark theme's colors pulled directly from Revit's own "Weave" UI tokens rather than guessed.

| Elevation after Apply | Resulting floor plan |
|---|---|
| ![Grids and levels intersecting in an elevation view](docs/screenshots/grid-level-intersection-elevation.png) | ![Grid mesh in a generated floor plan](docs/screenshots/grid-plan.png) |

## Installation

1. Build `RevitGridCreationCommand.csproj` (Release, `net8.0-windows`) — or grab a build output containing `RevitGridCreationCommand.dll`.
2. Copy `BasicRevitTest.addin` and `RevitGridCreationCommand.dll` into `%ProgramData%\Autodesk\Revit\Addins\2025\`.
3. Start Revit 2025. A **Grid Manager** command is added to the Add-Ins tab.

## Usage

1. Open a project, run **Grid Manager**.
2. Enter X/Y coordinate strings and labels for the grids, Z elevations (and optional labels) for the levels, and line-extension/origin values.
3. **Apply** — grids and levels are created/updated/removed to match, and their extents are reconciled across all elevation and section views.
4. **Create Views for Levels** — adds a Floor Plan for any level that doesn't have one yet.

## Technical notes

A few things that weren't obvious going in, in case they save someone else the time:

- **`Grid.Location` isn't a `LocationCurve`** in current-generation Revit (multi-segment grids changed the API) — confirmed via a live `InvalidCastException`. Repositioning a grid is done by deleting and recreating it rather than mutating its curve in place; `SetCurveInView` only re-extends a grid along its *existing* line and throws if asked to actually move it sideways.
- **Per-view extents default to generic values unrelated to the project** — a new grid defaults to roughly ±15 ft and a new level to roughly ±50 ft in any given view, regardless of where the rest of the model's datums actually are. Fixing the visual mesh meant reading each grid/level's *current* 2D curve in every elevation/section view via `GetCurvesInView` and replacing only the free-axis endpoint, anchored at the same reference point Revit already uses — not just any point on the infinite line.
- **A fresh Floor Plan view's View Range doesn't necessarily include its own level's grids** — `EnsureViewRangeIncludes` widens the plan's View Range (top/bottom/view-depth clip planes) so the generated plan isn't empty.
- **Diagnosing a real crash without touching the crashed process** — a Close-button click was crashing Revit for real. Rather than re-run the crashing flow against a live session, the Revit journal file (`journal.NNNN.txt`) was read directly: it showed an unhandled CLR exception immediately following the Close button's `Click()`, pointing to a `UIThemeManager.ThemeChanged` unsubscribe in the window's `Closed` handler calling back into a `UIApplication` reference captured well outside any valid Revit API context. The fix was to drop the live theme-change subscription entirely — the theme is read once when the dialog opens, which is enough since reopening the dialog always picks up the current theme anyway.
- **A WinUI-style theming library (WPF-UI) was tried and then removed** — its control restyling and custom title bar both perform one-time, process-wide `DependencyProperty` registrations that can only ever succeed once per Revit session; reopening the add-in's window a second time (or anything else in the process claiming the same registration first) reliably crashed either the window or, once during testing, Revit itself. The theming now used is a pair of plain `ResourceDictionary` XAML files swapped at runtime — safe to repeat indefinitely since it only merges resource dictionaries rather than registering anything.

## Stack

.NET 8 (`net8.0-windows`), WPF, Revit 2025 API (`RevitAPI` / `RevitAPIUI`), Extensible Storage for persisted settings.
