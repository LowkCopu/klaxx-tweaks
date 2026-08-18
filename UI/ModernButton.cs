using System.Drawing.Drawing2D;

namespace KlaxTweaker.UI;

public class ModernButton : Button
{
    private Color _normalColor = Color.FromArgb(110, 80, 255);
    private Color _hoverColor = Color.FromArgb(135, 105, 255);
    private Color _pressedColor = Color.FromArgb(90, 65, 220);
    private Color _disabledColor = Color.FromArgb(60, 60, 70);
    private Color _textColor = Color.White;
    private Color _borderColor = Color.Transparent;
    private int _cornerRadius = 8;
    private bool _isAnimating = false;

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

    public Color PressedColor
    {
        get => _pressedColor;
        set => _pressedColor = value;
    }

    public Color DisabledColor
    {
        get => _disabledColor;
        set => _disabledColor = value;
    }

    public Color TextColor
    {
        get => _textColor;
        set => _textColor = value;
    }

    public Color BorderColor
    {
        get => _borderColor;
        set => _borderColor = value;
    }

    public int CornerRadius
    {
        get => _cornerRadius;
        set => _cornerRadius = value;
    }

    public ModernButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Color.Transparent;
        BackColor = _normalColor;
        ForeColor = _textColor;
        Cursor = Cursors.Hand;
        Padding = new Padding(20, 8, 20, 8);
        Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // Draw rounded rectangle
        using var path = CreateRoundedRectangle(ClientRectangle, _cornerRadius);
        using var brush = new SolidBrush(BackColor);
        e.Graphics.FillPath(brush, path);

        // Draw border if specified
        if (_borderColor != Color.Transparent)
        {
            using var pen = new Pen(_borderColor, 1);
            e.Graphics.DrawPath(pen, path);
        }

        // Draw text
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        // Ensure radius doesn't exceed half the width or height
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
        if (!Enabled || _isAnimating) return;
        
        _isAnimating = true;
        AnimationHelper.AnimateColor(this, _hoverColor, 150);
        _isAnimating = false;
        
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (!Enabled || _isAnimating) return;
        
        _isAnimating = true;
        AnimationHelper.AnimateColor(this, _normalColor, 150);
        _isAnimating = false;
        
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (!Enabled) return;
        
        _isAnimating = true;
        AnimationHelper.AnimateColor(this, _pressedColor, 100);
        _isAnimating = false;
        
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        if (!Enabled) return;
        
        _isAnimating = true;
        AnimationHelper.AnimateColor(this, _hoverColor, 100);
        _isAnimating = false;
        
        base.OnMouseUp(mevent);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        if (!Enabled)
        {
            BackColor = _disabledColor;
            ForeColor = Color.FromArgb(150, 150, 150);
        }
        else
        {
            BackColor = _normalColor;
            ForeColor = _textColor;
        }
        
        base.OnEnabledChanged(e);
    }
}