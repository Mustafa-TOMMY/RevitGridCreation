import { useCurrentFrame, interpolate, AbsoluteFill } from "remotion";
import { theme } from "../theme";
import { FrameGrid } from "./FrameGrid";

// Phase timing (local frames within this scene).
const X_TYPE = [60, 110] as const;
const X_APPLY = 115;
const X_ANIM = [115, 145] as const;

const Z_TYPE = [180, 230] as const;
const Z_APPLY = 235;
const Z_ANIM = [235, 265] as const;

const EXT_ERASE = [300, 315] as const;
const EXT_TYPE = [318, 346] as const;
const EXT_APPLY = 350;
const EXT_ANIM = [350, 380] as const;

const clampInterp = (frame: number, range: readonly [number, number], out: readonly [number, number]) =>
  interpolate(frame, range as unknown as number[], out as unknown as number[], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  });

const typedSuffix = (suffix: string, frame: number, start: number, end: number) => {
  const n = Math.max(0, Math.floor(clampInterp(frame, [start, end], [0, suffix.length])));
  return suffix.slice(0, n);
};

const erasedThenTyped = (
  oldText: string,
  newText: string,
  frame: number,
  eraseStart: number,
  eraseEnd: number,
  typeStart: number,
  typeEnd: number,
) => {
  if (frame < eraseStart) return oldText;
  if (frame <= eraseEnd) {
    const remaining = oldText.length - Math.floor(clampInterp(frame, [eraseStart, eraseEnd], [0, oldText.length]));
    return oldText.slice(0, Math.max(0, remaining));
  }
  if (frame < typeStart) return "";
  if (frame <= typeEnd) {
    const n = Math.floor(clampInterp(frame, [typeStart, typeEnd], [0, newText.length]));
    return newText.slice(0, n);
  }
  return newText;
};

const pulse = (frame: number, pressFrame: number) =>
  interpolate(frame, [pressFrame, pressFrame + 6, pressFrame + 14], [1, 0.9, 1], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  });

const glow = (frame: number, pressFrame: number) =>
  interpolate(frame, [pressFrame, pressFrame + 6, pressFrame + 30], [0, 1, 0], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  });

const Row: React.FC<{ label: string; value: string; active: boolean }> = ({ label, value, active }) => (
  <div style={{ display: "flex", alignItems: "center", marginBottom: 7 }}>
    <div style={{ width: 54, color: theme.textSecondary, fontSize: 13, fontFamily: "Segoe UI, Arial" }}>{label}</div>
    <div
      style={{
        flex: 1,
        height: 26,
        borderRadius: 5,
        background: theme.windowBg,
        border: `1px solid ${active ? theme.accent : "rgba(188,211,238,0.35)"}`,
        display: "flex",
        alignItems: "center",
        padding: "0 8px",
        color: theme.textPrimary,
        fontSize: 13,
        fontFamily: "Consolas, monospace",
        boxShadow: active ? `0 0 10px rgba(6,150,215,0.35)` : "none",
      }}
    >
      {value}
      <span style={{ opacity: 0.6 }}>|</span>
    </div>
  </div>
);

export const SplitViewScene: React.FC = () => {
  const frame = useCurrentFrame();

  const colCount = clampInterp(frame, [0, X_ANIM[0]], [4, 4]) + clampInterp(frame, X_ANIM, [0, 1]);
  const levelCount = clampInterp(frame, [0, Z_ANIM[0]], [3, 3]) + clampInterp(frame, Z_ANIM, [0, 1]);
  const ext = 20 + 50 * clampInterp(frame, EXT_ANIM, [0, 1]);

  const establishOpacity = clampInterp(frame, [0, 40], [0, 1]);

  const xField = "0 6000 6000 6000" + typedSuffix(" 6000", frame, X_TYPE[0], X_TYPE[1]);
  const zField = "0 3000 6000" + typedSuffix(" 9000", frame, Z_TYPE[0], Z_TYPE[1]);
  const extField = erasedThenTyped("600", "1800", frame, EXT_ERASE[0], EXT_ERASE[1], EXT_TYPE[0], EXT_TYPE[1]);

  const applyScale = Math.min(pulse(frame, X_APPLY), pulse(frame, Z_APPLY), pulse(frame, EXT_APPLY));
  const applyGlow = Math.max(glow(frame, X_APPLY), glow(frame, Z_APPLY), glow(frame, EXT_APPLY));

  const activeX = frame >= 45 && frame < 150;
  const activeZ = frame >= 170 && frame < 270;
  const activeExt = frame >= 290 && frame < 385;

  let caption = "";
  if (frame >= 40 && frame < 150) caption = "Change X coordinates...";
  else if (frame >= 150 && frame < 270) caption = "Change Z (levels)...";
  else if (frame >= 270 && frame < 390) caption = "Change line extension...";
  else if (frame >= 420) caption = "Every change applies to both views instantly";
  const captionOpacity = clampInterp(frame, [frame >= 420 ? 420 : 0, (frame >= 420 ? 420 : 0) + 14], [0, 1]);

  const zoom = 1 + 0.05 * clampInterp(frame, [420, 480], [0, 1]);

  return (
    <AbsoluteFill style={{ background: theme.windowBg, opacity: establishOpacity }}>
      <div style={{ textAlign: "center", marginTop: 26, height: 26 }}>
        <div style={{ color: theme.textPrimary, fontSize: 18, fontWeight: 600, fontFamily: "Segoe UI, Arial", opacity: captionOpacity }}>
          {caption}
        </div>
      </div>

      <div
        style={{
          display: "flex",
          justifyContent: "center",
          gap: 60,
          marginTop: 10,
          transform: `scale(${zoom})`,
        }}
      >
        <FrameGrid colCount={colCount} levelCount={levelCount} extAbove={ext} extBelow={ext} label="2D Elevation" />
        <FrameGrid colCount={colCount} levelCount={levelCount} extAbove={ext} extBelow={ext} depth3D label="3D View" />
      </div>

      <div
        style={{
          position: "absolute",
          left: 40,
          bottom: 36,
          width: 280,
          background: "#242A33",
          borderRadius: 10,
          boxShadow: "0 18px 40px rgba(0,0,0,0.45)",
          overflow: "hidden",
        }}
      >
        <div style={{ height: 26, background: "#1E242C", display: "flex", alignItems: "center", padding: "0 10px", gap: 6 }}>
          <div style={{ width: 8, height: 8, borderRadius: 4, background: "#E0574C" }} />
          <div style={{ width: 8, height: 8, borderRadius: 4, background: "#E0B93F" }} />
          <div style={{ width: 8, height: 8, borderRadius: 4, background: "#49B36B" }} />
          <div style={{ marginLeft: 6, color: theme.textSecondary, fontSize: 11, fontFamily: "Segoe UI, Arial" }}>Grid Manager</div>
        </div>
        <div style={{ padding: 12 }}>
          <Row label="X" value={xField} active={activeX} />
          <Row label="Z" value={zField} active={activeZ} />
          <Row label="Extend" value={extField} active={activeExt} />
          <div style={{ display: "flex", justifyContent: "flex-end", marginTop: 6 }}>
            <div
              style={{
                transform: `scale(${applyScale})`,
                background: theme.accent,
                boxShadow: `0 0 ${16 * applyGlow}px ${5 * applyGlow}px rgba(6,150,215,${0.6 * applyGlow})`,
                color: "#fff",
                fontWeight: 600,
                fontFamily: "Segoe UI, Arial",
                fontSize: 12,
                borderRadius: 5,
                padding: "6px 16px",
              }}
            >
              Apply
            </div>
          </div>
        </div>
      </div>
    </AbsoluteFill>
  );
};
