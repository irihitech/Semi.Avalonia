using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace Semi.Avalonia.Demo.Android;

[Activity(
    Label = "Semi.Avalonia",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@mipmap/ic_launcher",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity;