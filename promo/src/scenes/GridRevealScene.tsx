import { useCurrentFrame, interpolate } from "remotion";
import { theme } from "../theme";

const COLS = ["A", "B", "C", "D", "E", "F"];
const ROWS = ["Level 3", "Level 2", "Level 1"];

const drawProgress = (frame: number, start: number, dur: number) =>
  interpolate(frame, [start, start + dur], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

export const GridRevealScene: React.FC = () => {
  const frame = useCurrentFrame();

  const W = 800;
  const H = 420;
  const marginX = 90;
  const marginTop = 60;
  const marginBottom = 70;
  const colGap = (W - marginX * 2) / (COLS.length - 1);
  const rowGap = (H - marginTop - marginBottom) / (ROWS.length - 1);

  const headline = interpolate(frame, [0, 16], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

  return (
    <div
      style={{
        flex: 1,
        background: theme.windowBg,
        display: "flex",
        flexDirection: "column",
        alignItems: "center",
        justifyContent: "center",
      }}
    >
      <div
        style={{
          opacity: headline,
          color: theme.textPrimary,
          fontSize: 26,
          fontWeight: 600,
          fontFamily: "Segoe UI, Arial",
          marginBottom: 6,
        }}
      >
        One Apply click sets out the whole structure
      </div>

      <svg width={W} height={H} viewBox={`0 0 ${W} ${H}`}>
        {COLS.map((label, i) => {
          const x = marginX + i * colGap;
          const p = drawProgress(frame, 10 + i * 6, 26);
          const labelP = drawProgress(frame, 10 + i * 6, 10);
          return (
            <g key={label}>
              <line
                x1={x}
                y1={marginTop}
                x2={x}
                y2={H - marginBottom}
                stroke={theme.gridLine}
                strokeWidth={2}
                strokeDasharray="8 6"
                pathLength={1}
                strokeDashoffset={1 - p}
                style={{ strokeDasharray: `${p} 1` as unknown as string }}
              />
              <circle cx={x} cy={marginTop - 22} r={14} fill="none" stroke={theme.accent} strokeWidth={2} opacity={labelP} />
              <text x={x} y={marginTop - 17} fill={theme.textPrimary} fontSize={13} textAnchor="middle" opacity={labelP} fontFamily="Segoe UI, Arial">
                {label}
              </text>
            </g>
          );
        })}

        {ROWS.map((label, i) => {
          const y = marginTop + i * rowGap;
          const start = 10 + COLS.length * 6 + i * 10;
          const p = drawProgress(frame, start, 26);
          const labelP = drawProgress(frame, start, 10);
          return (
            <g key={label}>
              <line
                x1={marginX}
                y1={y}
                x2={W - marginX}
                y2={y}
                stroke={theme.accent}
                strokeWidth={2}
                style={{ strokeDasharray: `${p} 1` as unknown as string }}
                pathLength={1}
              />
              <text
                x={W - marginX + 14}
                y={y + 4}
                fill={theme.textSecondary}
                fontSize={14}
                opacity={labelP}
                fontFamily="Segoe UI, Arial"
              >
                {label}
              </text>
            </g>
          );
        })}
      </svg>
    </div>
  );
};
