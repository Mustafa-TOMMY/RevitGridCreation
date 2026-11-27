import { theme } from "../theme";

export const MAX_COLS = 5;
export const MAX_LEVELS = 4;

const COL_SPACING = 64;
const LEVEL_SPACING = 50;
const BASE_X = 50;
const BASE_Y = 270; // y of level 0 (bottom-most level)

const colX = (i: number) => BASE_X + i * COL_SPACING;
const levelY = (i: number) => BASE_Y - i * LEVEL_SPACING;

const indexToAlpha = (i: number) => String.fromCharCode(65 + i);

const reveal = (count: number, i: number) => Math.max(0, Math.min(1, count - i));

export interface FrameGridProps {
  colCount: number; // can be fractional while animating in a new column
  levelCount: number; // can be fractional while animating in a new level
  extAbove: number; // px, how far grid lines protrude above the top level
  extBelow: number; // px, how far grid lines protrude below the bottom level
  depth3D?: boolean;
  label: string;
}

export const FrameGrid: React.FC<FrameGridProps> = ({ colCount, levelCount, extAbove, extBelow, depth3D, label }) => {
  const topLevelY = BASE_Y - (levelCount - 1) * LEVEL_SPACING;
  const topEdgeY = topLevelY - extAbove;
  const bottomEdgeY = BASE_Y + extBelow;
  const rightmostX = colX(colCount - 1);
  const leftmostX = colX(0);

  const W = 460;
  const H = 400;
  const labelRowY = topEdgeY - 16;

  const DX = 56;
  const DY = -34;

  return (
    <div style={{ display: "flex", flexDirection: "column", alignItems: "center" }}>
      <div
        style={{
          color: theme.textSecondary,
          fontSize: 15,
          fontFamily: "Segoe UI, Arial",
          marginBottom: 4,
          letterSpacing: 0.5,
        }}
      >
        {label}
      </div>
      <svg width={W} height={H} viewBox={`0 0 ${W} ${H}`}>
        {depth3D &&
          (() => {
            const corners: [number, number][] = [
              [leftmostX, topEdgeY],
              [rightmostX, topEdgeY],
              [rightmostX, bottomEdgeY],
              [leftmostX, bottomEdgeY],
            ];
            const back = corners.map(([x, y]) => [x + DX, y + DY] as [number, number]);
            const path = (pts: [number, number][]) =>
              pts.map((p, i) => `${i === 0 ? "M" : "L"}${p[0]},${p[1]}`).join(" ") + " Z";
            return (
              <g opacity={0.55}>
                <path d={path(back)} fill="none" stroke={theme.cardBorder} strokeWidth={1.5} />
                {corners.map(([x, y], i) => (
                  <line key={i} x1={x} y1={y} x2={back[i][0]} y2={back[i][1]} stroke={theme.cardBorder} strokeWidth={1.5} strokeDasharray="4 4" />
                ))}
              </g>
            );
          })()}

        {Array.from({ length: MAX_COLS }).map((_, i) => {
          const op = reveal(colCount, i);
          if (op <= 0) return null;
          const x = colX(i);
          return (
            <g key={i} opacity={op}>
              <line x1={x} y1={topEdgeY} x2={x} y2={bottomEdgeY} stroke={theme.gridLine} strokeWidth={2} />
              <circle cx={x} cy={labelRowY} r={12} fill={theme.windowBg} stroke={theme.accent} strokeWidth={2} />
              <text x={x} y={labelRowY + 4} fill={theme.textPrimary} fontSize={12} textAnchor="middle" fontFamily="Segoe UI, Arial">
                {indexToAlpha(i)}
              </text>
            </g>
          );
        })}

        {Array.from({ length: MAX_LEVELS }).map((_, i) => {
          const op = reveal(levelCount, i);
          if (op <= 0) return null;
          const y = levelY(i);
          return (
            <g key={i} opacity={op}>
              <line x1={leftmostX} y1={y} x2={rightmostX} y2={y} stroke={theme.accent} strokeWidth={2} />
              <text x={rightmostX + 10} y={y + 4} fill={theme.textSecondary} fontSize={12} fontFamily="Segoe UI, Arial">
                Level {i + 1}
              </text>
            </g>
          );
        })}
      </svg>
    </div>
  );
};
