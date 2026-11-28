import { useCurrentFrame, interpolate, spring, useVideoConfig } from "remotion";
import { theme } from "../theme";

// Portfolio variant of DialogMockScene: also shows the Z (level) coordinates
// and labels being typed, and uses exactly 5 X labels / 5 Y labels so they
// match the 5x5 grid in Grid3DScene that follows.

const typed = (text: string, frame: number, start: number, end: number) => {
  const n = Math.max(0, Math.floor(interpolate(frame, [start, end], [0, text.length], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  })));
  return text.slice(0, n);
};

const Field: React.FC<{ label: string; value: string }> = ({ label, value }) => (
  <div style={{ display: "flex", alignItems: "center", marginBottom: 9 }}>
    <div style={{ width: 22, color: theme.textSecondary, fontSize: 14, fontFamily: "Segoe UI, Arial" }}>{label}</div>
    <div
      style={{
        flex: 1,
        height: 28,
        borderRadius: 5,
        background: theme.windowBg,
        border: `1px solid ${theme.cardBorder}`,
        display: "flex",
        alignItems: "center",
        padding: "0 10px",
        color: theme.textPrimary,
        fontSize: 14,
        fontFamily: "Consolas, monospace",
        whiteSpace: "nowrap",
        overflow: "hidden",
      }}
    >
      {value}
      <span style={{ opacity: 0.6 }}>|</span>
    </div>
  </div>
);

const Card: React.FC<{ title: string; delay: number; frame: number; children: React.ReactNode }> = ({
  title,
  delay,
  frame,
  children,
}) => {
  const p = interpolate(frame, [delay, delay + 14], [0, 1], { extrapolateLeft: "clamp", extrapolateRight: "clamp" });
  return (
    <div
      style={{
        opacity: p,
        transform: `translateY(${(1 - p) * 16}px)`,
        background: theme.cardBg,
        border: `1px solid ${theme.cardBorder}`,
        borderRadius: 8,
        padding: "11px 16px",
        marginBottom: 11,
      }}
    >
      <div style={{ color: theme.textPrimary, fontWeight: 600, fontSize: 15, marginBottom: 7, fontFamily: "Segoe UI, Arial" }}>
        {title}
      </div>
      {children}
    </div>
  );
};

export const DIALOG_PORTFOLIO_LEN = 360;

export const DialogMockScenePortfolio: React.FC = () => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();

  const enter = spring({ frame, fps, config: { damping: 16 } });

  const xText = typed("0 6000 1000 2*6000.00", frame, 20, 70);
  const yText = typed("0 4*6000.00", frame, 75, 105);
  const zText = typed("0 3000 6000", frame, 110, 145);

  const xLabelsText = typed("1 2 3 4 5", frame, 185, 210);
  const yLabelsText = typed("A B C D E", frame, 215, 238);
  const zLabelsText = typed("Ground First Second", frame, 243, 278);

  const applyFrame = 300;
  const applyPress = interpolate(frame, [applyFrame, applyFrame + 6, applyFrame + 14], [1, 0.92, 1], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  });
  const applyGlow = interpolate(frame, [applyFrame, applyFrame + 6, applyFrame + 30], [0, 1, 0], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  });

  return (
    <div
      style={{
        flex: 1,
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        background: theme.windowBg,
      }}
    >
      <div
        style={{
          width: 480,
          transform: `scale(${0.9 + enter * 0.1}) translateY(${(1 - enter) * 24}px)`,
          opacity: enter,
          background: "#242A33",
          borderRadius: 10,
          boxShadow: "0 24px 60px rgba(0,0,0,0.45)",
          overflow: "hidden",
        }}
      >
        <div
          style={{
            height: 34,
            background: "#1E242C",
            display: "flex",
            alignItems: "center",
            padding: "0 12px",
            gap: 7,
          }}
        >
          <div style={{ width: 10, height: 10, borderRadius: 5, background: "#E0574C" }} />
          <div style={{ width: 10, height: 10, borderRadius: 5, background: "#E0B93F" }} />
          <div style={{ width: 10, height: 10, borderRadius: 5, background: "#49B36B" }} />
          <div style={{ marginLeft: 10, color: theme.textSecondary, fontSize: 13, fontFamily: "Segoe UI, Arial" }}>
            Grid Manager
          </div>
        </div>

        <div style={{ padding: 16 }}>
          <Card title="Coordinates (mm)" delay={10} frame={frame}>
            <Field label="X" value={xText} />
            <Field label="Y" value={yText} />
            <Field label="Z" value={zText} />
          </Card>

          <Card title="Labels" delay={160} frame={frame}>
            <Field label="X" value={xLabelsText} />
            <Field label="Y" value={yLabelsText} />
            <Field label="Z" value={zLabelsText} />
          </Card>

          <div style={{ display: "flex", justifyContent: "flex-end", marginTop: 4 }}>
            <div
              style={{
                transform: `scale(${applyPress})`,
                background: theme.accent,
                boxShadow: `0 0 ${18 * applyGlow}px ${6 * applyGlow}px rgba(6,150,215,${0.6 * applyGlow})`,
                color: "#fff",
                fontWeight: 600,
                fontFamily: "Segoe UI, Arial",
                fontSize: 14,
                borderRadius: 6,
                padding: "8px 22px",
              }}
            >
              Apply
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
