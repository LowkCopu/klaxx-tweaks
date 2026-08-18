using System.Drawing.Drawing2D;

namespace KlaxTweaker.UI;

public class ModernCard : Panel
{
    private Color _normalColor = Color.FromArgb(20, 22, 27);
    private Color _hoverColor = Color.FromArgb(27, 29, 35);
    private Color _borderColor = Color.FromArgb(40, 42, 49);
    private Color _hoverBorderColor = Color.FromArgb(60, 62, 70);
    private int _cornerRadius = 10;
    private bool _isAnimating = false;
    private bool _hoverEnabled = true;

    public Color NormalColor
    {
        get => _normalColor;
        set => _normalColor = value;
    }

    public Color HoverColor
    {
        get => _hoverColor;
        set => _hoverColor = value;
    }

    public Color BorderColor
    {
        get => _borderColor;
        set => _borderColor = value;
    }

    public Color HoverBorderColor
    {
        get => _hoverBorderColor;
        set => _hoverBorderColor = value;
    }

    public int CornerRadius
    {
        get => _cornerRadius;
        set => _cornerRadius = value;
    }

    public bool HoverEnabled
    {
        get => _hoverEnabled;
        set => _hoverEnabled = value;
    }

    public ModernCard()
    {
        BackColor = _normalColor;
        Padding = new Padding(20);
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // Draw rounded rectangle
        using var path = CreateRoundedRectangle(ClientRectangle, _cornerRadius);
        using var brush = new SolidBrush(BackColor);
        e.Graphics.FillPath(brush, path);

        // Draw border
        using var pen = new Pen(_borderColor, 1);
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        radius = Math.Min(radius, Math.Min(rect.Width / 2, rect.Height / 2));

        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
        path.CloseAllFigures();

        return path;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        if (!_hoverEnabled || _isAnimating) return;
        
        _isAnimating = true;
        AnimationHelper.AnimateColor(this, _hoverColor, 150);
        _borderColor = _hoverBorderColor;
        Invalidate();
        _isAnimating = false;
        
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (!_hoverEnabled || _isAnimating) return;
        
        _isAnimating = true;
        AnimationHelper.AnimateColor(this, _normalColor, 150);
        _borderColor = Color.FromArgb(40, 42, 49);
        Invalidate();
        _isAnimating = false;
        
        base.OnMouseLeave(e);
    }
}