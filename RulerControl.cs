using System;
using System.Drawing;
using System.Windows.Forms;

namespace ImageWiz.Controls
{
    public enum RulerOrientation { Horizontal, Vertical }

    public class RulerControl : Control
    {
        public RulerOrientation Orientation { get; set; } = RulerOrientation.Horizontal;
        public float Zoom { get; set; } = 1f;
        public Point MousePositionGlobal { get; set; } = Point.Empty;
        public string UnitSystem { get; set; } = "Standard"; // Oder "Imperial"
        public bool ShowCrosshair { get; set; } = true;

        public RulerControl()
        {
            this.DoubleBuffered = true;
            this.Height = 25;
            this.Width = 25;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawRuler(e.Graphics);
        }

        private void DrawRuler(Graphics g)
        {
            // Verbesserte Rendering-Qualität
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None; // Kein AA für Lines (schärfer)
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighSpeed; // Bessere Pixel-Ausrichtung

            g.Clear(Color.FromArgb(240, 240, 240));

            using (Pen tickPen = new Pen(Color.Black, 1f)) // Dünn wie Crosshair
            using (Pen crosshairPen = new Pen(Color.Red, 1f))
            {
                float dpi = (Orientation == RulerOrientation.Horizontal) ? g.DpiX : g.DpiY;
                float dpiFactor = (UnitSystem == "Imperial") ? dpi : 1f; // Nutze echte DPI für Inches; für Pixels =1
                float unit = dpiFactor * Zoom;

                int length = (Orientation == RulerOrientation.Horizontal) ? this.Width : this.Height;

                for (int i = 0; i < length; i++)
                {
                    float value = i / unit;
                    float px = i + 0.5f;

                    int tickSize;
                    if (Math.Abs(value % 10) < 0.001f) // Volle cm/inch: Doppelt lang
                        tickSize = 20;
                    else if (Math.Abs(value % 5) < 0.001f) // 5mm/half-inch: 3/4 Länge
                        tickSize = 15;
                    else
                        tickSize = 5; // mm/0.1 inch: Klein

                    if (Orientation == RulerOrientation.Horizontal)
                    {
                        g.DrawLine(tickPen, px, this.Height, px, this.Height - tickSize);
                    }
                    else
                    {
                        g.DrawLine(tickPen, this.Width, px, this.Width - tickSize, px);
                    }
                }

                if (ShowCrosshair && !MousePositionGlobal.IsEmpty)
                {
                    if (Orientation == RulerOrientation.Horizontal)
                        g.DrawLine(crosshairPen, MousePositionGlobal.X + 0.5f, 0, MousePositionGlobal.X + 0.5f, Height);
                    else
                        g.DrawLine(crosshairPen, 0, MousePositionGlobal.Y + 0.5f, Width, MousePositionGlobal.Y + 0.5f);
                }
            }
        }
    }
}