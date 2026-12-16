# Semi.Avalonia

[![Semi Avalonia](https://img.shields.io/nuget/v/Semi.Avalonia.svg?color=red&style=flat-square)](https://www.nuget.org/packages/Semi.Avalonia/)
[![Semi Avalonia](https://img.shields.io/nuget/dt/Semi.Avalonia.svg?style=flat-square)](https://www.nuget.org/packages/Semi.Avalonia/)

Avalonia theme inspired by [Semi Design](https://semi.design/).

## Features

- **Built-in controls, restyled.** 60+ control themes — Button, TextBox, ComboBox, Calendar, TreeView, Window, … — with opt-in style classes and ControlTheme variants.
- **Light, Dark and four high-contrast themes.** Light and Dark follow `RequestedThemeVariant`; `Aquatic`, `Desert`, `Dusk` and `NightSky` mirror the Windows high-contrast color schemes.
- **Design tokens.** Every color, radius, spacing, font and icon sits behind a resource key, so overriding a key restyles the whole application.
- **16 built-in locales** for the text Avalonia's controls display, switchable at runtime.
- **NativeAOT and trimming friendly.** No reflection; the demo itself ships as a NativeAOT build.

## Installation

```bash
dotnet add package Semi.Avalonia
```

## Usage

Include Semi Design Styles in application:

```xaml
<Application
    ...
    xmlns:semi="https://irihi.tech/semi">
    <Application.Styles>
        <semi:SemiTheme Locale="zh-CN" />
    </Application.Styles>
</Application>
```

That's all.

### Theme Variants

Light and Dark follow `RequestedThemeVariant` as in any Avalonia theme (`Default` follows the system). The four high-contrast themes are theme variants exposed by `SemiTheme`:

```csharp
if (Application.Current is { } app)
{
    app.RequestedThemeVariant = SemiTheme.Dusk;
}
```

`RegisterFollowSystemTheme()` follows the operating system's Light/Dark setting and, on Windows, its high-contrast color scheme:

```csharp
public override void OnFrameworkInitializationCompleted()
{
    this.RegisterFollowSystemTheme();
    base.OnFrameworkInitializationCompleted();
}
```

### Locale

`Locale` picks the language of the text Avalonia's controls display, such as the TextBox context menu or the file chooser. Built-in locales: `zh-CN` (the default), `zh-TW`, `en-US`, `en-GB`, `de-DE`, `es-ES`, `fr-FR`, `it-IT`, `it-CH`, `nl-NL`, `nl-BE`, `ja-JP`, `ko-KR`, `pl-PL`, `ru-RU` and `uk-UA`.

To switch at runtime:

```csharp
if (Application.Current is { } app)
{
    SemiTheme.OverrideLocaleResources(app, new CultureInfo("en-US"));
}
```

### Style Classes and Variants

Some controls have extra looks that keep their behavior intact:

```xaml
<Button Classes="Primary" Content="Primary" />
<ProgressBar Theme="{DynamicResource ProgressRing}" Value="30" />
```

### Resource Keys

Reference a token by its key, or through the typed key classes so that a mistyped key is a compile error instead of a missing resource:

```xaml
<Button Background="{DynamicResource {x:Static semi:PaletteKeys.ColorPrimary}}"
        CornerRadius="{DynamicResource {x:Static semi:VariableKeys.BorderRadiusMedium}}" />
<PathIcon Data="{StaticResource {x:Static semi:IconKeys.Close}}" />
```

| Key class               | Keys                                                        |
|:------------------------|:------------------------------------------------------------|
| `semi:VariableKeys`     | Sizing, spacing, border, radius, font and motion tokens     |
| `semi:PaletteKeys`      | Colors, brushes, gradients and shadows of the Light and Dark palettes |
| `semi:HighContrastKeys` | The system colors of the high-contrast themes               |
| `semi:IconKeys`         | Icon geometries                                             |

Override a key in your application's resources to customize the theme. Every class, variant and overridable key is listed in [llms.txt](https://irihitech.github.io/Semi.Avalonia/llms.txt), and the [documentation](https://docs.irihi.tech/semi/docs/basic/resource-customization) shows the override patterns.

### Popup Animations

Popups are not animated by default. Add the optional style after `SemiTheme` to animate every popup in the application:

```xaml
<semi:SemiPopupAnimations />
```

## Additional Packages

ColorPicker, DataGrid and TreeDataGrid are themed in separate packages that live in the Semi.Avalonia repository. Each needs `Semi.Avalonia` and is added after `SemiTheme`. Dock, Tabalonia, AvaloniaEdit and MediaPlayer are used the same way:

```bash
dotnet add package Semi.Avalonia.ColorPicker
dotnet add package Semi.Avalonia.DataGrid
dotnet add package Semi.Avalonia.TreeDataGrid
dotnet add package Semi.Avalonia.Dock
dotnet add package Semi.Avalonia.Tabalonia
dotnet add package Semi.Avalonia.AvaloniaEdit
dotnet add package Semi.Avalonia.MediaPlayer
```

```xaml
<Application.Styles>
    <semi:ColorPickerSemiTheme />
    <semi:DataGridSemiTheme />
    <semi:TreeDataGridSemiTheme />
    <semi:DockSemiTheme />
    <semi:TabaloniaSemiTheme />
    <semi:AvaloniaEditSemiTheme />
    <semi:MediaSemiTheme />
</Application.Styles>
```

Notice: Dock, Tabalonia, AvaloniaEdit and MediaPlayer are delivered via NuGet for free, but not open source. Please read the license and agree to continue use these packages. If you need source code, please contact us via email: [contact@irihi.tech](mailto:contact@irihi.tech)

## Resources

- [Documentation](https://docs.irihi.tech/semi/)
- [Repository](https://github.com/irihitech/Semi.Avalonia)
- [Online Demo](https://irihitech.github.io/Semi.Avalonia/)
- [Download Demo](https://github.com/irihitech/Semi.Avalonia/releases)
- [AI assistants](https://irihitech.github.io/Semi.Avalonia/llms.txt)

## Credits

[Semi Design](https://semi.design/)

[Avalonia](https://github.com/AvaloniaUI/Avalonia)
