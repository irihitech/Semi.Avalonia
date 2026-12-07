# Semi.Avalonia tokens

Every resource key of the theme, extracted from the sources of version 12.2.0-beta1. Use the key with `DynamicResource`, or the `VariableKeys` member with `x:Static` — a mistyped member fails at build time.

```xml
<Border Background="{DynamicResource SemiColorPrimary}" />
<Border Background="{DynamicResource {x:Static semi:VariableKeys.ColorPrimary}}" />
```


## Sizing

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiHeightControlSmall` | `VariableKeys.HeightControlSmall` | Double | 24 | 表单项高度 - 小尺寸 |
| `SemiHeightControlDefault` | `VariableKeys.HeightControlDefault` | Double | 32 | 表单项高度 - 默认尺寸 |
| `SemiHeightControlLarge` | `VariableKeys.HeightControlLarge` | Double | 40 | 表单项高度 - 大尺寸 |
| `SemiWidthIconExtraSmall` | `VariableKeys.WidthIconExtraSmall` | Double | 8 | 图标尺寸 - 超小 |
| `SemiWidthIconSmall` | `VariableKeys.WidthIconSmall` | Double | 12 | 图标尺寸 - 小 |
| `SemiWidthIconMedium` | `VariableKeys.WidthIconMedium` | Double | 16 | 图标尺寸 - 中 |
| `SemiWidthIconLarge` | `VariableKeys.WidthIconLarge` | Double | 20 | 图标尺寸 - 大 |
| `SemiWidthIconExtraLarge` | `VariableKeys.WidthIconExtraLarge` | Double | 24 | 图标尺寸 - 超大 |

## Border

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiBorderSpacing` | `VariableKeys.BorderSpacing` | Double | 0 | 描边间距 - 零 |
| `SemiBorderSpacingControl` | `VariableKeys.BorderSpacingControl` | Double | 1 | 描边间距 - 默认状态 |
| `SemiBorderSpacingControlFocus` | `VariableKeys.BorderSpacingControlFocus` | Double | 1 | 描边间距 - focus 状态 |
| `SemiBorderThickness` | `VariableKeys.BorderThickness` | Thickness | 0 | 描边宽度 - 零 |
| `SemiBorderThicknessControl` | `VariableKeys.BorderThicknessControl` | Thickness | 1 | 描边宽度 - 默认状态 |
| `SemiBorderThicknessControlFocus` | `VariableKeys.BorderThicknessControlFocus` | Thickness | 1 | 描边宽度 - focus 状态 |
| `SemiBorderRadiusSpacingExtraSmall` | `VariableKeys.BorderRadiusSpacingExtraSmall` | Double | 3 | 半径 - 超小 |
| `SemiBorderRadiusSpacingSmall` | `VariableKeys.BorderRadiusSpacingSmall` | Double | 3 | 半径 - 小 |
| `SemiBorderRadiusSpacingMedium` | `VariableKeys.BorderRadiusSpacingMedium` | Double | 6 | 半径 - 中 |
| `SemiBorderRadiusSpacingLarge` | `VariableKeys.BorderRadiusSpacingLarge` | Double | 12 | 半径 - 大 |
| `SemiBorderRadiusSpacingFull` | `VariableKeys.BorderRadiusSpacingFull` | Double | 9999 | 半径 - 全圆 |
| `SemiBorderRadiusExtraSmall` | `VariableKeys.BorderRadiusExtraSmall` | CornerRadius | 3 | 圆角 - 超小 |
| `SemiBorderRadiusSmall` | `VariableKeys.BorderRadiusSmall` | CornerRadius | 3 | 圆角 - 小 |
| `SemiBorderRadiusMedium` | `VariableKeys.BorderRadiusMedium` | CornerRadius | 6 | 圆角 - 中 |
| `SemiBorderRadiusLarge` | `VariableKeys.BorderRadiusLarge` | CornerRadius | 12 | 圆角 - 大 |
| `SemiBorderRadiusFull` | `VariableKeys.BorderRadiusFull` | CornerRadius | 9999 | 圆角 - 全圆 |

## Spacing

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiSpacingNone` | `VariableKeys.SpacingNone` | Double | 0 | 间距 - 零 |
| `SemiSpacingSuperTight` | `VariableKeys.SpacingSuperTight` | Double | 2 | 间距 - 极紧凑 |
| `SemiSpacingExtraTight` | `VariableKeys.SpacingExtraTight` | Double | 4 | 间距 - 超紧凑 |
| `SemiSpacingTight` | `VariableKeys.SpacingTight` | Double | 8 | 间距 - 紧凑 |
| `SemiSpacingBaseTight` | `VariableKeys.SpacingBaseTight` | Double | 12 | 间距 - 偏紧凑 |
| `SemiSpacingBase` | `VariableKeys.SpacingBase` | Double | 16 | 间距 - 默认 |
| `SemiSpacingBaseLoose` | `VariableKeys.SpacingBaseLoose` | Double | 20 | 间距 - 偏宽松 |
| `SemiSpacingLoose` | `VariableKeys.SpacingLoose` | Double | 24 | 间距 - 宽松 |
| `SemiSpacingExtraLoose` | `VariableKeys.SpacingExtraLoose` | Double | 32 | 间距 - 超宽松 |
| `SemiSpacingSuperLoose` | `VariableKeys.SpacingSuperLoose` | Double | 40 | 间距 - 极宽松 |

## Thickness

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiThicknessNone` | `VariableKeys.ThicknessNone` | Thickness | 0 | 宽度 - 零 |
| `SemiThicknessSuperTight` | `VariableKeys.ThicknessSuperTight` | Thickness | 2 | 宽度 - 极紧凑 |
| `SemiThicknessExtraTight` | `VariableKeys.ThicknessExtraTight` | Thickness | 4 | 宽度 - 超紧凑 |
| `SemiThicknessTight` | `VariableKeys.ThicknessTight` | Thickness | 8 | 宽度 - 紧凑 |
| `SemiThicknessBaseTight` | `VariableKeys.ThicknessBaseTight` | Thickness | 12 | 宽度 - 偏紧凑 |
| `SemiThicknessBase` | `VariableKeys.ThicknessBase` | Thickness | 16 | 宽度 - 默认 |
| `SemiThicknessBaseLoose` | `VariableKeys.ThicknessBaseLoose` | Thickness | 20 | 宽度 - 偏宽松 |
| `SemiThicknessLoose` | `VariableKeys.ThicknessLoose` | Thickness | 24 | 宽度 - 宽松 |
| `SemiThicknessExtraLoose` | `VariableKeys.ThicknessExtraLoose` | Thickness | 32 | 宽度 - 超宽松 |
| `SemiThicknessSuperLoose` | `VariableKeys.ThicknessSuperLoose` | Thickness | 40 | 宽度 - 极宽松 |

## Font

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiFontSizeSmall` | `VariableKeys.FontSizeSmall` | Double | 12 | 小文本字号 |
| `SemiFontSizeRegular` | `VariableKeys.FontSizeRegular` | Double | 14 | 常规文本字号 |
| `SemiFontSizeHeader6` | `VariableKeys.FontSizeHeader6` | Double | 16 | 六级标题字号 |
| `SemiFontSizeHeader5` | `VariableKeys.FontSizeHeader5` | Double | 18 | 五级标题字号 |
| `SemiFontSizeHeader4` | `VariableKeys.FontSizeHeader4` | Double | 20 | 四级标题字号 |
| `SemiFontSizeHeader3` | `VariableKeys.FontSizeHeader3` | Double | 24 | 三级标题字号 |
| `SemiFontSizeHeader2` | `VariableKeys.FontSizeHeader2` | Double | 28 | 二级标题字号 |
| `SemiFontSizeHeader1` | `VariableKeys.FontSizeHeader1` | Double | 32 | 一级标题字号 |
| `SemiFontWeightLight` | `VariableKeys.FontWeightLight` | FontWeight | 200 | 字重 - 轻 |
| `SemiFontWeightRegular` | `VariableKeys.FontWeightRegular` | FontWeight | 400 | 字重 - 常规 |
| `SemiFontWeightBold` | `VariableKeys.FontWeightBold` | FontWeight | 600 | 字重 - 粗 |
| `SemiFontFamilyRegular` | `VariableKeys.FontFamilyRegular` | FontFamily | fonts:Inter#Inter, Inter, -apple-system, BlinkMacSystemFont, PingFang SC, |  |

## Color

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiColorWhite` | `VariableKeys.ColorWhite` | Brush | White |  |
| `SemiColorBlack` | `VariableKeys.ColorBlack` | Brush | Black |  |
| `SemiColorPrimary` | `VariableKeys.ColorPrimary` | Brush | #0064FA |  |
| `SemiColorPrimaryPointerover` | `VariableKeys.ColorPrimaryPointerover` | Brush | #0062D6 |  |
| `SemiColorPrimaryActive` | `VariableKeys.ColorPrimaryActive` | Brush | #004FB3 |  |
| `SemiColorPrimaryDisabled` | `VariableKeys.ColorPrimaryDisabled` | Brush | #98CDFD |  |
| `SemiColorPrimaryLight` | `VariableKeys.ColorPrimaryLight` | Brush | #EAF5FF |  |
| `SemiColorPrimaryLightPointerover` | `VariableKeys.ColorPrimaryLightPointerover` | Brush | #CBE7FE |  |
| `SemiColorPrimaryLightActive` | `VariableKeys.ColorPrimaryLightActive` | Brush | #98CDFD |  |
| `SemiColorSecondary` | `VariableKeys.ColorSecondary` | Brush | #0095EE |  |
| `SemiColorSecondaryPointerover` | `VariableKeys.ColorSecondaryPointerover` | Brush | #007BCA |  |
| `SemiColorSecondaryActive` | `VariableKeys.ColorSecondaryActive` | Brush | #0063A7 |  |
| `SemiColorSecondaryDisabled` | `VariableKeys.ColorSecondaryDisabled` | Brush | #95D8F8 |  |
| `SemiColorSecondaryLight` | `VariableKeys.ColorSecondaryLight` | Brush | #E9F7FD |  |
| `SemiColorSecondaryLightPointerover` | `VariableKeys.ColorSecondaryLightPointerover` | Brush | #C9ECFC |  |
| `SemiColorSecondaryLightActive` | `VariableKeys.ColorSecondaryLightActive` | Brush | #95D8F8 |  |
| `SemiColorTertiary` | `VariableKeys.ColorTertiary` | Brush | #6B7075 |  |
| `SemiColorTertiaryPointerover` | `VariableKeys.ColorTertiaryPointerover` | Brush | #555B61 |  |
| `SemiColorTertiaryActive` | `VariableKeys.ColorTertiaryActive` | Brush | #41464C |  |
| `SemiColorTertiaryLight` | `VariableKeys.ColorTertiaryLight` | Brush | #F9F9F9 |  |
| `SemiColorTertiaryLightPointerover` | `VariableKeys.ColorTertiaryLightPointerover` | Brush | #E6E8EA |  |
| `SemiColorTertiaryLightActive` | `VariableKeys.ColorTertiaryLightActive` | Brush | #C6CACD |  |
| `SemiColorDanger` | `VariableKeys.ColorDanger` | Brush | #F93920 |  |
| `SemiColorDangerPointerover` | `VariableKeys.ColorDangerPointerover` | Brush | #D52515 |  |
| `SemiColorDangerActive` | `VariableKeys.ColorDangerActive` | Brush | #B2140C |  |
| `SemiColorDangerLight` | `VariableKeys.ColorDangerLight` | Brush | #FEF2ED |  |
| `SemiColorDangerLightPointerover` | `VariableKeys.ColorDangerLightPointerover` | Brush | #FEDDD2 |  |
| `SemiColorDangerLightActive` | `VariableKeys.ColorDangerLightActive` | Brush | #FDB7A5 |  |
| `SemiColorWarning` | `VariableKeys.ColorWarning` | Brush | #FC8800 |  |
| `SemiColorWarningPointerover` | `VariableKeys.ColorWarningPointerover` | Brush | #D26700 |  |
| `SemiColorWarningActive` | `VariableKeys.ColorWarningActive` | Brush | #A84A00 |  |
| `SemiColorWarningLight` | `VariableKeys.ColorWarningLight` | Brush | #FFF8EA |  |
| `SemiColorWarningLightPointerover` | `VariableKeys.ColorWarningLightPointerover` | Brush | #FEEECC |  |
| `SemiColorWarningLightActive` | `VariableKeys.ColorWarningLightActive` | Brush | #FED998 |  |
| `SemiColorSuccess` | `VariableKeys.ColorSuccess` | Brush | #3BB346 |  |
| `SemiColorSuccessPointerover` | `VariableKeys.ColorSuccessPointerover` | Brush | #30953B |  |
| `SemiColorSuccessActive` | `VariableKeys.ColorSuccessActive` | Brush | #25772F |  |
| `SemiColorSuccessDisabled` | `VariableKeys.ColorSuccessDisabled` | Brush | #A4E0A7 |  |
| `SemiColorSuccessLight` | `VariableKeys.ColorSuccessLight` | Brush | #ECF7EC |  |
| `SemiColorSuccessLightPointerover` | `VariableKeys.ColorSuccessLightPointerover` | Brush | #D0F0D1 |  |
| `SemiColorSuccessLightActive` | `VariableKeys.ColorSuccessLightActive` | Brush | #A4E0A7 |  |
| `SemiColorInformation` | `VariableKeys.ColorInformation` | Brush | #0064FA |  |
| `SemiColorInformationPointerover` | `VariableKeys.ColorInformationPointerover` | Brush | #0062D6 |  |
| `SemiColorInformationActive` | `VariableKeys.ColorInformationActive` | Brush | #004FB3 |  |
| `SemiColorInformationDisabled` | `VariableKeys.ColorInformationDisabled` | Brush | #98CDFD |  |
| `SemiColorInformationLight` | `VariableKeys.ColorInformationLight` | Brush | #EAF5FF |  |
| `SemiColorInformationLightPointerover` | `VariableKeys.ColorInformationLightPointerover` | Brush | #CBE7FE |  |
| `SemiColorInformationLightActive` | `VariableKeys.ColorInformationLightActive` | Brush | #98CDFD |  |
| `SemiColorText0` | `VariableKeys.ColorText0` | Brush | #1C1F23 |  |
| `SemiColorText1` | `VariableKeys.ColorText1` | Brush | ref:SemiGrey9Color @ 0.8 opacity |  |
| `SemiColorText2` | `VariableKeys.ColorText2` | Brush | ref:SemiGrey9Color @ 0.62 opacity |  |
| `SemiColorText3` | `VariableKeys.ColorText3` | Brush | ref:SemiGrey9Color @ 0.35 opacity |  |
| `SemiColorBackground0` | `VariableKeys.ColorBackground0` | Brush | White |  |
| `SemiColorBackground1` | `VariableKeys.ColorBackground1` | Brush | White |  |
| `SemiColorBackground2` | `VariableKeys.ColorBackground2` | Brush | White |  |
| `SemiColorBackground3` | `VariableKeys.ColorBackground3` | Brush | White |  |
| `SemiColorBackground4` | `VariableKeys.ColorBackground4` | Brush | White |  |
| `SemiColorFill0` | `VariableKeys.ColorFill0` | Brush | ref:SemiGrey8Color @ 0.05 opacity |  |
| `SemiColorFill1` | `VariableKeys.ColorFill1` | Brush | ref:SemiGrey8Color @ 0.09 opacity |  |
| `SemiColorFill2` | `VariableKeys.ColorFill2` | Brush | ref:SemiGrey8Color @ 0.13 opacity |  |
| `SemiColorBorder` | `VariableKeys.ColorBorder` | Brush | ref:SemiGrey9Color @ 0.08 opacity |  |
| `SemiColorFocusBorder` | `VariableKeys.ColorFocusBorder` | Brush | #0064FA |  |
| `SemiColorDisabledBackground` | `VariableKeys.ColorDisabledBackground` | Brush | #E6E8EA |  |
| `SemiColorDisabledBorder` | `VariableKeys.ColorDisabledBorder` | Brush | #E6E8EA |  |
| `SemiColorDisabledFill` | `VariableKeys.ColorDisabledFill` | Brush | ref:SemiGrey8Color @ 0.02 opacity |  |
| `SemiColorDisabledText` | `VariableKeys.ColorDisabledText` | Brush | ref:SemiGrey9Color @ 0.35 opacity |  |
| `SemiColorLink` | `VariableKeys.ColorLink` | Brush | #0064FA |  |
| `SemiColorLinkPointerover` | `VariableKeys.ColorLinkPointerover` | Brush | #0062D6 |  |
| `SemiColorLinkActive` | `VariableKeys.ColorLinkActive` | Brush | #004FB3 |  |
| `SemiColorLinkVisited` | `VariableKeys.ColorLinkVisited` | Brush | #0064FA |  |
| `SemiColorHighlight` | `VariableKeys.ColorHighlight` | Brush | White |  |
| `SemiColorHighlightBackground` | `VariableKeys.ColorHighlightBackground` | Brush | #FDF398 |  |
| `SemiColorOverlayBackground` | `VariableKeys.ColorOverlayBackground` | Brush | #16161A @ 0.6 opacity |  |
| `SemiColorNavBackground` | `VariableKeys.ColorNavBackground` | Brush | White |  |
| `SemiColorShadow` | `VariableKeys.ColorShadow` | BoxShadows | 0 0 #0A000000 |  |
| `SemiShadowElevated` | `VariableKeys.ShadowElevated` | BoxShadows | 0 0 1 #4A000000, 0 4 14 #1A000000 |  |
| `SemiColorAIGeneral` | `VariableKeys.ColorAIGeneral` | Brush | gradient |  |
| `SemiColorAIGeneralPointerover` | `VariableKeys.ColorAIGeneralPointerover` | Brush | gradient |  |
| `SemiColorAIGeneralActive` | `VariableKeys.ColorAIGeneralActive` | Brush | gradient |  |
| `SemiColorAIGeneralDisabled` | `VariableKeys.ColorAIGeneralDisabled` | Brush | gradient |  |
| `SemiColorAIPurple` | `VariableKeys.ColorAIPurple` | Brush | #A647FF |  |
| `SemiColorAIPurplePointerover` | `VariableKeys.ColorAIPurplePointerover` | Brush | #8636DB |  |
| `SemiColorAIPurpleActive` | `VariableKeys.ColorAIPurpleActive` | Brush | #6928B8 |  |
| `SemiColorAIPurpleDisabled` | `VariableKeys.ColorAIPurpleDisabled` | Brush | #E3B5FF |  |
| `SemiColorAIBackgroundTop` | `VariableKeys.ColorAIBackgroundTop` | Brush | gradient |  |
| `SemiColorAIBackgroundTopPointerover` | `VariableKeys.ColorAIBackgroundTopPointerover` | Brush | gradient |  |
| `SemiColorAIBackgroundTopActive` | `VariableKeys.ColorAIBackgroundTopActive` | Brush | gradient |  |
| `SemiColorAIBackgroundBottom` | `VariableKeys.ColorAIBackgroundBottom` | Brush | gradient |  |
| `SemiColorAIBackgroundBottomPointerover` | `VariableKeys.ColorAIBackgroundBottomPointerover` | Brush | gradient |  |
| `SemiColorAIBackgroundBottomActive` | `VariableKeys.ColorAIBackgroundBottomActive` | Brush | gradient |  |

## Palette

| Resource key | VariableKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiWhite` | `VariableKeys.White` | Brush | White |  |
| `SemiWhiteColor` | `VariableKeys.WhiteColor` | Color | White |  |
| `SemiBlack` | `VariableKeys.Black` | Brush | Black |  |
| `SemiBlackColor` | `VariableKeys.BlackColor` | Color | Black |  |
| `SemiBackground0Color` | `VariableKeys.Background0Color` | Color | White |  |
| `SemiBackground1Color` | `VariableKeys.Background1Color` | Color | White |  |
| `SemiBackground2Color` | `VariableKeys.Background2Color` | Color | White |  |
| `SemiBackground3Color` | `VariableKeys.Background3Color` | Color | White |  |
| `SemiBackground4Color` | `VariableKeys.Background4Color` | Color | White |  |
| `SemiRed0` | `VariableKeys.Red0` | Brush | #FEF2ED |  |
| `SemiRed0Color` | `VariableKeys.Red0Color` | Color | #FEF2ED |  |
| `SemiRed1` | `VariableKeys.Red1` | Brush | #FEDDD2 |  |
| `SemiRed1Color` | `VariableKeys.Red1Color` | Color | #FEDDD2 |  |
| `SemiRed2` | `VariableKeys.Red2` | Brush | #FDB7A5 |  |
| `SemiRed2Color` | `VariableKeys.Red2Color` | Color | #FDB7A5 |  |
| `SemiRed3` | `VariableKeys.Red3` | Brush | #FB9078 |  |
| `SemiRed3Color` | `VariableKeys.Red3Color` | Color | #FB9078 |  |
| `SemiRed4` | `VariableKeys.Red4` | Brush | #FA664C |  |
| `SemiRed4Color` | `VariableKeys.Red4Color` | Color | #FA664C |  |
| `SemiRed5` | `VariableKeys.Red5` | Brush | #F93920 |  |
| `SemiRed5Color` | `VariableKeys.Red5Color` | Color | #F93920 |  |
| `SemiRed6` | `VariableKeys.Red6` | Brush | #D52515 |  |
| `SemiRed6Color` | `VariableKeys.Red6Color` | Color | #D52515 |  |
| `SemiRed7` | `VariableKeys.Red7` | Brush | #B2140C |  |
| `SemiRed7Color` | `VariableKeys.Red7Color` | Color | #B2140C |  |
| `SemiRed8` | `VariableKeys.Red8` | Brush | #8E0805 |  |
| `SemiRed8Color` | `VariableKeys.Red8Color` | Color | #8E0805 |  |
| `SemiRed9` | `VariableKeys.Red9` | Brush | #6A0103 |  |
| `SemiRed9Color` | `VariableKeys.Red9Color` | Color | #6A0103 |  |
| `SemiPink0` | `VariableKeys.Pink0` | Brush | #FDECEF |  |
| `SemiPink0Color` | `VariableKeys.Pink0Color` | Color | #FDECEF |  |
| `SemiPink1` | `VariableKeys.Pink1` | Brush | #FBCFD8 |  |
| `SemiPink1Color` | `VariableKeys.Pink1Color` | Color | #FBCFD8 |  |
| `SemiPink2` | `VariableKeys.Pink2` | Brush | #F6A0B5 |  |
| `SemiPink2Color` | `VariableKeys.Pink2Color` | Color | #F6A0B5 |  |
| `SemiPink3` | `VariableKeys.Pink3` | Brush | #F27396 |  |
| `SemiPink3Color` | `VariableKeys.Pink3Color` | Color | #F27396 |  |
| `SemiPink4` | `VariableKeys.Pink4` | Brush | #ED487B |  |
| `SemiPink4Color` | `VariableKeys.Pink4Color` | Color | #ED487B |  |
| `SemiPink5` | `VariableKeys.Pink5` | Brush | #E91E63 |  |
| `SemiPink5Color` | `VariableKeys.Pink5Color` | Color | #E91E63 |  |
| `SemiPink6` | `VariableKeys.Pink6` | Brush | #C51356 |  |
| `SemiPink6Color` | `VariableKeys.Pink6Color` | Color | #C51356 |  |
| `SemiPink7` | `VariableKeys.Pink7` | Brush | #A20B48 |  |
| `SemiPink7Color` | `VariableKeys.Pink7Color` | Color | #A20B48 |  |
| `SemiPink8` | `VariableKeys.Pink8` | Brush | #7E053A |  |
| `SemiPink8Color` | `VariableKeys.Pink8Color` | Color | #7E053A |  |
| `SemiPink9` | `VariableKeys.Pink9` | Brush | #5A012B |  |
| `SemiPink9Color` | `VariableKeys.Pink9Color` | Color | #5A012B |  |
| `SemiAmber0` | `VariableKeys.Amber0` | Brush | #FEFBEB |  |
| `SemiAmber0Color` | `VariableKeys.Amber0Color` | Color | #FEFBEB |  |
| `SemiAmber1` | `VariableKeys.Amber1` | Brush | #FCF5CE |  |
| `SemiAmber1Color` | `VariableKeys.Amber1Color` | Color | #FCF5CE |  |
| `SemiAmber2` | `VariableKeys.Amber2` | Brush | #F9E89E |  |
| `SemiAmber2Color` | `VariableKeys.Amber2Color` | Color | #F9E89E |  |
| `SemiAmber3` | `VariableKeys.Amber3` | Brush | #F6D86F |  |
| `SemiAmber3Color` | `VariableKeys.Amber3Color` | Color | #F6D86F |  |
| `SemiAmber4` | `VariableKeys.Amber4` | Brush | #F3C641 |  |
| `SemiAmber4Color` | `VariableKeys.Amber4Color` | Color | #F3C641 |  |
| `SemiAmber5` | `VariableKeys.Amber5` | Brush | #F0B114 |  |
| `SemiAmber5Color` | `VariableKeys.Amber5Color` | Color | #F0B114 |  |
| `SemiAmber6` | `VariableKeys.Amber6` | Brush | #C88A0F |  |
| `SemiAmber6Color` | `VariableKeys.Amber6Color` | Color | #C88A0F |  |
| `SemiAmber7` | `VariableKeys.Amber7` | Brush | #A0660A |  |
| `SemiAmber7Color` | `VariableKeys.Amber7Color` | Color | #A0660A |  |
| `SemiAmber8` | `VariableKeys.Amber8` | Brush | #784606 |  |
| `SemiAmber8Color` | `VariableKeys.Amber8Color` | Color | #784606 |  |
| `SemiAmber9` | `VariableKeys.Amber9` | Brush | #502B03 |  |
| `SemiAmber9Color` | `VariableKeys.Amber9Color` | Color | #502B03 |  |
| `SemiOrange0` | `VariableKeys.Orange0` | Brush | #FFF8EA |  |
| `SemiOrange0Color` | `VariableKeys.Orange0Color` | Color | #FFF8EA |  |
| `SemiOrange1` | `VariableKeys.Orange1` | Brush | #FEEECC |  |
| `SemiOrange1Color` | `VariableKeys.Orange1Color` | Color | #FEEECC |  |
| `SemiOrange2` | `VariableKeys.Orange2` | Brush | #FED998 |  |
| `SemiOrange2Color` | `VariableKeys.Orange2Color` | Color | #FED998 |  |
| `SemiOrange3` | `VariableKeys.Orange3` | Brush | #FDC165 |  |
| `SemiOrange3Color` | `VariableKeys.Orange3Color` | Color | #FDC165 |  |
| `SemiOrange4` | `VariableKeys.Orange4` | Brush | #FDA633 |  |
| `SemiOrange4Color` | `VariableKeys.Orange4Color` | Color | #FDA633 |  |
| `SemiOrange5` | `VariableKeys.Orange5` | Brush | #FC8800 |  |
| `SemiOrange5Color` | `VariableKeys.Orange5Color` | Color | #FC8800 |  |
| `SemiOrange6` | `VariableKeys.Orange6` | Brush | #D26700 |  |
| `SemiOrange6Color` | `VariableKeys.Orange6Color` | Color | #D26700 |  |
| `SemiOrange7` | `VariableKeys.Orange7` | Brush | #A84A00 |  |
| `SemiOrange7Color` | `VariableKeys.Orange7Color` | Color | #A84A00 |  |
| `SemiOrange8` | `VariableKeys.Orange8` | Brush | #7E3100 |  |
| `SemiOrange8Color` | `VariableKeys.Orange8Color` | Color | #7E3100 |  |
| `SemiOrange9` | `VariableKeys.Orange9` | Brush | #541D00 |  |
| `SemiOrange9Color` | `VariableKeys.Orange9Color` | Color | #541D00 |  |
| `SemiYellow0` | `VariableKeys.Yellow0` | Brush | #FFFDEA |  |
| `SemiYellow0Color` | `VariableKeys.Yellow0Color` | Color | #FFFDEA |  |
| `SemiYellow1` | `VariableKeys.Yellow1` | Brush | #FEFBCB |  |
| `SemiYellow1Color` | `VariableKeys.Yellow1Color` | Color | #FEFBCB |  |
| `SemiYellow2` | `VariableKeys.Yellow2` | Brush | #FDF398 |  |
| `SemiYellow2Color` | `VariableKeys.Yellow2Color` | Color | #FDF398 |  |
| `SemiYellow3` | `VariableKeys.Yellow3` | Brush | #FCE865 |  |
| `SemiYellow3Color` | `VariableKeys.Yellow3Color` | Color | #FCE865 |  |
| `SemiYellow4` | `VariableKeys.Yellow4` | Brush | #FBDA32 |  |
| `SemiYellow4Color` | `VariableKeys.Yellow4Color` | Color | #FBDA32 |  |
| `SemiYellow5` | `VariableKeys.Yellow5` | Brush | #FAC800 |  |
| `SemiYellow5Color` | `VariableKeys.Yellow5Color` | Color | #FAC800 |  |
| `SemiYellow6` | `VariableKeys.Yellow6` | Brush | #D0AA00 |  |
| `SemiYellow6Color` | `VariableKeys.Yellow6Color` | Color | #D0AA00 |  |
| `SemiYellow7` | `VariableKeys.Yellow7` | Brush | #A78B00 |  |
| `SemiYellow7Color` | `VariableKeys.Yellow7Color` | Color | #A78B00 |  |
| `SemiYellow8` | `VariableKeys.Yellow8` | Brush | #7D6A00 |  |
| `SemiYellow8Color` | `VariableKeys.Yellow8Color` | Color | #7D6A00 |  |
| `SemiYellow9` | `VariableKeys.Yellow9` | Brush | #534800 |  |
| `SemiYellow9Color` | `VariableKeys.Yellow9Color` | Color | #534800 |  |
| `SemiLime0` | `VariableKeys.Lime0` | Brush | #F2FAE6 |  |
| `SemiLime0Color` | `VariableKeys.Lime0Color` | Color | #F2FAE6 |  |
| `SemiLime1` | `VariableKeys.Lime1` | Brush | #E3F6C5 |  |
| `SemiLime1Color` | `VariableKeys.Lime1Color` | Color | #E3F6C5 |  |
| `SemiLime2` | `VariableKeys.Lime2` | Brush | #CBED8E |  |
| `SemiLime2Color` | `VariableKeys.Lime2Color` | Color | #CBED8E |  |
| `SemiLime3` | `VariableKeys.Lime3` | Brush | #B7E35B |  |
| `SemiLime3Color` | `VariableKeys.Lime3Color` | Color | #B7E35B |  |
| `SemiLime4` | `VariableKeys.Lime4` | Brush | #A7DA2C |  |
| `SemiLime4Color` | `VariableKeys.Lime4Color` | Color | #A7DA2C |  |
| `SemiLime5` | `VariableKeys.Lime5` | Brush | #9BD100 |  |
| `SemiLime5Color` | `VariableKeys.Lime5Color` | Color | #9BD100 |  |
| `SemiLime6` | `VariableKeys.Lime6` | Brush | #7EAE00 |  |
| `SemiLime6Color` | `VariableKeys.Lime6Color` | Color | #7EAE00 |  |
| `SemiLime7` | `VariableKeys.Lime7` | Brush | #638B00 |  |
| `SemiLime7Color` | `VariableKeys.Lime7Color` | Color | #638B00 |  |
| `SemiLime8` | `VariableKeys.Lime8` | Brush | #486800 |  |
| `SemiLime8Color` | `VariableKeys.Lime8Color` | Color | #486800 |  |
| `SemiLime9` | `VariableKeys.Lime9` | Brush | #2F4600 |  |
| `SemiLime9Color` | `VariableKeys.Lime9Color` | Color | #2F4600 |  |
| `SemiLightGreen0` | `VariableKeys.LightGreen0` | Brush | #F3F8EC |  |
| `SemiLightGreen0Color` | `VariableKeys.LightGreen0Color` | Color | #F3F8EC |  |
| `SemiLightGreen1` | `VariableKeys.LightGreen1` | Brush | #E3F0D0 |  |
| `SemiLightGreen1Color` | `VariableKeys.LightGreen1Color` | Color | #E3F0D0 |  |
| `SemiLightGreen2` | `VariableKeys.LightGreen2` | Brush | #C8E2A5 |  |
| `SemiLightGreen2Color` | `VariableKeys.LightGreen2Color` | Color | #C8E2A5 |  |
| `SemiLightGreen3` | `VariableKeys.LightGreen3` | Brush | #ADD37E |  |
| `SemiLightGreen3Color` | `VariableKeys.LightGreen3Color` | Color | #ADD37E |  |
| `SemiLightGreen4` | `VariableKeys.LightGreen4` | Brush | #93C55B |  |
| `SemiLightGreen4Color` | `VariableKeys.LightGreen4Color` | Color | #93C55B |  |
| `SemiLightGreen5` | `VariableKeys.LightGreen5` | Brush | #7BB63C |  |
| `SemiLightGreen5Color` | `VariableKeys.LightGreen5Color` | Color | #7BB63C |  |
| `SemiLightGreen6` | `VariableKeys.LightGreen6` | Brush | #649830 |  |
| `SemiLightGreen6Color` | `VariableKeys.LightGreen6Color` | Color | #649830 |  |
| `SemiLightGreen7` | `VariableKeys.LightGreen7` | Brush | #4E7926 |  |
| `SemiLightGreen7Color` | `VariableKeys.LightGreen7Color` | Color | #4E7926 |  |
| `SemiLightGreen8` | `VariableKeys.LightGreen8` | Brush | #395B1B |  |
| `SemiLightGreen8Color` | `VariableKeys.LightGreen8Color` | Color | #395B1B |  |
| `SemiLightGreen9` | `VariableKeys.LightGreen9` | Brush | #253D12 |  |
| `SemiLightGreen9Color` | `VariableKeys.LightGreen9Color` | Color | #253D12 |  |
| `SemiGreen0` | `VariableKeys.Green0` | Brush | #ECF7EC |  |
| `SemiGreen0Color` | `VariableKeys.Green0Color` | Color | #ECF7EC |  |
| `SemiGreen1` | `VariableKeys.Green1` | Brush | #D0F0D1 |  |
| `SemiGreen1Color` | `VariableKeys.Green1Color` | Color | #D0F0D1 |  |
| `SemiGreen2` | `VariableKeys.Green2` | Brush | #A4E0A7 |  |
| `SemiGreen2Color` | `VariableKeys.Green2Color` | Color | #A4E0A7 |  |
| `SemiGreen3` | `VariableKeys.Green3` | Brush | #7DD182 |  |
| `SemiGreen3Color` | `VariableKeys.Green3Color` | Color | #7DD182 |  |
| `SemiGreen4` | `VariableKeys.Green4` | Brush | #5AC262 |  |
| `SemiGreen4Color` | `VariableKeys.Green4Color` | Color | #5AC262 |  |
| `SemiGreen5` | `VariableKeys.Green5` | Brush | #3BB346 |  |
| `SemiGreen5Color` | `VariableKeys.Green5Color` | Color | #3BB346 |  |
| `SemiGreen6` | `VariableKeys.Green6` | Brush | #30953B |  |
| `SemiGreen6Color` | `VariableKeys.Green6Color` | Color | #30953B |  |
| `SemiGreen7` | `VariableKeys.Green7` | Brush | #25772F |  |
| `SemiGreen7Color` | `VariableKeys.Green7Color` | Color | #25772F |  |
| `SemiGreen8` | `VariableKeys.Green8` | Brush | #1B5924 |  |
| `SemiGreen8Color` | `VariableKeys.Green8Color` | Color | #1B5924 |  |
| `SemiGreen9` | `VariableKeys.Green9` | Brush | #113C18 |  |
| `SemiGreen9Color` | `VariableKeys.Green9Color` | Color | #113C18 |  |
| `SemiCyan0` | `VariableKeys.Cyan0` | Brush | #E5F7F8 |  |
| `SemiCyan0Color` | `VariableKeys.Cyan0Color` | Color | #E5F7F8 |  |
| `SemiCyan1` | `VariableKeys.Cyan1` | Brush | #C2EFF0 |  |
| `SemiCyan1Color` | `VariableKeys.Cyan1Color` | Color | #C2EFF0 |  |
| `SemiCyan2` | `VariableKeys.Cyan2` | Brush | #8ADDE2 |  |
| `SemiCyan2Color` | `VariableKeys.Cyan2Color` | Color | #8ADDE2 |  |
| `SemiCyan3` | `VariableKeys.Cyan3` | Brush | #58CBD3 |  |
| `SemiCyan3Color` | `VariableKeys.Cyan3Color` | Color | #58CBD3 |  |
| `SemiCyan4` | `VariableKeys.Cyan4` | Brush | #2CB8C5 |  |
| `SemiCyan4Color` | `VariableKeys.Cyan4Color` | Color | #2CB8C5 |  |
| `SemiCyan5` | `VariableKeys.Cyan5` | Brush | #05A4B6 |  |
| `SemiCyan5Color` | `VariableKeys.Cyan5Color` | Color | #05A4B6 |  |
| `SemiCyan6` | `VariableKeys.Cyan6` | Brush | #038698 |  |
| `SemiCyan6Color` | `VariableKeys.Cyan6Color` | Color | #038698 |  |
| `SemiCyan7` | `VariableKeys.Cyan7` | Brush | #016979 |  |
| `SemiCyan7Color` | `VariableKeys.Cyan7Color` | Color | #016979 |  |
| `SemiCyan8` | `VariableKeys.Cyan8` | Brush | #004D5B |  |
| `SemiCyan8Color` | `VariableKeys.Cyan8Color` | Color | #004D5B |  |
| `SemiCyan9` | `VariableKeys.Cyan9` | Brush | #00323D |  |
| `SemiCyan9Color` | `VariableKeys.Cyan9Color` | Color | #00323D |  |
| `SemiTeal0` | `VariableKeys.Teal0` | Brush | #E4F7F4 |  |
| `SemiTeal0Color` | `VariableKeys.Teal0Color` | Color | #E4F7F4 |  |
| `SemiTeal1` | `VariableKeys.Teal1` | Brush | #C0F0E8 |  |
| `SemiTeal1Color` | `VariableKeys.Teal1Color` | Color | #C0F0E8 |  |
| `SemiTeal2` | `VariableKeys.Teal2` | Brush | #87E0D3 |  |
| `SemiTeal2Color` | `VariableKeys.Teal2Color` | Color | #87E0D3 |  |
| `SemiTeal3` | `VariableKeys.Teal3` | Brush | #54D1C1 |  |
| `SemiTeal3Color` | `VariableKeys.Teal3Color` | Color | #54D1C1 |  |
| `SemiTeal4` | `VariableKeys.Teal4` | Brush | #27C2B0 |  |
| `SemiTeal4Color` | `VariableKeys.Teal4Color` | Color | #27C2B0 |  |
| `SemiTeal5` | `VariableKeys.Teal5` | Brush | #00B3A1 |  |
| `SemiTeal5Color` | `VariableKeys.Teal5Color` | Color | #00B3A1 |  |
| `SemiTeal6` | `VariableKeys.Teal6` | Brush | #009589 |  |
| `SemiTeal6Color` | `VariableKeys.Teal6Color` | Color | #009589 |  |
| `SemiTeal7` | `VariableKeys.Teal7` | Brush | #00776F |  |
| `SemiTeal7Color` | `VariableKeys.Teal7Color` | Color | #00776F |  |
| `SemiTeal8` | `VariableKeys.Teal8` | Brush | #005955 |  |
| `SemiTeal8Color` | `VariableKeys.Teal8Color` | Color | #005955 |  |
| `SemiTeal9` | `VariableKeys.Teal9` | Brush | #003C3A |  |
| `SemiTeal9Color` | `VariableKeys.Teal9Color` | Color | #003C3A |  |
| `SemiLightBlue0` | `VariableKeys.LightBlue0` | Brush | #E9F7FD |  |
| `SemiLightBlue0Color` | `VariableKeys.LightBlue0Color` | Color | #E9F7FD |  |
| `SemiLightBlue1` | `VariableKeys.LightBlue1` | Brush | #C9ECFC |  |
| `SemiLightBlue1Color` | `VariableKeys.LightBlue1Color` | Color | #C9ECFC |  |
| `SemiLightBlue2` | `VariableKeys.LightBlue2` | Brush | #95D8F8 |  |
| `SemiLightBlue2Color` | `VariableKeys.LightBlue2Color` | Color | #95D8F8 |  |
| `SemiLightBlue3` | `VariableKeys.LightBlue3` | Brush | #62C3F5 |  |
| `SemiLightBlue3Color` | `VariableKeys.LightBlue3Color` | Color | #62C3F5 |  |
| `SemiLightBlue4` | `VariableKeys.LightBlue4` | Brush | #30ACF1 |  |
| `SemiLightBlue4Color` | `VariableKeys.LightBlue4Color` | Color | #30ACF1 |  |
| `SemiLightBlue5` | `VariableKeys.LightBlue5` | Brush | #0095EE |  |
| `SemiLightBlue5Color` | `VariableKeys.LightBlue5Color` | Color | #0095EE |  |
| `SemiLightBlue6` | `VariableKeys.LightBlue6` | Brush | #007BCA |  |
| `SemiLightBlue6Color` | `VariableKeys.LightBlue6Color` | Color | #007BCA |  |
| `SemiLightBlue7` | `VariableKeys.LightBlue7` | Brush | #0063A7 |  |
| `SemiLightBlue7Color` | `VariableKeys.LightBlue7Color` | Color | #0063A7 |  |
| `SemiLightBlue8` | `VariableKeys.LightBlue8` | Brush | #004B83 |  |
| `SemiLightBlue8Color` | `VariableKeys.LightBlue8Color` | Color | #004B83 |  |
| `SemiLightBlue9` | `VariableKeys.LightBlue9` | Brush | #00355F |  |
| `SemiLightBlue9Color` | `VariableKeys.LightBlue9Color` | Color | #00355F |  |
| `SemiBlue0` | `VariableKeys.Blue0` | Brush | #EAF5FF |  |
| `SemiBlue0Color` | `VariableKeys.Blue0Color` | Color | #EAF5FF |  |
| `SemiBlue1` | `VariableKeys.Blue1` | Brush | #CBE7FE |  |
| `SemiBlue1Color` | `VariableKeys.Blue1Color` | Color | #CBE7FE |  |
| `SemiBlue2` | `VariableKeys.Blue2` | Brush | #98CDFD |  |
| `SemiBlue2Color` | `VariableKeys.Blue2Color` | Color | #98CDFD |  |
| `SemiBlue3` | `VariableKeys.Blue3` | Brush | #65B2FC |  |
| `SemiBlue3Color` | `VariableKeys.Blue3Color` | Color | #65B2FC |  |
| `SemiBlue4` | `VariableKeys.Blue4` | Brush | #3295FB |  |
| `SemiBlue4Color` | `VariableKeys.Blue4Color` | Color | #3295FB |  |
| `SemiBlue5` | `VariableKeys.Blue5` | Brush | #0064FA |  |
| `SemiBlue5Color` | `VariableKeys.Blue5Color` | Color | #0064FA |  |
| `SemiBlue6` | `VariableKeys.Blue6` | Brush | #0062D6 |  |
| `SemiBlue6Color` | `VariableKeys.Blue6Color` | Color | #0062D6 |  |
| `SemiBlue7` | `VariableKeys.Blue7` | Brush | #004FB3 |  |
| `SemiBlue7Color` | `VariableKeys.Blue7Color` | Color | #004FB3 |  |
| `SemiBlue8` | `VariableKeys.Blue8` | Brush | #003D8F |  |
| `SemiBlue8Color` | `VariableKeys.Blue8Color` | Color | #003D8F |  |
| `SemiBlue9` | `VariableKeys.Blue9` | Brush | #002C6B |  |
| `SemiBlue9Color` | `VariableKeys.Blue9Color` | Color | #002C6B |  |
| `SemiIndigo0` | `VariableKeys.Indigo0` | Brush | #ECEFF8 |  |
| `SemiIndigo0Color` | `VariableKeys.Indigo0Color` | Color | #ECEFF8 |  |
| `SemiIndigo1` | `VariableKeys.Indigo1` | Brush | #D1D8F0 |  |
| `SemiIndigo1Color` | `VariableKeys.Indigo1Color` | Color | #D1D8F0 |  |
| `SemiIndigo2` | `VariableKeys.Indigo2` | Brush | #A7B3E1 |  |
| `SemiIndigo2Color` | `VariableKeys.Indigo2Color` | Color | #A7B3E1 |  |
| `SemiIndigo3` | `VariableKeys.Indigo3` | Brush | #8090D3 |  |
| `SemiIndigo3Color` | `VariableKeys.Indigo3Color` | Color | #8090D3 |  |
| `SemiIndigo4` | `VariableKeys.Indigo4` | Brush | #5E6FC4 |  |
| `SemiIndigo4Color` | `VariableKeys.Indigo4Color` | Color | #5E6FC4 |  |
| `SemiIndigo5` | `VariableKeys.Indigo5` | Brush | #3F51B5 |  |
| `SemiIndigo5Color` | `VariableKeys.Indigo5Color` | Color | #3F51B5 |  |
| `SemiIndigo6` | `VariableKeys.Indigo6` | Brush | #3342A1 |  |
| `SemiIndigo6Color` | `VariableKeys.Indigo6Color` | Color | #3342A1 |  |
| `SemiIndigo7` | `VariableKeys.Indigo7` | Brush | #28348C |  |
| `SemiIndigo7Color` | `VariableKeys.Indigo7Color` | Color | #28348C |  |
| `SemiIndigo8` | `VariableKeys.Indigo8` | Brush | #1F2878 |  |
| `SemiIndigo8Color` | `VariableKeys.Indigo8Color` | Color | #1F2878 |  |
| `SemiIndigo9` | `VariableKeys.Indigo9` | Brush | #171D63 |  |
| `SemiIndigo9Color` | `VariableKeys.Indigo9Color` | Color | #171D63 |  |
| `SemiViolet0` | `VariableKeys.Violet0` | Brush | #F3EDF9 |  |
| `SemiViolet0Color` | `VariableKeys.Violet0Color` | Color | #F3EDF9 |  |
| `SemiViolet1` | `VariableKeys.Violet1` | Brush | #E2D1F4 |  |
| `SemiViolet1Color` | `VariableKeys.Violet1Color` | Color | #E2D1F4 |  |
| `SemiViolet2` | `VariableKeys.Violet2` | Brush | #C4A7E9 |  |
| `SemiViolet2Color` | `VariableKeys.Violet2Color` | Color | #C4A7E9 |  |
| `SemiViolet3` | `VariableKeys.Violet3` | Brush | #A67FDD |  |
| `SemiViolet3Color` | `VariableKeys.Violet3Color` | Color | #A67FDD |  |
| `SemiViolet4` | `VariableKeys.Violet4` | Brush | #885BD2 |  |
| `SemiViolet4Color` | `VariableKeys.Violet4Color` | Color | #885BD2 |  |
| `SemiViolet5` | `VariableKeys.Violet5` | Brush | #6A3AC7 |  |
| `SemiViolet5Color` | `VariableKeys.Violet5Color` | Color | #6A3AC7 |  |
| `SemiViolet6` | `VariableKeys.Violet6` | Brush | #572FB3 |  |
| `SemiViolet6Color` | `VariableKeys.Violet6Color` | Color | #572FB3 |  |
| `SemiViolet7` | `VariableKeys.Violet7` | Brush | #46259E |  |
| `SemiViolet7Color` | `VariableKeys.Violet7Color` | Color | #46259E |  |
| `SemiViolet8` | `VariableKeys.Violet8` | Brush | #361C8A |  |
| `SemiViolet8Color` | `VariableKeys.Violet8Color` | Color | #361C8A |  |
| `SemiViolet9` | `VariableKeys.Violet9` | Brush | #281475 |  |
| `SemiViolet9Color` | `VariableKeys.Violet9Color` | Color | #281475 |  |
| `SemiPurple0` | `VariableKeys.Purple0` | Brush | #F7E9F7 |  |
| `SemiPurple0Color` | `VariableKeys.Purple0Color` | Color | #F7E9F7 |  |
| `SemiPurple1` | `VariableKeys.Purple1` | Brush | #EFCAF0 |  |
| `SemiPurple1Color` | `VariableKeys.Purple1Color` | Color | #EFCAF0 |  |
| `SemiPurple2` | `VariableKeys.Purple2` | Brush | #DD9BE0 |  |
| `SemiPurple2Color` | `VariableKeys.Purple2Color` | Color | #DD9BE0 |  |
| `SemiPurple3` | `VariableKeys.Purple3` | Brush | #C96FD1 |  |
| `SemiPurple3Color` | `VariableKeys.Purple3Color` | Color | #C96FD1 |  |
| `SemiPurple4` | `VariableKeys.Purple4` | Brush | #B449C2 |  |
| `SemiPurple4Color` | `VariableKeys.Purple4Color` | Color | #B449C2 |  |
| `SemiPurple5` | `VariableKeys.Purple5` | Brush | #9E28B3 |  |
| `SemiPurple5Color` | `VariableKeys.Purple5Color` | Color | #9E28B3 |  |
| `SemiPurple6` | `VariableKeys.Purple6` | Brush | #871E9E |  |
| `SemiPurple6Color` | `VariableKeys.Purple6Color` | Color | #871E9E |  |
| `SemiPurple7` | `VariableKeys.Purple7` | Brush | #71168A |  |
| `SemiPurple7Color` | `VariableKeys.Purple7Color` | Color | #71168A |  |
| `SemiPurple8` | `VariableKeys.Purple8` | Brush | #5C0F75 |  |
| `SemiPurple8Color` | `VariableKeys.Purple8Color` | Color | #5C0F75 |  |
| `SemiPurple9` | `VariableKeys.Purple9` | Brush | #490A61 |  |
| `SemiPurple9Color` | `VariableKeys.Purple9Color` | Color | #490A61 |  |
| `SemiGrey0` | `VariableKeys.Grey0` | Brush | #F9F9F9 |  |
| `SemiGrey0Color` | `VariableKeys.Grey0Color` | Color | #F9F9F9 |  |
| `SemiGrey1` | `VariableKeys.Grey1` | Brush | #E6E8EA |  |
| `SemiGrey1Color` | `VariableKeys.Grey1Color` | Color | #E6E8EA |  |
| `SemiGrey2` | `VariableKeys.Grey2` | Brush | #C6CACD |  |
| `SemiGrey2Color` | `VariableKeys.Grey2Color` | Color | #C6CACD |  |
| `SemiGrey3` | `VariableKeys.Grey3` | Brush | #A7ABB0 |  |
| `SemiGrey3Color` | `VariableKeys.Grey3Color` | Color | #A7ABB0 |  |
| `SemiGrey4` | `VariableKeys.Grey4` | Brush | #888D92 |  |
| `SemiGrey4Color` | `VariableKeys.Grey4Color` | Color | #888D92 |  |
| `SemiGrey5` | `VariableKeys.Grey5` | Brush | #6B7075 |  |
| `SemiGrey5Color` | `VariableKeys.Grey5Color` | Color | #6B7075 |  |
| `SemiGrey6` | `VariableKeys.Grey6` | Brush | #555B61 |  |
| `SemiGrey6Color` | `VariableKeys.Grey6Color` | Color | #555B61 |  |
| `SemiGrey7` | `VariableKeys.Grey7` | Brush | #41464C |  |
| `SemiGrey7Color` | `VariableKeys.Grey7Color` | Color | #41464C |  |
| `SemiGrey8` | `VariableKeys.Grey8` | Brush | #2E3238 |  |
| `SemiGrey8Color` | `VariableKeys.Grey8Color` | Color | #2E3238 |  |
| `SemiGrey9` | `VariableKeys.Grey9` | Brush | #1C1F23 |  |
| `SemiGrey9Color` | `VariableKeys.Grey9Color` | Color | #1C1F23 |  |
| `SemiAIPurple0` | `VariableKeys.AIPurple0` | Brush | #F8EDFF |  |
| `SemiAIPurple0Color` | `VariableKeys.AIPurple0Color` | Color | #F8EDFF |  |
| `SemiAIPurple1` | `VariableKeys.AIPurple1` | Brush | #F2DAFF |  |
| `SemiAIPurple1Color` | `VariableKeys.AIPurple1Color` | Color | #F2DAFF |  |
| `SemiAIPurple2` | `VariableKeys.AIPurple2` | Brush | #E3B5FF |  |
| `SemiAIPurple2Color` | `VariableKeys.AIPurple2Color` | Color | #E3B5FF |  |
| `SemiAIPurple3` | `VariableKeys.AIPurple3` | Brush | #D191FF |  |
| `SemiAIPurple3Color` | `VariableKeys.AIPurple3Color` | Color | #D191FF |  |
| `SemiAIPurple4` | `VariableKeys.AIPurple4` | Brush | #BD6CFF |  |
| `SemiAIPurple4Color` | `VariableKeys.AIPurple4Color` | Color | #BD6CFF |  |
| `SemiAIPurple5` | `VariableKeys.AIPurple5` | Brush | #A647FF |  |
| `SemiAIPurple5Color` | `VariableKeys.AIPurple5Color` | Color | #A647FF |  |
| `SemiAIPurple6` | `VariableKeys.AIPurple6` | Brush | #8636DB |  |
| `SemiAIPurple6Color` | `VariableKeys.AIPurple6Color` | Color | #8636DB |  |
| `SemiAIPurple7` | `VariableKeys.AIPurple7` | Brush | #6928B8 |  |
| `SemiAIPurple7Color` | `VariableKeys.AIPurple7Color` | Color | #6928B8 |  |
| `SemiAIPurple8` | `VariableKeys.AIPurple8` | Brush | #4E1C94 |  |
| `SemiAIPurple8Color` | `VariableKeys.AIPurple8Color` | Color | #4E1C94 |  |
| `SemiAIPurple9` | `VariableKeys.AIPurple9` | Brush | #361270 |  |
| `SemiAIPurple9Color` | `VariableKeys.AIPurple9Color` | Color | #361270 |  |
| `SemiAIGeneral0` | `VariableKeys.AIGeneral0` | Brush | gradient |  |
| `SemiAIGeneral1` | `VariableKeys.AIGeneral1` | Brush | gradient |  |
| `SemiAIGeneral2` | `VariableKeys.AIGeneral2` | Brush | gradient |  |
| `SemiAIGeneral3` | `VariableKeys.AIGeneral3` | Brush | gradient |  |
| `SemiAIGeneral4` | `VariableKeys.AIGeneral4` | Brush | gradient |  |
| `SemiAIGeneral5` | `VariableKeys.AIGeneral5` | Brush | gradient |  |
| `SemiAIGeneral6` | `VariableKeys.AIGeneral6` | Brush | gradient |  |
| `SemiAIGeneral7` | `VariableKeys.AIGeneral7` | Brush | gradient |  |
| `SemiAIGeneral8` | `VariableKeys.AIGeneral8` | Brush | gradient |  |
| `SemiAIGeneral9` | `VariableKeys.AIGeneral9` | Brush | gradient |  |

## HighContrast

| Resource key | HighContrastKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiColorWindow` | `HighContrastKeys.ColorWindow` | Brush | high-contrast presets only, e.g. #202020 |  |
| `SemiColorWindowText` | `HighContrastKeys.ColorWindowText` | Brush | high-contrast presets only, e.g. #FFFFFF |  |
| `SemiColorHotlight` | `HighContrastKeys.ColorHotlight` | Brush | high-contrast presets only, e.g. #75E9FC |  |
| `SemiColorGrayText` | `HighContrastKeys.ColorGrayText` | Brush | high-contrast presets only, e.g. #A6A6A6 |  |
| `SemiColorHighlightText` | `HighContrastKeys.ColorHighlightText` | Brush | high-contrast presets only, e.g. #263B50 |  |
| `SemiColorHighlight` | `HighContrastKeys.ColorHighlight` | Brush | high-contrast presets, e.g. #8EE3F0 |  |
| `SemiColorButtonText` | `HighContrastKeys.ColorButtonText` | Brush | high-contrast presets only, e.g. #FFFFFF |  |
| `SemiColorButtonFace` | `HighContrastKeys.ColorButtonFace` | Brush | high-contrast presets only, e.g. #202020 |  |

## Palette colors

Raw color scales; each key exists in the Light and the Dark palette.

| Key | Light | Dark |
|---|---|---|
| `SemiWhiteColor` | White | White |
| `SemiBlackColor` | Black | Black |
| `SemiRed0Color` | #FEF2ED | #6C090B |
| `SemiRed1Color` | #FEDDD2 | #901110 |
| `SemiRed2Color` | #FDB7A5 | #B42019 |
| `SemiRed3Color` | #FB9078 | #D73324 |
| `SemiRed4Color` | #FA664C | #FB4932 |
| `SemiRed5Color` | #F93920 | #FC725A |
| `SemiRed6Color` | #D52515 | #FD9983 |
| `SemiRed7Color` | #B2140C | #FDBEAC |
| `SemiRed8Color` | #8E0805 | #FEE0D5 |
| `SemiRed9Color` | #6A0103 | #FFF3EF |
| `SemiPink0Color` | #FDECEF | #5C0730 |
| `SemiPink1Color` | #FBCFD8 | #800E41 |
| `SemiPink2Color` | #F6A0B5 | #A41751 |
| `SemiPink3Color` | #F27396 | #C72261 |
| `SemiPink4Color` | #ED487B | #EB2F71 |
| `SemiPink5Color` | #E91E63 | #EF5686 |
| `SemiPink6Color` | #C51356 | #F37E9F |
| `SemiPink7Color` | #A20B48 | #F7A8BC |
| `SemiPink8Color` | #7E053A | #FBD3DC |
| `SemiPink9Color` | #5A012B | #FDEEF1 |
| `SemiPurple0Color` | #F7E9F7 | #4A1061 |
| `SemiPurple1Color` | #EFCAF0 | #5E1776 |
| `SemiPurple2Color` | #DD9BE0 | #731F8A |
| `SemiPurple3Color` | #C96FD1 | #89289F |
| `SemiPurple4Color` | #B449C2 | #A033B3 |
| `SemiPurple5Color` | #9E28B3 | #B553C2 |
| `SemiPurple6Color` | #871E9E | #CA78D1 |
| `SemiPurple7Color` | #71168A | #DDA0E1 |
| `SemiPurple8Color` | #5C0F75 | #EFCEF0 |
| `SemiPurple9Color` | #490A61 | #F7EBF7 |
| `SemiViolet0Color` | #F3EDF9 | #401B77 |
| `SemiViolet1Color` | #E2D1F4 | #4C248C |
| `SemiViolet2Color` | #C4A7E9 | #582EA0 |
| `SemiViolet3Color` | #A67FDD | #6439B5 |
| `SemiViolet4Color` | #885BD2 | #7246C9 |
| `SemiViolet5Color` | #6A3AC7 | #8865D4 |
| `SemiViolet6Color` | #572FB3 | #A288DF |
| `SemiViolet7Color` | #46259E | #BEADE9 |
| `SemiViolet8Color` | #361C8A | #DDD4F4 |
| `SemiViolet9Color` | #281475 | #F1EEFA |
| `SemiIndigo0Color` | #ECEFF8 | #171E65 |
| `SemiIndigo1Color` | #D1D8F0 | #20297A |
| `SemiIndigo2Color` | #A7B3E1 | #29368E |
| `SemiIndigo3Color` | #8090D3 | #3444A3 |
| `SemiIndigo4Color` | #5E6FC4 | #4053B7 |
| `SemiIndigo5Color` | #3F51B5 | #5F71C5 |
| `SemiIndigo6Color` | #3342A1 | #8191D4 |
| `SemiIndigo7Color` | #28348C | #A7B4E2 |
| `SemiIndigo8Color` | #1F2878 | #D1D8F1 |
| `SemiIndigo9Color` | #171D63 | #EDEFF8 |
| `SemiBlue0Color` | #EAF5FF | #053170 |
| `SemiBlue1Color` | #CBE7FE | #0A4694 |
| `SemiBlue2Color` | #98CDFD | #135CB8 |
| `SemiBlue3Color` | #65B2FC | #1D75DB |
| `SemiBlue4Color` | #3295FB | #2990FF |
| `SemiBlue5Color` | #0064FA | #54A9FF |
| `SemiBlue6Color` | #0062D6 | #7FC1FF |
| `SemiBlue7Color` | #004FB3 | #A9D7FF |
| `SemiBlue8Color` | #003D8F | #D4ECFF |
| `SemiBlue9Color` | #002C6B | #EFF8FF |
| `SemiLightBlue0Color` | #E9F7FD | #003761 |
| `SemiLightBlue1Color` | #C9ECFC | #004D85 |
| `SemiLightBlue2Color` | #95D8F8 | #0366A9 |
| `SemiLightBlue3Color` | #62C3F5 | #0A81CC |
| `SemiLightBlue4Color` | #30ACF1 | #139FF0 |
| `SemiLightBlue5Color` | #0095EE | #40B4F3 |
| `SemiLightBlue6Color` | #007BCA | #6EC8F6 |
| `SemiLightBlue7Color` | #0063A7 | #9DDCF9 |
| `SemiLightBlue8Color` | #004B83 | #CEEEFC |
| `SemiLightBlue9Color` | #00355F | #EBF8FE |
| `SemiCyan0Color` | #E5F7F8 | #04343D |
| `SemiCyan1Color` | #C2EFF0 | #074F5C |
| `SemiCyan2Color` | #8ADDE2 | #0A6C7B |
| `SemiCyan3Color` | #58CBD3 | #0E8999 |
| `SemiCyan4Color` | #2CB8C5 | #13A8B8 |
| `SemiCyan5Color` | #05A4B6 | #38BBC6 |
| `SemiCyan6Color` | #038698 | #62CDD4 |
| `SemiCyan7Color` | #016979 | #91DFE3 |
| `SemiCyan8Color` | #004D5B | #C6EFF1 |
| `SemiCyan9Color` | #00323D | #E7F7F8 |
| `SemiTeal0Color` | #E4F7F4 | #023C39 |
| `SemiTeal1Color` | #C0F0E8 | #045A55 |
| `SemiTeal2Color` | #87E0D3 | #07776F |
| `SemiTeal3Color` | #54D1C1 | #0A9588 |
| `SemiTeal4Color` | #27C2B0 | #0EB3A1 |
| `SemiTeal5Color` | #00B3A1 | #33C2B0 |
| `SemiTeal6Color` | #009589 | #5ED1C1 |
| `SemiTeal7Color` | #00776F | #8EE1D3 |
| `SemiTeal8Color` | #005955 | #C4F0E8 |
| `SemiTeal9Color` | #003C3A | #E6F7F4 |
| `SemiGreen0Color` | #ECF7EC | #123C19 |
| `SemiGreen1Color` | #D0F0D1 | #1C5A25 |
| `SemiGreen2Color` | #A4E0A7 | #277731 |
| `SemiGreen3Color` | #7DD182 | #32953D |
| `SemiGreen4Color` | #5AC262 | #3EB349 |
| `SemiGreen5Color` | #3BB346 | #5DC264 |
| `SemiGreen6Color` | #30953B | #7FD184 |
| `SemiGreen7Color` | #25772F | #A6E1A8 |
| `SemiGreen8Color` | #1B5924 | #D0F0D1 |
| `SemiGreen9Color` | #113C18 | #ECF7EC |
| `SemiLightGreen0Color` | #F3F8EC | #263D13 |
| `SemiLightGreen1Color` | #E3F0D0 | #3B5C1D |
| `SemiLightGreen2Color` | #C8E2A5 | #517B28 |
| `SemiLightGreen3Color` | #ADD37E | #679934 |
| `SemiLightGreen4Color` | #93C55B | #7FB840 |
| `SemiLightGreen5Color` | #7BB63C | #97C65F |
| `SemiLightGreen6Color` | #649830 | #B0D481 |
| `SemiLightGreen7Color` | #4E7926 | #C9E3A7 |
| `SemiLightGreen8Color` | #395B1B | #E4F1D1 |
| `SemiLightGreen9Color` | #253D12 | #F3F8ED |
| `SemiLime0Color` | #F2FAE6 | #314603 |
| `SemiLime1Color` | #E3F6C5 | #4B6905 |
| `SemiLime2Color` | #CBED8E | #678D09 |
| `SemiLime3Color` | #B7E35B | #84B00C |
| `SemiLime4Color` | #A7DA2C | #A2D311 |
| `SemiLime5Color` | #9BD100 | #AEDC3A |
| `SemiLime6Color` | #7EAE00 | #BDE566 |
| `SemiLime7Color` | #638B00 | #CFED96 |
| `SemiLime8Color` | #486800 | #E5F6C9 |
| `SemiLime9Color` | #2F4600 | #F3FBE9 |
| `SemiYellow0Color` | #FFFDEA | #544903 |
| `SemiYellow1Color` | #FEFBCB | #7E6C06 |
| `SemiYellow2Color` | #FDF398 | #A88E0A |
| `SemiYellow3Color` | #FCE865 | #D2AF0F |
| `SemiYellow4Color` | #FBDA32 | #FCCE14 |
| `SemiYellow5Color` | #FAC800 | #FDDE43 |
| `SemiYellow6Color` | #D0AA00 | #FDEB71 |
| `SemiYellow7Color` | #A78B00 | #FEF5A0 |
| `SemiYellow8Color` | #7D6A00 | #FEFBD0 |
| `SemiYellow9Color` | #534800 | #FFFEEC |
| `SemiAmber0Color` | #FEFBEB | #512E09 |
| `SemiAmber1Color` | #FCF5CE | #794B0F |
| `SemiAmber2Color` | #F9E89E | #A16B16 |
| `SemiAmber3Color` | #F6D86F | #CA8F1E |
| `SemiAmber4Color` | #F3C641 | #F2B726 |
| `SemiAmber5Color` | #F0B114 | #F5CA50 |
| `SemiAmber6Color` | #C88A0F | #F7DB7A |
| `SemiAmber7Color` | #A0660A | #FAEAA6 |
| `SemiAmber8Color` | #784606 | #FCF6D2 |
| `SemiAmber9Color` | #502B03 | #FEFBED |
| `SemiOrange0Color` | #FFF8EA | #551F03 |
| `SemiOrange1Color` | #FEEECC | #803506 |
| `SemiOrange2Color` | #FED998 | #AA500A |
| `SemiOrange3Color` | #FDC165 | #D56F0F |
| `SemiOrange4Color` | #FDA633 | #FF9214 |
| `SemiOrange5Color` | #FC8800 | #FFAE43 |
| `SemiOrange6Color` | #D26700 | #FFC772 |
| `SemiOrange7Color` | #A84A00 | #FFDDA1 |
| `SemiOrange8Color` | #7E3100 | #FFEFD0 |
| `SemiOrange9Color` | #541D00 | #FFF9ED |
| `SemiGrey0Color` | #F9F9F9 | #1C1F23 |
| `SemiGrey1Color` | #E6E8EA | #2E3238 |
| `SemiGrey2Color` | #C6CACD | #41464C |
| `SemiGrey3Color` | #A7ABB0 | #555B61 |
| `SemiGrey4Color` | #888D92 | #6B7075 |
| `SemiGrey5Color` | #6B7075 | #888D92 |
| `SemiGrey6Color` | #555B61 | #A7ABB0 |
| `SemiGrey7Color` | #41464C | #C6CACD |
| `SemiGrey8Color` | #2E3238 | #E6E8EA |
| `SemiGrey9Color` | #1C1F23 | #F9F9F9 |
| `SemiBackground0Color` | White | #16161A |
| `SemiBackground1Color` | White | #232429 |
| `SemiBackground2Color` | White | #35363C |
| `SemiBackground3Color` | White | #43444A |
| `SemiBackground4Color` | White | #4F5159 |
| `SemiAIPurple0Color` | #F8EDFF | #3A1770 |
| `SemiAIPurple1Color` | #F2DAFF | #532394 |
| `SemiAIPurple2Color` | #E3B5FF | #6F31B8 |
| `SemiAIPurple3Color` | #D191FF | #8D41DB |
| `SemiAIPurple4Color` | #BD6CFF | #A744FF |
| `SemiAIPurple5Color` | #A647FF | #C375FF |
| `SemiAIPurple6Color` | #8636DB | #D598FF |
| `SemiAIPurple7Color` | #6928B8 | #E5BAFF |
| `SemiAIPurple8Color` | #4E1C94 | #F3DDFF |
| `SemiAIPurple9Color` | #361270 | #FBF3FF |

## Semantic color tokens

The brushes controls actually consume; the ones to override when re-branding.

| Key | Light | Dark |
|---|---|---|
| `SemiWhite` | White | White |
| `SemiBlack` | Black | Black |
| `SemiRed0` | #FEF2ED | #6C090B |
| `SemiRed1` | #FEDDD2 | #901110 |
| `SemiRed2` | #FDB7A5 | #B42019 |
| `SemiRed3` | #FB9078 | #D73324 |
| `SemiRed4` | #FA664C | #FB4932 |
| `SemiRed5` | #F93920 | #FC725A |
| `SemiRed6` | #D52515 | #FD9983 |
| `SemiRed7` | #B2140C | #FDBEAC |
| `SemiRed8` | #8E0805 | #FEE0D5 |
| `SemiRed9` | #6A0103 | #FFF3EF |
| `SemiPink0` | #FDECEF | #5C0730 |
| `SemiPink1` | #FBCFD8 | #800E41 |
| `SemiPink2` | #F6A0B5 | #A41751 |
| `SemiPink3` | #F27396 | #C72261 |
| `SemiPink4` | #ED487B | #EB2F71 |
| `SemiPink5` | #E91E63 | #EF5686 |
| `SemiPink6` | #C51356 | #F37E9F |
| `SemiPink7` | #A20B48 | #F7A8BC |
| `SemiPink8` | #7E053A | #FBD3DC |
| `SemiPink9` | #5A012B | #FDEEF1 |
| `SemiPurple0` | #F7E9F7 | #4A1061 |
| `SemiPurple1` | #EFCAF0 | #5E1776 |
| `SemiPurple2` | #DD9BE0 | #731F8A |
| `SemiPurple3` | #C96FD1 | #89289F |
| `SemiPurple4` | #B449C2 | #A033B3 |
| `SemiPurple5` | #9E28B3 | #B553C2 |
| `SemiPurple6` | #871E9E | #CA78D1 |
| `SemiPurple7` | #71168A | #DDA0E1 |
| `SemiPurple8` | #5C0F75 | #EFCEF0 |
| `SemiPurple9` | #490A61 | #F7EBF7 |
| `SemiViolet0` | #F3EDF9 | #401B77 |
| `SemiViolet1` | #E2D1F4 | #4C248C |
| `SemiViolet2` | #C4A7E9 | #582EA0 |
| `SemiViolet3` | #A67FDD | #6439B5 |
| `SemiViolet4` | #885BD2 | #7246C9 |
| `SemiViolet5` | #6A3AC7 | #8865D4 |
| `SemiViolet6` | #572FB3 | #A288DF |
| `SemiViolet7` | #46259E | #BEADE9 |
| `SemiViolet8` | #361C8A | #DDD4F4 |
| `SemiViolet9` | #281475 | #F1EEFA |
| `SemiIndigo0` | #ECEFF8 | #171E65 |
| `SemiIndigo1` | #D1D8F0 | #20297A |
| `SemiIndigo2` | #A7B3E1 | #29368E |
| `SemiIndigo3` | #8090D3 | #3444A3 |
| `SemiIndigo4` | #5E6FC4 | #4053B7 |
| `SemiIndigo5` | #3F51B5 | #5F71C5 |
| `SemiIndigo6` | #3342A1 | #8191D4 |
| `SemiIndigo7` | #28348C | #A7B4E2 |
| `SemiIndigo8` | #1F2878 | #D1D8F1 |
| `SemiIndigo9` | #171D63 | #EDEFF8 |
| `SemiBlue0` | #EAF5FF | #053170 |
| `SemiBlue1` | #CBE7FE | #0A4694 |
| `SemiBlue2` | #98CDFD | #135CB8 |
| `SemiBlue3` | #65B2FC | #1D75DB |
| `SemiBlue4` | #3295FB | #2990FF |
| `SemiBlue5` | #0064FA | #54A9FF |
| `SemiBlue6` | #0062D6 | #7FC1FF |
| `SemiBlue7` | #004FB3 | #A9D7FF |
| `SemiBlue8` | #003D8F | #D4ECFF |
| `SemiBlue9` | #002C6B | #EFF8FF |
| `SemiLightBlue0` | #E9F7FD | #003761 |
| `SemiLightBlue1` | #C9ECFC | #004D85 |
| `SemiLightBlue2` | #95D8F8 | #0366A9 |
| `SemiLightBlue3` | #62C3F5 | #0A81CC |
| `SemiLightBlue4` | #30ACF1 | #139FF0 |
| `SemiLightBlue5` | #0095EE | #40B4F3 |
| `SemiLightBlue6` | #007BCA | #6EC8F6 |
| `SemiLightBlue7` | #0063A7 | #9DDCF9 |
| `SemiLightBlue8` | #004B83 | #CEEEFC |
| `SemiLightBlue9` | #00355F | #EBF8FE |
| `SemiCyan0` | #E5F7F8 | #04343D |
| `SemiCyan1` | #C2EFF0 | #074F5C |
| `SemiCyan2` | #8ADDE2 | #0A6C7B |
| `SemiCyan3` | #58CBD3 | #0E8999 |
| `SemiCyan4` | #2CB8C5 | #13A8B8 |
| `SemiCyan5` | #05A4B6 | #38BBC6 |
| `SemiCyan6` | #038698 | #62CDD4 |
| `SemiCyan7` | #016979 | #91DFE3 |
| `SemiCyan8` | #004D5B | #C6EFF1 |
| `SemiCyan9` | #00323D | #E7F7F8 |
| `SemiTeal0` | #E4F7F4 | #023C39 |
| `SemiTeal1` | #C0F0E8 | #045A55 |
| `SemiTeal2` | #87E0D3 | #07776F |
| `SemiTeal3` | #54D1C1 | #0A9588 |
| `SemiTeal4` | #27C2B0 | #0EB3A1 |
| `SemiTeal5` | #00B3A1 | #33C2B0 |
| `SemiTeal6` | #009589 | #5ED1C1 |
| `SemiTeal7` | #00776F | #8EE1D3 |
| `SemiTeal8` | #005955 | #C4F0E8 |
| `SemiTeal9` | #003C3A | #E6F7F4 |
| `SemiGreen0` | #ECF7EC | #123C19 |
| `SemiGreen1` | #D0F0D1 | #1C5A25 |
| `SemiGreen2` | #A4E0A7 | #277731 |
| `SemiGreen3` | #7DD182 | #32953D |
| `SemiGreen4` | #5AC262 | #3EB349 |
| `SemiGreen5` | #3BB346 | #5DC264 |
| `SemiGreen6` | #30953B | #7FD184 |
| `SemiGreen7` | #25772F | #A6E1A8 |
| `SemiGreen8` | #1B5924 | #D0F0D1 |
| `SemiGreen9` | #113C18 | #ECF7EC |
| `SemiLightGreen0` | #F3F8EC | #263D13 |
| `SemiLightGreen1` | #E3F0D0 | #3B5C1D |
| `SemiLightGreen2` | #C8E2A5 | #517B28 |
| `SemiLightGreen3` | #ADD37E | #679934 |
| `SemiLightGreen4` | #93C55B | #7FB840 |
| `SemiLightGreen5` | #7BB63C | #97C65F |
| `SemiLightGreen6` | #649830 | #B0D481 |
| `SemiLightGreen7` | #4E7926 | #C9E3A7 |
| `SemiLightGreen8` | #395B1B | #E4F1D1 |
| `SemiLightGreen9` | #253D12 | #F3F8ED |
| `SemiLime0` | #F2FAE6 | #314603 |
| `SemiLime1` | #E3F6C5 | #4B6905 |
| `SemiLime2` | #CBED8E | #678D09 |
| `SemiLime3` | #B7E35B | #84B00C |
| `SemiLime4` | #A7DA2C | #A2D311 |
| `SemiLime5` | #9BD100 | #AEDC3A |
| `SemiLime6` | #7EAE00 | #BDE566 |
| `SemiLime7` | #638B00 | #CFED96 |
| `SemiLime8` | #486800 | #E5F6C9 |
| `SemiLime9` | #2F4600 | #F3FBE9 |
| `SemiYellow0` | #FFFDEA | #544903 |
| `SemiYellow1` | #FEFBCB | #7E6C06 |
| `SemiYellow2` | #FDF398 | #A88E0A |
| `SemiYellow3` | #FCE865 | #D2AF0F |
| `SemiYellow4` | #FBDA32 | #FCCE14 |
| `SemiYellow5` | #FAC800 | #FDDE43 |
| `SemiYellow6` | #D0AA00 | #FDEB71 |
| `SemiYellow7` | #A78B00 | #FEF5A0 |
| `SemiYellow8` | #7D6A00 | #FEFBD0 |
| `SemiYellow9` | #534800 | #FFFEEC |
| `SemiAmber0` | #FEFBEB | #512E09 |
| `SemiAmber1` | #FCF5CE | #794B0F |
| `SemiAmber2` | #F9E89E | #A16B16 |
| `SemiAmber3` | #F6D86F | #CA8F1E |
| `SemiAmber4` | #F3C641 | #F2B726 |
| `SemiAmber5` | #F0B114 | #F5CA50 |
| `SemiAmber6` | #C88A0F | #F7DB7A |
| `SemiAmber7` | #A0660A | #FAEAA6 |
| `SemiAmber8` | #784606 | #FCF6D2 |
| `SemiAmber9` | #502B03 | #FEFBED |
| `SemiOrange0` | #FFF8EA | #551F03 |
| `SemiOrange1` | #FEEECC | #803506 |
| `SemiOrange2` | #FED998 | #AA500A |
| `SemiOrange3` | #FDC165 | #D56F0F |
| `SemiOrange4` | #FDA633 | #FF9214 |
| `SemiOrange5` | #FC8800 | #FFAE43 |
| `SemiOrange6` | #D26700 | #FFC772 |
| `SemiOrange7` | #A84A00 | #FFDDA1 |
| `SemiOrange8` | #7E3100 | #FFEFD0 |
| `SemiOrange9` | #541D00 | #FFF9ED |
| `SemiGrey0` | #F9F9F9 | #1C1F23 |
| `SemiGrey1` | #E6E8EA | #2E3238 |
| `SemiGrey2` | #C6CACD | #41464C |
| `SemiGrey3` | #A7ABB0 | #555B61 |
| `SemiGrey4` | #888D92 | #6B7075 |
| `SemiGrey5` | #6B7075 | #888D92 |
| `SemiGrey6` | #555B61 | #A7ABB0 |
| `SemiGrey7` | #41464C | #C6CACD |
| `SemiGrey8` | #2E3238 | #E6E8EA |
| `SemiGrey9` | #1C1F23 | #F9F9F9 |
| `SemiAIPurple0` | #F8EDFF | #3A1770 |
| `SemiAIPurple1` | #F2DAFF | #532394 |
| `SemiAIPurple2` | #E3B5FF | #6F31B8 |
| `SemiAIPurple3` | #D191FF | #8D41DB |
| `SemiAIPurple4` | #BD6CFF | #A744FF |
| `SemiAIPurple5` | #A647FF | #C375FF |
| `SemiAIPurple6` | #8636DB | #D598FF |
| `SemiAIPurple7` | #6928B8 | #E5BAFF |
| `SemiAIPurple8` | #4E1C94 | #F3DDFF |
| `SemiAIPurple9` | #361270 | #FBF3FF |
| `SemiColorWhite` | White | White |
| `SemiColorBlack` | Black | Black |
| `SemiColorPrimary` | #0064FA | #54A9FF |
| `SemiColorPrimaryPointerover` | #0062D6 | #7FC1FF |
| `SemiColorPrimaryActive` | #004FB3 | #A9D7FF |
| `SemiColorPrimaryDisabled` | #98CDFD | #135CB8 |
| `SemiColorPrimaryLight` | #EAF5FF | ref:SemiBlue5Color @ 0.2 opacity |
| `SemiColorPrimaryLightPointerover` | #CBE7FE | ref:SemiBlue5Color @ 0.3 opacity |
| `SemiColorPrimaryLightActive` | #98CDFD | ref:SemiBlue5Color @ 0.4 opacity |
| `SemiColorSecondary` | #0095EE | #40B4F3 |
| `SemiColorSecondaryPointerover` | #007BCA | #6EC8F6 |
| `SemiColorSecondaryActive` | #0063A7 | #9DDCF9 |
| `SemiColorSecondaryDisabled` | #95D8F8 | #0366A9 |
| `SemiColorSecondaryLight` | #E9F7FD | ref:SemiLightBlue5Color @ 0.2 opacity |
| `SemiColorSecondaryLightPointerover` | #C9ECFC | ref:SemiLightBlue5Color @ 0.3 opacity |
| `SemiColorSecondaryLightActive` | #95D8F8 | ref:SemiLightBlue5Color @ 0.4 opacity |
| `SemiColorTertiary` | #6B7075 | #888D92 |
| `SemiColorTertiaryPointerover` | #555B61 | #A7ABB0 |
| `SemiColorTertiaryActive` | #41464C | #C6CACD |
| `SemiColorTertiaryLight` | #F9F9F9 | ref:SemiGrey5Color @ 0.2 opacity |
| `SemiColorTertiaryLightPointerover` | #E6E8EA | ref:SemiGrey5Color @ 0.3 opacity |
| `SemiColorTertiaryLightActive` | #C6CACD | ref:SemiGrey5Color @ 0.4 opacity |
| `SemiColorInformation` | #0064FA | #54A9FF |
| `SemiColorInformationPointerover` | #0062D6 | #7FC1FF |
| `SemiColorInformationActive` | #004FB3 | #A9D7FF |
| `SemiColorInformationDisabled` | #98CDFD | #135CB8 |
| `SemiColorInformationLight` | #EAF5FF | ref:SemiBlue5Color @ 0.2 opacity |
| `SemiColorInformationLightPointerover` | #CBE7FE | ref:SemiBlue5Color @ 0.3 opacity |
| `SemiColorInformationLightActive` | #98CDFD | ref:SemiBlue5Color @ 0.4 opacity |
| `SemiColorSuccess` | #3BB346 | #5DC264 |
| `SemiColorSuccessPointerover` | #30953B | #7FD184 |
| `SemiColorSuccessActive` | #25772F | #A6E1A8 |
| `SemiColorSuccessDisabled` | #A4E0A7 | #277731 |
| `SemiColorSuccessLight` | #ECF7EC | ref:SemiGreen5Color @ 0.2 opacity |
| `SemiColorSuccessLightPointerover` | #D0F0D1 | ref:SemiGreen5Color @ 0.3 opacity |
| `SemiColorSuccessLightActive` | #A4E0A7 | ref:SemiGreen5Color @ 0.4 opacity |
| `SemiColorWarning` | #FC8800 | #FFAE43 |
| `SemiColorWarningPointerover` | #D26700 | #FFC772 |
| `SemiColorWarningActive` | #A84A00 | #FFDDA1 |
| `SemiColorWarningLight` | #FFF8EA | ref:SemiOrange5Color @ 0.2 opacity |
| `SemiColorWarningLightPointerover` | #FEEECC | ref:SemiOrange5Color @ 0.3 opacity |
| `SemiColorWarningLightActive` | #FED998 | ref:SemiOrange5Color @ 0.4 opacity |
| `SemiColorDanger` | #F93920 | #FC725A |
| `SemiColorDangerPointerover` | #D52515 | #FD9983 |
| `SemiColorDangerActive` | #B2140C | #FDBEAC |
| `SemiColorDangerLight` | #FEF2ED | ref:SemiRed5Color @ 0.2 opacity |
| `SemiColorDangerLightPointerover` | #FEDDD2 | ref:SemiRed5Color @ 0.3 opacity |
| `SemiColorDangerLightActive` | #FDB7A5 | ref:SemiRed5Color @ 0.4 opacity |
| `SemiColorAIPurple` | #A647FF | #C375FF |
| `SemiColorAIPurplePointerover` | #8636DB | #D598FF |
| `SemiColorAIPurpleActive` | #6928B8 | #E5BAFF |
| `SemiColorAIPurpleDisabled` | #E3B5FF | #6F31B8 |
| `SemiColorText0` | #1C1F23 | #F9F9F9 |
| `SemiColorText1` | ref:SemiGrey9Color @ 0.8 opacity | ref:SemiGrey9Color @ 0.8 opacity |
| `SemiColorText2` | ref:SemiGrey9Color @ 0.62 opacity | ref:SemiGrey9Color @ 0.6 opacity |
| `SemiColorText3` | ref:SemiGrey9Color @ 0.35 opacity | ref:SemiGrey9Color @ 0.35 opacity |
| `SemiColorLink` | #0064FA | #54A9FF |
| `SemiColorLinkPointerover` | #0062D6 | #7FC1FF |
| `SemiColorLinkActive` | #004FB3 | #A9D7FF |
| `SemiColorLinkVisited` | #0064FA | #54A9FF |
| `SemiColorBackground0` | White | #16161A |
| `SemiColorBackground1` | White | #232429 |
| `SemiColorBackground2` | White | #35363C |
| `SemiColorBackground3` | White | #43444A |
| `SemiColorBackground4` | White | #4F5159 |
| `SemiColorFill0` | ref:SemiGrey8Color @ 0.05 opacity | ref:SemiWhiteColor @ 0.12 opacity |
| `SemiColorFill1` | ref:SemiGrey8Color @ 0.09 opacity | ref:SemiWhiteColor @ 0.16 opacity |
| `SemiColorFill2` | ref:SemiGrey8Color @ 0.13 opacity | ref:SemiWhiteColor @ 0.20 opacity |
| `SemiColorBorder` | ref:SemiGrey9Color @ 0.08 opacity | ref:SemiWhiteColor @ 0.08 opacity |
| `SemiColorFocusBorder` | #0064FA | #54A9FF |
| `SemiColorDisabledText` | ref:SemiGrey9Color @ 0.35 opacity | ref:SemiGrey9Color @ 0.35 opacity |
| `SemiColorDisabledBorder` | #E6E8EA | #2E3238 |
| `SemiColorDisabledBackground` | #E6E8EA | #2E3238 |
| `SemiColorDisabledFill` | ref:SemiGrey8Color @ 0.02 opacity | ref:SemiGrey8Color @ 0.04 opacity |
| `SemiColorNavBackground` | White | #232429 |
| `SemiColorOverlayBackground` | #16161A @ 0.6 opacity | ref:SemiBackground0Color @ 0.6 opacity |
| `SemiColorHighlightBackground` | #FDF398 | #FCCE14 |
| `SemiColorHighlight` | White | Black |
| `SemiAIGeneral0` | gradient | gradient |
| `SemiAIGeneral1` | gradient | gradient |
| `SemiAIGeneral2` | gradient | gradient |
| `SemiAIGeneral3` | gradient | gradient |
| `SemiAIGeneral4` | gradient | gradient |
| `SemiAIGeneral5` | gradient | gradient |
| `SemiAIGeneral6` | gradient | gradient |
| `SemiAIGeneral7` | gradient | gradient |
| `SemiAIGeneral8` | gradient | gradient |
| `SemiAIGeneral9` | gradient | gradient |
| `SemiColorAIGeneral` | gradient | gradient |
| `SemiColorAIGeneralPointerover` | gradient | gradient |
| `SemiColorAIGeneralActive` | gradient | gradient |
| `SemiColorAIGeneralDisabled` | gradient | gradient |
| `SemiColorAIBackgroundBottom` | gradient | gradient |
| `SemiColorAIBackgroundBottomPointerover` | gradient | gradient |
| `SemiColorAIBackgroundBottomActive` | gradient | gradient |
| `SemiColorAIBackgroundTop` | gradient | gradient |
| `SemiColorAIBackgroundTopPointerover` | gradient | gradient |
| `SemiColorAIBackgroundTopActive` | gradient | gradient |

## High-contrast presets

Each preset theme overrides only the keys below; every other key is inherited from its parent Light/Dark variant. Keys without the `Semi` prefix are the preset's private helper colors.

### Aquatic

| Key | Kind | Value |
|---|---|---|
| `ButtonFaceColor` | Color | #202020 |
| `ButtonTextColor` | Color | #FFFFFF |
| `GrayTextColor` | Color | #A6A6A6 |
| `HighlightColor` | Color | #8EE3F0 |
| `HighlightTextColor` | Color | #263B50 |
| `HotlightColor` | Color | #75E9FC |
| `SemiColorButtonFace` | Brush | #202020 |
| `SemiColorButtonText` | Brush | #FFFFFF |
| `SemiColorGrayText` | Brush | #A6A6A6 |
| `SemiColorHighlight` | Brush | #8EE3F0 |
| `SemiColorHighlightText` | Brush | #263B50 |
| `SemiColorHotlight` | Brush | #75E9FC |
| `SemiColorWindow` | Brush | #202020 |
| `SemiColorWindowText` | Brush | #FFFFFF |
| `WindowColor` | Color | #202020 |
| `WindowTextColor` | Color | #FFFFFF |

### Desert

| Key | Kind | Value |
|---|---|---|
| `ButtonFaceColor` | Color | #FFFAEF |
| `ButtonTextColor` | Color | #202020 |
| `GrayTextColor` | Color | #676767 |
| `HighlightColor` | Color | #903909 |
| `HighlightTextColor` | Color | #FFF5E3 |
| `HotlightColor` | Color | #1C5E75 |
| `SemiColorButtonFace` | Brush | #FFFAEF |
| `SemiColorButtonText` | Brush | #202020 |
| `SemiColorGrayText` | Brush | #676767 |
| `SemiColorHighlight` | Brush | #903909 |
| `SemiColorHighlightText` | Brush | #FFF5E3 |
| `SemiColorHotlight` | Brush | #1C5E75 |
| `SemiColorWindow` | Brush | #FFFAEF |
| `SemiColorWindowText` | Brush | #3D3D3D |
| `WindowColor` | Color | #FFFAEF |
| `WindowTextColor` | Color | #3D3D3D |

### Dusk

| Key | Kind | Value |
|---|---|---|
| `ButtonFaceColor` | Color | #2D3236 |
| `ButtonTextColor` | Color | #B6F6F0 |
| `GrayTextColor` | Color | #A6A6A6 |
| `HighlightColor` | Color | #A1BFDE |
| `HighlightTextColor` | Color | #212D3B |
| `HotlightColor` | Color | #70EBDE |
| `SemiColorButtonFace` | Brush | #2D3236 |
| `SemiColorButtonText` | Brush | #B6F6F0 |
| `SemiColorGrayText` | Brush | #A6A6A6 |
| `SemiColorHighlight` | Brush | #A1BFDE |
| `SemiColorHighlightText` | Brush | #212D3B |
| `SemiColorHotlight` | Brush | #70EBDE |
| `SemiColorWindow` | Brush | #2D3236 |
| `SemiColorWindowText` | Brush | #FFFFFF |
| `WindowColor` | Color | #2D3236 |
| `WindowTextColor` | Color | #FFFFFF |

### NightSky

| Key | Kind | Value |
|---|---|---|
| `ButtonFaceColor` | Color | #000000 |
| `ButtonTextColor` | Color | #FFEE32 |
| `GrayTextColor` | Color | #A6A6A6 |
| `HighlightColor` | Color | #D6B4FD |
| `HighlightTextColor` | Color | #2B2B2B |
| `HotlightColor` | Color | #8080FF |
| `SemiColorButtonFace` | Brush | #000000 |
| `SemiColorButtonText` | Brush | #FFEE32 |
| `SemiColorGrayText` | Brush | #A6A6A6 |
| `SemiColorHighlight` | Brush | #D6B4FD |
| `SemiColorHighlightText` | Brush | #2B2B2B |
| `SemiColorHotlight` | Brush | #8080FF |
| `SemiColorWindow` | Brush | #000000 |
| `SemiColorWindowText` | Brush | #FFFFFF |
| `WindowColor` | Color | #000000 |
| `WindowTextColor` | Color | #FFFFFF |
