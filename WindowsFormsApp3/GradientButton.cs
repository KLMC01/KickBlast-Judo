using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Assignment_Programming
{
    public class GradientButton : Button
    {
        private Timer animationTimer;
        private float gradientAngle = 0;  // keeps track of angle

        public GradientButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;

            // Setup timer for animation
            animationTimer = new Timer();
            animationTimer.Interval = 50; // speed (ms) → lower = faster
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            gradientAngle += 5; // rotate gradient
            if (gradientAngle >= 360) gradientAngle = 0;
            this.Invalidate(); // redraw button
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int borderRadius = 25;
            int borderSize = 10;

            Rectangle rectSurface = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -1, -1);

            using (GraphicsPath pathSurface = GetRoundedPath(rectSurface, borderRadius))
            using (GraphicsPath pathBorder = GetRoundedPath(rectBorder, borderRadius - 2))
            using (LinearGradientBrush brush = new LinearGradientBrush(rectSurface,
                Color.LightGoldenrodYellow, Color.DarkOrange, gradientAngle))
            using (Pen penBorder = new Pen(brush, borderSize))
            {
                // ✅ Apply 3-color blend (blue → purple → cyan)
                ColorBlend colorBlend = new ColorBlend();
                colorBlend.Colors = new Color[] { Color.Blue, Color.Purple, Color.Cyan };
                colorBlend.Positions = new float[] { 0f, 0.5f, 1f };
                brush.InterpolationColors = colorBlend;

                // ✅ Glow Effect (draw multiple transparent layers)
                for (int i = 1; i <= 6; i++) // 6 layers of glow
                {
                    int glowSize = i * 3; // expand each layer
                    int alpha = 40 - (i * 6); // fade out
                    if (alpha < 0) alpha = 0;

                    Rectangle glowRect = new Rectangle(
                        rectSurface.X - glowSize / 2,
                        rectSurface.Y - glowSize / 2,
                        rectSurface.Width + glowSize,
                        rectSurface.Height + glowSize
                    );

                    using (GraphicsPath glowPath = GetRoundedPath(glowRect, borderRadius + (i * 2)))
                    using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(alpha, Color.Cyan)))
                    {
                        g.FillPath(glowBrush, glowPath);
                    }
                }

                // Rounded region (cut black box)
                this.Region = new Region(pathSurface);

                // Fill inside
                using (SolidBrush insideBrush = new SolidBrush(this.BackColor))
                {
                    g.FillPath(insideBrush, pathSurface);
                }

                // Border
                g.DrawPath(penBorder, pathBorder);

                // Text
                TextRenderer.DrawText(g, this.Text, this.Font, rectSurface, this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }


        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

