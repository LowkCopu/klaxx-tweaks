using KlaxTweaker.Models;
using KlaxTweaker.Models.Results;
using KlaxTweaker.Services;
using KlaxTweaker.UI;
using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace KlaxTweaker;

public class MainForm : Form
{
    // =========================
    // FIELDS & UI STATE
    // =========================

    private readonly List<Tweak> _tweaks = null!;
    private SettingsConfig _settings = null!;
    private Panel _navbar = null!;
    private Panel _content = null!;
    private Panel _mainContainer = null!;
    private FlowLayoutPanel _body = null!;
    private TextBox _searchBox = null!;
    private Button _settingsButton = null!;
    private Panel _activeIndicator = null!;
    private readonly List<Button> _navButtons = new();
    private string? _currentCategory;
    private string? _currentPage = "Dashboard";

    // Navigation Line Animation
    private readonly System.Windows.Forms.Timer _renderTimer = new();
    private float _targetIndicatorX = 250;
    private float _currentIndicatorX = 250;
    private float _targetIndicatorWidth = 100;
    private float _currentIndicatorWidth = 100;

    // Community Invite Link
    private const string CommunityInviteUrl = "https://discord.gg/your-invite-code";

    // =========================
    // PREMIUM PURPLE & BLACK THEME
    // =========================

    public static readonly Color ObsidianBg = Color.FromArgb(11, 11, 16);
    public static readonly Color GlassCardBg = Color.FromArgb(20, 18, 30);
    public static readonly Color GlassCardHover = Color.FromArgb(30, 26, 46);
    public static readonly Color GlassBorder = Color.FromArgb(45, 38, 68);
    
    public static readonly Color NeonPurple = Color.FromArgb(157, 78, 221);
    public static readonly Color ElectricPurple = Color.FromArgb(123, 44, 191);
    public static readonly Color DeepPurpleGlow = Color.FromArgb(60, 9, 108);
    
    public static readonly Color TextWhite = Color.FromArgb(245, 245, 250);
    public static readonly Color TextSubtle = Color.FromArgb(150, 145, 170);
    public static readonly Color TextDarkMuted = Color.FromArgb(90, 85, 110);

    public MainForm()
    {
        try
        {
            _tweaks = InitializeDefaultTweaks();
            _settings = SettingsConfig.Load();

            Text = "KLAX TWEAKS // PREMIUM OS OPTIMIZER";
            Width = 1280;
            Height = 800;
            MinimumSize = new Size(1080, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ObsidianBg;
            ForeColor = TextWhite;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            DoubleBuffered = true;

            CreateMainLayout();
            CreateNavbar();
            CreateContentArea();

            InitAnimationLoop();

            ShowDashboard();
            ApplySettings();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error initializing KLAX Tweaker: {ex.Message}\n\n{ex.StackTrace}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void InitAnimationLoop()
    {
        _renderTimer.Interval = 16;
        _renderTimer.Tick += (_, _) =>
        {
            float lerpFactor = 0.25f;
            _currentIndicatorX += (_targetIndicatorX - _currentIndicatorX) * lerpFactor;
            _currentIndicatorWidth += (_targetIndicatorWidth - _currentIndicatorWidth) * lerpFactor;

            if (_activeIndicator != null && _activeIndicator.Visible)
            {
                _activeIndicator.Location = new Point((int)_currentIndicatorX, _navbar.Height - 3);
                _activeIndicator.Width = Math.Max(1, (int)_currentIndicatorWidth);
            }
        };
        _renderTimer.Start();
    }

    private List<Tweak> InitializeDefaultTweaks()
    {
        return new List<Tweak>
        {
            // GAMING
            new Tweak { Id = "game_mode", Name = "Windows Game Mode", Description = "Prioritizes GPU & CPU allocation for active gaming processes.", Category = TweakCategory.Gaming, Risk = TweakRisk.Safe },
            new Tweak { Id = "hags", Name = "Hardware GPU Scheduling", Description = "Allows the GPU to manage its own memory for reduced rendering latency.", Category = TweakCategory.Gaming, Risk = TweakRisk.Safe },
            new Tweak { Id = "fso_disable", Name = "Disable Fullscreen Optimizations", Description = "Eliminates DWM presentation latency overlay in DirectX games.", Category = TweakCategory.Gaming, Risk = TweakRisk.Safe },

            // PERFORMANCE
            new Tweak { Id = "ultimate_perf", Name = "Ultimate Performance Plan", Description = "Removes all power throttling features for raw CPU frequency output.", Category = TweakCategory.Performance, Risk = TweakRisk.Safe },
            new Tweak { Id = "cpu_core_parking", Name = "Disable CPU Core Parking", Description = "Forces all CPU logical cores to remain unparked and ready at max speed.", Category = TweakCategory.Performance, Risk = TweakRisk.Advanced },

            // INPUT
            new Tweak { Id = "mouse_accel", Name = "Disable Mouse Acceleration", Description = "Enforces linear 1:1 raw hardware cursor precision.", Category = TweakCategory.Input, Risk = TweakRisk.Safe },
            new Tweak { Id = "keyboard_delay", Name = "Optimize Key Repeat Rate", Description = "Lowers repeat delay to 0 for instant key press response.", Category = TweakCategory.Input, Risk = TweakRisk.Safe },

            // NETWORK
            new Tweak { Id = "network_throttling", Name = "Disable Network Throttling", Description = "Disables Windows network throttling index to minimize in-game packet latency.", Category = TweakCategory.Network, Risk = TweakRisk.Advanced },
            new Tweak { Id = "nagle_algorithm", Name = "Disable Nagle's Algorithm", Description = "Sends TCP packets instantly without queuing buffer delays.", Category = TweakCategory.Network, Risk = TweakRisk.Advanced },

            // WINDOWS & DEBLOAT
            new Tweak { Id = "telemetry", Name = "Disable Windows Telemetry", Description = "Stops background diagnostic tracking services and data logging.", Category = TweakCategory.Windows, Risk = TweakRisk.Safe },
            new Tweak { Id = "disable_cortana", Name = "Purge Cortana Background Task", Description = "Prevents Cortana service memory leaks and active CPU usage.", Category = TweakCategory.Debloat, Risk = TweakRisk.Safe }
        };
    }

    private void CreateMainLayout()
    {
        _mainContainer = new DoubleBufferedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = ObsidianBg
        };

        Controls.Add(_mainContainer);
    }

    private void CreateNavbar()
    {
        _navbar = new DoubleBufferedPanel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = Color.FromArgb(15, 13, 22),
            Padding = new Padding(20, 0, 20, 0)
        };

        _mainContainer.Controls.Add(_navbar);

        _activeIndicator = new Panel
        {
            Height = 3,
            BackColor = NeonPurple,
            Visible = false
        };

        _navbar.Controls.Add(_activeIndicator);

        CreateBranding();
        CreateNavigationButtons();
        CreateSearchBox();
        CreateSettingsButton();
    }

    private void CreateBranding()
    {
        var brandPanel = new Panel
        {
            Width = 220,
            Height = 45,
            Location = new Point(20, 12),
            BackColor = Color.Transparent
        };

        var logoBox = new PictureBox
        {
            Size = new Size(40, 40),
            Location = new Point(0, 2),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };

        string downloadsPath = @"c:\Users\chris\Downloads\Klax.png";
        string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Klax.png");

        if (File.Exists(localPath)) logoBox.Image = Image.FromFile(localPath);
        else if (File.Exists(downloadsPath)) logoBox.Image = Image.FromFile(downloadsPath);
        else
        {
            Bitmap fallbackLogo = new Bitmap(40, 40);
            using (Graphics g = Graphics.FromImage(fallbackLogo))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var p = new Pen(NeonPurple, 3);
                g.DrawLine(p, 6, 6, 18, 20);
                g.DrawLine(p, 18, 20, 6, 34);
                g.DrawLine(p, 22, 6, 34, 34);
            }
            logoBox.Image = fallbackLogo;
        }

        var novaLabel = new Label
        {
            Text = "KLAX",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = TextWhite,
            AutoSize = true,
            Location = new Point(48, 0)
        };

        var tweakerLabel = new Label
        {
            Text = "TWEAKS",
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = NeonPurple,
            AutoSize = true,
            Location = new Point(50, 24)
        };

        brandPanel.Controls.Add(logoBox);
        brandPanel.Controls.Add(novaLabel);
        brandPanel.Controls.Add(tweakerLabel);
        _navbar.Controls.Add(brandPanel);
    }

    private void CreateNavigationButtons()
    {
        var navItems = new[] { "Dashboard", "Tweaks", "Settings", "Discord" };
        int startX = 250;
        int buttonWidth = 100;
        int spacing = 10;

        for (int i = 0; i < navItems.Length; i++)
        {
            var currentItem = navItems[i];
            var button = new Button
            {
                Text = currentItem,
                Width = buttonWidth,
                Height = 40,
                Location = new Point(startX + (i * (buttonWidth + spacing)), 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = TextSubtle,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Tag = currentItem
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.Transparent;

            button.Click += (_, _) =>
            {
                if (currentItem == "Discord")
                {
                    OpenCommunityInvite();
                    return;
                }

                SelectNavigationButton(button);
                NavigateTo(currentItem);
            };

            button.MouseEnter += (_, _) => { if (button.ForeColor != NeonPurple) button.ForeColor = TextWhite; };
            button.MouseLeave += (_, _) => { if (button.ForeColor != NeonPurple) button.ForeColor = TextSubtle; };

            _navButtons.Add(button);
            _navbar.Controls.Add(button);
        }

        SelectNavigationButton(_navButtons[0]);
    }

    private void OpenCommunityInvite()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = CommunityInviteUrl,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open external link: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CreateSearchBox()
    {
        _searchBox = new TextBox
        {
            Width = 220,
            Height = 32,
            Location = new Point(_navbar.ClientSize.Width - 280, 20),
            BackColor = GlassCardBg,
            ForeColor = TextWhite,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "🔍 Search tweaks...",
            Font = new Font("Segoe UI", 9.5f),
            Visible = false
        };

        _searchBox.TextChanged += (_, _) => RefreshTweaks();
        _navbar.Controls.Add(_searchBox);
        _navbar.Resize += (_, _) => _searchBox.Location = new Point(_navbar.ClientSize.Width - 280, 20);
    }

    private void CreateSettingsButton()
    {
        _settingsButton = new Button
        {
            Text = "⚙",
            Width = 38,
            Height = 38,
            Location = new Point(_navbar.ClientSize.Width - 45, 16),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = TextSubtle,
            Font = new Font("Segoe UI", 14),
            Cursor = Cursors.Hand
        };

        _settingsButton.FlatAppearance.BorderSize = 0;
        _settingsButton.Click += (_, _) =>
        {
            var settingsBtn = _navButtons.FirstOrDefault(b => (string?)b.Tag == "Settings");
            if (settingsBtn != null) SelectNavigationButton(settingsBtn);
            NavigateTo("Settings");
        };

        _settingsButton.MouseEnter += (_, _) => _settingsButton.ForeColor = NeonPurple;
        _settingsButton.MouseLeave += (_, _) => _settingsButton.ForeColor = TextSubtle;

        _navbar.Controls.Add(_settingsButton);
        _navbar.Resize += (_, _) => _settingsButton.Location = new Point(_navbar.ClientSize.Width - 45, 16);
    }

    private void CreateContentArea()
    {
        _content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(30)
        };

        _mainContainer.Controls.Add(_content);

        _body = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0)
        };

        _content.Controls.Add(_body);
        _body.Resize += (_, _) => ResizeCards();
    }

    private void SelectNavigationButton(Button selected)
    {
        foreach (var button in _navButtons)
        {
            bool isActive = button == selected;
            button.ForeColor = isActive ? NeonPurple : TextSubtle;
        }

        if (selected != null)
        {
            _activeIndicator.Visible = true;
            _targetIndicatorX = selected.Location.X;
            _targetIndicatorWidth = selected.Width;
            _activeIndicator.BringToFront();
        }
    }

    private void NavigateTo(string destination)
    {
        switch (destination)
        {
            case "Dashboard": ShowDashboard(); break;
            case "Tweaks": ShowTweaks(); break;
            case "Settings": ShowSettings(); break;
            default: ShowDashboard(); break;
        }
    }

    private void ShowDashboard()
    {
        _currentPage = "Dashboard";
        _currentCategory = null;
        _searchBox.Visible = false;
        ClearBody();

        _body.Controls.Add(CreateWelcomeSection());
        _body.Controls.Add(CreateHeroCard());
        _body.Controls.Add(CreateStatisticsPanel());
        _body.Controls.Add(CreateQuickActionsPanel());
    }

    private Panel CreateWelcomeSection()
    {
        var panel = new Panel
        {
            Width = GetContentWidth(),
            Height = 75,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 15)
        };

        var titleLabel = new Label { Text = "Welcome to Klax Tweaks", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = TextWhite, AutoSize = true, Location = new Point(0, 0) };
        var subtitleLabel = new Label { Text = "Supercharge your operating system with professional grade performance tweaks.", Font = new Font("Segoe UI", 9.5f), ForeColor = TextSubtle, AutoSize = true, Location = new Point(2, 40) };

        panel.Controls.Add(titleLabel);
        panel.Controls.Add(subtitleLabel);
        return panel;
    }

    private DarkPurpleCard CreateHeroCard()
    {
        var card = new DarkPurpleCard
        {
            Width = GetContentWidth(),
            Height = 130,
            CornerRadius = 14,
            Margin = new Padding(0, 0, 0, 20)
        };

        var titleLabel = new Label { Text = "KLAX ENGINE READY", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = NeonPurple, AutoSize = true, Location = new Point(25, 20) };
        var subtitleLabel = new Label { Text = "Latency reduction, system debloating, and power plan optimizations uninhibited.", Font = new Font("Segoe UI", 9.5f), ForeColor = TextWhite, AutoSize = true, Location = new Point(25, 52) };

        var exploreButton = new Button
        {
            Text = "Launch Tweaks ➔",
            Width = 160,
            Height = 36,
            Location = new Point(25, 80),
            FlatStyle = FlatStyle.Flat,
            BackColor = ElectricPurple,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        exploreButton.FlatAppearance.BorderSize = 0;

        exploreButton.Click += (_, _) =>
        {
            var tweaksNavBtn = _navButtons.FirstOrDefault(b => (string?)b.Tag == "Tweaks");
            if (tweaksNavBtn != null) SelectNavigationButton(tweaksNavBtn);
            NavigateTo("Tweaks");
        };

        card.Controls.Add(titleLabel);
        card.Controls.Add(subtitleLabel);
        card.Controls.Add(exploreButton);
        return card;
    }

    private Panel CreateStatisticsPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Width = GetContentWidth(),
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 20)
        };

        panel.Controls.Add(CreateStatCard("TOTAL TWEAKS", _tweaks.Count.ToString(), "Available optimizations", NeonPurple));
        panel.Controls.Add(CreateStatCard("CATEGORIES", "6", "Optimization modules", NeonPurple));
        panel.Controls.Add(CreateStatCard("ACTIVE", _tweaks.Count(t => t.Applied).ToString(), "Applied tweaks", NeonPurple));
        panel.Controls.Add(CreateStatCard("SYSTEM STATUS", "OPTIMIZED", "System running clear", Color.MediumSpringGreen));

        return panel;
    }

    private DarkPurpleCard CreateStatCard(string title, string value, string description, Color accent)
    {
        var card = new DarkPurpleCard
        {
            Width = 235,
            Height = 100,
            CornerRadius = 12,
            Margin = new Padding(0, 0, 15, 15)
        };

        var titleLabel = new Label { Text = title, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = TextDarkMuted, AutoSize = true, Location = new Point(18, 12) };
        var valueLabel = new Label { Text = value, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(18, 30) };
        var descLabel = new Label { Text = description, Font = new Font("Segoe UI", 8.5f), ForeColor = TextSubtle, AutoSize = true, Location = new Point(18, 68) };

        card.Controls.Add(titleLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(descLabel);
        return card;
    }

    private Panel CreateQuickActionsPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Width = GetContentWidth(),
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 20)
        };

        panel.Controls.Add(CreateQuickActionCard("Gaming", "⚡", "Maximize FPS & frame delivery"));
        panel.Controls.Add(CreateQuickActionCard("Performance", "🚀", "Accelerate CPU thread scheduling"));
        panel.Controls.Add(CreateQuickActionCard("Debloat", "✦", "Purge background OS bloatware"));
        panel.Controls.Add(CreateQuickActionCard("Network", "🌐", "Low latency TCP/IP stack tweaks"));
        panel.Controls.Add(CreateQuickActionCard("Input", "⌨", "Zero input delay response"));
        panel.Controls.Add(CreateQuickActionCard("Windows", "❖", "Custom OS telemetry rules"));

        return panel;
    }

    private DarkPurpleCard CreateQuickActionCard(string title, string icon, string description)
    {
        var card = new DarkPurpleCard
        {
            Width = 240,
            Height = 85,
            CornerRadius = 12,
            Margin = new Padding(0, 0, 15, 15),
            Cursor = Cursors.Hand
        };

        var iconLabel = new Label { Text = icon, Font = new Font("Segoe UI", 14), ForeColor = NeonPurple, AutoSize = true, Location = new Point(15, 15), Cursor = Cursors.Hand };
        var titleLabel = new Label { Text = title, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = TextWhite, AutoSize = true, Location = new Point(48, 15), Cursor = Cursors.Hand };
        var descLabel = new Label { Text = description, Font = new Font("Segoe UI", 8.5f), ForeColor = TextSubtle, AutoSize = true, Location = new Point(15, 50), Cursor = Cursors.Hand };

        card.Controls.Add(iconLabel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(descLabel);

        EventHandler onClick = (_, _) => ShowCategory(title);

        card.Click += onClick;
        iconLabel.Click += onClick;
        titleLabel.Click += onClick;
        descLabel.Click += onClick;

        return card;
    }

    private void ShowTweaks()
    {
        _currentPage = "Tweaks";
        _searchBox.Visible = true;
        ClearBody();

        _body.Controls.Add(CreateTweaksHeader());
        _body.Controls.Add(CreateFiltersPanel());
        RefreshTweaks();
    }

    private Panel CreateTweaksHeader()
    {
        var panel = new Panel
        {
            Width = GetContentWidth(),
            Height = 75,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 15)
        };

        var titleLabel = new Label { Text = "Optimization Tweaks", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = TextWhite, AutoSize = true, Location = new Point(0, 0) };
        var descLabel = new Label { Text = "Enable or disable system tweaks with automatic state saving.", Font = new Font("Segoe UI", 9.5f), ForeColor = TextSubtle, AutoSize = true, Location = new Point(2, 40) };

        panel.Controls.Add(titleLabel);
        panel.Controls.Add(descLabel);
        return panel;
    }

    private Panel CreateFiltersPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Width = GetContentWidth(),
            Height = 45,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 20)
        };

        var categories = new[] { "All", "Gaming", "Performance", "Input", "Network", "Windows", "Debloat" };
        foreach (var cat in categories)
        {
            var button = CreateFilterButton(cat, _currentCategory ?? "All");
            panel.Controls.Add(button);
        }

        return panel;
    }

    private Button CreateFilterButton(string text, string currentFilter)
    {
        bool isSelected = text == currentFilter;
        var button = new Button
        {
            Text = text,
            Width = 95,
            Height = 32,
            FlatStyle = FlatStyle.Flat,
            BackColor = isSelected ? ElectricPurple : GlassCardBg,
            ForeColor = isSelected ? Color.White : TextSubtle,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) =>
        {
            _currentCategory = text == "All" ? null : text;
            RefreshFilters();
            RefreshTweaks();
        };

        return button;
    }

    private void RefreshFilters()
    {
        var filtersPanel = _body.Controls.OfType<FlowLayoutPanel>().FirstOrDefault(p => p.Height == 45);
        if (filtersPanel != null)
        {
            _body.Controls.Remove(filtersPanel);
            _body.Controls.Add(CreateFiltersPanel());
            _body.Controls.SetChildIndex(_body.Controls.OfType<FlowLayoutPanel>().Last(), 1);
        }
    }

    private void RefreshTweaks()
    {
        if (_currentPage != "Tweaks") return;

        _body.SuspendLayout();
        try
        {
            while (_body.Controls.Count > 2)
            {
                _body.Controls.RemoveAt(2);
            }

            var search = _searchBox.Text.Trim();
            var tweaks = _tweaks
                .Where(t => _currentCategory == null || t.Category.ToString().Equals(_currentCategory, StringComparison.OrdinalIgnoreCase))
                .Where(t => string.IsNullOrWhiteSpace(search) ||
                           t.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                           t.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var tweak in tweaks)
            {
                _body.Controls.Add(CreateTweakCard(tweak));
            }
        }
        finally
        {
            _body.ResumeLayout();
        }
    }

    private DarkPurpleCard CreateTweakCard(Tweak tweak)
    {
        var card = new DarkPurpleCard
        {
            Width = GetContentWidth(),
            Height = 85,
            CornerRadius = 12,
            Margin = new Padding(0, 0, 0, 12)
        };

        var nameLabel = new Label { Text = tweak.Name, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = TextWhite, AutoSize = true, Location = new Point(20, 16) };
        var descLabel = new Label { Text = tweak.Description, Font = new Font("Segoe UI", 8.5f), ForeColor = TextSubtle, AutoSize = false, Width = card.Width - 180, Height = 32, Location = new Point(20, 42) };

        var toggleSwitch = new ModernToggle
        {
            IsChecked = tweak.Applied,
            Location = new Point(card.Width - 80, 26)
        };

        toggleSwitch.CheckedChanged += (_, _) =>
        {
            if (toggleSwitch.IsChecked) ApplyTweak(tweak);
            else RestoreTweak(tweak);
        };

        card.Controls.Add(nameLabel);
        card.Controls.Add(descLabel);
        card.Controls.Add(toggleSwitch);

        return card;
    }

    private void ShowCategory(string category)
    {
        _currentCategory = category;

        var tweaksNavBtn = _navButtons.FirstOrDefault(b => (string?)b.Tag == "Tweaks");
        if (tweaksNavBtn != null) SelectNavigationButton(tweaksNavBtn);

        ShowTweaks();
    }

    private void ShowSettings()
    {
        _currentPage = "Settings";
        _searchBox.Visible = false;
        ClearBody();

        var header = new Panel
        {
            Width = GetContentWidth(),
            Height = 75,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 15)
        };

        var titleLabel = new Label { Text = "Settings & Safety", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = TextWhite, AutoSize = true, Location = new Point(0, 0) };
        var descLabel = new Label { Text = "Manage global system safety flags and preferences.", Font = new Font("Segoe UI", 9.5f), ForeColor = TextSubtle, AutoSize = true, Location = new Point(2, 40) };

        header.Controls.Add(titleLabel);
        header.Controls.Add(descLabel);
        _body.Controls.Add(header);

        var card = new DarkPurpleCard
        {
            Width = GetContentWidth(),
            Height = 160,
            CornerRadius = 12,
            Margin = new Padding(0, 0, 0, 15)
        };

        var autoRestoreCheck = new CheckBox
        {
            Text = "Create System Restore point automatically before executing tweaks",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = TextWhite,
            AutoSize = true,
            Location = new Point(25, 25),
            Checked = true
        };

        autoRestoreCheck.CheckedChanged += (_, _) => _settings.Save();

        var discordBtn = new Button
        {
            Text = "Join Community",
            Width = 180,
            Height = 38,
            Location = new Point(25, 75),
            FlatStyle = FlatStyle.Flat,
            BackColor = ElectricPurple,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        discordBtn.FlatAppearance.BorderSize = 0;
        discordBtn.Click += (_, _) => OpenCommunityInvite();

        card.Controls.Add(autoRestoreCheck);
        card.Controls.Add(discordBtn);
        _body.Controls.Add(card);
    }

    private void ApplyTweak(Tweak tweak)
    {
        var result = tweak.Apply();
        if (result.Success) ShowToast("Tweak Activated", $"{tweak.Name} successfully applied.");
        RefreshTweaks();
    }

    private void RestoreTweak(Tweak tweak)
    {
        var result = tweak.Restore();
        if (result.Success) ShowToast("Tweak Restored", $"{tweak.Name} reverted to default.");
        RefreshTweaks();
    }

    private void ShowToast(string title, string message, ToastType type = ToastType.Success)
    {
        var toast = new ToastNotification
        {
            Title = title,
            Message = message,
            Type = type,
            Duration = 3000
        };
        toast.Show(this);
    }

    private int GetContentWidth() => Math.Max(600, _body.ClientSize.Width - 20);

    private void ClearBody()
    {
        _body.SuspendLayout();
        try { _body.Controls.Clear(); }
        finally { _body.ResumeLayout(); }
    }

    private void ResizeCards()
    {
        int width = GetContentWidth();

        foreach (Control control in _body.Controls)
        {
            if (control is DarkPurpleCard card)
            {
                card.Width = width;
                foreach (Control child in card.Controls)
                {
                    if (child is ModernToggle toggle)
                    {
                        toggle.Location = new Point(width - 80, toggle.Location.Y);
                    }
                }
            }
            else if (control is Panel panel && panel.Height <= 85)
            {
                panel.Width = width;
            }
        }
    }

    private void ApplySettings()
    {
        BackColor = ObsidianBg;
        ForeColor = TextWhite;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _settings.Save();
        _renderTimer.Stop();
        base.OnFormClosing(e);
    }
}

// ==========================================
// CUSTOM UI CONTROLS FOR PURPLE REDESIGN
// ==========================================

public class DarkPurpleCard : Panel
{
    public int CornerRadius { get; set; } = 12;

    public DarkPurpleCard()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using GraphicsPath path = GetRoundedPath(rect, CornerRadius);
        
        using (SolidBrush bgBrush = new SolidBrush(MainForm.GlassCardBg))
        {
            g.FillPath(bgBrush, path);
        }

        using (Pen borderPen = new Pen(MainForm.GlassBorder, 1))
        {
            g.DrawPath(borderPen, path);
        }
    }

    private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public class ModernToggle : Control
{
    private bool _isChecked;
    public event EventHandler? CheckedChanged;

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (_isChecked != value)
            {
                _isChecked = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public ModernToggle()
    {
        Size = new Size(50, 26);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        IsChecked = !IsChecked;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using GraphicsPath path = GetCapsulePath(rect);

        Color trackColor = IsChecked ? MainForm.ElectricPurple : Color.FromArgb(40, 36, 56);
        using (SolidBrush fillBrush = new SolidBrush(trackColor))
        {
            g.FillPath(fillBrush, path);
        }

        int thumbSize = Height - 6;
        int thumbX = IsChecked ? Width - thumbSize - 3 : 3;
        Rectangle thumbRect = new Rectangle(thumbX, 3, thumbSize, thumbSize);

        using (SolidBrush thumbBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(thumbBrush, thumbRect);
        }
    }

    private GraphicsPath GetCapsulePath(Rectangle rect)
    {
        GraphicsPath path = new GraphicsPath();
        int diameter = rect.Height;
        path.AddArc(rect.X, rect.Y, diameter, diameter, 90, 180);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 180);
        path.CloseFigure();
        return path;
    }
}

public class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        UpdateStyles();
    }
}