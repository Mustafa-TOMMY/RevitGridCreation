# The promo videos (`promo/`)

A Remotion (React) project rendering stylized *mock* UI animations - not
screen captures of the real dialog - into MP4/GIF promo clips. Compositions
are registered in `promo/src/Root.tsx`; render any of them with
`npx remotion render src/index.ts <CompositionId> out/<file>` (or the
matching `npm run` script) from inside `promo/`.

## Compositions, oldest to newest

- **`GridManagerPromo`** (~21s) - overview: title, a mock dialog typing
  X/Y coordinates and labels and clicking Apply, a 2D elevation reveal of the
  resulting grid+level mesh, end card.
- **`GridManagerLiveDemo`** (~22s) - a mock dialog editing X, Z, and line
  extension, with a 2D elevation panel and a pseudo-3D panel (same data,
  drawn twice - flat, and with an isometric depth-outline box) updating
  together on each simulated Apply.
- **`GridManagerFull`** (~36s) - the two above merged into one piece (start
  / feature 1 / feature 2 / end) using `@remotion/transitions`
  (`TransitionSeries`, `fade()`/`slide()`) for real crossfades between
  scenes, instead of each clip's own independent fade-in/fade-out.
- **`GridManagerPortfolio`** (`src/portfolio/`, ~41s) - a copy of `Full` for
  portfolio use: the dialog slide also types Z coordinates/labels (and uses
  exactly 5 X labels / 5 Y labels), and the flat 2D grid reveal is replaced
  with `Grid3DScene` - a true isometric wireframe (every grid line at every
  level, full-height columns, labels on both the grids and the levels), not
  just a bounding-box outline.

## Conventions that must stay consistent across scenes

These are easy to break when adding or editing a scene, because nothing
enforces them at compile time - they're conventions tracked only by eye
(and were each the subject of a real bug caught by review):

- **X labels numeric, Y labels alphabetic** - same convention as the real
  add-in (see `references/coordinate-syntax.md`). `FrameGrid.tsx`'s grid
  columns are driven by a field literally labeled "X" in
  `SplitViewScene.tsx` - they must render numeric labels (`1, 2, 3...`), not
  alphabetic ones, even though "a sequence of circled labels" might
  instinctively suggest letters.
- **A scene that types a custom name must use that exact name downstream**,
  not a generic placeholder. `DialogMockScenePortfolio` types Z labels
  "Ground First Second"; `Grid3DScene`'s level labels must be exactly
  `["Ground", "First", "Second"]`, not `["Level 1", "Level 2", "Level 3"]` -
  the whole point of that slide sequence is showing the dialog's typed input
  become the model.
- **Counts must match across a dialog slide and the visualization that
  follows it** - if a dialog types 5 X values and 5 Y labels, the next
  scene's grid must have exactly 5 columns in each direction, not a
  different illustrative number.

When adding a new scene or editing an existing one, trace every typed
string/count forward to everywhere it's visually represented later in the
same composition, and check it still matches - don't assume consistency,
verify it (render stills at a few frames in each affected scene and look).

## Rendering gotchas already hit

- Remotion's own headless-Chrome auto-download doesn't complete in a
  sandboxed environment (`npx remotion still/render` fails with
  `TypeError: No browser found`) - `remotion.config.ts` points
  `Config.setBrowserExecutable(...)` at a locally-installed Chrome/Edge
  instead; update that path if the target machine's Chrome lives elsewhere.
- `FrameGrid.tsx`'s SVG canvas size/origin (`BASE_Y`, `LEVEL_SPACING`, `H`)
  must leave enough headroom for the **maximum** possible `extAbove` value
  the scene ever animates to - a canvas sized only for the *initial* state
  clips the topmost circles/labels once the line-extension value grows. If
  you add a new animated value that can grow a drawing's bounds, size the
  canvas for its max, not its starting value.
