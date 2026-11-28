import { Composition } from "remotion";
import { GridManagerPromo, DURATION_IN_FRAMES, FPS } from "./GridManagerPromo";
import { LiveDemo, LIVE_DURATION_IN_FRAMES, LIVE_FPS } from "./LiveDemo";
import { GridManagerFull, FULL_DURATION_IN_FRAMES, FULL_FPS } from "./GridManagerFull";

export const Root: React.FC = () => {
  return (
    <>
      <Composition
        id="GridManagerPromo"
        component={GridManagerPromo}
        durationInFrames={DURATION_IN_FRAMES}
        fps={FPS}
        width={1280}
        height={720}
      />
      <Composition
        id="GridManagerPromoGif"
        component={GridManagerPromo}
        durationInFrames={DURATION_IN_FRAMES}
        fps={FPS}
        width={800}
        height={450}
      />

      <Composition
        id="GridManagerLiveDemo"
        component={LiveDemo}
        durationInFrames={LIVE_DURATION_IN_FRAMES}
        fps={LIVE_FPS}
        width={1280}
        height={720}
      />
      <Composition
        id="GridManagerLiveDemoGif"
        component={LiveDemo}
        durationInFrames={LIVE_DURATION_IN_FRAMES}
        fps={LIVE_FPS}
        width={800}
        height={450}
      />

      <Composition
        id="GridManagerFull"
        component={GridManagerFull}
        durationInFrames={FULL_DURATION_IN_FRAMES}
        fps={FULL_FPS}
        width={1280}
        height={720}
      />
      <Composition
        id="GridManagerFullGif"
        component={GridManagerFull}
        durationInFrames={FULL_DURATION_IN_FRAMES}
        fps={FULL_FPS}
        width={800}
        height={450}
      />
    </>
  );
};
