# 主题资源改造要求

适用于 Semi.Avalonia 与 Ursa.Themes.Semi。本文是约束清单，不是教程；每条都写明「必须 / 禁止」和判断依据。

## 1. 三层结构

| 层 | 是什么 | 在哪里 | 规则 |
| --- | --- | --- | --- |
| L1 Design Token | 基础 token：调色板、语义色、间距、圆角、字号、字重 | `Semi.Avalonia/Tokens` | 库的使用方不定义、不复制 |
| L2 语义资源 | 带语义名的 key，值只指向 L1 | `Themes/Shared`、`Themes/{Light,Dark,HighContrast}` | 只做别名；Semi 没有对应 token 时才写具体值 |
| L3 控件层 | ControlTheme / Style / 模板 | `Controls`、`Styles` | 只引用 L2，不出现 L1，不出现字面量 |

- L3 **禁止**直接引用任何 L1（`Semi*` 颜色、间距、圆角等），**禁止**硬编码颜色、`Thickness`、`CornerRadius`、`FontSize`。
- L3 需要一个值时，先找已有的 L2；没有再在 L2 新建，命名后使用。
- 唯一例外见第 6 节：明显只是模板内部固定值的，直接写值，不提取。

## 2. Static token 写法

- 引用 L1 一律用 key 类 + `x:Static`，由编译器检查成员名。key 都在 `Semi.Avalonia.Tokens` 命名空间，XAML 里统一用 `xmlns:semi="https://irihi.tech/semi"`；成员名规则是 key = `"Semi" + 成员名`：

  | 类 | 对应的文件 | 内容 |
  | --- | --- | --- |
  | `VariableKeys` | `Tokens/Variables.axaml` | 尺寸、描边、间距、字体 |
  | `PaletteKeys` | `Tokens/Palette/{Light,Dark}.axaml` | 颜色、画刷、阴影 |
  | `HighContrastKeys` | `Tokens/HighContrast/*.axaml` | 高对比度预设的系统颜色 |

  - `<StaticResource x:Key="ButtonPrimaryForeground" ResourceKey="{x:Static semi:PaletteKeys.ColorPrimary}" />`
  - 高对比度：`{x:Static semi:HighContrastKeys.ColorHighlight}`
  - 预设里 8 个原始颜色的 key（`WindowColor`、`HighlightColor` 等）没有 `Semi` 前缀，是历史遗留的公开 key，不改名；它们的成员名就是 key 本身：`HighContrastKeys.WindowColor`。
- 图标同理，用 `Semi.Avalonia.Icons` 命名空间下的 `IconKeys`，成员名是 key 去掉 `SemiIcon` 前缀：
  - `<StaticResource x:Key="MenuCheckGlyph" ResourceKey="{x:Static semi:IconKeys.Tick}" />`
  - `<PathIcon Data="{StaticResource {x:Static semi:IconKeys.Close}}" />`
- **禁止**字符串 key 引用 L1（`ResourceKey="SemiColorPrimary"`、`{DynamicResource SemiColorPrimary}`、`{StaticResource SemiIconClose}`）。
- L2 的 key 名本身用普通字符串 `x:Key`，保持可被使用方按名覆盖。
- 外层 `StaticResource` / `DynamicResource` 的查找行为不变：颜色随主题切换的用 `DynamicResource`，且定义必须放在变体字典里（见第 3 节）。

## 3. 目录与职责

```
Themes/
  Shared/<Control>.axaml        与主题无关的条目，每个 key 只定义一次
  Light/<Control>.axaml         颜色、画刷
  Dark/<Control>.axaml
  HighContrast/<Control>.axaml
  {Shared,Light,Dark,HighContrast}/_index.axaml
```

- `Themes/Shared` 是**普通字典**，直接放条目；**禁止**把它写成重新包含变体文件的 `ThemeDictionaries` 包装。
- 主题入口必须合并 `Themes/Shared/_index.axaml`；移除这个合并会让 Shared 里的值全部失效。
- 放 Shared：尺寸、`Thickness`、`CornerRadius`、字重、图标几何、动效之外的数值、指向非颜色 token 的别名。
- 放变体：颜色、画刷、任何随主题变化的别名。三套变体的 key 集合必须相同。
- 与主题无关的条目**禁止**在 Light / Dark / HighContrast 里各写一份。
- 一个控件一个字典文件；索引按文件名排序，索引与目录里的文件一一对应。
- 某控件确实没有与主题无关的条目时，Shared 文件保留为空字典并写一行注释说明。

## 4. 禁止 Mixer

**禁止**用 `ThicknessMixerExtension` / `CornerRadiusMixerExtension`拼资源。

- `SemiThicknessTight`、`SemiBorderRadiusSmall`、`SemiBorderThicknessControl` 本身就是 `Thickness` / `CornerRadius` 类型，直接别名。
- 四边相同且落在 token 档位上：别名到 token。
- 其余：写具体值。

```xml
<StaticResource x:Key="BannerBorderPadding" ResourceKey="{x:Static semi:VariableKeys.ThicknessBaseTight}" />
<Thickness x:Key="AnchorIndent">8,4,0,4</Thickness>
<StaticResource x:Key="ButtonGroupCornerRadius" ResourceKey="{x:Static semi:VariableKeys.BorderRadiusSmall}" />
<CornerRadius x:Key="ClockHourHandCornerRadius">8</CornerRadius>
```

## 5. Token 按语义选，不看数值

一个 token 只有在**语义类别**也对得上时才能用；数值碰巧相等不算。

| key 的结尾 | 只能用 | 说明 |
| --- | --- | --- |
| `CornerRadius` / `Radius` | `BorderRadius*` | 对不上档位（3 / 6 / 12 / 9999）就写具体值，不借用 `Spacing*` |
| `Margin` / `Padding` / `Indent` / `Insets` | `Thickness*` | Semi 自己也是这么用的 |
| `BorderThickness` | `BorderThicknessControl` / `BorderThickness` / `Thickness*` | |
| `Height` | `HeightControl*` | |
| 宽、高、尺寸（`Width` / `Height` / `Size`） | 尺寸类 token | `Spacing*` 是布局间距，**不能**当作控件尺寸；没有对应 token 就写具体值 |
| `FontSize` / `FontWeight` | `FontSize*` / `FontWeight*` | |
| 颜色、画刷 | 语义色优先，调色板次之 | |

反例（都已在 Ursa 中改掉）：圆角 ← `SpacingTight`，分隔线宽度 ← `BorderSpacingControl`，`AvatarSmallWidth` ← `SpacingExtraLoose`。

## 6. 什么时候不要提取

提取资源是为了让使用方能改，不是为了消灭字面量。以下情况直接在控件 `.axaml` 里写值：

- 明显的固定值：`Transparent`、`0`（空 inset、隐藏透明度）、`1`（可见透明度）、直角 `0`。
- 动画内部常量：时长、关键帧位置、位移量、`rotate(90deg)` 这类变换字符串、`KeySpline`。
- 只被一个控件模板使用、且没有可调意义的数值。

配套规则：

- **禁止**建立跨控件的「杂物」字典，如 `Common.axaml`、`Motion.axaml`。
- **禁止**为只有一个使用处、语义等同于字面量的东西造 key。
- `Design.PreviewWith` 不受「禁止字面量」约束，直接写值；**禁止**为预览造 `DesignPreview*` 之类的资源。
- 模板上基于 `TemplateBinding` 的转换器（`iri:ThicknessMixerConverter` 等）不属于第 4 节的范围。

## 7. 复用已有的 L2

- Semi 已经提供同义同类型资源的，直接引用，**禁止**在 Ursa 里再定义一个同值的 key。
  例如 `AutoCompleteBoxDefaultHeight`、`TextBoxContentPadding`、`BorderCardBackground`。
- 多个控件共用同一含义的值，只定义一份。
- 同一控件内保持一致：不要一部分尺寸别名到 token、另一部分写具体值而没有理由。

## 8. 高对比度

- HighContrast 是 Light 的子集：只覆盖 Primary 和中性条目，其余 key 不写，回落到默认变体。
- **不要**为按色相区分的变体写高对比度条目（Button 的 Secondary / Tertiary / Success / Warning / Danger / Colorful，Label 的各色标签，状态前景色等）。
- **不要**把阴影置空：`BoxShadows` 保持回落。
- 明显是刻意设定的值**不要**覆盖，即使它看起来在高对比度下不合适，例如 `PipsPagerButtonForeground`（0.5 透明度 + 黑色）、`TextBlock*Foreground` 的几档灰阶、输入框 `Classes="Bordered"` 的那组资源。
- 与回落值相同的条目（如透明底色）、会改变类型的条目也不写。
- 系统颜色一律通过 `HighContrastKeys` 类引用，**禁止** `WindowColor`、`HighlightColor` 这类字符串 key。
- 强调底色与文字按 Highlight / HighlightText 配对；普通底色与内容用 Window / WindowText；边框和状态用 Hotlight、ButtonFace、ButtonText、GrayText。
- 高对比度的取值是设计决定，需要人工逐页过，不能只靠规则推导。

## 9. 命名

- `<Control><Part><State><Role>`，例如 `PaginationItemActiveBackground`、`ButtonGroupLargePadding`。
- 不用 `Control*` 这类泛前缀。
- 已有的公开 key 不改名，包括历史上的拼写错误（`Calender*`）；要改名单独处理。

## 10. 公开契约

- 已有的 key：名字、类型、在 Light / Dark 下的实际取值都不能变。
- 新增 key 即新增公开 API，需要能说明「使用方会想改它」。
- 删除未使用的 key 属于契约变更，单独成提交或 PR，并在提交信息里列出全部 key。
- 字面量换成资源时，替换前后的实际取值必须一致。

## 11. 验收清单

1. `Controls`、`Styles` 中 `Semi*` L1 零出现，硬编码颜色、`Thickness`、`CornerRadius`、`FontSize` 零出现（预览除外）。
2. 整个 `Themes` 中 `MixerExtension` 零出现。
3. Light / Dark key 集合相同；HighContrast 是 Light 的子集；与 Shared 无重叠；四套索引与文件一一对应，并按文件名排序。
4. 所有字典里引用的 token 名，在目标版本的常量类中都存在。
5. HighContrast 中零字符串 key（图标除外）。
6. 对基线已有的 key：逐个解析成实际颜色或数值，Light / Dark 下与改造前相同。
7. 模板里的字面量替换：按同一行同一属性配对，替换前后取值相同。
8. 构建零错误；测试全过；Demo 启动无资源解析报错。
9. 亮、暗、高对比度各实际过一遍界面。

第 1 项的 L1 引用和第 2–5 项由 `tools/Semi.Avalonia.Llms` 检查，退出码非零即失败；模板字面量、取值对比和界面走查靠人工。

## 12. Semi.Avalonia 当前状态

2026-12-06 改造后（分支 `refactor/theme-resource-layering`）：

- 已合规：`Controls` 无 L1 引用、无 Mixer，L2 别名全部走 `x:Static`，四套索引有序，主包 / DataGrid / ColorPicker 的高对比度变体已注册。
- `Semi.Avalonia.TreeDataGrid` 未改造，仍是扁平的 `Light.axaml` / `Dark.axaml` / `Shared.axaml` 和字符串 key：它的目标框架是 `net6.0`，而主包只出 net8.0 / net10.0，拿不到 `VariableKeys` 的编译期引用。
- 模板里单处使用的间距字面量按第 6 节保留（`DatePicker`、`TimePicker`、`Slider` 等）。
- 已知但未处理的公开 key：`ColorSliderThumbBorderBrush` 实际类型是 `Thickness`（名字是历史遗留）；`ColorViewComponentNumericMargin` 是 `x:Double` 却写着 `Thickness` 的值，且没有使用处。
- 第 11 节第 9 条（各主题实际过一遍界面）尚未执行。

`Tokens/Light.axaml`、`Tokens/Dark.axaml` 里的十六进制颜色和 L1 引用属于 token 定义本身，不在整改范围内。
