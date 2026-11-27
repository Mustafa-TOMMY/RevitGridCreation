# Promo videos

Two animated clips for the add-in, built with [Remotion](https://www.remotion.dev) (React). The UI shown is a stylized mock, not a screen capture, so it reads clearly at GIF/social resolutions.

- **Overview** (~21s) - what the add-in is and does.
- **Live demo** (~22s) - editing X, Z, and the line extension in the dialog and clicking Apply, with a mock 2D elevation and 3D view updating together in real time.

```
npm install
npm run render        # out/grid-manager-promo.mp4       (1280x720)
npm run gif           # out/grid-manager-promo.gif       (800x450)
npm run render:live   # out/grid-manager-live-demo.mp4   (1280x720)
npm run gif:live      # out/grid-manager-live-demo.gif   (800x450)
```

If Remotion's own headless Chrome download doesn't complete in your environment, point `Config.setBrowserExecutable(...)` in `remotion.config.ts` at a local Chrome/Edge install instead.
