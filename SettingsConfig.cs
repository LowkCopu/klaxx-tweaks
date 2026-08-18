using System.Text.Json;

namespace KlaxTweaker.Models;

public class SettingsConfig
{
    public string Theme { get; set; } = "Dark";
    public string AccentColor { get; set; } = "Purple";
    public bool AnimationsEnabled { get; set; } = true;
    public int AnimationSpeed { get; set; } = 1; // 0=Slow, 1=Normal, 2=Fast
    public bool ReduceMotion { get; set; } = false;
    public int UIScale { get; set; } = 100;
    public bool CompactMode { get; set; } = false;
    public bool ShowIcons { get; set; } = true;
    public bool ShowDescriptions { get; set; } = true;
    public bool HoverEffects { get; set; } = true;
    public bool GlowEffects { get; set; } = true;
    public bool CardAnimations { get; set; } = true;
    public bool StartWithWindows { get; set; } = false;
    public bool ConfirmAdvancedTweaks { get; set; } = true;
    public bool CreateRestorePointBeforeTweaks { get; set; } = true;
    public bool ShowSuccessNotifications { get; set; } = true;
    public bool ShowErrorNotifications { get; set; } = true;
    public bool ShowWarningNotifications { get; set; } = true;
    public bool ShowRestorePointNotifications { get; set; } = true;
    public bool ShowTweakCompletionNotifications { get; set; } = true;
    public int ToastDuration { get; set; } = 1; // 0=Short, 1=Normal, 2=Long
    public bool ShowDiscordButton { get; set; } = true;
    public bool DiscordRichPresence { get; set; } = false;
    public bool EnableDetailedLogging { get; set; } = false;
    public bool DeveloperMode { get; set; } = false;

    private static readonly string ConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KlaxTweaker",
        "settings.json"
    );

    public static SettingsConfig Load()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            
            if (File.Exists(ConfigPath))
            {
                var json = File.ReadAllText(ConfigPath);
                return JsonSerializer.Deserialize<SettingsConfig>(json) ?? new SettingsConfig();
            }
        }
        catch
        {
            // Return default if loading fails
        }
        
        return new SettingsConfig();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            File.WriteAllText(ConfigPath, json);
        }
        catch
        {
            // Silent fail for save errors
        }
    }
}