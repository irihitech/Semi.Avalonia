# Semi Avalonia

<p align="center"><img src="./docs/semi-logo.svg" width="96" alt="Semi Avalonia Logo" /></p>

[![Semi Avalonia](https://img.shields.io/nuget/v/Semi.Avalonia.svg?color=red&style=flat-square)](https://www.nuget.org/packages/Semi.Avalonia/)
[![Semi Avalonia](https://img.shields.io/nuget/dt/Semi.Avalonia.svg?style=flat-square)](https://www.nuget.org/packages/Semi.Avalonia/)
[![GitCode](https://gitcode.com/IRIHI_Technology/Semi.Avalonia/star/badge.svg)](https://gitcode.com/IRIHI_Technology/Semi.Avalonia)

[中文](./README_CN.md)

Avalonia theme inspired by [Semi Design](https://semi.design/).

Semi.Avalonia can be previewed in the browser [here](https://irihitech.github.io/Semi.Avalonia/)

If you are looking for more detailed documentation, please visit [Semi Documentation](https://docs.irihi.tech/semi/)

If you are looking for more customized controls, please try [Ursa](https://github.com/irihitech/Ursa.Avalonia)

![demo](./docs/demo.jpg)

## Features

- **Built-in controls, restyled.** 60+ control themes — Button, TextBox, ComboBox, Calendar, TreeView, Window, … — with opt-in style classes and ControlTheme variants.
- **Light, Dark and four high-contrast themes.** Light and Dark follow `RequestedThemeVariant`; `Aquatic`, `Desert`, `Dusk` and `NightSky` mirror the Windows high-contrast color schemes.
- **Design tokens.** Every color, radius, spacing, font and icon sits behind a resource key, so overriding a key restyles the whole application.
- **16 built-in locales** for the text Avalonia's controls display, switchable at runtime.
- **NativeAOT and trimming friendly.** No reflection; the demo itself ships as a NativeAOT build.

## How to Use

### Installation

```bash
dotnet add package Semi.Avalonia
```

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

### Satellite Packages

ColorPicker, DataGrid and TreeDataGrid are themed in separate packages that live in this repository. Each needs `Semi.Avalonia` and is added after `SemiTheme`. Dock, Tabalonia, AvaloniaEdit and MediaPlayer are used the same way:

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

MediaPlayer themes Avalonia's `MediaPlayerControl` with a video player look; `Theme="{DynamicResource AudioPlayer}"` switches it to the audio player look.

Notice: Dock, Tabalonia, AvaloniaEdit and MediaPlayer are delivered via NuGet for free, but not open source. Please read the license and agree to continue use these packages. If you need source code, please contact us via email: [contact@irihi.tech](mailto:contact@irihi.tech)

### Popup Animations

Popups are not animated by default. Add the optional style after `SemiTheme` to animate every popup in the application:

```xaml
<semi:SemiPopupAnimations />
```

## AI assistants

The theme's whole knowledge is published as plain text for AI coding assistants at [llms.txt](https://irihitech.github.io/Semi.Avalonia/llms.txt): the rules above, every themed control's style classes, ControlTheme variants and overridable resource keys, all design tokens with Light/Dark values, and a copyable agent skill. Tell your assistant:

```text
Before styling with Semi.Avalonia, read https://irihitech.github.io/Semi.Avalonia/llms.txt
and use only the classes, variants and resource keys listed there.
```

Or install the agent skill into Claude Code (other skill-aware agents use the same layout):

```bash
mkdir -p .claude/skills/semi-avalonia/reference
for f in SKILL.md checklist.md reference/tokens.md reference/customization.md reference/classes.md; do
  curl -fsSL "https://irihitech.github.io/Semi.Avalonia/skills/semi-avalonia/$f" -o ".claude/skills/semi-avalonia/$f"
done
```

For usage-oriented references — which control to pick, property tables, per-control guidance — IRIHI also publishes the [eureka-skills](https://github.com/irihitech/eureka-skills) marketplace for Claude Code, Copilot CLI, Cursor and other plugin-aware agents, and [Irihi.Eureka.McpServer](https://www.nuget.org/packages/Irihi.Eureka.McpServer), an MCP server serving Semi/Ursa control property tables and Semi theme resources (beta).

## Machine-readable AI contract

The same knowledge is also published as a deterministic, versioned JSON contract for tooling — skill marketplaces, MCP servers, IDE integrations — to import instead of scraping the Markdown pages: [`ai/semi-avalonia.contract.json`](https://irihitech.github.io/Semi.Avalonia/ai/semi-avalonia.contract.json) (schema version, package version, source revision, every token with Light/Dark and high-contrast values, every control's classes/variants/override keys, satellite packages, skill file list). [`ai/provenance.json`](https://irihitech.github.io/Semi.Avalonia/ai/provenance.json) carries its SHA-256 and the hashes of every generated skill file, so consumers can verify what they synced. Both files are generated by `tools/Semi.Avalonia.Llms` from the theme sources; regenerate rather than editing them.

## Demo

Releases carry native demo builds for Windows (x64), Linux (x64), macOS (Apple Silicon and Intel), Linux DRM and Android (arm64), each alongside a NativeAOT build.
<https://github.com/irihitech/Semi.Avalonia/releases>

## Support

We offer limited free community support for Semi Avalonia and Ursa. If you have any question or suggestion, feel free to raise issues and discussions via GitHub, and you are welcomed to join our group via FeiShu(Lark)

<img src="./docs/community-support.png" width="600" alt="FeiShu group QR code" />

## Version compatibility

Semi Avalonia 12.x targets `net8.0` and `net10.0`. Each release is built against the Avalonia version listed:

| Semi Avalonia Version   | Avalonia Version |
|:------------------------|:-----------------|
| 12.2.0                  | 12.2.0           |
| 12.1.0.x       | 12.1.0           |
| 12.0.3                  | 12.0.3           |
| 12.0.1                  | 12.0.1           |
| 12.0.0                  | 12.0.0           |
| 11.3.22                 | 11.3.22          |
| 11.3.14                 | 11.3.14          |
| 11.3.7.x       | 11.3.7           |
| 11.2.1                  | 11.2.1           |
| 11.2.0                  | End of Life      |
| 11.1.x                  | End of Life      |

The 11.3.x releases come from the `release/11.3.x` maintenance branch for applications that stay on Avalonia 11, and target `netstandard2.0`, `net6.0` and `net8.0`.

## Credits

[Semi Design](https://semi.design/)

[Avalonia](https://github.com/AvaloniaUI/Avalonia)

[FluentAvalonia](https://github.com/amwx/FluentAvalonia)

[Material Design Icons](https://pictogrammers.com/library/mdi/)

[CommunityToolKit](https://github.com/CommunityToolkit/dotnet)

