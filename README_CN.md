# Semi Avalonia

<p align="center"><img src="./docs/semi-logo.svg" width="96" alt="Semi Avalonia Logo" /></p>

[![Semi Avalonia](https://img.shields.io/nuget/v/Semi.Avalonia.svg?color=red&style=flat-square)](https://www.nuget.org/packages/Semi.Avalonia/)
[![Semi Avalonia](https://img.shields.io/nuget/dt/Semi.Avalonia.svg?style=flat-square)](https://www.nuget.org/packages/Semi.Avalonia/)
[![GitCode](https://gitcode.com/IRIHI_Technology/Semi.Avalonia/star/badge.svg)](https://gitcode.com/IRIHI_Technology/Semi.Avalonia)

[English](./README.md)

Avalonia UI 控件主题，灵感来自 [Semi Design](https://semi.design/)。

Semi.Avalonia 现在可以在浏览器上 [查看效果](https://irihitech.github.io/Semi.Avalonia/)

如果您希望查看更详细的文档，请浏览 [Semi 文档](https://docs.irihi.tech/semi/)

如果您希望使用更多的拓展控件，欢迎尝试 [Ursa](https://github.com/irihitech/Ursa.Avalonia)

![demo](./docs/demo.jpg)

## 特性

- **重新设计的原生控件。** 60 多个控件主题——Button、TextBox、ComboBox、Calendar、TreeView、Window 等——并提供可选的样式类与 ControlTheme 变体。
- **明暗双主题与四套高对比度主题。** 明暗主题跟随 `RequestedThemeVariant`；`Aquatic`、`Desert`、`Dusk`、`NightSky` 对应 Windows 的高对比度配色方案。
- **设计令牌。** 颜色、圆角、间距、字体和图标全部由资源键定义，覆盖一个键即可调整整个应用的外观。
- **16 种内置语言**，覆盖 Avalonia 控件自带的文字，并支持运行时切换。
- **兼容 NativeAOT 与裁剪。** 不使用反射，示例程序本身即以 NativeAOT 发布。

## 如何使用

### 安装

```bash
dotnet add package Semi.Avalonia
```

在样式中引用 Semi 主题：

```xaml
<Application
    ...
    xmlns:semi="https://irihi.tech/semi">
    <Application.Styles>
        <semi:SemiTheme Locale="zh-CN" />
    </Application.Styles>
</Application>
```

这样就可以了。

### 主题变体

明暗主题与其他 Avalonia 主题一样跟随 `RequestedThemeVariant`（`Default` 表示跟随系统）。四套高对比度主题是 `SemiTheme` 暴露的主题变体：

```csharp
if (Application.Current is { } app)
{
    app.RequestedThemeVariant = SemiTheme.Dusk;
}
```

`RegisterFollowSystemTheme()` 会跟随操作系统的明暗设置，在 Windows 上还会跟随系统的高对比度配色方案：

```csharp
public override void OnFrameworkInitializationCompleted()
{
    this.RegisterFollowSystemTheme();
    base.OnFrameworkInitializationCompleted();
}
```

### 语言

`Locale` 决定 Avalonia 控件自带文字的语言，例如 TextBox 的右键菜单、文件选择器。内置语言：`zh-CN`（默认）、`zh-TW`、`en-US`、`en-GB`、`de-DE`、`es-ES`、`fr-FR`、`it-IT`、`it-CH`、`nl-NL`、`nl-BE`、`ja-JP`、`ko-KR`、`pl-PL`、`ru-RU`、`uk-UA`。

运行时切换：

```csharp
if (Application.Current is { } app)
{
    SemiTheme.OverrideLocaleResources(app, new CultureInfo("en-US"));
}
```

### 样式类与变体

部分控件提供了保持原有行为的额外外观：

```xaml
<Button Classes="Primary" Content="Primary" />
<ProgressBar Theme="{DynamicResource ProgressRing}" Value="30" />
```

### 资源键

既可以用字符串引用令牌，也可以通过类型化的键类引用——写错键名会在编译期报错，而不是静默丢失资源：

```xaml
<Button Background="{DynamicResource {x:Static semi:PaletteKeys.ColorPrimary}}"
        CornerRadius="{DynamicResource {x:Static semi:VariableKeys.BorderRadiusMedium}}" />
<PathIcon Data="{StaticResource {x:Static semi:IconKeys.Close}}" />
```

| 键类                     | 内容                                   |
|:-------------------------|:---------------------------------------|
| `semi:VariableKeys`      | 尺寸、间距、边框、圆角、字体与动效令牌 |
| `semi:PaletteKeys`       | 明暗两套调色板的颜色、画刷、渐变与阴影 |
| `semi:HighContrastKeys`  | 高对比度主题的系统色                   |
| `semi:IconKeys`          | 图标几何数据                           |

在应用的资源中覆盖某个键即可定制主题。全部样式类、变体与可覆盖的资源键都收录在 [llms.txt](https://irihitech.github.io/Semi.Avalonia/llms.txt)，覆盖写法请参阅文档中的[资源定制](https://docs.irihi.tech/semi/docs/basic/resource-customization)。

### 扩展包

ColorPicker、DataGrid 和 TreeDataGrid 的主题以独立的包分发，源码位于本仓库。它们都需要 `Semi.Avalonia`，并添加在 `SemiTheme` 之后。Dock、Tabalonia、AvaloniaEdit 和 MediaPlayer 的用法相同：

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

注意：Dock、Tabalonia、AvaloniaEdit 和 MediaPlayer 是通过 NuGet 免费分发的，但不是开源的。请阅读许可协议并同意后继续使用这些包。如果您需要源代码，请通过电子邮件联系我们：[contact@irihi.tech](mailto:contact@irihi.tech)

### 弹窗动画

默认不为 Popup 添加动画。在 `SemiTheme` 之后加入这个可选样式，即可为应用中的所有弹窗启用动画：

```xaml
<semi:SemiPopupAnimations />
```

## AI 编程助手

主题的全部知识以纯文本形式发布给 AI 编程助手，入口是 [llms.txt](https://irihitech.github.io/Semi.Avalonia/llms.txt)：使用规则、每个控件的主题类与 ControlTheme 变体、可覆盖的资源键、全部设计令牌的明暗双份取值，以及一个可复制的智能体技能。对助手说：

```text
使用 Semi.Avalonia 编写界面前，先阅读 https://irihitech.github.io/Semi.Avalonia/llms.txt，
并且只使用其中列出的样式类、变体与资源键。
```

也可以把智能体技能安装到 Claude Code（其他支持技能的智能体使用相同的目录结构）：

```bash
mkdir -p .claude/skills/semi-avalonia/reference
for f in SKILL.md checklist.md reference/tokens.md reference/customization.md reference/classes.md; do
  curl -fsSL "https://irihitech.github.io/Semi.Avalonia/skills/semi-avalonia/$f" -o ".claude/skills/semi-avalonia/$f"
done
```

如果需要偏使用层面的参考——选哪个控件、属性表、逐控件用法——IRIHI 还发布了面向 Claude Code、Copilot CLI、Cursor 等智能体的 [eureka-skills](https://github.com/irihitech/eureka-skills) 技能市场，以及提供 Semi/Ursa 控件属性表查询的 MCP 服务器 [Irihi.Eureka.McpServer](https://www.nuget.org/packages/Irihi.Eureka.McpServer)（beta）。

## 机器可读的 AI 契约

同样的知识还以确定性的、带版本号的 JSON 契约发布，供技能市场、MCP 服务器、IDE 集成等工具直接导入，而无需抓取 Markdown 页面：[`ai/semi-avalonia.contract.json`](https://irihitech.github.io/Semi.Avalonia/ai/semi-avalonia.contract.json)（包含 schema 版本、包版本、源码修订号、每个令牌的明暗与高对比度取值、每个控件的样式类/变体/可覆盖键、扩展包以及技能文件列表）。[`ai/provenance.json`](https://irihitech.github.io/Semi.Avalonia/ai/provenance.json) 记录了它的 SHA-256 以及每个生成的技能文件的哈希，便于使用方校验所同步的内容。这两个文件均由 `tools/Semi.Avalonia.Llms` 从主题源码生成，请重新生成而不要手工编辑。

## 示例

各版本的 Release 附带原生示例程序：Windows（x64）、Linux（x64）、macOS（Apple Silicon 与 Intel）、Linux DRM 和 Android（arm64），并各自提供 NativeAOT 版本。
<https://github.com/irihitech/Semi.Avalonia/releases>

## 社区支持

我们提供有限度的免费社区支持，如果您有任何问题或建议，除了在GitHub上提交issue或发起讨论，也欢迎加入我们的飞书交流群：

<img src="./docs/community-support.png" width="600" alt="飞书群二维码" />

## 版本兼容性

Semi Avalonia 12.x 的目标框架为 `net8.0` 和 `net10.0`。每个版本均基于下表所列的 Avalonia 版本构建：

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

11.3.x 各版本来自 `release/11.3.x` 维护分支，面向仍停留在 Avalonia 11 的应用，目标框架为 `netstandard2.0`、`net6.0` 和 `net8.0`。

## 致谢

[Semi Design](https://semi.design/)

[Avalonia](https://github.com/AvaloniaUI/Avalonia)

[FluentAvalonia](https://github.com/amwx/FluentAvalonia)

[Material Design Icons](https://pictogrammers.com/library/mdi/)

[CommunityToolKit](https://github.com/CommunityToolkit/dotnet)

