# Promo video

A 20s animated promo for the add-in, built with [Remotion](https://www.remotion.dev) (React). The UI shown is a stylized mock, not a screen capture, so it reads clearly at GIF/social resolutions.

```
npm install
npm run render   # out/grid-manager-promo.mp4  (1280x720)
npm run gif      # out/grid-manager-promo.gif  (800x450)
```

If Remotion's own headless Chrome download doesn't complete in your environment, point `Config.setBrowserExecutable(...)` in `remotion.config.ts` at a local Chrome/Edge install instead.
