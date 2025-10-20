using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedGroupBox : GroupBox
{
    private Color borderColor = Color.Black;
    private int cornerRadius = 15;

    // Public properties to customize the border
    public Color BorderColor
    {
        get { return borderColor; }
        set { borderColor = value; Invalidate(); }
    }

    public int CornerRadius
    {
        get { return cornerRadius; }
        set { cornerRadius = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Set up a graphics path to draw the rounded rectangle
        GraphicsPath path = new GraphicsPath();
        Rectangle rect = this.ClientRectangle;
        rect.Width -= 1;
        rect.Height -= 1;
        int diameter = cornerRadius * 2;
        int titleWidth = TextRenderer.MeasureText(this.Text, this.Font).Width;

        // Define the rounded corners
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90); // Top-left
        path.AddArc(rect.X + rect.Width - diameter, rect.Y, diameter, diameter, 270, 90); // Top-right
        path.AddArc(rect.X + rect.Width - diameter, rect.Y + rect.Height - diameter, diameter, diameter, 0, 90); // Bottom-right
        path.AddArc(rect.X, rect.Y + rect.Height - diameter, diameter, diameter, 90, 90); // Bottom-left
        path.CloseFigure();

        // Draw the rounded border and fill the background
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (Pen borderPen = new Pen(borderColor, 2))
        {
            e.Graphics.DrawPath(borderPen, path);
        }
        e.Graphics.FillPath(new SolidBrush(this.BackColor), path);

        // Draw the text
        if (!string.IsNullOrEmpty(this.Text))
        {
            using (SolidBrush textBrush = new SolidBrush(this.ForeColor))
            {
                e.Graphics.DrawString(this.Text, this.Font, textBrush, new PointF(10, 0));
            }

            // Erase the line behind the text
            using (SolidBrush eraseBrush = new SolidBrush(this.Parent.BackColor))
            {
                e.Graphics.FillRectangle(eraseBrush, new Rectangle(9, 0, titleWidth + 2, TextRenderer.MeasureText(this.Text, this.Font).Height));
                e.Graphics.DrawString(this.Text, this.Font, new SolidBrush(this.ForeColor), new PointF(10, 0));
            }
        }
    }
}