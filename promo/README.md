# Promo videos

Animated clips for the add-in, built with [Remotion](https://www.remotion.dev) (React). The UI shown is a stylized mock, not a screen capture, so it reads clearly at GIF/social resolutions.

- **Overview** (~21s) - what the add-in is and does.
- **Live demo** (~22s) - editing X, Z, and the line extension in the dialog and clicking Apply, with a mock 2D elevation and 3D view updating together in real time.
- **Full** (~36s) - the two above merged into one piece (start / feature 1 / feature 2 / end) with real crossfade/slide transitions between every section, via `@remotion/transitions`.
- **Portfolio** (~41s, `src/portfolio/`) - a copy of Full where the dialog slide also types the Z (level) coordinates/labels (5 X labels, 5 Y labels, to match), and the flat 2D grid reveal is replaced with `Grid3DScene`: a true isometric wireframe of every grid line at every level plus full-height columns, labeled on both the grids and the levels - not just a bounding-box outline.

```
npm install
npm run render            # out/grid-manager-promo.mp4       (1280x720)
npm run gif               # out/grid-manager-promo.gif       (800x450)
npm run render:live       # out/grid-manager-live-demo.mp4   (1280x720)
npm run gif:live          # out/grid-manager-live-demo.gif   (800x450)
npm run render:full       # out/grid-manager-full.mp4        (1280x720)
npm run gif:full          # out/grid-manager-full.gif        (800x450)
npm run render:portfolio  # out/grid-manager-portfolio.mp4   (1280x720)
npm run gif:portfolio     # out/grid-manager-portfolio.gif   (800x450)
```

If Remotion's own headless Chrome download doesn't complete in your environment, point `Config.setBrowserExecutable(...)` in `remotion.config.ts` at a local Chrome/Edge install instead.

Rendered output (`out/`) and `node_modules/` are gitignored - only the source is tracked.
