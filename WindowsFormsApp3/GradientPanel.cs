using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class GradientPanel : Panel
{
    // These properties allow you to set the colors and angle from the designer or code.
    public Color TopColor { get; set; } = Color.Red;
    public Color BottomColor { get; set; } = Color.DarkRed;
    public float Angle { get; set; } = 0;

    private Timer animationTimer;

    public GradientPanel()
    {
        // **Critical:** Enable double buffering for this control to prevent it from flickering on its own.
        this.DoubleBuffered = true;
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        this.UpdateStyles();

        // Setup the timer for the animation.
        animationTimer = new Timer();
        animationTimer.Interval = 50; // Controls the animation speed (lower = faster).
        animationTimer.Tick += AnimationTimer_Tick;
    }

    private void AnimationTimer_Tick(object sender, EventArgs e)
    {
        // Increment the angle to create the rotation effect.
        Angle = (Angle + 2) % 360;

        // Force this panel to redraw. The rest of the form is unaffected if it's double buffered.
        this.Invalidate();
    }

    // Public method to start the animation.
    public void StartAnimation()
    {
        if (!animationTimer.Enabled)
        {
            animationTimer.Start();
        }
    }

    // Public method to stop the animation.
    public void StopAnimation()
    {
        if (animationTimer.Enabled)
        {
            animationTimer.Stop();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Only draw if the panel has a size.
        if (this.ClientRectangle.Width > 0 && this.ClientRectangle.Height > 0)
        {
            using (LinearGradientBrush lgb = new LinearGradientBrush(this.ClientRectangle, this.TopColor, this.BottomColor, this.Angle))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillRectangle(lgb, this.ClientRectangle);
            }
        }
        base.OnPaint(e);
    }
}