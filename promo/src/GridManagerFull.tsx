import { AbsoluteFill } from "remotion";
import { TransitionSeries, linearTiming } from "@remotion/transitions";
import { fade } from "@remotion/transitions/fade";
import { slide } from "@remotion/transitions/slide";
import { TitleScene } from "./scenes/TitleScene";
import { DialogMockScene } from "./scenes/DialogMockScene";
import { GridRevealScene } from "./scenes/GridRevealScene";
import { SplitViewScene } from "./scenes/SplitViewScene";
import { EndCardScene } from "./scenes/EndCardScene";

export const FULL_FPS = 30;

// start
const TITLE_LEN = 100;
// feature1 - the Tekla-style dialog, then the grid/level mesh it produces
const DIALOG_LEN = 260;
const GRID_LEN = 210;
// feature2 - editing X/Z/line-extension live, 2D + 3D together
const SPLIT_LEN = 520;
// end
const END_LEN = 70;

const FADE_LEN = 20;
const SLIDE_LEN = 25;

export const FULL_DURATION_IN_FRAMES =
  TITLE_LEN + DIALOG_LEN + GRID_LEN + SPLIT_LEN + END_LEN - FADE_LEN * 3 - SLIDE_LEN;

/**
 * The two standalone promos (GridManagerPromo, GridManagerLiveDemo) merged
 * into one piece - start (title) -> feature 1 (the Tekla-style dialog and
 * the grid/level mesh it produces) -> feature 2 (editing X/Z/line-extension
 * live, 2D + 3D together) -> end. Each standalone clip's own intro/outro
 * fades are dropped here in favor of real TransitionSeries crossfades
 * between every scene, so cuts read as one continuous piece rather than
 * two clips stitched together.
 */
export const GridManagerFull: React.FC = () => {
  return (
    <AbsoluteFill style={{ backgroundColor: "#1A1F26" }}>
      <TransitionSeries>
        <TransitionSeries.Sequence durationInFrames={TITLE_LEN}>
          <TitleScene />
        </TransitionSeries.Sequence>

        <TransitionSeries.Transition presentation={fade()} timing={linearTiming({ durationInFrames: FADE_LEN })} />

        <TransitionSeries.Sequence durationInFrames={DIALOG_LEN}>
          <DialogMockScene />
        </TransitionSeries.Sequence>

        <TransitionSeries.Transition presentation={fade()} timing={linearTiming({ durationInFrames: FADE_LEN })} />

        <TransitionSeries.Sequence durationInFrames={GRID_LEN}>
          <GridRevealScene />
        </TransitionSeries.Sequence>

        <TransitionSeries.Transition
          presentation={slide({ direction: "from-right" })}
          timing={linearTiming({ durationInFrames: SLIDE_LEN })}
        />

        <TransitionSeries.Sequence durationInFrames={SPLIT_LEN}>
          <SplitViewScene />
        </TransitionSeries.Sequence>

        <TransitionSeries.Transition presentation={fade()} timing={linearTiming({ durationInFrames: FADE_LEN })} />

        <TransitionSeries.Sequence durationInFrames={END_LEN}>
          <EndCardScene />
        </TransitionSeries.Sequence>
      </TransitionSeries>
    </AbsoluteFill>
  );
};
