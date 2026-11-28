import { AbsoluteFill } from "remotion";
import { TransitionSeries, linearTiming } from "@remotion/transitions";
import { fade } from "@remotion/transitions/fade";
import { slide } from "@remotion/transitions/slide";
import { TitleScene } from "../scenes/TitleScene";
import { SplitViewScene } from "../scenes/SplitViewScene";
import { EndCardScene } from "../scenes/EndCardScene";
import { DialogMockScenePortfolio, DIALOG_PORTFOLIO_LEN } from "./DialogMockScenePortfolio";
import { Grid3DScene, GRID3D_LEN } from "./Grid3DScene";

export const PORTFOLIO_FPS = 30;

// start
const TITLE_LEN = 100;
// feature1 - X/Y/Z coordinates+labels typed into the dialog, then the full
// 3D grid+level lattice it produces
const DIALOG_LEN = DIALOG_PORTFOLIO_LEN;
const GRID3D_LEN_ = GRID3D_LEN;
// feature2 - editing X/Z/line-extension live, 2D + 3D together
const SPLIT_LEN = 520;
// end
const END_LEN = 70;

const FADE_LEN = 20;
const SLIDE_LEN = 25;

export const PORTFOLIO_DURATION_IN_FRAMES =
  TITLE_LEN + DIALOG_LEN + GRID3D_LEN_ + SPLIT_LEN + END_LEN - FADE_LEN * 3 - SLIDE_LEN;

/**
 * Portfolio cut of GridManagerFull: the dialog slide also types the Z
 * (level) coordinates/labels and uses exactly 5 X/5 Y labels, and the plain
 * 2D grid reveal is replaced with a true isometric 3D grid+level lattice
 * (every grid line at every level, full-height columns, labels on both the
 * grids and the levels) instead of a bounding-box outline.
 */
export const GridManagerPortfolio: React.FC = () => {
  return (
    <AbsoluteFill style={{ backgroundColor: "#1A1F26" }}>
      <TransitionSeries>
        <TransitionSeries.Sequence durationInFrames={TITLE_LEN}>
          <TitleScene />
        </TransitionSeries.Sequence>

        <TransitionSeries.Transition presentation={fade()} timing={linearTiming({ durationInFrames: FADE_LEN })} />

        <TransitionSeries.Sequence durationInFrames={DIALOG_LEN}>
          <DialogMockScenePortfolio />
        </TransitionSeries.Sequence>

        <TransitionSeries.Transition presentation={fade()} timing={linearTiming({ durationInFrames: FADE_LEN })} />

        <TransitionSeries.Sequence durationInFrames={GRID3D_LEN_}>
          <Grid3DScene />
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
