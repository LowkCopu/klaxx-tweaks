using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KlaxTweaker.UI;

public enum ToastType
{
    Success,
    Error,
    Warning,
    Info
}

public class ToastNotification : Form
{
    private readonly Label _messageLabel;
    private readonly Label _titleLabel;
    private readonly Panel _iconPanel;

    private int _duration = 3000;
    private System.Windows.Forms.Timer? _dismissTimer;

    public string Title
    {
        get => _titleLabel.Text;
        set => _titleLabel.Text = value;
    }

    public string Message
    {
        get => _messageLabel.Text;
        set => _messageLabel.Text = value;
    }

    public ToastType Type { get; set; } = ToastType.Success;

    public int Duration
    {
        get => _duration;
        set => _duration = Math.Max(0, value);
    }

    public ToastNotification()
    {
        FormBorderStyle = FormBorderStyle.None;
        BackColor = Color.FromArgb(20, 22, 27);
        ShowInTaskbar = false;
        TopMost = true;
        Width = 380;
        Height = 80;
        StartPosition = FormStartPosition.Manual;
        DoubleBuffered = true;

        _iconPanel = new Panel
        {
            Width = 40,
            Height = 40,
            Location = new Point(20, 20),
            BackColor = Color.Transparent
        };

        _titleLabel = new Label
        {
            Text = "Success",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(245, 245, 248),
            AutoSize = true,
            Location = new Point(70, 18),
            BackColor = Color.Transparent
        };

        _messageLabel = new Label
        {
            Text = "Operation completed successfully.",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(160, 163, 173),
            AutoSize = true,
            Location = new Point(70, 42),
            BackColor = Color.Transparent
        };

        Controls.Add(_iconPanel);
        Controls.Add(_titleLabel);
        Controls.Add(_messageLabel);

        Paint += ToastNotification_Paint;
    }

    private void ToastNotification_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var path = CreateRoundedRectangle(ClientRectangle, 10);
        using var brush = new SolidBrush(BackColor);

        e.Graphics.FillPath(brush, path);

        using var pen = new Pen(Color.FromArgb(40, 42, 49), 1);
        e.Graphics.DrawPath(pen, path);

        DrawIcon(e.Graphics, _iconPanel.Location);
    }

    private void DrawIcon(Graphics g, Point location)
    {
        var iconColor = Type switch
        {
            ToastType.Success => Color.FromArgb(80, 200, 130),
            ToastType.Error => Color.FromArgb(235, 80, 90),
            ToastType.Warning => Color.FromArgb(240, 180, 70),
            ToastType.Info => Color.FromArgb(110, 80, 255),
            _ => Color.FromArgb(110, 80, 255)
        };

        using var brush = new SolidBrush(iconColor);
        using var font = new Font("Segoe UI", 16);

        var icon = Type switch
        {
            ToastType.Success => "✓",
            ToastType.Error => "✕",
            ToastType.Warning => "⚠",
            ToastType.Info => "ℹ",
            _ => "✓"
        };

        g.DrawString(icon, font, brush, location);
    }

    private static GraphicsPath CreateRoundedRectangle(
        Rectangle rect,
        int radius)
    {
        var path = new GraphicsPath();

        if (rect.Width <= 0 || rect.Height <= 0)
            return path;

        radius = Math.Min(
            radius,
            Math.Min(rect.Width / 2, rect.Height / 2));

        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        path.AddArc(
            rect.X,
            rect.Y,
            radius * 2,
            radius * 2,
            180,
            90);

        path.AddArc(
            rect.Right - radius * 2,
            rect.Y,
            radius * 2,
            radius * 2,
            270,
            90);

        path.AddArc(
            rect.Right - radius * 2,
            rect.Bottom - radius * 2,
            radius * 2,
            radius * 2,
            0,
            90);

        path.AddArc(
            rect.X,
            rect.Bottom - radius * 2,
            radius * 2,
            radius * 2,
            90,
            90);

        path.CloseAllFigures();

        return path;
    }

    public new void Show(IWin32Window owner)
    {
        Screen ownerScreen;

        if (owner.Handle != IntPtr.Zero)
        {
            ownerScreen = Screen.FromHandle(owner.Handle);
        }
        else
        {
            ownerScreen =
                Screen.PrimaryScreen ??
                Screen.AllScreens.FirstOrDefault() ??
                throw new InvalidOperationException(
                    "No display screen is available.");
        }

        var workingArea = ownerScreen.WorkingArea;

        int targetX = workingArea.Right - Width - 20;
        int targetY = workingArea.Bottom - Height - 20;

        int startY = targetY + 50;

        Location = new Point(targetX, startY);

        base.Show(owner);

        var animationTimer = new System.Windows.Forms.Timer
        {
            Interval = 16
        };

        int steps = 15;
        int currentStep = 0;

        animationTimer.Tick += (_, _) =>
        {
            currentStep++;

            float ratio =
                Math.Min(1f, (float)currentStep / steps);

            ratio = AnimationHelper.EaseOutCubic(ratio);

            int newY =
                startY +
                (int)((targetY - startY) * ratio);

            Location = new Point(Location.X, newY);

            if (currentStep >= steps)
            {
                animationTimer.Stop();
                animationTimer.Dispose();

                Location = new Point(
                    Location.X,
                    targetY);

                StartDismissTimer();
            }
        };

        animationTimer.Start();
    }

    private void StartDismissTimer()
    {
        _dismissTimer?.Stop();
        _dismissTimer?.Dispose();

        _dismissTimer =
            new System.Windows.Forms.Timer
            {
                Interval = _duration
            };

        _dismissTimer.Tick += (_, _) => Dismiss();
        _dismissTimer.Start();
    }

    public void Dismiss()
    {
        if (_dismissTimer != null)
        {
            _dismissTimer.Stop();
            _dismissTimer.Dispose();
            _dismissTimer = null;
        }

        if (IsDisposed || Disposing)
            return;

        int startY = Location.Y;
        int targetY = startY + 50;

        var animationTimer =
            new System.Windows.Forms.Timer
            {
                Interval = 16
            };

        int steps = 15;
        int currentStep = 0;

        animationTimer.Tick += (_, _) =>
        {
            currentStep++;

            float ratio =
                Math.Min(1f, (float)currentStep / steps);

            ratio = AnimationHelper.EaseInQuad(ratio);

            int newY =
                startY +
                (int)((targetY - startY) * ratio);

            Location = new Point(Location.X, newY);

            if (currentStep >= steps)
            {
                animationTimer.Stop();
                animationTimer.Dispose();

                Close();
            }
        };

        animationTimer.Start();
    }

    protected override void OnClick(EventArgs e)
    {
        Dismiss();
        base.OnClick(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _dismissTimer?.Stop();
            _dismissTimer?.Dispose();
            _dismissTimer = null;
        }

        base.Dispose(disposing);
    }
}