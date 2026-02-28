using System.Drawing.Drawing2D;

namespace KeloGuard;

// Modern button with rounded corners and hover effects
public class ModernButton : Button
{
    private bool isHovered = false;
    private Color baseColor = Color.FromArgb(0, 120, 212); // Windows 10/11 blue
    private Color hoverColor = Color.FromArgb(0, 103, 192);
    private Color textColor = Color.White;
    private int cornerRadius = 6;
    private bool isPrimary = false;

    public ModernButton(bool primary = false)
    {
        isPrimary = primary;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Color.Transparent;
        FlatAppearance.MouseDownBackColor = Color.Transparent;
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        Cursor = Cursors.Hand;

        if (!isPrimary)
        {
            baseColor = Color.FromArgb(245, 245, 245);
            hoverColor = Color.FromArgb(230, 230, 230);
            textColor = Color.FromArgb(32, 32, 32);
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        isHovered = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        var path = GetRoundedRect(rect, cornerRadius);

        var currentColor = isHovered ? hoverColor : baseColor;
        using (var brush = new SolidBrush(currentColor))
        {
            e.Graphics.FillPath(brush, path);
        }

        var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        using (var brush = new SolidBrush(textColor))
        {
            e.Graphics.DrawString(Text, Font, brush, ClientRectangle, sf);
        }
    }

    private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = radius * 2;
        var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();

        return path;
    }
}

// Flat secondary button
public class SecondaryButton : ModernButton
{
    public SecondaryButton() : base(false) { }
}

// Primary accent button
public class PrimaryButton : ModernButton
{
    public PrimaryButton() : base(true) { }
}
