import { useCurrentFrame, interpolate } from "remotion";
import { theme } from "../theme";

// A true isometric 3D wireframe of the grid + level lattice the dialog just
// described - every grid line at every level, plus the full-height columns
// at each intersection - not just a bounding-box outline like the 2D/3D
// split view uses. Deliberately a plain wireframe (no hidden-line removal)
// to match the rest of the project's sketch aesthetic.

const LETTERS = ["A", "B", "C", "D", "E"];
const NUMBERS = ["1", "2", "3", "4", "5"];
// Matches the Z labels typed in DialogMockScenePortfolio ("Ground First
// Second") - these must stay in sync since the whole point of this slide
// is showing the dialog's input become the 3D model.
const LEVELS = ["Ground", "First", "Second"];

const U = 44; // px per bay, in plan
const LEVEL_PX = 62; // px per level, vertical
const COS30 = Math.cos(Math.PI / 6);
const SIN30 = Math.sin(Math.PI / 6);

const CX = 350;
const CY = 300;

const project = (a: number, b: number, z: number): [number, number] => {
  const isoX = (a - b) * U * COS30;
  const isoY = (a + b) * U * SIN30 - z * LEVEL_PX;
  return [CX + isoX, CY + isoY];
};

const drawP = (frame: number, start: number, dur: number) =>
  interpolate(frame, [start, start + dur], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

export const GRID3D_LEN = 260;

export const Grid3DScene: React.FC = () => {
  const frame = useCurrentFrame();
  const nA = LETTERS.length - 1;
  const nB = NUMBERS.length - 1;
  const topZ = LEVELS.length - 1;

  const headline = interpolate(frame, [0, 16], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });

  // Plates draw bottom level first, rising; verticals draw last, connecting them.
  const plateStart = (z: number) => 14 + z * 26;
  const plateDur = 30;
  const verticalsStart = 14 + LEVELS.length * 26 + 10;
  const verticalsDur = 34;
  const labelsStart = verticalsStart + verticalsDur + 6;
  const labelsP = drawP(frame, labelsStart, 18);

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
          fontSize: 24,
          fontWeight: 600,
          fontFamily: "Segoe UI, Arial",
          marginBottom: 2,
        }}
      >
        The full grid &amp; level lattice, in 3D
      </div>

      <svg width={700} height={460} viewBox="0 0 700 460">
        {/* grid plates, one per level */}
        {LEVELS.map((_, z) => {
          const p = drawP(frame, plateStart(z), plateDur);
          if (p <= 0) return null;
          return (
            <g key={z} opacity={p}>
              {LETTERS.map((_, a) => {
                const [x1, y1] = project(a, 0, z);
                const [x2, y2] = project(a, nB, z);
                return (
                  <line key={`a${a}`} x1={x1} y1={y1} x2={x2} y2={y2} stroke={theme.gridLine} strokeWidth={1.4} opacity={0.8} />
                );
              })}
              {NUMBERS.map((_, b) => {
                const [x1, y1] = project(0, b, z);
                const [x2, y2] = project(nA, b, z);
                return (
                  <line key={`b${b}`} x1={x1} y1={y1} x2={x2} y2={y2} stroke={theme.accent} strokeWidth={1.4} opacity={0.55} />
                );
              })}
            </g>
          );
        })}

        {/* columns connecting every intersection through all levels */}
        {(() => {
          const p = drawP(frame, verticalsStart, verticalsDur);
          if (p <= 0) return null;
          const lines: React.ReactNode[] = [];
          for (let a = 0; a <= nA; a++) {
            for (let b = 0; b <= nB; b++) {
              const [x1, y1] = project(a, b, 0);
              const [x2, y2] = project(a, b, topZ);
              lines.push(
                <line key={`c${a}-${b}`} x1={x1} y1={y1} x2={x2} y2={y2} stroke={theme.gridLine} strokeWidth={1} opacity={0.4} />,
              );
            }
          }
          return <g opacity={p}>{lines}</g>;
        })()}

        {/* letter labels (A-E), along the front edge at the top level */}
        {LETTERS.map((label, a) => {
          const [x, y] = project(a, -0.55, topZ);
          return (
            <g key={label} opacity={labelsP}>
              <circle cx={x} cy={y} r={11} fill={theme.windowBg} stroke={theme.accent} strokeWidth={1.6} />
              <text x={x} y={y + 4} fill={theme.textPrimary} fontSize={11} textAnchor="middle" fontFamily="Segoe UI, Arial">
                {label}
              </text>
            </g>
          );
        })}

        {/* number labels (1-5), along the other front edge at the top level */}
        {NUMBERS.map((label, b) => {
          const [x, y] = project(-0.55, b, topZ);
          return (
            <g key={label} opacity={labelsP}>
              <circle cx={x} cy={y} r={11} fill={theme.windowBg} stroke={theme.accent} strokeWidth={1.6} />
              <text x={x} y={y + 4} fill={theme.textPrimary} fontSize={11} textAnchor="middle" fontFamily="Segoe UI, Arial">
                {label}
              </text>
            </g>
          );
        })}

        {/* level labels, up the side corner */}
        {LEVELS.map((label, z) => {
          const [x, y] = project(nA, 0, z);
          return (
            <g key={label} opacity={labelsP}>
              <line x1={x} y1={y} x2={x + 16} y2={y} stroke={theme.textSecondary} strokeWidth={1} />
              <text x={x + 22} y={y + 4} fill={theme.textSecondary} fontSize={12} fontFamily="Segoe UI, Arial">
                {label}
              </text>
            </g>
          );
        })}
      </svg>
    </div>
  );
};
