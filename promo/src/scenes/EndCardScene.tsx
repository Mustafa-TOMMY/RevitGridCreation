import { useCurrentFrame, interpolate, spring, useVideoConfig } from "remotion";
import { theme } from "../theme";

export const EndCardScene: React.FC = () => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();

  const scale = spring({ frame, fps, config: { damping: 15 } });
  const tagOpacity = interpolate(frame, [14, 28], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });
  const linkOpacity = interpolate(frame, [26, 40], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

  return (
    <div
      style={{
        flex: 1,
        display: "flex",
        flexDirection: "column",
        alignItems: "center",
        justifyContent: "center",
        background: theme.windowBg,
      }}
    >
      <div
        style={{
          transform: `scale(${scale})`,
          color: theme.textPrimary,
          fontSize: 48,
          fontWeight: 700,
          fontFamily: "Segoe UI, Arial",
        }}
      >
        Grid Manager
      </div>
      <div
        style={{
          opacity: tagOpacity,
          marginTop: 12,
          color: theme.textSecondary,
          fontSize: 20,
          fontFamily: "Segoe UI, Arial",
        }}
      >
        Faster, easier grid &amp; level edits - one window.
      </div>
      <div
        style={{
          opacity: linkOpacity,
          marginTop: 28,
          color: theme.accent,
          fontSize: 17,
          fontFamily: "Consolas, monospace",
        }}
      >
        github.com/Mustafa-TOMMY/RevitGridCreation
      </div>
    </div>
  );
};
