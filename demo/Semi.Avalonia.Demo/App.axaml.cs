using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Styling;
using Semi.Avalonia.Demo.ViewModels;
using Semi.Avalonia.Demo.Views;

namespace Semi.Avalonia.Demo;

public partial class App : Application
{
    // The title-bar, taskbar and tray icon follows the theme; the macOS tray icon is a
    // template that the system recolours, and macOS takes the window icon from the bundle.
    private static readonly WindowIcon s_lightIcon = LoadIcon("avares://Semi.Avalonia.Demo/Assets/semi.ico");
    private static readonly WindowIcon s_darkIcon = LoadIcon("avares://Semi.Avalonia.Demo/Assets/semi-dark.ico");

    private static WindowIcon LoadIcon(string uri)
    {
        using var stream = AssetLoader.Open(new Uri(uri));
        return new WindowIcon(stream);
    }

    public override void Initialize()
    {
        LanguageManager.Instance.UpdateCulture(new CultureInfo("zh-CN"));
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
        DataContext = new ApplicationViewModel();
        if (OperatingSystem.IsLinux())
        {
            Resources.Add("DefaultFontFamily", null);
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow { DataContext = new MainViewModel() };
            desktop.MainWindow.ActualThemeVariantChanged += (_, _) => ApplyThemeIcon();
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime applicationLifetime)
        {
            applicationLifetime.MainViewFactory = () => new PageNavigationHost()
            {
                Page = new MainView()
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new PageNavigationHost()
            {
                Page = new MainView()
            };
        }

        this.RegisterFollowSystemTheme();
        ActualThemeVariantChanged += (_, _) => ApplyThemeIcon();
        ApplyThemeIcon();
        base.OnFrameworkInitializationCompleted();
    }

    private void ApplyThemeIcon()
    {
        var isDark = InheritsDark(ActualThemeVariant);
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
        {
            window.Icon = isDark ? s_darkIcon : s_lightIcon;
        }

        if (!OperatingSystem.IsMacOS() && TrayIcon.GetIcons(this) is { } trayIcons)
        {
            foreach (var trayIcon in trayIcons)
            {
                trayIcon.Icon = isDark ? s_darkIcon : s_lightIcon;
            }
        }
    }

    // The high-contrast variants inherit from Light or Dark and take their plate from there.
    private static bool InheritsDark(ThemeVariant? variant)
    {
        for (var current = variant; current is not null; current = current.InheritVariant)
        {
            if (current == ThemeVariant.Dark)
            {
                return true;
            }
        }

        return false;
    }
}
