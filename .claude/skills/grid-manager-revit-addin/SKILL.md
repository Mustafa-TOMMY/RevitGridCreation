---
name: grid-manager-revit-addin
description: Reference for the Grid Manager Revit add-in in this repository (RevitGridCreationCommand) - a WPF dialog that creates, updates, and removes Revit Grids and Levels, with labels, line extensions, and Floor Plan view creation, from Tekla-style coordinate strings. Use this whenever touching GridAxisParser, GridManagerService, GridInputWindow, GridSettingsStorage, the .addin manifest/RibbonApp, the Inno Setup installer, or the promo/ Remotion videos in this repo - and whenever parsing or generating Tekla-style cumulative grid coordinate strings, working with grid/level labels or line extensions (XExtendBelow/Above, YExtendLeft/Right), creating Floor Plan views per level, debugging grid/level positioning or per-view extents, or working with Extensible Storage or WPF theming in this codebase. Read this before editing any of those, even for a small change: several non-obvious Revit API crashes and positioning bugs were already hit and fixed once here, and the fixes are easy to accidentally undo without this context.
---

# Grid Manager (RevitGridCreationCommand)

A Revit 2025/2026 add-in: one modeless WPF dialog takes Tekla-style coordinate
strings for Grids (X/Y) and Levels (Z) and reconciles the whole model to match
on **Apply** - creating, repositioning, or deleting elements as needed, and
re-extending every grid/level across every view so the set actually
intersects. This file is the map; each `references/` file is the detail for
one area - read the relevant one before changing that area, don't guess.

## File map

| File | Responsibility |
|---|---|
| `MainClass.cs` | `IExternalCommand` entry point. Reuses the open window via a static field instead of opening a duplicate. |
| `RibbonApp.cs` | `IExternalApplication`. Builds the dedicated ribbon button/panel at startup (see `references/ribbon-and-manifest.md`). |
| `GridInputWindow.xaml(.cs)` | The modeless dialog. Applies the light/dark theme once at construction - no live `ThemeChanged` subscription (see pitfalls). |
| `GridExternalEventHandler.cs` | `IExternalEventHandler`; the window raises an `ExternalEvent` instead of calling the Revit API directly (modeless windows can't). |
| `GridManagerService.cs` | All the actual model logic: `Apply(doc, input)` and `CreateLevelViews(doc)`. See `references/reconciliation-model.md`. |
| `GridAxisParser.cs` | Parses coordinate/label strings. See `references/coordinate-syntax.md` - get this wrong and every downstream position is wrong. |
| `GridSettingsStorage.cs` | Extensible Storage: saves/loads the last-applied `GridInputData` on `doc.ProjectInformation`. |
| `GridReader.cs` | First-run-only fallback: derives starting field values from existing model geometry when no stored settings exist yet. |
| `GridInputData.cs` / `GridApplyResult.cs` / `GridSnapshot.cs` | Plain data holders passed between the above. |
| `Themes/DarkTheme.xaml`, `LightTheme.xaml` | Plain `ResourceDictionary` brushes, swapped at runtime - not a themed control library (see pitfalls, WPF-UI). |
| `installer/` | Inno Setup installer + `build.ps1`. See `references/build-and-install.md`. |
| `promo/` | Remotion (React) promo videos. See `references/promo-videos.md`. |

## The coordinate/label syntax (quick version)

X/Y coordinates are **cumulative**: `"0 6000 1000 8*6000"` means start at 0,
then add each following number in turn, where `N*value` repeats an increment N
times. Z coordinates are **absolute**: every token is a position outright.
Labels are plain tokens, auto-continued (numeric or alphabetic) past whatever
is typed, and by convention **X labels are numeric, Y labels are alphabetic**
(every scene/example in this repo, including the promo videos, follows this -
don't flip it). Full grammar, edge cases, and the auto-continue algorithm:
`references/coordinate-syntax.md`.

## The reconciliation model (quick version)

`Apply` is **not** additive - it treats the dialog's current contents as the
entire desired state. Existing grids are matched by `Name`; a grid at the
same geometry is left alone, one whose line changed is deleted and recreated
(Revit's `Grid` has no way to move an existing line - see pitfalls), and any
grid no longer named in the list is deleted. Levels match by elevation within
~1mm tolerance, and are renamed in place if `ZLabels` differs. After
create/update/delete, the vertical extent of every grid and the horizontal
extent of every level is corrected in every Elevation/Section view, because
Revit's default per-view extents are generic and unrelated to the model (see
`references/reconciliation-model.md` for exactly why and how).

**Line extensions are cross-wired, not per-axis-per-axis**: the X row's
Below/Above values control X-grids' plan length (they run along Y) *and* the
vertical Z-extent of every grid in elevation views; the Y row's Left/Right
values control Y-grids' plan length (they run along X). Get this backwards
and a change will look right in plan but wrong in elevation, or vice versa -
see the "Line extensions" section of `references/reconciliation-model.md`
before changing any of the four extend fields' behavior.

**Create Floor Plan Views for Levels** is the dialog's second action
(`GridManagerService.CreateLevelViews`): adds a Floor Plan per level that
doesn't have one, and widens its View Range so the grids are actually
visible on it - a level not at the grids' own elevation otherwise gets a
*completely empty* plan, since View Range defaults to bracketing only that
level's own Z. See "Floor Plan views and View Range" in
`references/reconciliation-model.md`.

## Known pitfalls - read before you "fix" something that's already fixed

These were each found the hard way (live `InvalidCastException`s, a real
Revit crash, testing-induced crashes). Full writeups with root cause and the
actual fix are in `references/pitfalls.md`; the one-line version:

- **`Grid.Location` is not a `LocationCurve`** in this Revit version - use
  `grid.Curve` (get-only) and delete+recreate to reposition, never cast.
- **A new grid/level's per-view 2D extent defaults to a generic size**
  unrelated to the project (±15ft for grids, ±50ft for levels) - this is why
  `ReconcileVerticalExtents`/`ReconcileLevelHorizontalExtents` exist; don't
  remove them thinking they're redundant.
- **A fresh Floor Plan's View Range doesn't include its own grids' Z** -
  `EnsureViewRangeIncludes` fixes this; it's not optional polish.
- **Never add a live `UIThemeManager.ThemeChanged` subscription that
  unsubscribes in the window's `Closed` handler** - this crashed Revit for
  real (confirmed via the Revit journal) because it calls back into a
  captured `UIApplication` outside any valid API context. Theme is read once
  at construction; that's intentional, not a missed feature.
- **Don't reach for WPF-UI (or any library whose controls/title bar do
  one-time `DependencyProperty.OverrideMetadata` registration)** for this
  window - reopening it, or anything else in the process claiming the same
  registration, crashes the window or Revit itself. The hand-rolled
  `ResourceDictionary` theming in `Themes/` is deliberate, not a placeholder.
- **Extensible Storage numeric fields need `.SetSpec(SpecTypeId.Number)` at
  schema build time and `UnitTypeId.General` on every `Get`/`Set`** - omit
  either and you get a "units required" or "unit not compatible" exception.

## Testing this add-in

There's no unit-test project - verification is live, against a running
Revit process via the `rvt-mcp` MCP server (or equivalent): `revit_send_code_to_revit`
for quick checks, `revit_capture_view_image` for visual confirmation, and
`revit_health` to confirm the process is still alive after something
risky. For anything that touches the dialog's `Closed`/crash-prone paths,
read the Revit journal file (`%LOCALAPPDATA%\Autodesk\Revit\Autodesk Revit
<year>\Journals\journal.NNNN.txt`) rather than guessing - it shows the exact
API call before a crash. Prefer this over repeated live stress-testing: the
one real crash this project had was caused by aggressive automated testing,
not by the bug itself.

To confirm a ribbon-button click path end-to-end (not just calling
`Execute()` directly), simulate a real click via
`System.Windows.Automation.Peers.ButtonAutomationPeer` /
`IInvokeProvider.Invoke()` - that's what caught the real crash in the first
place; calling the command in-process does not.

## Other reference files

- `references/coordinate-syntax.md` - full `GridAxisParser` grammar and label auto-continuation rules, with worked examples.
- `references/reconciliation-model.md` - `Apply`'s full matching/delete/recreate logic and the per-view extent fix, in detail.
- `references/pitfalls.md` - every gotcha above, with root cause and the fix, so a future change doesn't reintroduce one.
- `references/ribbon-and-manifest.md` - `Type="Command"` vs `Type="Application"` .addin entries, and the `RibbonApp` pattern.
- `references/build-and-install.md` - the `RevitVersion` csproj property, per-year staged builds, and the Inno Setup installer.
- `references/promo-videos.md` - the Remotion project's compositions and conventions, if asked to extend the promo videos.
