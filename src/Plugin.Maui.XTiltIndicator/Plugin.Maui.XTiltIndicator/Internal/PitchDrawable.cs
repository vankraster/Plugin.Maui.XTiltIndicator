using Microsoft.Maui.Graphics;

namespace Plugin.Maui.XTiltIndicator.Internal
{
    /// <summary>
    /// Draws the tilt indicator in a flat "precision instrument" style:
    /// hairline neutral scales, a single accent color for live values, and no glow effects.
    /// </summary>
    internal class PitchDrawable : IDrawable
    {
        public TPitchType HorizontalPitch { get; set; } = TPitchType.Gauge;
        public TPitchType VerticalPitch { get; set; } = TPitchType.Gauge;

        public double Pitch { get; set; }

        public double PitchLeft { get; set; }
        public double PitchRight { get; set; }
        public float LeftBarX { get; set; } = 0;
        public float RightBarX { get; set; } = 0;

        public Color PitchColor { get; set; } = Colors.Lime;
        public Color PitchZeroColor { get; set; } = Colors.Red;
        public bool ShowHorizontalPitchValue { get; set; } = true;

        // Neutral slate tone that reads well on both light and dark backgrounds.
        private static readonly Color Neutral = Color.FromRgba(142, 150, 166, 255);

        // Below this angle (degrees) the device counts as level.
        private const double LevelThreshold = 0.5;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float width = dirtyRect.Width;
            float height = dirtyRect.Height;
            float cx = dirtyRect.Center.X;
            float cy = dirtyRect.Center.Y;

            canvas.Antialias = true;

            DrawReferenceLine(canvas, width, cy);

            if (VerticalPitch == TPitchType.Bars)
                DrawVerticalBars(canvas, height, cy);
            else if (VerticalPitch == TPitchType.Gauge)
                DrawVerticalTape(canvas, height, cy);

            if (HorizontalPitch == TPitchType.Bars)
                DrawHorizontalBar(canvas, width, height, cx, cy);
            else if (HorizontalPitch == TPitchType.Gauge)
                DrawHorizontalGauge(canvas, width, height, cx, cy);
        }

        #region Reference line
        private static void DrawReferenceLine(ICanvas canvas, float width, float cy)
        {
            // Hairline horizon that fades out toward both edges.
            canvas.SaveState();
            var rect = new RectF(0, cy - 0.5f, width, 1f);
            canvas.SetFillPaint(new LinearGradientPaint(
                new[]
                {
                    new PaintGradientStop(0f, Neutral.WithAlpha(0f)),
                    new PaintGradientStop(0.2f, Neutral.WithAlpha(0.22f)),
                    new PaintGradientStop(0.8f, Neutral.WithAlpha(0.22f)),
                    new PaintGradientStop(1f, Neutral.WithAlpha(0f)),
                },
                new Point(0, 0.5), new Point(1, 0.5)), rect);
            canvas.FillRectangle(rect);
            canvas.RestoreState();
        }
        #endregion

        #region Horizontal - Bars (attitude style)
        private void DrawHorizontalBar(ICanvas canvas, float width, float height, float cx, float cy)
        {
            bool level = IsLevel(Pitch);
            float half = Math.Min(width * 0.2f, 160f);
            float scaleR = Math.Min(half + 8f, height * 0.42f);
            float p = (float)Math.Clamp(Pitch, -60, 60);

            canvas.SaveState();
            canvas.StrokeLineCap = LineCap.Round;

            // Roll scale: a thin arc across the top with graduated ticks.
            canvas.StrokeColor = Neutral.WithAlpha(0.3f);
            canvas.StrokeSize = 1f;
            canvas.DrawPath(ArcPath(cx, cy, scaleR, -60, 60));

            foreach (int deg in new[] { -60, -45, -30, -20, -10, 0, 10, 20, 30, 45, 60 })
            {
                bool major = deg == 0 || Math.Abs(deg) == 30 || Math.Abs(deg) == 60;
                float len = major ? 8f : 5f;
                var (x1, y1) = Polar(cx, cy, scaleR, deg);
                var (x2, y2) = Polar(cx, cy, scaleR + len, deg);
                canvas.StrokeSize = major ? 1.5f : 1f;
                canvas.StrokeColor = deg == 0 ? PitchZeroColor : Neutral.WithAlpha(major ? 0.75f : 0.45f);
                canvas.DrawLine(x1, y1, x2, y2);
            }

            // Pointer that rides inside the roll scale.
            DrawTriangle(canvas, cx, cy, scaleR - 3f, p, 6f, PitchColor, inward: true);

            // Fixed level references ("wings") just outside the bar ends.
            canvas.StrokeColor = PitchZeroColor;
            canvas.StrokeSize = 2f;
            canvas.DrawLine(cx - half - 22, cy, cx - half - 8, cy);
            canvas.DrawLine(cx + half + 8, cy, cx + half + 22, cy);

            // Rotating bar with a center gap and a chevron, like an attitude indicator symbol.
            canvas.SaveState();
            canvas.Translate(cx, cy);
            canvas.Rotate((float)Pitch);
            canvas.StrokeColor = PitchColor;
            canvas.StrokeSize = 3f;
            canvas.DrawLine(-half, 0, -16, 0);
            canvas.DrawLine(16, 0, half, 0);

            var chevron = new PathF();
            chevron.MoveTo(-16, 0);
            chevron.LineTo(0, 9);
            chevron.LineTo(16, 0);
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.StrokeSize = 2.5f;
            canvas.DrawPath(chevron);
            canvas.RestoreState();

            DrawHub(canvas, cx, cy, 4f, level);

            canvas.RestoreState();

            if (ShowHorizontalPitchValue)
            {
                float chipY = Math.Min(cy + 40, cy + height * 0.5f - 16);
                DrawValueChip(canvas, cx, chipY, FormatAngle(Pitch), level);
            }
        }
        #endregion

        #region Horizontal - Gauge
        private void DrawHorizontalGauge(ICanvas canvas, float width, float height, float cx, float cy)
        {
            bool level = IsLevel(Pitch);
            float r = Math.Min(width * 0.3f, height * 0.42f);
            const float track = 4f;
            float p = (float)Math.Clamp(Pitch, -90, 90);

            canvas.SaveState();
            canvas.StrokeLineCap = LineCap.Round;

            // Background track.
            canvas.StrokeColor = Neutral.WithAlpha(0.18f);
            canvas.StrokeSize = track;
            canvas.DrawPath(ArcPath(cx, cy, r, -90, 90));

            // Active arc from 0 to the current value.
            if (Math.Abs(p) > 0.05f)
            {
                canvas.StrokeColor = PitchColor;
                canvas.DrawPath(ArcPath(cx, cy, r, Math.Min(0, p), Math.Max(0, p)));
            }

            // Inner graduations every 5°, labels every 30°.
            for (int deg = -90; deg <= 90; deg += 5)
            {
                bool major = deg % 30 == 0;
                bool mid = !major && deg % 10 == 0;
                float outer = r - track / 2 - 5;
                float inner = outer - (major ? 9f : mid ? 6f : 3f);
                var (x1, y1) = Polar(cx, cy, inner, deg);
                var (x2, y2) = Polar(cx, cy, outer, deg);

                canvas.StrokeSize = major ? 1.5f : 1f;
                canvas.StrokeColor = deg == 0
                    ? PitchZeroColor
                    : Neutral.WithAlpha(major ? 0.8f : mid ? 0.5f : 0.28f);
                canvas.DrawLine(x1, y1, x2, y2);

                if (major && deg != 0)
                {
                    var (tx, ty) = Polar(cx, cy, r + track / 2 + 12, deg);
                    canvas.FontColor = Neutral;
                    canvas.FontSize = 10;
                    canvas.DrawString(Math.Abs(deg).ToString(), tx - 12, ty - 7, 24, 14,
                        HorizontalAlignment.Center, VerticalAlignment.Center);
                }
            }

            // Zero reference marker outside the track.
            DrawTriangle(canvas, cx, cy, r + track / 2 + 3, 0, 5f, PitchZeroColor, inward: true);

            // Slim tapered needle.
            DrawNeedle(canvas, cx, cy, r - track / 2 - 18, p);
            DrawHub(canvas, cx, cy, 5f, level);

            if (ShowHorizontalPitchValue)
            {
                float valueY = cy + Math.Min(18f, r * 0.2f);
                canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
                canvas.FontSize = Math.Clamp(r * 0.22f, 16f, 30f);
                canvas.FontColor = PitchColor;
                canvas.DrawString(FormatAngle(Pitch), cx - 80, valueY, 160, 36,
                    HorizontalAlignment.Center, VerticalAlignment.Center);

                DrawCaption(canvas, cx, valueY + 40, level ? "LEVEL" : "ROLL", level);
            }

            canvas.RestoreState();
        }
        #endregion

        #region Vertical - Bars
        private void DrawVerticalBars(ICanvas canvas, float height, float cy)
        {
            DrawVerticalBar(canvas, LeftBarX, cy, height, PitchLeft);
            DrawVerticalBar(canvas, RightBarX, cy, height, PitchRight);
        }

        private void DrawVerticalBar(ICanvas canvas, float x, float cy, float height, double angle)
        {
            bool level = IsLevel(angle);
            float half = height * 0.4f;

            canvas.SaveState();
            canvas.StrokeLineCap = LineCap.Round;

            // Fixed level marker across the pivot.
            canvas.StrokeColor = PitchZeroColor;
            canvas.StrokeSize = 2f;
            canvas.DrawLine(x - 14, cy, x - 7, cy);
            canvas.DrawLine(x + 7, cy, x + 14, cy);

            // Rotating bar.
            canvas.Translate(x, cy);
            canvas.Rotate((float)angle);
            canvas.StrokeColor = PitchColor;
            canvas.StrokeSize = 3f;
            canvas.DrawLine(0, -half, 0, -7);
            canvas.DrawLine(0, 7, 0, half);
            canvas.RestoreState();

            DrawHub(canvas, x, cy, 4f, level);
        }
        #endregion

        #region Vertical - Gauge (tape)
        private void DrawVerticalTape(ICanvas canvas, float height, float cy)
        {
            const float spacing = 20f;          // pixels per 0.5°
            float value = (float)PitchRight;
            float half = height / 2;
            float range = height / (spacing * 2);
            float x = RightBarX;
            bool level = IsLevel(value);

            var window = new RectF(x - 66, cy - 13, 58, 26);

            canvas.SaveState();
            canvas.StrokeLineCap = LineCap.Round;

            // Spine of the tape.
            canvas.StrokeColor = Neutral.WithAlpha(0.2f);
            canvas.StrokeSize = 1f;
            canvas.DrawLine(x, cy - half * 0.9f, x, cy + half * 0.9f);

            for (float v = MathF.Floor((value - range) * 2) / 2; v <= value + range; v += 0.5f)
            {
                float y = cy - (v - value) * spacing * 2;

                // Fade ticks out toward the top and bottom edges.
                float t = Math.Clamp(Math.Abs(y - cy) / half, 0f, 1f);
                float fade = 1f - t * t;
                if (fade <= 0.02f)
                    continue;

                bool isMain = Math.Abs(v % 1) < 0.001f;
                bool isZero = Math.Abs(v) < 0.001f;
                float len = isZero ? 16f : isMain ? 11f : 5f;

                canvas.StrokeSize = isZero ? 2f : 1f;
                canvas.StrokeColor = isZero
                    ? PitchZeroColor.WithAlpha(fade)
                    : Neutral.WithAlpha((isMain ? 0.8f : 0.4f) * fade);
                canvas.DrawLine(x - len, y, x, y);

                // Labels, hidden where the readout window covers them.
                if (isMain && Math.Abs(y - cy) > window.Height)
                {
                    canvas.FontColor = Neutral.WithAlpha(fade);
                    canvas.FontSize = 10;
                    canvas.DrawString(v.ToString("+0;-0;0"), x - 50, y - 7, 34, 14,
                        HorizontalAlignment.Right, VerticalAlignment.Center);
                }
            }

            // Readout window with the current value.
            canvas.FillColor = level ? PitchColor.WithAlpha(0.16f) : Neutral.WithAlpha(0.14f);
            canvas.FillRoundedRectangle(window, 6);
            canvas.StrokeColor = level ? PitchColor : Neutral.WithAlpha(0.5f);
            canvas.StrokeSize = 1f;
            canvas.DrawRoundedRectangle(window, 6);
            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
            canvas.FontSize = 12;
            canvas.FontColor = PitchColor;
            canvas.DrawString(FormatAngle(value), window, HorizontalAlignment.Center, VerticalAlignment.Center);

            // Index pointer between the window and the scale.
            var pointer = new PathF();
            pointer.MoveTo(window.Right, cy - 5);
            pointer.LineTo(x - 1, cy);
            pointer.LineTo(window.Right, cy + 5);
            pointer.Close();
            canvas.FillColor = level ? PitchColor : Neutral.WithAlpha(0.7f);
            canvas.FillPath(pointer);

            canvas.RestoreState();
        }
        #endregion

        #region Helpers
        private static bool IsLevel(double angle) => Math.Abs(angle) < LevelThreshold;

        private static string FormatAngle(double value)
        {
            // Avoid "-0.0" flicker around zero.
            double v = Math.Round(value, 1);
            return v == 0 ? "0.0°" : $"{v:+0.0;-0.0}°";
        }

        /// <summary>Hub: neutral ring with an accent core; the core fills in when level.</summary>
        private void DrawHub(ICanvas canvas, float x, float y, float radius, bool level)
        {
            canvas.SaveState();
            canvas.StrokeColor = level ? PitchColor : Neutral.WithAlpha(0.8f);
            canvas.StrokeSize = 1.5f;
            canvas.DrawCircle(x, y, radius + 3);
            canvas.FillColor = PitchColor;
            canvas.FillCircle(x, y, level ? radius : radius * 0.6f);
            canvas.RestoreState();
        }

        private void DrawNeedle(ICanvas canvas, float cx, float cy, float length, float deg)
        {
            var (tx, ty) = Polar(cx, cy, length, deg);
            var (lx, ly) = Polar(cx, cy, 3f, deg - 90);
            var (rx, ry) = Polar(cx, cy, 3f, deg + 90);
            var (bx, by) = Polar(cx, cy, 10f, deg + 180);

            var needle = new PathF();
            needle.MoveTo(tx, ty);
            needle.LineTo(rx, ry);
            needle.LineTo(bx, by);
            needle.LineTo(lx, ly);
            needle.Close();

            canvas.SaveState();
            canvas.FillColor = PitchColor;
            canvas.FillPath(needle);
            canvas.RestoreState();
        }

        /// <summary>Small isosceles triangle at radius r and angle deg, pointing toward (inward) or away from the center.</summary>
        private static void DrawTriangle(ICanvas canvas, float cx, float cy, float r, float deg, float size, Color color, bool inward)
        {
            float tipR = inward ? r - size : r + size;
            var (tx, ty) = Polar(cx, cy, tipR, deg);
            float spread = size / r * 180f / MathF.PI;
            var (ax, ay) = Polar(cx, cy, r, deg - spread);
            var (bx, by) = Polar(cx, cy, r, deg + spread);

            var path = new PathF();
            path.MoveTo(tx, ty);
            path.LineTo(ax, ay);
            path.LineTo(bx, by);
            path.Close();

            canvas.SaveState();
            canvas.FillColor = color;
            canvas.FillPath(path);
            canvas.RestoreState();
        }

        private void DrawValueChip(ICanvas canvas, float cx, float cy, string text, bool level)
        {
            var rect = new RectF(cx - 38, cy - 13, 76, 26);

            canvas.SaveState();
            canvas.FillColor = level ? PitchColor.WithAlpha(0.16f) : Neutral.WithAlpha(0.14f);
            canvas.FillRoundedRectangle(rect, 13);
            canvas.StrokeColor = level ? PitchColor : Neutral.WithAlpha(0.45f);
            canvas.StrokeSize = 1f;
            canvas.DrawRoundedRectangle(rect, 13);
            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
            canvas.FontSize = 13;
            canvas.FontColor = PitchColor;
            canvas.DrawString(text, rect, HorizontalAlignment.Center, VerticalAlignment.Center);
            canvas.RestoreState();
        }

        private void DrawCaption(ICanvas canvas, float cx, float y, string text, bool level)
        {
            canvas.SaveState();
            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
            canvas.FontSize = 9;
            canvas.FontColor = level ? PitchColor : Neutral;
            canvas.DrawString(text, cx - 40, y - 7, 80, 14,
                HorizontalAlignment.Center, VerticalAlignment.Center);
            canvas.RestoreState();
        }

        // Angle convention: 0 = straight up, positive = clockwise (to the right), in degrees.
        private static (float X, float Y) Polar(float cx, float cy, float r, double deg)
        {
            double rad = (90 - deg) * Math.PI / 180.0;
            return (cx + r * (float)Math.Cos(rad), cy - r * (float)Math.Sin(rad));
        }

        private static PathF ArcPath(float cx, float cy, float r, float fromDeg, float toDeg)
        {
            var path = new PathF();
            var (sx, sy) = Polar(cx, cy, r, fromDeg);
            path.MoveTo(sx, sy);
            const float step = 1f;
            for (float d = fromDeg + step; d < toDeg; d += step)
            {
                var (x, y) = Polar(cx, cy, r, d);
                path.LineTo(x, y);
            }
            var (ex, ey) = Polar(cx, cy, r, toDeg);
            path.LineTo(ex, ey);
            return path;
        }
        #endregion
    }
}
