# The reconciliation model (`GridManagerService.Apply`)

## Line extensions - which field controls what (this is the non-obvious part)

The dialog's "Line extensions" card has two rows, each with a Below/Left and
an Above/Right value: `XExtendBelow`/`XExtendAbove` and
`YExtendLeft`/`YExtendRight`. It is **not** "the X row extends X grids, the Y
row extends Y grids" - the mapping is cross-wired, because a grid's line
runs *perpendicular* to the axis whose position it represents:

- **X grids** are vertical lines at each X position, running along Y - so
  their plan-view length is controlled by `XExtendBelow`/`XExtendAbove`,
  which extend `yStart`/`yEnd` (the Y-direction span) beyond the Y
  min/max of the actual grid positions.
- **Y grids** are horizontal lines at each Y position, running along X - so
  their plan-view length is controlled by `YExtendLeft`/`YExtendRight`,
  extending `xStart`/`xEnd` (the X-direction span) beyond the X min/max.

On top of that, `XExtendBelow`/`XExtendAbove` are **reused a second time**,
unrelated to plan-view grid length: they're also the vertical (Z) margin
added below the lowest level / above the highest level when setting every
grid's extent in Elevation/Section views (`ReconcileVerticalExtents`) - see
`zLowFt`/`zHighFt` in `Apply`. There's no separate "vertical extension"
field; the X row's Below/Above does double duty. If you ever add a UI
surface that explains or visualizes line extensions (a tooltip, a promo
scene, a test), get this cross-mapping right - "X row extends X grids
vertically-in-elevation AND Y-grids'-neighbors horizontally-in-plan" is easy
to state backwards.

`xStart`/`xEnd`/`yStart`/`yEnd` (the already-extended plan ranges) are also
exactly what's passed to `ReconcileLevelHorizontalExtents` as the target
range for level lines in elevation/section views - so a single Apply click's
line-extension values end up driving grid length in plan, grid length in
elevation, and level length in elevation, all from the same four numbers.

`Apply` reconciles the model to the dialog's contents in one Revit
transaction. It is reconciliation, not creation - the dialog's current state
is the single source of truth for what should exist, every time.

## Grids: match by name, reposition by delete+recreate

1. Collect every existing `Grid` into a `Name -> Grid` dictionary.
2. For each X position (vertical grid line) and Y position (horizontal grid
   line), build the `Line` it should be, then `CreateOrUpdateGrid`:
   - If a grid with that **name** already exists and its curve's endpoints
     already match (within ~0.3mm) - leave it untouched, count as kept.
   - If a grid with that name exists but the curve differs - **delete it and
     create a new one** under the same name. This is the only way to
     reposition a grid: see `references/pitfalls.md` for why `Grid.Location`
     can't be cast to `LocationCurve` here, and why `SetCurveInView` can only
     re-extend a grid along its existing infinite line, never move it.
   - If no grid with that name exists - create one.
3. Any existing grid whose name wasn't touched this pass (not in the current
   X/Y label list) is deleted.

A degenerate line (near-zero length, e.g. a single X position with no real
span) is silently skipped rather than attempted.

## Levels: match by elevation, rename in place

Levels match differently from grids - by **elevation** (within ~1mm), not by
name, because a level's defining property is its Z position, and the whole
point of the Z Labels field is letting you rename an existing level (e.g.
Revit's auto-generated "Level 1") without recreating it.

- An existing level within tolerance of a wanted Z position is kept; if a
  (non-blank) Z label was given and differs from its current name, it's
  renamed - the level itself isn't touched otherwise.
- A wanted Z position with no matching existing level gets a new `Level`,
  optionally named from the corresponding Z label.
- Any existing level not matched to a wanted position this pass is deleted.

## Why every grid/level needs its per-view extent fixed afterward

A `Grid` has no inherent vertical extent - it's a flat X/Y datum - but
Elevation/Section views draw it as a tall line anyway, using a **per-view,
per-grid 2D override** (`DatumExtentType.ViewSpecific`) that Revit sets to a
generic default (roughly ±15ft around Z=0) the moment the grid is created,
with no relationship to the project's actual levels. Likewise a `Level`'s
horizontal 2D line in those same views defaults to a generic ±50ft stub,
unrelated to where the grids actually are. Left alone, a freshly-created
grid/level system looks fine in plan but doesn't visually reach each other
in elevation - which is wrong for the Tekla-style "everything intersects"
look this add-in exists to produce.

`ReconcileVerticalExtents` and `ReconcileLevelHorizontalExtents` fix this, in
every Elevation/Section view, after every Apply (not just for newly-created
elements - existing ones get re-extended too, since the grid/level range as a
whole may have changed):

- **Vertical (grids):** for each grid/view pair, read the grid's *current*
  override curve via `GetCurvesInView`, keep its X/Y (Revit requires the new
  curve's X/Y to match the grid's own existing reference point for that
  view - not just any point on its infinite line, this was found by
  experiment, not documented behavior), and replace only its Z range with
  `[lowest level - X row's Below extension, highest level + X row's Above
  extension]`.
- **Horizontal (levels):** same idea, but first **detects which screen axis
  is horizontal in that view** from the existing curve (X-varying vs
  Y-varying - views can face either way), then replaces that axis's range
  with the grids' X or Y span plus the matching extension amount. A view
  whose horizontal axis is a diagonal mix of X and Y (a rotated section) is
  left alone rather than guessed at.

Both loops wrap each grid/view (or level/view) attempt in a bare `catch` -
not every combination supports a per-view override (e.g. a grid not visible
in that view), and that's expected, not an error worth surfacing.

## Floor Plan views and View Range (`CreateLevelViews`)

A separate, optional action: creates a Floor Plan view for every level that
doesn't have one yet (so newly-created levels are actually navigable from the
Project Browser), then calls `EnsureViewRangeIncludes` on every level's plan
- new or pre-existing - to widen its View Range (`BottomClipPlane`,
`ViewDepthPlane`, `TopClipPlane`) so it brackets the grids' Z. This matters
because grids are flat at a single elevation (typically 0), so any level
*not* at that same elevation would otherwise show a completely empty plan -
its default View Range only ever brackets its own level, never the grids'.
