import { AbsoluteFill, Sequence, useCurrentFrame, interpolate } from "remotion";
import { TitleScene } from "./scenes/TitleScene";
import { DialogMockScene } from "./scenes/DialogMockScene";
import { GridRevealScene } from "./scenes/GridRevealScene";
import { EndCardScene } from "./scenes/EndCardScene";

export const FPS = 30;
export const DURATION_IN_FRAMES = 640; // ~21s @ 30fps

const TITLE_LEN = 100;
const DIALOG_LEN = 260;
const GRID_LEN = 210;
const END_LEN = 70;

const FADE = 12;

const Fade: React.FC<{ durationInFrames: number; children: React.ReactNode }> = ({ durationInFrames, children }) => {
  const frame = useCurrentFrame();
  const opacity = interpolate(
    frame,
    [0, FADE, durationInFrames - FADE, durationInFrames],
    [0, 1, 1, 0],
    { extrapolateLeft: "clamp", extrapolateRight: "clamp" },
  );
  return <AbsoluteFill style={{ opacity }}>{children}</AbsoluteFill>;
};

export const GridManagerPromo: React.FC = () => {
  return (
    <AbsoluteFill style={{ background: "#1A1F26" }}>
      <Sequence from={0} durationInFrames={TITLE_LEN}>
        <Fade durationInFrames={TITLE_LEN}>
          <TitleScene />
        </Fade>
      </Sequence>

      <Sequence from={TITLE_LEN} durationInFrames={DIALOG_LEN}>
        <Fade durationInFrames={DIALOG_LEN}>
          <DialogMockScene />
        </Fade>
      </Sequence>

      <Sequence from={TITLE_LEN + DIALOG_LEN} durationInFrames={GRID_LEN}>
        <Fade durationInFrames={GRID_LEN}>
          <GridRevealScene />
        </Fade>
      </Sequence>

      <Sequence from={TITLE_LEN + DIALOG_LEN + GRID_LEN} durationInFrames={END_LEN}>
        <Fade durationInFrames={END_LEN}>
          <EndCardScene />
        </Fade>
      </Sequence>
    </AbsoluteFill>
  );
};
