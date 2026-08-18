using System.Drawing.Drawing2D;

namespace KlaxTweaker.UI;

public class ToggleSwitch : Control
{
    private bool _isOn = false;
    private Color _offColor = Color.FromArgb(60, 60, 70);
    private Color _onColor = Color.FromArgb(110, 80, 255);
    private Color _knobColor = Color.White;
    private int _cornerRadius = 10;
    private bool _isAnimating = false;
    private int _knobPosition = 0;

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn != value)
            {
                _isOn = value;
                UpdateKnobPosition();
                Invalidate();
                OnToggled?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public Color OffColor
    {
        get => _offColor;
        set => _offColor = value;
    }

    public Color OnColor
    {
        get => _onColor;
        set => _onColor = value;
    }

    public Color KnobColor
    {
        get => _knobColor;
        set => _knobColor = value;
    }

    public int CornerRadius
    {
        get => _cornerRadius;
        set => _cornerRadius = value;
    }

    public event EventHandler? OnToggled;

    public ToggleSwitch()
    {
        Width = 50;
        Height = 26;
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        UpdateKnobPosition();
    }

    private void UpdateKnobPosition()
    {
        if (_isOn)
        {
            _knobPosition = Width - Height - 2;
        }
        else
        {
            _knobPosition = 2;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // Draw background track
        using var path = CreateRoundedRectangle(new Rectangle(0, 0, Width, Height), _cornerRadius);
        using var brush = new SolidBrush(_isOn ? _onColor : _offColor);
        e.Graphics.FillPath(brush, path);

        // Draw knob
        var knobSize = Height - 4;
        var knobRect = new Rectangle(_knobPosition, 2, knobSize, knobSize);
        using var knobPath = CreateRoundedRectangle(knobRect, knobSize / 2);
        using var knobBrush = new SolidBrush(_knobColor);
        e.Graphics.FillPath(knobBrush, knobPath);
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

    protected override void OnClick(EventArgs e)
    {
        if (_isAnimating) return;
        
        _isAnimating = true;
        IsOn = !IsOn;
        
        // Animate knob movement
        var targetPosition = _isOn ? Width - Height - 2 : 2;
        var startPosition = _knobPosition;
        var timer = new System.Windows.Forms.Timer { Interval = 16 };
        int steps = 10;
        int currentStep = 0;

        timer.Tick += (_, _) =>
        {
            currentStep++;
            float ratio = (float)currentStep / steps;
            ratio = AnimationHelper.EaseOutCubic(ratio);
            
            _knobPosition = (int)(startPosition + (targetPosition - startPosition) * ratio);
            Invalidate();

            if (currentStep >= steps)
            {
                timer.Stop();
                timer.Dispose();
                _knobPosition = targetPosition;
                Invalidate();
                _isAnimating = false;
            }
        };

        timer.Start();
        
        base.OnClick(e);
    }
}