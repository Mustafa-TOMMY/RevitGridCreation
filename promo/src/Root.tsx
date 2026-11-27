import { Composition } from "remotion";
import { GridManagerPromo, DURATION_IN_FRAMES, FPS } from "./GridManagerPromo";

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
    </>
  );
};
