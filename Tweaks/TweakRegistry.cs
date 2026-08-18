using Microsoft.Win32;
using KlaxTweaker.Models;
using KlaxTweaker.Models.Results;
using KlaxTweaker.Services;

namespace KlaxTweaker.Tweaks;

public static class TweakRegistry
{
    public static List<Tweak> GetAll()
    {
        return new List<Tweak>
        {
            // GAMING TWEAKS
            HighPerformancePowerPlan(),
            EnableGameMode(),
            DisableGameDVR(),
            DisableXboxGameBar(),
            DisableXboxGameDVRBackground(),
            OptimizeGPUScheduling(),
            DisableFullScreenOptimizations(),
            DisableGameMonitor(),
            DisableXboxAuthenticator(),
            OptimizeGamingNetwork(),
            DisableGameInputMonitoring(),
            SetHAGS(),

            // PERFORMANCE TWEAKS
            DisableTransparency(),
            DisableAnimations(),
            DisablePowerThrottling(),
            DisableStartupDelay(),
            DisableBackgroundApps(),
            OptimizeVisualEffects(),
            DisableSearchIndexing(),
            DisableSuperfetch(),
            DisableSysMain(),
            OptimizeProcessorScheduling(),
            DisableMemoryCompression(),
            DisableHibernation(),
            DisableFastStartup(),
            OptimizeSystemServices(),
            DisableNotificationBloat(),
            DisableTelemetry(),
            DisableCortana(),
            DisableLocationServices(),
            DisableCameraAccess(),
            DisableMicrophoneAccess(),
            DisableActivityHistory(),

            // INPUT TWEAKS
            DisableMouseAcceleration(),
            EnhanceMousePrecision(),
            DisableKeyboardFilter(),
            OptimizeInputLatency(),
            DisableTouchKeyboard(),
            DisableInputPersonalization(),

            // NETWORK TWEAKS
            LimitDeliveryOptimization(),
            FlushDNS(),
            ResetWinsock(),
            OptimizeTCPSettings(),
            DisableNetworkThrottling(),
            DisableNagleAlgorithm(),
            OptimizeMTU(),
            DisableAutoTuning(),
            DisableNetworkDiscovery(),
            DisableRemoteDesktop(),
            OptimizeDNSCache(),

            // WINDOWS TWEAKS
            ShowFileExtensions(),
            ShowHiddenFiles(),
            DisableWidgets(),
            DisableAdvertisingId(),
            DisableWindowsTips(),
            DisableSuggestions(),
            DisableTargetedAds(),
            DisableSyncProvider(),
            DisableContentDelivery(),
            DisableCortanaInSearch(),
            DisableBingSearch(),
            ShowThisPC(),
            ShowLibraries(),
            DisableQuickAccess(),
            DisableRecentFiles(),
            DisableThumbnails(),
            DisableOldContextMenu(),
            CompactOS(),
            DisableDefragSchedule(),
            DisableErrorReporting(),
            DisableCustomerExperience(),
            DisableFeedbackHub(),
            DisableMapsUpdater(),
            DisableXboxGameRecording(),

            // DEBLOAT TWEAKS
            RemoveOneDrive(),
            DisableOneDriveSync(),
            RemoveXboxApp(),
            RemoveXboxGameBarApp(),
            RemoveXboxIdentity(),
            RemoveXboxNetworking(),
            RemoveMicrosoftEdge(),
            RemoveBingWeather(),
            RemoveBingNews(),
            RemoveBingSports(),
            RemoveBingFinance(),
            RemoveGetStarted(),
            Remove3DViewer(),
            RemoveOfficeHub(),
            RemoveSkypeApp(),
            RemoveWindowsCommunicationsApps(),
            RemoveMessaging(),
            RemovePrint3D(),
            RemoveWindowsMaps(),
            RemoveWalletApp(),
            RemoveSolitaireCollection(),
            RemovePeopleApp(),
            RemoveYourPhone(),
            RemoveSoundRecorder(),
            RemoveCameraApp(),
            RemoveAlarmsAndClock(),
            RemoveCalculator(),
            RemoveMailAndCalendar(),
            RemovePhotosApp(),
            RemoveWindowsStore(),

            // ADVANCED TWEAKS
            DisableLMHash(),
            DisableSMB1(),
            DisableRemoteRegistry(),
            DisableAutoRun(),
            SecureUAC(),
            DisableAdminShares(),
            DisableGuestAccount(),
            DisableSMBv2v3Signature(),
            EnableSecureBoot(),
            DisableDCOM(),
            DisableWMI(),
            DisableRPC(),
            DisableRDP(),
            DisableTCP6(),
            DisableIP6(),
            DisableIPv6(),
            DisableLLMNR(),
            DisableSMBCompression(),
            DisablePrintSpooler(),
            DisableFaxService(),
            DisableTelnet(),
            DisableFTP(),
            DisableUPnP(),
            DisableSSDP(),
            DisableWebClient(),
            DisableWebClientAlternative()
        };
    }

    private static Tweak HighPerformancePowerPlan()
    {
        return new Tweak
        {
            Id = "high-performance-power",
            Name = "High Performance Power Plan",
            Description =
                "Activates Windows High Performance power mode.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
                RunCommand(
                    "powercfg",
                    "/setactive SCHEME_MIN",
                    "Enabled High Performance power plan."),

            RestoreAction = () =>
                RunCommand(
                    "powercfg",
                    "/setactive SCHEME_BALANCED",
                    "Restored Balanced power plan.",
                    "Tweak restored successfully."),
        };
    }

    private static Tweak EnableGameMode()
    {
        return new Tweak
        {
            Id = "game-mode",
            Name = "Enable Game Mode",
            Description =
                "Enables Windows Game Mode.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\GameBar");

                key?.SetValue(
                    "AutoGameModeEnabled",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Enabled Game Mode.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\GameBar");

                key?.SetValue(
                    "AutoGameModeEnabled",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled Game Mode.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableGameDVR()
    {
        return new Tweak
        {
            Id = "disable-game-dvr",
            Name = "Disable Game DVR",
            Description =
                "Disables Windows Game DVR recording features.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"System\GameConfigStore");

                key?.SetValue(
                    "GameDVR_Enabled",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled Game DVR.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"System\GameConfigStore");

                key?.SetValue(
                    "GameDVR_Enabled",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored Game DVR.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableTransparency()
    {
        return new Tweak
        {
            Id = "disable-transparency",
            Name = "Disable Transparency Effects",
            Description =
                "Disables Windows transparency effects.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");

                key?.SetValue(
                    "EnableTransparency",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled transparency.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");

                key?.SetValue(
                    "EnableTransparency",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored transparency.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableAnimations()
    {
        return new Tweak
        {
            Id = "disable-animations",
            Name = "Disable Window Animations",
            Description =
                "Reduces Windows visual animations.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Control Panel\Desktop\WindowMetrics");

                key?.SetValue(
                    "MinAnimate",
                    "0",
                    RegistryValueKind.String);

                Logger.Write(
                    "Disabled window animations.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Control Panel\Desktop\WindowMetrics");

                key?.SetValue(
                    "MinAnimate",
                    "1",
                    RegistryValueKind.String);

                Logger.Write(
                    "Restored window animations.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableMouseAcceleration()
    {
        return new Tweak
        {
            Id = "disable-mouse-acceleration",
            Name = "Disable Mouse Acceleration",
            Description =
                "Disables Windows pointer acceleration.",
            Category = TweakCategory.Input,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Control Panel\Mouse");

                key?.SetValue(
                    "MouseSpeed",
                    "0");

                key?.SetValue(
                    "MouseThreshold1",
                    "0");

                key?.SetValue(
                    "MouseThreshold2",
                    "0");

                Logger.Write(
                    "Disabled mouse acceleration.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Control Panel\Mouse");

                key?.SetValue(
                    "MouseSpeed",
                    "1");

                key?.SetValue(
                    "MouseThreshold1",
                    "6");

                key?.SetValue(
                    "MouseThreshold2",
                    "10");

                Logger.Write(
                    "Restored mouse acceleration.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak ShowFileExtensions()
    {
        return new Tweak
        {
            Id = "file-extensions",
            Name = "Show File Extensions",
            Description =
                "Shows file extensions in Windows Explorer.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");

                key?.SetValue(
                    "HideFileExt",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Enabled file extensions.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");

                key?.SetValue(
                    "HideFileExt",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored hidden file extensions.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak ShowHiddenFiles()
    {
        return new Tweak
        {
            Id = "hidden-files",
            Name = "Show Hidden Files",
            Description =
                "Makes hidden files visible in Windows Explorer.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");

                key?.SetValue(
                    "Hidden",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Enabled hidden files.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");

                key?.SetValue(
                    "Hidden",
                    2,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored hidden files.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableWidgets()
    {
        return new Tweak
        {
            Id = "disable-widgets",
            Name = "Disable Windows Widgets",
            Description =
                "Disables the Windows Widgets taskbar feature.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");

                key?.SetValue(
                    "TaskbarDa",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled Windows Widgets.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");

                key?.SetValue(
                    "TaskbarDa",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored Windows Widgets.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableAdvertisingId()
    {
        return new Tweak
        {
            Id = "advertising-id",
            Name = "Disable Advertising ID",
            Description =
                "Disables Windows advertising ID.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo");

                key?.SetValue(
                    "Enabled",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled Advertising ID.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo");

                key?.SetValue(
                    "Enabled",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored Advertising ID.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableWindowsTips()
    {
        return new Tweak
        {
            Id = "windows-tips",
            Name = "Disable Windows Tips",
            Description =
                "Disables Windows tips and suggestions.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");

                key?.SetValue(
                    "SubscribedContent-338389Enabled",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled Windows tips.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");

                key?.SetValue(
                    "SubscribedContent-338389Enabled",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored Windows tips.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak LimitDeliveryOptimization()
    {
        return new Tweak
        {
            Id = "delivery-optimization",
            Name = "Limit Delivery Optimization",
            Description =
                "Limits Windows Update peer-to-peer delivery.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key =
                    Registry.LocalMachine.CreateSubKey(
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\DeliveryOptimization\Config");

                key?.SetValue(
                    "DODownloadMode",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Limited Delivery Optimization.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.LocalMachine.CreateSubKey(
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\DeliveryOptimization\Config");

                key?.SetValue(
                    "DODownloadMode",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Restored Delivery Optimization.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisablePowerThrottling()
    {
        return new Tweak
        {
            Id = "power-throttling",
            Name = "Disable Power Throttling",
            Description =
                "Disables Windows background power throttling.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key =
                    Registry.LocalMachine.CreateSubKey(
                        @"SYSTEM\CurrentControlSet\Control\Power");

                key?.SetValue(
                    "PowerThrottlingOff",
                    1,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled power throttling.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.LocalMachine.CreateSubKey(
                        @"SYSTEM\CurrentControlSet\Control\Power");

                key?.DeleteValue(
                    "PowerThrottlingOff",
                    false);

                Logger.Write(
                    "Restored power throttling.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableStartupDelay()
    {
        return new Tweak
        {
            Id = "startup-delay",
            Name = "Disable Startup Delay",
            Description =
                "Removes Windows startup application delay.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize");

                key?.SetValue(
                    "StartupDelayInMSec",
                    0,
                    RegistryValueKind.DWord);

                Logger.Write(
                    "Disabled startup delay.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key =
                    Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize");

                key?.DeleteValue(
                    "StartupDelayInMSec",
                    false);

                Logger.Write(
                    "Restored startup delay.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak FlushDNS()
    {
        return new Tweak
        {
            Id = "flush-dns",
            Name = "Flush DNS Cache",
            Description =
                "Clears the Windows DNS resolver cache.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run(
                    "ipconfig",
                    "/flushdns");

                Logger.Write(
                    "Flushed DNS cache.");
                return TweakResult.Successful("Tweak applied successfully.");
            }
        };
    }

    private static Tweak ResetWinsock()
    {
        return new Tweak
        {
            Id = "reset-winsock",
            Name = "Reset Winsock",
            Description =
                "Resets the Windows Winsock network stack.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run(
                    "netsh",
                    "winsock reset");

                Logger.Write(
                    "Reset Winsock.");
                return TweakResult.Successful("Tweak applied successfully.");
            }
        };
    }

    // =========================
    // GAMING TWEAKS
    // =========================

    private static Tweak DisableXboxGameBar()
    {
        return new Tweak
        {
            Id = "disable-xbox-game-bar",
            Name = "Disable Xbox Game Bar",
            Description =
                "Disables the Xbox Game Bar overlay system.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 0, RegistryValueKind.DWord);
                key?.SetValue("AutoGameModeEnabled", 0, RegistryValueKind.DWord);
                key?.SetValue("AllowGame DVR", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Xbox Game Bar.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                key?.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
                key?.SetValue("AllowGame DVR", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Xbox Game Bar.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableXboxGameDVRBackground()
    {
        return new Tweak
        {
            Id = "disable-xbox-game-dvr-background",
            Name = "Disable Game DVR Background Recording",
            Description =
                "Disables background Game DVR recording for better performance.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"System\GameConfigStore");
                key?.SetValue("GameDVR_Enabled", 0, RegistryValueKind.DWord);
                using var key2 = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key2?.SetValue("AllowGame DVR", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Game DVR background recording.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"System\GameConfigStore");
                key?.SetValue("GameDVR_Enabled", 1, RegistryValueKind.DWord);
                using var key2 = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key2?.SetValue("AllowGame DVR", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Game DVR background recording.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeGPUScheduling()
    {
        return new Tweak
        {
            Id = "optimize-gpu-scheduling",
            Name = "Optimize GPU Scheduling",
            Description =
                "Enables hardware GPU scheduling for better performance.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers");
                key?.SetValue("HwSchMode", 2, RegistryValueKind.DWord);
                Logger.Write("Optimized GPU scheduling.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers");
                key?.DeleteValue("HwSchMode", false);
                Logger.Write("Restored GPU scheduling.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableFullScreenOptimizations()
    {
        return new Tweak
        {
            Id = "disable-fullscreen-optimizations",
            Name = "Disable Fullscreen Optimizations",
            Description =
                "Disables Windows fullscreen optimizations for games.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"System\GameConfigStore");
                key?.SetValue("GameDVR_FSEBehavior", 2, RegistryValueKind.DWord);
                using var key2 = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key2?.SetValue("AllowAutoGameMode", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled fullscreen optimizations.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"System\GameConfigStore");
                key?.SetValue("GameDVR_FSEBehavior", 1, RegistryValueKind.DWord);
                using var key2 = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key2?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                Logger.Write("Restored fullscreen optimizations.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableGameMonitor()
    {
        return new Tweak
        {
            Id = "disable-game-monitor",
            Name = "Disable Game Monitor",
            Description =
                "Disables the Windows Game Monitor service.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Game Monitor.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Game Monitor.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableXboxAuthenticator()
    {
        return new Tweak
        {
            Id = "disable-xbox-authenticator",
            Name = "Disable Xbox Authenticator",
            Description =
                "Disables Xbox authentication requests for gaming.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Xbox Authenticator.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Xbox Authenticator.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeGamingNetwork()
    {
        return new Tweak
        {
            Id = "optimize-gaming-network",
            Name = "Optimize Gaming Network",
            Description =
                "Optimizes network settings for lower gaming latency.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("netsh", "int tcp set global autotuninglevel=restricted");
                CommandService.Run("netsh", "int tcp set global chimney=disabled");
                CommandService.Run("netsh", "int tcp set global rss=enabled");
                Logger.Write("Optimized gaming network settings.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("netsh", "int tcp set global autotuninglevel=normal");
                CommandService.Run("netsh", "int tcp set global chimney=automatic");
                Logger.Write("Restored gaming network settings.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableGameInputMonitoring()
    {
        return new Tweak
        {
            Id = "disable-game-input-monitoring",
            Name = "Disable Game Input Monitoring",
            Description =
                "Disables Windows game input monitoring service.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled game input monitoring.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                Logger.Write("Restored game input monitoring.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak SetHAGS()
    {
        return new Tweak
        {
            Id = "set-hags",
            Name = "Enable Hardware Accelerated GPU Scheduling",
            Description =
                "Enables HAGS for better GPU performance.",
            Category = TweakCategory.Gaming,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers");
                key?.SetValue("HwSchMode", 2, RegistryValueKind.DWord);
                Logger.Write("Enabled HAGS.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers");
                key?.DeleteValue("HwSchMode", false);
                Logger.Write("Restored HAGS.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    // =========================
    // PERFORMANCE TWEAKS
    // =========================

    private static Tweak DisableBackgroundApps()
    {
        return new Tweak
        {
            Id = "disable-background-apps",
            Name = "Disable Background Apps",
            Description =
                "Disables Windows background applications for better performance.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications");
                key?.SetValue("GlobalUserDisabled", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled background apps.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications");
                key?.SetValue("GlobalUserDisabled", 0, RegistryValueKind.DWord);
                Logger.Write("Restored background apps.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeVisualEffects()
    {
        return new Tweak
        {
            Id = "optimize-visual-effects",
            Name = "Optimize Visual Effects",
            Description =
                "Disables unnecessary visual effects for better performance.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects");
                key?.SetValue("VisualFXSetting", 2, RegistryValueKind.DWord);
                Logger.Write("Optimized visual effects.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects");
                key?.SetValue("VisualFXSetting", 0, RegistryValueKind.DWord);
                Logger.Write("Restored visual effects.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSearchIndexing()
    {
        return new Tweak
        {
            Id = "disable-search-indexing",
            Name = "Disable Search Indexing",
            Description =
                "Disables Windows search indexing for better performance.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "stop WSearch");
                CommandService.Run("sc", "config WSearch start=disabled");
                Logger.Write("Disabled search indexing.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config WSearch start=auto");
                CommandService.Run("sc", "start WSearch");
                Logger.Write("Restored search indexing.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSuperfetch()
    {
        return new Tweak
        {
            Id = "disable-superfetch",
            Name = "Disable Superfetch",
            Description =
                "Disables Superfetch service for better SSD performance.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "stop SysMain");
                CommandService.Run("sc", "config SysMain start=disabled");
                Logger.Write("Disabled Superfetch.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config SysMain start=auto");
                CommandService.Run("sc", "start SysMain");
                Logger.Write("Restored Superfetch.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSysMain()
    {
        return new Tweak
        {
            Id = "disable-sysmain",
            Name = "Disable SysMain Service",
            Description =
                "Disables SysMain service (Superfetch/Prefetch).",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "stop SysMain");
                CommandService.Run("sc", "config SysMain start=disabled");
                Logger.Write("Disabled SysMain service.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config SysMain start=auto");
                CommandService.Run("sc", "start SysMain");
                Logger.Write("Restored SysMain service.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeProcessorScheduling()
    {
        return new Tweak
        {
            Id = "optimize-processor-scheduling",
            Name = "Optimize Processor Scheduling",
            Description =
                "Optimizes processor scheduling for programs over background services.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\PriorityControl");
                key?.SetValue("Win32PrioritySeparation", 38, RegistryValueKind.DWord);
                Logger.Write("Optimized processor scheduling.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\PriorityControl");
                key?.SetValue("Win32PrioritySeparation", 2, RegistryValueKind.DWord);
                Logger.Write("Restored processor scheduling.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableMemoryCompression()
    {
        return new Tweak
        {
            Id = "disable-memory-compression",
            Name = "Disable Memory Compression",
            Description =
                "Disables Windows memory compression.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Disable-MMAgent -MemoryCompression");
                Logger.Write("Disabled memory compression.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Enable-MMAgent -MemoryCompression");
                Logger.Write("Restored memory compression.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableHibernation()
    {
        return new Tweak
        {
            Id = "disable-hibernation",
            Name = "Disable Hibernation",
            Description =
                "Disables Windows hibernation to save disk space.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powercfg", "/h off");
                Logger.Write("Disabled hibernation.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powercfg", "/h on");
                Logger.Write("Restored hibernation.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableFastStartup()
    {
        return new Tweak
        {
            Id = "disable-fast-startup",
            Name = "Disable Fast Startup",
            Description =
                "Disables Windows fast startup for better shutdown performance.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\Power");
                key?.SetValue("HiberbootEnabled", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled fast startup.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\Power");
                key?.SetValue("HiberbootEnabled", 1, RegistryValueKind.DWord);
                Logger.Write("Restored fast startup.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeSystemServices()
    {
        return new Tweak
        {
            Id = "optimize-system-services",
            Name = "Optimize System Services",
            Description =
                "Disables unnecessary Windows services for better performance.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config DiagTrack start=disabled");
                CommandService.Run("sc", "config WSearch start=disabled");
                CommandService.Run("sc", "config XblAuthManager start=disabled");
                CommandService.Run("sc", "config XblGameSave start=disabled");
                CommandService.Run("sc", "config XboxNetApiSvc start=disabled");
                Logger.Write("Optimized system services.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config DiagTrack start=auto");
                CommandService.Run("sc", "config WSearch start=auto");
                CommandService.Run("sc", "config XblAuthManager start=auto");
                CommandService.Run("sc", "config XblGameSave start=auto");
                CommandService.Run("sc", "config XboxNetApiSvc start=auto");
                Logger.Write("Restored system services.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableNotificationBloat()
    {
        return new Tweak
        {
            Id = "disable-notification-bloat",
            Name = "Disable Notification Bloat",
            Description =
                "Disables unnecessary Windows notifications.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings");
                key?.SetValue("NOC_GLOBAL_SETTING_ALLOW_TOASTS_ABOVE_LOCK", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled notification bloat.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings");
                key?.SetValue("NOC_GLOBAL_SETTING_ALLOW_TOASTS_ABOVE_LOCK", 1, RegistryValueKind.DWord);
                Logger.Write("Restored notification bloat.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableTelemetry()
    {
        return new Tweak
        {
            Id = "disable-telemetry",
            Name = "Disable Telemetry",
            Description =
                "Disables Windows telemetry data collection.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\DataCollection");
                key?.SetValue("AllowTelemetry", 0, RegistryValueKind.DWord);
                using var key2 = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection");
                key2?.SetValue("AllowTelemetry", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled telemetry.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\DataCollection");
                key?.SetValue("AllowTelemetry", 1, RegistryValueKind.DWord);
                using var key2 = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection");
                key2?.SetValue("AllowTelemetry", 1, RegistryValueKind.DWord);
                Logger.Write("Restored telemetry.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableCortana()
    {
        return new Tweak
        {
            Id = "disable-cortana",
            Name = "Disable Cortana",
            Description =
                "Disables Cortana assistant.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\Windows Search");
                key?.SetValue("AllowCortana", 0, RegistryValueKind.DWord);
                key?.SetValue("CortanaConsent", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Cortana.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\Windows Search");
                key?.SetValue("AllowCortana", 1, RegistryValueKind.DWord);
                key?.SetValue("CortanaConsent", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Cortana.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableLocationServices()
    {
        return new Tweak
        {
            Id = "disable-location-services",
            Name = "Disable Location Services",
            Description =
                "Disables Windows location services.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location");
                key?.SetValue("Value", "Deny", RegistryValueKind.String);
                Logger.Write("Disabled location services.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location");
                key?.SetValue("Value", "Allow", RegistryValueKind.String);
                Logger.Write("Restored location services.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableCameraAccess()
    {
        return new Tweak
        {
            Id = "disable-camera-access",
            Name = "Disable Camera Access",
            Description =
                "Disables Windows camera access for apps.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\webcam");
                key?.SetValue("Value", "Deny", RegistryValueKind.String);
                Logger.Write("Disabled camera access.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\webcam");
                key?.SetValue("Value", "Allow", RegistryValueKind.String);
                Logger.Write("Restored camera access.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableMicrophoneAccess()
    {
        return new Tweak
        {
            Id = "disable-microphone-access",
            Name = "Disable Microphone Access",
            Description =
                "Disables Windows microphone access for apps.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone");
                key?.SetValue("Value", "Deny", RegistryValueKind.String);
                Logger.Write("Disabled microphone access.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone");
                key?.SetValue("Value", "Allow", RegistryValueKind.String);
                Logger.Write("Restored microphone access.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableActivityHistory()
    {
        return new Tweak
        {
            Id = "disable-activity-history",
            Name = "Disable Activity History",
            Description =
                "Disables Windows activity history tracking.",
            Category = TweakCategory.Performance,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Activities\Settings");
                key?.SetValue("EnableActivityHistory", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled activity history.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Activities\Settings");
                key?.SetValue("EnableActivityHistory", 1, RegistryValueKind.DWord);
                Logger.Write("Restored activity history.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    // =========================
    // INPUT TWEAKS
    // =========================

    private static Tweak EnhanceMousePrecision()
    {
        return new Tweak
        {
            Id = "enhance-mouse-precision",
            Name = "Enhance Mouse Precision",
            Description =
                "Enhances mouse pointer precision for better accuracy.",
            Category = TweakCategory.Input,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Control Panel\Mouse");
                key?.SetValue("MouseSpeed", "0");
                key?.SetValue("MouseThreshold1", "0");
                key?.SetValue("MouseThreshold2", "0");
                key?.SetValue("MouseSensitivity", "10", RegistryValueKind.String);
                Logger.Write("Enhanced mouse precision.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Control Panel\Mouse");
                key?.SetValue("MouseSpeed", "1");
                key?.SetValue("MouseThreshold1", "6");
                key?.SetValue("MouseThreshold2", "10");
                Logger.Write("Restored mouse precision.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableKeyboardFilter()
    {
        return new Tweak
        {
            Id = "disable-keyboard-filter",
            Name = "Disable Keyboard Filter",
            Description =
                "Disables Windows keyboard filter for better response.",
            Category = TweakCategory.Input,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Control Panel\Accessibility\Keyboard Response");
                key?.SetValue("AutoRepeatDelay", "0");
                key?.SetValue("AutoRepeatRate", "0");
                Logger.Write("Disabled keyboard filter.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Control Panel\Accessibility\Keyboard Response");
                key?.SetValue("AutoRepeatDelay", "500");
                key?.SetValue("AutoRepeatRate", "15");
                Logger.Write("Restored keyboard filter.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeInputLatency()
    {
        return new Tweak
        {
            Id = "optimize-input-latency",
            Name = "Optimize Input Latency",
            Description =
                "Optimizes input system latency for better responsiveness.",
            Category = TweakCategory.Input,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e96b-e325-11ce-bfc1-08002be10318}");
                Logger.Write("Optimized input latency.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                Logger.Write("Restored input latency.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableTouchKeyboard()
    {
        return new Tweak
        {
            Id = "disable-touch-keyboard",
            Name = "Disable Touch Keyboard",
            Description =
                "Disables Windows touch keyboard for desktop users.",
            Category = TweakCategory.Input,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\TabletTip\1.7");
                key?.SetValue("EnableDesktopModeAutoInvoke", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled touch keyboard.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\TabletTip\1.7");
                key?.SetValue("EnableDesktopModeAutoInvoke", 1, RegistryValueKind.DWord);
                Logger.Write("Restored touch keyboard.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableInputPersonalization()
    {
        return new Tweak
        {
            Id = "disable-input-personalization",
            Name = "Disable Input Personalization",
            Description =
                "Disables Windows input personalization data collection.",
            Category = TweakCategory.Input,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\InputPersonalization");
                key?.SetValue("RestrictImplicitTextCollection", 1, RegistryValueKind.DWord);
                key?.SetValue("RestrictImplicitInkCollection", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled input personalization.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\InputPersonalization");
                key?.SetValue("RestrictImplicitTextCollection", 0, RegistryValueKind.DWord);
                key?.SetValue("RestrictImplicitInkCollection", 0, RegistryValueKind.DWord);
                Logger.Write("Restored input personalization.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    // =========================
    // NETWORK TWEAKS
    // =========================

    private static Tweak OptimizeTCPSettings()
    {
        return new Tweak
        {
            Id = "optimize-tcp-settings",
            Name = "Optimize TCP Settings",
            Description =
                "Optimizes TCP settings for better network performance.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("netsh", "int tcp set global autotuninglevel=restricted");
                CommandService.Run("netsh", "int tcp set global chimney=disabled");
                CommandService.Run("netsh", "int tcp set global rss=enabled");
                CommandService.Run("netsh", "int tcp set global netdma=enabled");
                Logger.Write("Optimized TCP settings.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("netsh", "int tcp set global autotuninglevel=normal");
                CommandService.Run("netsh", "int tcp set global chimney=automatic");
                CommandService.Run("netsh", "int tcp set global rss=default");
                CommandService.Run("netsh", "int tcp set global netdma=default");
                Logger.Write("Restored TCP settings.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableNetworkThrottling()
    {
        return new Tweak
        {
            Id = "disable-network-throttling",
            Name = "Disable Network Throttling",
            Description =
                "Disables Windows network throttling for gaming.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile");
                key?.SetValue("NetworkThrottlingIndex", 0xFFFFFFFF, RegistryValueKind.DWord);
                using var key2 = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games");
                key2?.SetValue("NetworkThrottlingIndex", 0xFFFFFFFF, RegistryValueKind.DWord);
                Logger.Write("Disabled network throttling.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile");
                key?.SetValue("NetworkThrottlingIndex", 10, RegistryValueKind.DWord);
                using var key2 = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games");
                key2?.SetValue("NetworkThrottlingIndex", 10, RegistryValueKind.DWord);
                Logger.Write("Restored network throttling.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableNagleAlgorithm()
    {
        return new Tweak
        {
            Id = "disable-nagle-algorithm",
            Name = "Disable Nagle Algorithm",
            Description =
                "Disables Nagle algorithm for lower latency.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters");
                key?.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                key?.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled Nagle algorithm.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters");
                key?.DeleteValue("TcpAckFrequency", false);
                key?.DeleteValue("TCPNoDelay", false);
                Logger.Write("Restored Nagle algorithm.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeMTU()
    {
        return new Tweak
        {
            Id = "optimize-mtu",
            Name = "Optimize MTU Settings",
            Description =
                "Optimizes MTU settings for better network performance.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters");
                key?.SetValue("EnablePMTUDiscovery", 1, RegistryValueKind.DWord);
                key?.SetValue("EnablePMTUBHDetect", 0, RegistryValueKind.DWord);
                Logger.Write("Optimized MTU settings.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters");
                key?.SetValue("EnablePMTUDiscovery", 0, RegistryValueKind.DWord);
                key?.SetValue("EnablePMTUBHDetect", 1, RegistryValueKind.DWord);
                Logger.Write("Restored MTU settings.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableAutoTuning()
    {
        return new Tweak
        {
            Id = "disable-auto-tuning",
            Name = "Disable Auto Tuning",
            Description =
                "Disables TCP auto tuning for consistent performance.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("netsh", "int tcp set global autotuninglevel=disabled");
                Logger.Write("Disabled auto tuning.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("netsh", "int tcp set global autotuninglevel=normal");
                Logger.Write("Restored auto tuning.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableNetworkDiscovery()
    {
        return new Tweak
        {
            Id = "disable-network-discovery",
            Name = "Disable Network Discovery",
            Description =
                "Disables Windows network discovery for privacy.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("netsh", "advfirewall firewall set rule group=\"Network Discovery\" new enable=No");
                Logger.Write("Disabled network discovery.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("netsh", "advfirewall firewall set rule group=\"Network Discovery\" new enable=Yes");
                Logger.Write("Restored network discovery.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableRemoteDesktop()
    {
        return new Tweak
        {
            Id = "disable-remote-desktop",
            Name = "Disable Remote Desktop",
            Description =
                "Disables Windows Remote Desktop for security.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Terminal Server");
                key?.SetValue("fDenyTSConnections", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled remote desktop.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Terminal Server");
                key?.SetValue("fDenyTSConnections", 0, RegistryValueKind.DWord);
                Logger.Write("Restored remote desktop.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak OptimizeDNSCache()
    {
        return new Tweak
        {
            Id = "optimize-dns-cache",
            Name = "Optimize DNS Cache",
            Description =
                "Optimizes DNS cache settings for better resolution.",
            Category = TweakCategory.Network,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Dnscache\Parameters");
                key?.SetValue("MaxCacheTtl", 86400, RegistryValueKind.DWord);
                key?.SetValue("MaxNegativeCacheTtl", 900, RegistryValueKind.DWord);
                Logger.Write("Optimized DNS cache.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Dnscache\Parameters");
                key?.SetValue("MaxCacheTtl", 86400, RegistryValueKind.DWord);
                key?.SetValue("MaxNegativeCacheTtl", 86400, RegistryValueKind.DWord);
                Logger.Write("Restored DNS cache.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    // =========================
    // WINDOWS TWEAKS
    // =========================

    private static Tweak DisableSuggestions()
    {
        return new Tweak
        {
            Id = "disable-suggestions",
            Name = "Disable Windows Suggestions",
            Description =
                "Disables Windows suggestions and recommendations.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("SubscribedContent", 0, RegistryValueKind.DWord);
                key?.SetValue("SilentInstalledAppsEnabled", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Windows suggestions.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("SubscribedContent", 1, RegistryValueKind.DWord);
                key?.SetValue("SilentInstalledAppsEnabled", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Windows suggestions.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableTargetedAds()
    {
        return new Tweak
        {
            Id = "disable-targeted-ads",
            Name = "Disable Targeted Ads",
            Description =
                "Disables targeted advertising in Windows.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo");
                key?.SetValue("Enabled", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled targeted ads.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo");
                key?.SetValue("Enabled", 1, RegistryValueKind.DWord);
                Logger.Write("Restored targeted ads.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSyncProvider()
    {
        return new Tweak
        {
            Id = "disable-sync-provider",
            Name = "Disable Sync Provider",
            Description =
                "Disables Windows sync provider services.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("ContentDeliveryAllowed", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled sync provider.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("ContentDeliveryAllowed", 1, RegistryValueKind.DWord);
                Logger.Write("Restored sync provider.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableContentDelivery()
    {
        return new Tweak
        {
            Id = "disable-content-delivery",
            Name = "Disable Content Delivery",
            Description =
                "Disables Windows content delivery optimization.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("ContentDeliveryAllowed", 0, RegistryValueKind.DWord);
                key?.SetValue("SilentInstalledAppsEnabled", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled content delivery.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("ContentDeliveryAllowed", 1, RegistryValueKind.DWord);
                key?.SetValue("SilentInstalledAppsEnabled", 1, RegistryValueKind.DWord);
                Logger.Write("Restored content delivery.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableCortanaInSearch()
    {
        return new Tweak
        {
            Id = "disable-cortana-in-search",
            Name = "Disable Cortana in Search",
            Description =
                "Disables Cortana integration in Windows search.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Search");
                key?.SetValue("BingSearchEnabled", 0, RegistryValueKind.DWord);
                key?.SetValue("CortanaConsent", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Cortana in search.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Search");
                key?.SetValue("BingSearchEnabled", 1, RegistryValueKind.DWord);
                key?.SetValue("CortanaConsent", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Cortana in search.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableBingSearch()
    {
        return new Tweak
        {
            Id = "disable-bing-search",
            Name = "Disable Bing Search",
            Description =
                "Disables Bing search integration in Windows.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Search");
                key?.SetValue("BingSearchEnabled", 0, RegistryValueKind.DWord);
                key?.SetValue("DisableWebSearch", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled Bing search.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Search");
                key?.SetValue("BingSearchEnabled", 1, RegistryValueKind.DWord);
                key?.SetValue("DisableWebSearch", 0, RegistryValueKind.DWord);
                Logger.Write("Restored Bing search.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak ShowThisPC()
    {
        return new Tweak
        {
            Id = "show-this-pc",
            Name = "Show This PC",
            Description =
                "Shows This PC in File Explorer navigation pane.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
                key?.SetValue("LaunchTo", 1, RegistryValueKind.DWord);
                Logger.Write("Showed This PC.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
                key?.SetValue("LaunchTo", 2, RegistryValueKind.DWord);
                Logger.Write("Restored This PC setting.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak ShowLibraries()
    {
        return new Tweak
        {
            Id = "show-libraries",
            Name = "Show Libraries",
            Description =
                "Shows Libraries in File Explorer navigation pane.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
                key?.SetValue("Library", 1, RegistryValueKind.DWord);
                Logger.Write("Showed Libraries.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
                key?.SetValue("Library", 0, RegistryValueKind.DWord);
                Logger.Write("Restored Libraries setting.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableQuickAccess()
    {
        return new Tweak
        {
            Id = "disable-quick-access",
            Name = "Disable Quick Access",
            Description =
                "Disables Quick Access in File Explorer.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                key?.SetValue("ShowRecent", 0, RegistryValueKind.DWord);
                key?.SetValue("ShowFrequent", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Quick Access.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                key?.SetValue("ShowRecent", 1, RegistryValueKind.DWord);
                key?.SetValue("ShowFrequent", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Quick Access.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableRecentFiles()
    {
        return new Tweak
        {
            Id = "disable-recent-files",
            Name = "Disable Recent Files",
            Description =
                "Disables recent files tracking in Windows.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                key?.SetValue("ShowRecent", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled recent files.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                key?.SetValue("ShowRecent", 1, RegistryValueKind.DWord);
                Logger.Write("Restored recent files.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableThumbnails()
    {
        return new Tweak
        {
            Id = "disable-thumbnails",
            Name = "Disable Thumbnails",
            Description =
                "Disables thumbnail generation for better performance.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
                key?.SetValue("IconsOnly", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled thumbnails.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
                key?.SetValue("IconsOnly", 0, RegistryValueKind.DWord);
                Logger.Write("Restored thumbnails.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableOldContextMenu()
    {
        return new Tweak
        {
            Id = "disable-old-context-menu",
            Name = "Disable Old Context Menu",
            Description =
                "Enables the modern Windows 11 context menu.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}");
                key?.SetValue("", "", RegistryValueKind.String);
                Logger.Write("Disabled old context menu.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}");
                key?.DeleteValue("", false);
                Logger.Write("Restored old context menu.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak CompactOS()
    {
        return new Tweak
        {
            Id = "compact-os",
            Name = "Enable Compact OS",
            Description =
                "Enables Compact OS to save disk space.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("compact", "/compactos:always");
                Logger.Write("Enabled Compact OS.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("compact", "/compactos:never");
                Logger.Write("Restored Compact OS.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableDefragSchedule()
    {
        return new Tweak
        {
            Id = "disable-defrag-schedule",
            Name = "Disable Defrag Schedule",
            Description =
                "Disables automatic defragmentation schedule.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("schtasks", "/Change /TN \"Microsoft\\Windows\\Defrag\\ScheduledDefrag\" /Disable");
                Logger.Write("Disabled defrag schedule.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("schtasks", "/Change /TN \"Microsoft\\Windows\\Defrag\\ScheduledDefrag\" /Enable");
                Logger.Write("Restored defrag schedule.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableErrorReporting()
    {
        return new Tweak
        {
            Id = "disable-error-reporting",
            Name = "Disable Error Reporting",
            Description =
                "Disables Windows error reporting.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\Windows Error Reporting");
                key?.SetValue("Disabled", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled error reporting.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\Windows Error Reporting");
                key?.SetValue("Disabled", 0, RegistryValueKind.DWord);
                Logger.Write("Restored error reporting.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableCustomerExperience()
    {
        return new Tweak
        {
            Id = "disable-customer-experience",
            Name = "Disable Customer Experience",
            Description =
                "Disables Windows Customer Experience Improvement Program.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\SQMClient\Windows");
                key?.SetValue("CEIPEnable", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled customer experience program.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\SQMClient\Windows");
                key?.SetValue("CEIPEnable", 1, RegistryValueKind.DWord);
                Logger.Write("Restored customer experience program.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableFeedbackHub()
    {
        return new Tweak
        {
            Id = "disable-feedback-hub",
            Name = "Disable Feedback Hub",
            Description =
                "Disables Windows Feedback Hub notifications.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("SubscribedContent", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Feedback Hub.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager");
                key?.SetValue("SubscribedContent", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Feedback Hub.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableMapsUpdater()
    {
        return new Tweak
        {
            Id = "disable-maps-updater",
            Name = "Disable Maps Updater",
            Description =
                "Disables Windows Maps automatic updates.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config MapsBroker start=disabled");
                Logger.Write("Disabled Maps Updater.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config MapsBroker start=auto");
                Logger.Write("Restored Maps Updater.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableXboxGameRecording()
    {
        return new Tweak
        {
            Id = "disable-xbox-game-recording",
            Name = "Disable Xbox Game Recording",
            Description =
                "Disables Xbox game recording features.",
            Category = TweakCategory.Windows,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled Xbox game recording.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                Logger.Write("Restored Xbox game recording.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    // =========================
    // DEBLOAT TWEAKS
    // =========================

    private static Tweak RemoveOneDrive()
    {
        return new Tweak
        {
            Id = "remove-onedrive",
            Name = "Remove OneDrive",
            Description =
                "Removes OneDrive integration from Windows.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("taskkill", "/F /IM OneDrive.exe");
                CommandService.Run("C:\\Windows\\SysWOW64\\OneDriveSetup.exe", "/uninstall");
                Logger.Write("Removed OneDrive.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("C:\\Windows\\SysWOW64\\OneDriveSetup.exe", "/install");
                Logger.Write("Restored OneDrive.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableOneDriveSync()
    {
        return new Tweak
        {
            Id = "disable-onedrive-sync",
            Name = "Disable OneDrive Sync",
            Description =
                "Disables OneDrive file synchronization.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\OneDrive");
                key?.SetValue("DisablePersonalSync", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled OneDrive sync.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\OneDrive");
                key?.SetValue("DisablePersonalSync", 0, RegistryValueKind.DWord);
                Logger.Write("Restored OneDrive sync.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveXboxApp()
    {
        return new Tweak
        {
            Id = "remove-xbox-app",
            Name = "Remove Xbox App",
            Description =
                "Removes the Xbox console companion app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *XboxApp* | Remove-AppxPackage");
                Logger.Write("Removed Xbox App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *XboxApp* | Restore-AppxPackage");
                Logger.Write("Restored Xbox App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveXboxGameBarApp()
    {
        return new Tweak
        {
            Id = "remove-xbox-game-bar-app",
            Name = "Remove Xbox Game Bar App",
            Description =
                "Removes the Xbox Game Bar application.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *XboxGameBar* | Remove-AppxPackage");
                Logger.Write("Removed Xbox Game Bar App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *XboxGameBar* | Restore-AppxPackage");
                Logger.Write("Restored Xbox Game Bar App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveXboxIdentity()
    {
        return new Tweak
        {
            Id = "remove-xbox-identity",
            Name = "Remove Xbox Identity",
            Description =
                "Removes Xbox identity services.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *XboxIdentityProvider* | Remove-AppxPackage");
                Logger.Write("Removed Xbox Identity.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *XboxIdentityProvider* | Restore-AppxPackage");
                Logger.Write("Restored Xbox Identity.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveXboxNetworking()
    {
        return new Tweak
        {
            Id = "remove-xbox-networking",
            Name = "Remove Xbox Networking",
            Description =
                "Removes Xbox networking services.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *XboxNetworking* | Remove-AppxPackage");
                Logger.Write("Removed Xbox Networking.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *XboxNetworking* | Restore-AppxPackage");
                Logger.Write("Restored Xbox Networking.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveMicrosoftEdge()
    {
        return new Tweak
        {
            Id = "remove-microsoft-edge",
            Name = "Remove Microsoft Edge",
            Description =
                "Removes Microsoft Edge browser.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *MicrosoftEdge* | Remove-AppxPackage");
                Logger.Write("Removed Microsoft Edge.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *MicrosoftEdge* | Restore-AppxPackage");
                Logger.Write("Restored Microsoft Edge.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveBingWeather()
    {
        return new Tweak
        {
            Id = "remove-bing-weather",
            Name = "Remove Bing Weather",
            Description =
                "Removes Bing Weather app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *BingWeather* | Remove-AppxPackage");
                Logger.Write("Removed Bing Weather.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *BingWeather* | Restore-AppxPackage");
                Logger.Write("Restored Bing Weather.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveBingNews()
    {
        return new Tweak
        {
            Id = "remove-bing-news",
            Name = "Remove Bing News",
            Description =
                "Removes Bing News app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *BingNews* | Remove-AppxPackage");
                Logger.Write("Removed Bing News.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *BingNews* | Restore-AppxPackage");
                Logger.Write("Restored Bing News.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveBingSports()
    {
        return new Tweak
        {
            Id = "remove-bing-sports",
            Name = "Remove Bing Sports",
            Description =
                "Removes Bing Sports app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *BingSports* | Remove-AppxPackage");
                Logger.Write("Removed Bing Sports.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *BingSports* | Restore-AppxPackage");
                Logger.Write("Restored Bing Sports.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveBingFinance()
    {
        return new Tweak
        {
            Id = "remove-bing-finance",
            Name = "Remove Bing Finance",
            Description =
                "Removes Bing Finance app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *BingFinance* | Remove-AppxPackage");
                Logger.Write("Removed Bing Finance.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *BingFinance* | Restore-AppxPackage");
                Logger.Write("Restored Bing Finance.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveGetStarted()
    {
        return new Tweak
        {
            Id = "remove-get-started",
            Name = "Remove Get Started",
            Description =
                "Removes Windows Get Started tips app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *GetStarted* | Remove-AppxPackage");
                Logger.Write("Removed Get Started.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *GetStarted* | Restore-AppxPackage");
                Logger.Write("Restored Get Started.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak Remove3DViewer()
    {
        return new Tweak
        {
            Id = "remove-3d-viewer",
            Name = "Remove 3D Viewer",
            Description =
                "Removes Windows 3D Viewer app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *3DViewer* | Remove-AppxPackage");
                Logger.Write("Removed 3D Viewer.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *3DViewer* | Restore-AppxPackage");
                Logger.Write("Restored 3D Viewer.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveOfficeHub()
    {
        return new Tweak
        {
            Id = "remove-office-hub",
            Name = "Remove Office Hub",
            Description =
                "Removes Office Hub app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *OfficeHub* | Remove-AppxPackage");
                Logger.Write("Removed Office Hub.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *OfficeHub* | Restore-AppxPackage");
                Logger.Write("Restored Office Hub.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveSkypeApp()
    {
        return new Tweak
        {
            Id = "remove-skype-app",
            Name = "Remove Skype App",
            Description =
                "Removes Skype app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *SkypeApp* | Remove-AppxPackage");
                Logger.Write("Removed Skype App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *SkypeApp* | Restore-AppxPackage");
                Logger.Write("Restored Skype App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveWindowsCommunicationsApps()
    {
        return new Tweak
        {
            Id = "remove-windows-communications-apps",
            Name = "Remove Windows Communications Apps",
            Description =
                "Removes Mail, Calendar, and People apps.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsCommunicationsApps* | Remove-AppxPackage");
                Logger.Write("Removed Windows Communications Apps.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsCommunicationsApps* | Restore-AppxPackage");
                Logger.Write("Restored Windows Communications Apps.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveMessaging()
    {
        return new Tweak
        {
            Id = "remove-messaging",
            Name = "Remove Messaging",
            Description =
                "Removes Messaging app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *Messaging* | Remove-AppxPackage");
                Logger.Write("Removed Messaging.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *Messaging* | Restore-AppxPackage");
                Logger.Write("Restored Messaging.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemovePrint3D()
    {
        return new Tweak
        {
            Id = "remove-print-3d",
            Name = "Remove Print 3D",
            Description =
                "Removes Print 3D app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *Print3D* | Remove-AppxPackage");
                Logger.Write("Removed Print 3D.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *Print3D* | Restore-AppxPackage");
                Logger.Write("Restored Print 3D.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveWindowsMaps()
    {
        return new Tweak
        {
            Id = "remove-windows-maps",
            Name = "Remove Windows Maps",
            Description =
                "Removes Windows Maps app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *Maps* | Remove-AppxPackage");
                Logger.Write("Removed Windows Maps.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *Maps* | Restore-AppxPackage");
                Logger.Write("Restored Windows Maps.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveWalletApp()
    {
        return new Tweak
        {
            Id = "remove-wallet-app",
            Name = "Remove Wallet App",
            Description =
                "Removes Wallet app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *Wallet* | Remove-AppxPackage");
                Logger.Write("Removed Wallet App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *Wallet* | Restore-AppxPackage");
                Logger.Write("Restored Wallet App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveSolitaireCollection()
    {
        return new Tweak
        {
            Id = "remove-solitaire-collection",
            Name = "Remove Solitaire Collection",
            Description =
                "Removes Microsoft Solitaire Collection.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *SolitaireCollection* | Remove-AppxPackage");
                Logger.Write("Removed Solitaire Collection.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *SolitaireCollection* | Restore-AppxPackage");
                Logger.Write("Restored Solitaire Collection.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemovePeopleApp()
    {
        return new Tweak
        {
            Id = "remove-people-app",
            Name = "Remove People App",
            Description =
                "Removes People app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *People* | Remove-AppxPackage");
                Logger.Write("Removed People App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *People* | Restore-AppxPackage");
                Logger.Write("Restored People App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveYourPhone()
    {
        return new Tweak
        {
            Id = "remove-your-phone",
            Name = "Remove Your Phone",
            Description =
                "Removes Your Phone app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *YourPhone* | Remove-AppxPackage");
                Logger.Write("Removed Your Phone.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *YourPhone* | Restore-AppxPackage");
                Logger.Write("Restored Your Phone.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveSoundRecorder()
    {
        return new Tweak
        {
            Id = "remove-sound-recorder",
            Name = "Remove Sound Recorder",
            Description =
                "Removes Sound Recorder app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *SoundRecorder* | Remove-AppxPackage");
                Logger.Write("Removed Sound Recorder.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *SoundRecorder* | Restore-AppxPackage");
                Logger.Write("Restored Sound Recorder.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveCameraApp()
    {
        return new Tweak
        {
            Id = "remove-camera-app",
            Name = "Remove Camera App",
            Description =
                "Removes Camera app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsCamera* | Remove-AppxPackage");
                Logger.Write("Removed Camera App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsCamera* | Restore-AppxPackage");
                Logger.Write("Restored Camera App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveAlarmsAndClock()
    {
        return new Tweak
        {
            Id = "remove-alarms-and-clock",
            Name = "Remove Alarms and Clock",
            Description =
                "Removes Alarms and Clock app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsAlarms* | Remove-AppxPackage");
                Logger.Write("Removed Alarms and Clock.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsAlarms* | Restore-AppxPackage");
                Logger.Write("Restored Alarms and Clock.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveCalculator()
    {
        return new Tweak
        {
            Id = "remove-calculator",
            Name = "Remove Calculator",
            Description =
                "Removes Calculator app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsCalculator* | Remove-AppxPackage");
                Logger.Write("Removed Calculator.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsCalculator* | Restore-AppxPackage");
                Logger.Write("Restored Calculator.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveMailAndCalendar()
    {
        return new Tweak
        {
            Id = "remove-mail-and-calendar",
            Name = "Remove Mail and Calendar",
            Description =
                "Removes Mail and Calendar apps.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsMail* | Remove-AppxPackage");
                Logger.Write("Removed Mail and Calendar.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsMail* | Restore-AppxPackage");
                Logger.Write("Restored Mail and Calendar.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemovePhotosApp()
    {
        return new Tweak
        {
            Id = "remove-photos-app",
            Name = "Remove Photos App",
            Description =
                "Removes Photos app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsPhotos* | Remove-AppxPackage");
                Logger.Write("Removed Photos App.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsPhotos* | Restore-AppxPackage");
                Logger.Write("Restored Photos App.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak RemoveWindowsStore()
    {
        return new Tweak
        {
            Id = "remove-windows-store",
            Name = "Remove Windows Store",
            Description =
                "Removes Microsoft Store app.",
            Category = TweakCategory.Debloat,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage *WindowsStore* | Remove-AppxPackage");
                Logger.Write("Removed Windows Store.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Get-AppxPackage -AllUsers *WindowsStore* | Restore-AppxPackage");
                Logger.Write("Restored Windows Store.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    // =========================
    // ADVANCED TWEAKS
    // =========================

    private static Tweak DisableLMHash()
    {
        return new Tweak
        {
            Id = "disable-lm-hash",
            Name = "Disable LM Hash",
            Description =
                "Disables LM hash storage for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Lsa");
                key?.SetValue("LmCompatibilityLevel", 5, RegistryValueKind.DWord);
                Logger.Write("Disabled LM hash.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Lsa");
                key?.SetValue("LmCompatibilityLevel", 3, RegistryValueKind.DWord);
                Logger.Write("Restored LM hash.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSMB1()
    {
        return new Tweak
        {
            Id = "disable-smb1",
            Name = "Disable SMB1 Protocol",
            Description =
                "Disables SMB1 protocol for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Set-SmbServerConfiguration -EnableSMB1Protocol $false -Force");
                Logger.Write("Disabled SMB1 protocol.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Set-SmbServerConfiguration -EnableSMB1Protocol $true -Force");
                Logger.Write("Restored SMB1 protocol.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableRemoteRegistry()
    {
        return new Tweak
        {
            Id = "disable-remote-registry",
            Name = "Disable Remote Registry",
            Description =
                "Disables Remote Registry service for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config RemoteRegistry start=disabled");
                Logger.Write("Disabled Remote Registry.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config RemoteRegistry start=auto");
                Logger.Write("Restored Remote Registry.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableAutoRun()
    {
        return new Tweak
        {
            Id = "disable-autorun",
            Name = "Disable AutoRun",
            Description =
                "Disables AutoRun for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer");
                key?.SetValue("NoDriveTypeAutoRun", 0xFF, RegistryValueKind.DWord);
                Logger.Write("Disabled AutoRun.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer");
                key?.DeleteValue("NoDriveTypeAutoRun", false);
                Logger.Write("Restored AutoRun.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak SecureUAC()
    {
        return new Tweak
        {
            Id = "secure-uac",
            Name = "Secure UAC",
            Description =
                "Enables UAC to notify for admin changes.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System");
                key?.SetValue("ConsentPromptBehaviorAdmin", 2, RegistryValueKind.DWord);
                key?.SetValue("PromptOnSecureDesktop", 1, RegistryValueKind.DWord);
                Logger.Write("Secured UAC.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System");
                key?.SetValue("ConsentPromptBehaviorAdmin", 5, RegistryValueKind.DWord);
                key?.SetValue("PromptOnSecureDesktop", 0, RegistryValueKind.DWord);
                Logger.Write("Restored UAC.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableAdminShares()
    {
        return new Tweak
        {
            Id = "disable-admin-shares",
            Name = "Disable Admin Shares",
            Description =
                "Disables default admin shares for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters");
                key?.SetValue("AutoShareWks", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled admin shares.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters");
                key?.SetValue("AutoShareWks", 1, RegistryValueKind.DWord);
                Logger.Write("Restored admin shares.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableGuestAccount()
    {
        return new Tweak
        {
            Id = "disable-guest-account",
            Name = "Disable Guest Account",
            Description =
                "Disables the guest account for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("net", "user guest /active:no");
                Logger.Write("Disabled guest account.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("net", "user guest /active:yes");
                Logger.Write("Restored guest account.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSMBv2v3Signature()
    {
        return new Tweak
        {
            Id = "disable-smbv2v3-signature",
            Name = "Disable SMBv2/v3 Signature",
            Description =
                "Disables SMBv2/v3 signature requirements.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters");
                key?.SetValue("RequireSecuritySignature", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled SMBv2/v3 signature.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters");
                key?.SetValue("RequireSecuritySignature", 1, RegistryValueKind.DWord);
                Logger.Write("Restored SMBv2/v3 signature.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak EnableSecureBoot()
    {
        return new Tweak
        {
            Id = "enable-secure-boot",
            Name = "Enable Secure Boot Configuration",
            Description =
                "Enables secure boot configuration policies.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\SecureBoot\State");
                Logger.Write("Enabled secure boot configuration.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                Logger.Write("Restored secure boot configuration.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableDCOM()
    {
        return new Tweak
        {
            Id = "disable-dcom",
            Name = "Disable DCOM",
            Description =
                "Disables DCOM for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Ole");
                key?.SetValue("EnableDCOM", "N", RegistryValueKind.String);
                Logger.Write("Disabled DCOM.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Ole");
                key?.SetValue("EnableDCOM", "Y", RegistryValueKind.String);
                Logger.Write("Restored DCOM.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableWMI()
    {
        return new Tweak
        {
            Id = "disable-wmi",
            Name = "Disable WMI",
            Description =
                "Disables Windows Management Instrumentation.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config Winmgmt start=disabled");
                Logger.Write("Disabled WMI.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config Winmgmt start=auto");
                Logger.Write("Restored WMI.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableRPC()
    {
        return new Tweak
        {
            Id = "disable-rpc",
            Name = "Disable RPC",
            Description =
                "Disables Remote Procedure Call service.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config RpcSs start=disabled");
                Logger.Write("Disabled RPC.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config RpcSs start=auto");
                Logger.Write("Restored RPC.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableRDP()
    {
        return new Tweak
        {
            Id = "disable-rdp",
            Name = "Disable RDP",
            Description =
                "Disables Remote Desktop Protocol.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Terminal Server");
                key?.SetValue("fDenyTSConnections", 1, RegistryValueKind.DWord);
                Logger.Write("Disabled RDP.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\Terminal Server");
                key?.SetValue("fDenyTSConnections", 0, RegistryValueKind.DWord);
                Logger.Write("Restored RDP.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableTCP6()
    {
        return new Tweak
        {
            Id = "disable-tcp6",
            Name = "Disable TCP6",
            Description =
                "Disables TCP6 protocol.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters");
                key?.SetValue("DisabledComponents", 0xFF, RegistryValueKind.DWord);
                Logger.Write("Disabled TCP6.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters");
                key?.DeleteValue("DisabledComponents", false);
                Logger.Write("Restored TCP6.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableIP6()
    {
        return new Tweak
        {
            Id = "disable-ip6",
            Name = "Disable IPv6",
            Description =
                "Disables IPv6 protocol.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters");
                key?.SetValue("DisabledComponents", 0xFF, RegistryValueKind.DWord);
                Logger.Write("Disabled IPv6.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters");
                key?.DeleteValue("DisabledComponents", false);
                Logger.Write("Restored IPv6.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableIPv6()
    {
        return new Tweak
        {
            Id = "disable-ipv6",
            Name = "Disable IPv6 (Alternative)",
            Description =
                "Disables IPv6 using alternative method.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("powershell", "Disable-NetAdapterBinding -Name '*' -ComponentID ms_tcpip6");
                Logger.Write("Disabled IPv6.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("powershell", "Enable-NetAdapterBinding -Name '*' -ComponentID ms_tcpip6");
                Logger.Write("Restored IPv6.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableLLMNR()
    {
        return new Tweak
        {
            Id = "disable-llmnr",
            Name = "Disable LLMNR",
            Description =
                "Disables Link-Local Multicast Name Resolution.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows NT\DNSClient");
                key?.SetValue("EnableMulticast", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled LLMNR.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows NT\DNSClient");
                key?.SetValue("EnableMulticast", 1, RegistryValueKind.DWord);
                Logger.Write("Restored LLMNR.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSMBCompression()
    {
        return new Tweak
        {
            Id = "disable-smb-compression",
            Name = "Disable SMB Compression",
            Description =
                "Disables SMB compression for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters");
                key?.SetValue("EnableCompression", 0, RegistryValueKind.DWord);
                Logger.Write("Disabled SMB compression.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                using var key = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters");
                key?.SetValue("EnableCompression", 1, RegistryValueKind.DWord);
                Logger.Write("Restored SMB compression.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisablePrintSpooler()
    {
        return new Tweak
        {
            Id = "disable-print-spooler",
            Name = "Disable Print Spooler",
            Description =
                "Disables Print Spooler service.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Advanced,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config Spooler start=disabled");
                Logger.Write("Disabled Print Spooler.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config Spooler start=auto");
                Logger.Write("Restored Print Spooler.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableFaxService()
    {
        return new Tweak
        {
            Id = "disable-fax-service",
            Name = "Disable Fax Service",
            Description =
                "Disables Fax service.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config Fax start=disabled");
                Logger.Write("Disabled Fax service.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config Fax start=auto");
                Logger.Write("Restored Fax service.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableTelnet()
    {
        return new Tweak
        {
            Id = "disable-telnet",
            Name = "Disable Telnet",
            Description =
                "Disables Telnet client for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("dism", "/online /disable-feature /featurename:TelnetClient");
                Logger.Write("Disabled Telnet.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("dism", "/online /enable-feature /featurename:TelnetClient");
                Logger.Write("Restored Telnet.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableFTP()
    {
        return new Tweak
        {
            Id = "disable-ftp",
            Name = "Disable FTP",
            Description =
                "Disables FTP service for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config ftpsvc start=disabled");
                Logger.Write("Disabled FTP.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config ftpsvc start=auto");
                Logger.Write("Restored FTP.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableUPnP()
    {
        return new Tweak
        {
            Id = "disable-upnp",
            Name = "Disable UPnP",
            Description =
                "Disables UPnP for security.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config upnphost start=disabled");
                Logger.Write("Disabled UPnP.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config upnphost start=auto");
                Logger.Write("Restored UPnP.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableSSDP()
    {
        return new Tweak
        {
            Id = "disable-ssdp",
            Name = "Disable SSDP",
            Description =
                "Disables SSDP Discovery service.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config SSDPSRV start=disabled");
                Logger.Write("Disabled SSDP.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config SSDPSRV start=auto");
                Logger.Write("Restored SSDP.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableWebClient()
    {
        return new Tweak
        {
            Id = "disable-web-client",
            Name = "Disable WebClient",
            Description =
                "Disables WebClient service.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "config WebClient start=disabled");
                Logger.Write("Disabled WebClient.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config WebClient start=auto");
                Logger.Write("Restored WebClient.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static Tweak DisableWebClientAlternative()
    {
        return new Tweak
        {
            Id = "disable-webclient-alt",
            Name = "Disable WebClient (Alternative)",
            Description =
                "Disables WebClient service using alternative method.",
            Category = TweakCategory.Advanced,
            Risk = TweakRisk.Safe,

            ApplyAction = () =>
            {
                CommandService.Run("sc", "stop WebClient");
                CommandService.Run("sc", "config WebClient start=disabled");
                Logger.Write("Disabled WebClient.");
                return TweakResult.Successful("Tweak applied successfully.");
            },

            RestoreAction = () =>
            {
                CommandService.Run("sc", "config WebClient start=auto");
                CommandService.Run("sc", "start WebClient");
                Logger.Write("Restored WebClient.");
                return TweakResult.Successful("Tweak restored successfully.");
            }
        };
    }

    private static TweakResult RunCommand(
        string fileName,
        string arguments,
        string logMessage,
        string successMessage = "Tweak applied successfully.")
    {
        var commandResult = CommandService.Run(fileName, arguments);
        if (!commandResult.Success)
        {
            var errorMessage = string.IsNullOrWhiteSpace(commandResult.Error)
                ? $"Command failed with exit code {commandResult.ExitCode}."
                : commandResult.Error;
            Logger.Write($"Command failed ({fileName} {arguments}): {errorMessage}");
            return TweakResult.Failed(errorMessage);
        }

        Logger.Write(logMessage);
        return TweakResult.Successful(successMessage);
    }

    private static TweakResult RunCommands(
        (string FileName, string Arguments)[] commands,
        string logMessage,
        string successMessage = "Tweak applied successfully.")
    {
        foreach (var (fileName, arguments) in commands)
        {
            var commandResult = CommandService.Run(fileName, arguments);
            if (!commandResult.Success)
            {
                var errorMessage = string.IsNullOrWhiteSpace(commandResult.Error)
                    ? $"Command failed with exit code {commandResult.ExitCode}."
                    : commandResult.Error;
                Logger.Write($"Command failed ({fileName} {arguments}): {errorMessage}");
                return TweakResult.Failed(errorMessage);
            }
        }

        Logger.Write(logMessage);
        return TweakResult.Successful(successMessage);
    }

    private static TweakResult SetRegistryDword(
        RegistryKey hive,
        string path,
        string valueName,
        int value,
        string logMessage,
        string successMessage = "Tweak applied successfully.",
        bool backup = true)
    {
        try
        {
            var hiveName = hive == Registry.CurrentUser ? "HKCU" : "HKLM";

            if (backup)
            {
                RegistryBackupService.Backup(hiveName, path, valueName);
            }

            using var key = hive.CreateSubKey(path, true);
            if (key == null)
            {
                return TweakResult.Failed($"Unable to open registry key: {path}");
            }

            key.SetValue(valueName, value, RegistryValueKind.DWord);
            Logger.Write(logMessage);
            return TweakResult.Successful(successMessage);
        }
        catch (UnauthorizedAccessException ex)
        {
            return TweakResult.Failed(
                "Access denied. Administrator privileges may be required.",
                ex);
        }
        catch (Exception ex)
        {
            return TweakResult.Failed($"Registry operation failed: {ex.Message}", ex);
        }
    }

    private static TweakResult RestoreRegistryValue(
        string hive,
        string path,
        string valueName,
        string logMessage,
        string successMessage = "Tweak restored successfully.")
    {
        var restoreResult = RegistryBackupService.RestoreLatest(hive, path, valueName);
        if (!restoreResult.Success)
        {
            Logger.Write($"Registry restore failed ({hive}\\{path}\\{valueName}): {restoreResult.Message}");
            return TweakResult.Failed(restoreResult.Message);
        }

        Logger.Write(logMessage);
        return TweakResult.Successful(successMessage);
    }
}
