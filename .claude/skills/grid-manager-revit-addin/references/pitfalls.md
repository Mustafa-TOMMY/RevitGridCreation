# Known pitfalls, with root cause and the actual fix

Every one of these was found by hitting it live, not by reading
documentation. If a future change seems to call for undoing one of these
fixes ("this looks unnecessary", "let me simplify this"), stop and re-read
the relevant section first - that's very likely how it gets reintroduced.

## `Grid.Location` is not a `LocationCurve`

**Symptom:** `InvalidCastException` casting `grid.Location` to
`LocationCurve`, confirmed live.

**Root cause:** in current-generation Revit, multi-segment grids changed the
`Grid` API such that `Location` is a plain `Location`, not a
`LocationCurve` - the cast that works for most other curve-based elements
(walls, beams...) doesn't work for `Grid`.

**Fix:** read geometry via `grid.Curve` (get-only - `GridReader.cs`,
`GridManagerService.CreateOrUpdateGrid`'s comparison). To *reposition* a
grid, delete it and create a new one under the same name
(`CreateOrUpdateGrid`) - don't go looking for a mutate-in-place API, there
isn't one usable here.

## `SetCurveInView` can re-extend a grid, not move it

**Symptom:** `SetCurveInView` throws "curve is unbound or not coincident"
when given a curve that isn't on the grid's existing infinite line.

**Root cause:** `DatumPlane.SetCurveInView` only accepts a curve coincident
with the datum's *existing* line - it's meant for adjusting how far a grid's
visible segment extends along a line that's already there, not for moving
the line itself.

**Fix:** this is exactly why grids are deleted and recreated to reposition
them (see above), and why `ReconcileVerticalExtents` reads the *current*
override curve first and only replaces its Z, rather than constructing a new
X/Y/Z line from scratch.

## Per-view grid/level extents default to generic, project-unrelated values

**Symptom:** grids and levels don't visually reach/intersect each other in
Elevation/Section views, even though the model is otherwise correct.

**Root cause:** a grid's vertical extent and a level's horizontal extent in
any given view are each a per-view `DatumExtentType.ViewSpecific` override
that Revit sets to a generic default at creation time (~±15ft for grids,
~±50ft for levels) - unrelated to where the rest of the project's datums
actually are.

**Fix:** `ReconcileVerticalExtents` / `ReconcileLevelHorizontalExtents` in
`GridManagerService.cs`, run after every Apply across every Elevation/Section
view. See `references/reconciliation-model.md` for the exact mechanics
(anchor-point requirement, horizontal-axis detection). Don't remove these as
"this already looks fine in plan" - plan views were never the problem.

## A fresh Floor Plan's View Range excludes the grids

**Symptom:** a newly-created level's Floor Plan view appears empty even
though grids clearly exist in the model.

**Root cause:** a Floor Plan's default View Range only ever brackets its own
level's elevation; grids are flat at one elevation (often 0), so any level
not at that same elevation has a View Range that simply doesn't include
where the grids are.

**Fix:** `EnsureViewRangeIncludes` in `GridManagerService.cs`, called for
every level's plan (new or pre-existing) from `CreateLevelViews`.

## A live `ThemeChanged` subscription crashed Revit for real

**Symptom:** a real, reproducible Revit crash when clicking the dialog's
Close button, in an actual user session (not a test harness).

**Root cause:** an earlier version subscribed to
`UIApplication.ThemeChanged` when the window opened, and unsubscribed
(`-=`) in the window's `Closed` event handler. By the time `Closed` fires,
you're well outside any valid Revit API command/event context, yet the
handler still called back into a `UIApplication` instance captured much
earlier. Confirmed via the Revit journal file, which showed an unhandled CLR
exception (`0xe0434352`) immediately after the Close button's
`Click()`.

**Fix:** removed the subscription entirely. The dialog's theme
(`GridInputWindow.ApplyRevitTheme`) is read **once**, at construction, from
`UIThemeManager.CurrentTheme` - if Revit's theme changes while the dialog is
open, closing and reopening it picks up the change. This is an intentional
trade-off, not a missing feature: do not re-add a live subscription without
solving the lifetime problem first (and testing the exact Close-button click
path, not just calling the command in-process - see "Testing this add-in" in
`SKILL.md`).

## WPF-UI (and similar libraries) crash on reopen or crash Revit outright

**Symptom:** reopening the dialog a second time crashed the window; once,
during aggressive automated testing, it crashed Revit itself.

**Root cause:** WPF-UI's control restyling (`ControlsDictionary`) and its
custom title bar (`ui:TitleBar`) both perform **one-time, process-wide**
`DependencyProperty.OverrideMetadata` registrations - the kind of thing a
normal WPF *application* does once at startup and never again, but Revit
add-ins live inside Revit's own long-running process, where "reopen this
command's window" is a completely normal, expected, repeated action.
`ui:TitleBar`'s version of this failure happens during XAML parsing
(`InitializeComponent`), which is uncatchable from code-behind - it crashes
the window outright, not just throws a handleable exception.

**Fix:** removed WPF-UI entirely. Theming is a pair of plain
`ResourceDictionary` XAML files (`Themes/DarkTheme.xaml`, `LightTheme.xaml`)
with `SolidColorBrush` resources, swapped via
`Resources.MergedDictionaries` at runtime - this only merges dictionaries,
which is safe to repeat indefinitely. If a future UI change is tempted to
reach for a themed control library for a nicer look, check first whether it
does any one-time static registration anywhere in its control/title-bar
code - if so, it will eventually crash this add-in the same way.

## Extensible Storage numeric fields need an explicit unit spec

**Symptom:** `"Units are required for field X"`, then (after adding a spec)
`"unit not compatible"`.

**Root cause:** `SchemaBuilder.AddSimpleField(..., typeof(double))` alone
doesn't give a numeric field a unit type, and `Entity.Get`/`Set` for such a
field need a matching unit argument.

**Fix:** `.SetSpec(SpecTypeId.Number)` on the field at schema-build time
(`GridSettingsStorage.GetOrCreateSchema`), and `UnitTypeId.General` passed to
every corresponding `Get<double>`/`Set` call. `SpecTypeId.Number` +
`UnitTypeId.General` together mean "just a plain number, no real-world unit
conversion" - appropriate here since these are mm values already in the
units the dialog itself uses, not something Revit needs to convert.
