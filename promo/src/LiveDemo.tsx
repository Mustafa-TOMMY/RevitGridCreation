import { AbsoluteFill, Sequence, useCurrentFrame, interpolate, spring, useVideoConfig } from "remotion";
import { theme } from "./theme";
import { SplitViewScene } from "./scenes/SplitViewScene";
import { EndCardScene } from "./scenes/EndCardScene";

export const LIVE_FPS = 30;

const TEASER_LEN = 70;
const SPLIT_LEN = 520;
const END_LEN = 70;

export const LIVE_DURATION_IN_FRAMES = TEASER_LEN + SPLIT_LEN + END_LEN; // 660 frames, 22s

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

const TeaserScene: React.FC = () => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  const scale = spring({ frame, fps, config: { damping: 15 } });
  const subOpacity = interpolate(frame, [16, 32], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

  return (
    <AbsoluteFill style={{ background: theme.windowBg, alignItems: "center", justifyContent: "center" }}>
      <div style={{ transform: `scale(${scale})`, color: theme.textPrimary, fontSize: 44, fontWeight: 700, fontFamily: "Segoe UI, Arial" }}>
        One click. Every view updates.
      </div>
      <div style={{ opacity: subOpacity, marginTop: 14, color: theme.textSecondary, fontSize: 20, fontFamily: "Segoe UI, Arial" }}>
        Change X, Z, or the line extension - Apply updates the 2D and 3D views together
      </div>
    </AbsoluteFill>
  );
};

export const LiveDemo: React.FC = () => {
  return (
    <AbsoluteFill style={{ background: theme.windowBg }}>
      <Sequence from={0} durationInFrames={TEASER_LEN}>
        <Fade durationInFrames={TEASER_LEN}>
          <TeaserScene />
        </Fade>
      </Sequence>

      <Sequence from={TEASER_LEN} durationInFrames={SPLIT_LEN}>
        <Fade durationInFrames={SPLIT_LEN}>
          <SplitViewScene />
        </Fade>
      </Sequence>

      <Sequence from={TEASER_LEN + SPLIT_LEN} durationInFrames={END_LEN}>
        <Fade durationInFrames={END_LEN}>
          <EndCardScene />
        </Fade>
      </Sequence>
    </AbsoluteFill>
  );
};
