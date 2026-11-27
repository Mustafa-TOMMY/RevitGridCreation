import { useCurrentFrame, interpolate, spring, useVideoConfig } from "remotion";
import { theme } from "../theme";

export const TitleScene: React.FC = () => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();

  const logoScale = spring({ frame, fps, config: { damping: 14, mass: 0.6 } });
  const subOpacity = interpolate(frame, [18, 35], [0, 1], { extrapolateRight: "clamp", extrapolateLeft: "clamp" });
  const subY = interpolate(frame, [18, 35], [12, 0], { extrapolateRight: "clamp", extrapolateLeft: "clamp" });

  // Four tiny axis dots orbiting the title, hinting at grid intersections
  // without showing the real UI.
  const dotSpin = interpolate(frame, [0, 90], [0, 50]);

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
          position: "relative",
          transform: `scale(${logoScale})`,
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
        }}
      >
        <svg width={120} height={120} style={{ position: "absolute", left: -150 }}>
          <g transform={`rotate(${dotSpin} 60 60)`}>
            {[0, 90, 180, 270].map((a) => (
              <circle
                key={a}
                cx={60 + 42 * Math.cos((a * Math.PI) / 180)}
                cy={60 + 42 * Math.sin((a * Math.PI) / 180)}
                r={5}
                fill={theme.accent}
              />
            ))}
            <line x1={18} y1={60} x2={102} y2={60} stroke={theme.cardBorder} strokeWidth={2} />
            <line x1={60} y1={18} x2={60} y2={102} stroke={theme.cardBorder} strokeWidth={2} />
          </g>
        </svg>

        <div
          style={{
            fontSize: 64,
            fontWeight: 700,
            color: theme.textPrimary,
            fontFamily: "Segoe UI, Arial, sans-serif",
            letterSpacing: 1,
          }}
        >
          Grid Manager
        </div>
      </div>

      <div
        style={{
          marginTop: 18,
          opacity: subOpacity,
          transform: `translateY(${subY}px)`,
          fontSize: 24,
          color: theme.textSecondary,
          fontFamily: "Segoe UI, Arial, sans-serif",
        }}
      >
        Tekla-style grids &amp; levels, built for Autodesk Revit
      </div>
    </div>
  );
};
