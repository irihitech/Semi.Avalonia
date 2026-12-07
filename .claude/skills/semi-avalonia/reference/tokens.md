# Semi.Avalonia tokens

Every resource key of the theme, extracted from the sources of version 12.2.0-beta1. Use the key with `DynamicResource`, or the member of the key class that mirrors its file with `x:Static` (`VariableKeys`, `PaletteKeys`, `HighContrastKeys`) — a mistyped member fails at build time.

```xml
<Border Background="{DynamicResource SemiColorPrimary}" />
<Border Background="{DynamicResource {x:Static semi:PaletteKeys.ColorPrimary}}" />
```

## Icons

Icon geometry keys with their `IconKeys` member, used as `{StaticResource {x:Static semi:IconKeys.Close}}`.

- Fill: `Activity`, `Alarm`, `AlertCircle`, `AlertTriangle`, `AlignBottom`, `AlignCenter`, `AlignCenterVertical`, `AlignJustify`, `AlignLeft`, `AlignRight`, `AlignTop`, `Apartment`, `AppCenter`, `Apps`, `Archive`, `ArrowDown`, `ArrowDownLeft`, `ArrowDownRight`, `ArrowLeft`, `ArrowRight`, `ArrowUp`, `ArrowUpLeft`, `ArrowUpRight`, `Article`, `Ascend`, `At`, `BackTop`, `Backward`, `Beaker`, `Bell`, `Bold`, `Bolt`, `Book`, `Bookmark`, `Box`, `Brackets`, `Branch`, `Briefcase`, `Bulb`, `BytedanceLogo`, `Calendar`, `CalendarClock`, `Camera`, `Caretdown`, `Caretup`, `Cart`, `CaseSensitive`, `CheckboxIndeterminate`, `CheckboxTick`, `CheckList`, `ChevronDown`, `ChevronLeft`, `ChevronRight`, `ChevronUp`, `ChevronUpDown`, `Clear`, `Clock`, `Close`, `Cloud`, `Code`, `CoinMoney`, `ColorPalette`, `Command`, `Comment`, `Component`, `ConnectionPoint1`, `ConnectionPoint2`, `Contrast`, `Copy`, `CopyAdd`, `CreditCard`, `Crop`, `Crown`, `CustomerSupport`, `Customize`, `Delete`, `Descend`, `Descend2`, `Disc`, `DislikeThumb`, `Divide`, `DongchediLogo`, `DoubleChevronLeft`, `DoubleChevronRight`, `DownCircle`, `Download`, `Duration`, `Edit`, `Edit2`, `Emoji`, `Excel`, `Exit`, `Expand`, `Export`, `ExternalOpen`, `EyeClosed`, `EyeClosedSolid`, `Eyedropper`, `EyeOpened`, `Facebook`, `FaceuLogo`, `FastForward`, `FavoriteList`, `FeishuLogo`, `Female`, `Figma`, `File`, `FilledArrowDown`, `FilledArrowUp`, `FilpVertical`, `Filter`, `Flag`, `FlipHorizontal`, `Folder`, `FolderOpen`, `Font`, `FontColor`, `Forward`, `Gift`, `Git`, `GithubLogo`, `GitlabLogo`, `Globe`, `GlobeStroke`, `GridRectangle`, `GridSquare`, `GridView`, `GridView1`, `H1`, `H2`, `H3`, `H4`, `H5`, `H6`, `H7`, `H8`, `H9`, `Handle`, `Hash`, `Helm`, `HelpCircle`, `Histogram`, `History`, `Hn`, `Home`, `Horn`, `Hourglass`, `IdCard`, `Identity`, `Image`, `Import`, `Inbox`, `IndentLeft`, `IndentRight`, `InfoCircle`, `Inherit`, `Instagram`, `IrihiLogo`, `Italic`, `Jianying`, `Kanban`, `Key`, `Language`, `Layers`, `LeftCircle`, `LikeHeart`, `LikeThumb`, `LineHeight`, `Link`, `List`, `ListView`, `Live`, `Lock`, `Mail`, `MailStroked1`, `Male`, `MapPin`, `Mark`, `Maximize`, `Maximize2`, `Member`, `Menu`, `Microphone`, `MicrophoneOff`, `Minimize`, `MiniPlayer`, `Minus`, `MinusCircle`, `Moon`, `More`, `Music`, `Mute`, `NoteMoney`, `Option`, `OrderedList`, `Paperclip`, `Pause`, `Pdf`, `Percentage`, `Phone`, `PhoneStroke`, `Pin`, `PinOff`, `PipixiaLogo`, `Play`, `PlayCircle`, `Plus`, `PlusCircle`, `PriceTag`, `Prize`, `Print`, `Pulse`, `Puzzle`, `Qingyan`, `QrCode`, `Quit`, `Quote`, `RealSize`, `Redo`, `Refresh`, `Refresh2`, `Reply`, `Resso`, `Restart`, `Restore`, `Rotate`, `Route`, `Safe`, `Save`, `Scan`, `Scissors`, `Search`, `SemiLogo`, `Send`, `Server`, `Setting`, `Share`, `Shield`, `Shift`, `ShoppingBag`, `Shrink`, `Sidebar`, `Signal`, `Similarity`, `SmallTriangleDown`, `SmallTriangleLeft`, `SmallTriangleRight`, `SmallTriangleTop`, `Song`, `Sort`, `SourceControl`, `Star`, `Stop`, `StrikeThrough`, `Sun`, `Sync`, `Template`, `Terminal`, `TestScore`, `Text`, `TextRectangle`, `Tick`, `TickCircle`, `TicketCode`, `TiktokLogo`, `Top`, `TopbuzzLogo`, `ToutiaoLogo`, `TreeTriangleDown`, `TreeTriangleRight`, `TriangleArrowVertical`, `TriangleDown`, `TriangleUp`, `Twitter`, `Typograph`, `Underline`, `Undo`, `Unlock`, `Upload`, `UploadError`, `User`, `UserCardPhone`, `UserCardVideo`, `UserCircle`, `UserGroup`, `UserList`, `UserSetting`, `Verify`, `Video`, `VigoLogo`, `Volume1`, `Volume2`, `VolumnSilent`, `Weibo`, `WholeWord`, `Wifi`, `Word`, `Wrench`, `XiguaLogo`, `Youtube`, `CaretDown`, `CaretUp`, `CheckBoxIndeterminate`, `CheckBoxTick`, `Desktop`, `Gallery`, `Loading`, `RegExp`, `Spin`, `TriangleArrow`, `Unlink`, `UserAdd`
- Stroked: `AbsoluteStroked`, `AlarmStroked`, `AlignHCenterStroked`, `AlignHLeftStroked`, `AlignHRightStroked`, `AlignVBotStroked`, `AlignVBottomStroked`, `AlignVCenterStroked`, `AlignVTopStroked`, `BarChartHStroked`, `BarChartVStroked`, `BellStroked`, `BookH5Stroked`, `BookmarkAddStroked`, `BookmarkDeleteStroked`, `BookOpenStroked`, `BookStroked`, `BottomCenterStroked`, `BottomLeftStroked`, `BottomRightStroked`, `BriefStroked`, `BriefcaseStroked`, `ButtonStroked`, `CalendarClockStroked`, `CalendarStroked`, `CameraStroked`, `CandlestickChartStroked`, `CarouselStroked`, `CartStroked`, `CenterLeftStroked`, `CenterRightStroked`, `ChainStroked`, `CheckChoiceStroked`, `CheckCircleStroked`, `ChecklistStroked`, `ChevronDownStroked`, `ChevronRightStroked`, `ClockStroked`, `CloudStroked`, `CloudUploadStroked`, `CodeStroked`, `CoinMoneyStroked`, `ColumnsStroked`, `CommentStroked`, `ComponentPlaceholderStroked`, `ComponentStroked`, `CopyStroked`, `CornerRadiusStroked`, `CreditCardStroked`, `CrossCircleStroked`, `CrossStroked`, `CrownStroked`, `CustomerSupportStroked`, `DeleteStroked`, `DownCircleStroked`, `DownloadStroked`, `Edit2Stroked`, `EditStroked`, `ElementStroked`, `ExternalOpenStroked`, `EyeClosedStroked`, `EyeClosedSolidStroked`, `EyeOpenedStroked`, `FillStroked`, `FilterStroked`, `FingerLeftStroked`, `FixedStroked`, `FlagStroked`, `FlowChartStroked`, `FolderStroked`, `FolderOpenStroked`, `FollowStroked`, `ForwardStroked`, `FullScreenStroked`, `GiftStroked`, `GlobeStroked`, `GlobeStrokeStroked`, `GridStroked`, `HeartStroked`, `HelpCircleStroked`, `HomeStroked`, `HornStroked`, `HourglassStroked`, `IdCardStroked`, `ImageStroked`, `IndependentCornersStroked`, `InheritStroked`, `InnerSectionStroked`, `InteractiveStroked`, `InviteStroked`, `KeyStroked`, `LeftCircleStroked`, `LightningStroked`, `LineChartStroked`, `LockStroked`, `LoopTextStroked`, `MailStroked`, `MapPinStroked`, `MarginLeftStroked`, `MarginStroked`, `Maximize2Stroked`, `MicrophoneStroked`, `MicrophoneOffStroked`, `MinusCircleStroked`, `MinusStroked`, `ModalStroked`, `MoneyExchangeStroked`, `MonitorStroked`, `MoonStroked`, `MoreStroked`, `MusicNoteStroked`, `MuteStroked`, `NineGridStroked`, `NoteMoneyStroked`, `OrderedListStroked`, `PaperclipStroked`, `PhoneStroked`, `PieChart2Stroked`, `PiechartH5Stroked`, `PieChartStroked`, `PinOffStroked`, `PinStroked`, `PlusCircleStroked`, `PlusStroked`, `PrizeStroked`, `RankingCardStroked`, `RealSizeStroked`, `RedoStroked`, `ReplyStroked`, `RestoreStroked`, `RingChartStroked`, `RotationStroked`, `RowsStroked`, `SafeStroked`, `SaveStroked`, `ScissorsStroked`, `SearchStroked`, `SectionStroked`, `SendMsgStroked`, `SendStroked`, `ServerStroked`, `SettingStroked`, `ShareMoneyStroked`, `ShareStroked`, `ShoppingBagStroked`, `ShrinkScreenStroked`, `SmartphoneCheckStroked`, `SmartphoneStroked`, `SonicStroked`, `SortStroked`, `StackBarChartStroked`, `StarStroked`, `StopwatchStroked`, `StoryStroked`, `SunStroked`, `TabArrowStroked`, `TabsStroked`, `TaskMoneyStroked`, `TemplateStroked`, `TestScoreStroked`, `TextStroked`, `ThumbUpStroked`, `TicketCodeExchangeStroked`, `TicketCodeStroked`, `TopCenterStroked`, `TopLeftStroked`, `TopRightStroked`, `TransparentStroked`, `TrueFalseStroked`, `TvCheckedStroked`, `UnChainStroked`, `UnlockStroked`, `UserCardVideoStroked`, `UserCircleStroked`, `UserListStroked`, `UserStroked`, `VennChartStroked`, `VersionStroked`, `VideoDouyinStroked`, `VideoListStroked`, `VideoStroked`, `VideoUrlStroked`, `Volume1Stroked`, `Volume2Stroked`, `VolumeSilentStroked`, `VoteStroked`, `VoteVideoStroked`, `WindowAdaptionStroked`, `WrenchStroked`, `ConfigStroked`, `IssueStroked`, `ShieldStroked`
- AI: `AIBell`, `AIEdit`, `AIFile`, `AIFilled`, `AIImage`, `AISearch`, `AIStroked`, `AIWand`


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

| Resource key | PaletteKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiColorWhite` | `PaletteKeys.ColorWhite` | Brush | White |  |
| `SemiColorBlack` | `PaletteKeys.ColorBlack` | Brush | Black |  |
| `SemiColorPrimary` | `PaletteKeys.ColorPrimary` | Brush | #0064FA |  |
| `SemiColorPrimaryPointerover` | `PaletteKeys.ColorPrimaryPointerover` | Brush | #0062D6 |  |
| `SemiColorPrimaryActive` | `PaletteKeys.ColorPrimaryActive` | Brush | #004FB3 |  |
| `SemiColorPrimaryDisabled` | `PaletteKeys.ColorPrimaryDisabled` | Brush | #98CDFD |  |
| `SemiColorPrimaryLight` | `PaletteKeys.ColorPrimaryLight` | Brush | #EAF5FF |  |
| `SemiColorPrimaryLightPointerover` | `PaletteKeys.ColorPrimaryLightPointerover` | Brush | #CBE7FE |  |
| `SemiColorPrimaryLightActive` | `PaletteKeys.ColorPrimaryLightActive` | Brush | #98CDFD |  |
| `SemiColorSecondary` | `PaletteKeys.ColorSecondary` | Brush | #0095EE |  |
| `SemiColorSecondaryPointerover` | `PaletteKeys.ColorSecondaryPointerover` | Brush | #007BCA |  |
| `SemiColorSecondaryActive` | `PaletteKeys.ColorSecondaryActive` | Brush | #0063A7 |  |
| `SemiColorSecondaryDisabled` | `PaletteKeys.ColorSecondaryDisabled` | Brush | #95D8F8 |  |
| `SemiColorSecondaryLight` | `PaletteKeys.ColorSecondaryLight` | Brush | #E9F7FD |  |
| `SemiColorSecondaryLightPointerover` | `PaletteKeys.ColorSecondaryLightPointerover` | Brush | #C9ECFC |  |
| `SemiColorSecondaryLightActive` | `PaletteKeys.ColorSecondaryLightActive` | Brush | #95D8F8 |  |
| `SemiColorTertiary` | `PaletteKeys.ColorTertiary` | Brush | #6B7075 |  |
| `SemiColorTertiaryPointerover` | `PaletteKeys.ColorTertiaryPointerover` | Brush | #555B61 |  |
| `SemiColorTertiaryActive` | `PaletteKeys.ColorTertiaryActive` | Brush | #41464C |  |
| `SemiColorTertiaryLight` | `PaletteKeys.ColorTertiaryLight` | Brush | #F9F9F9 |  |
| `SemiColorTertiaryLightPointerover` | `PaletteKeys.ColorTertiaryLightPointerover` | Brush | #E6E8EA |  |
| `SemiColorTertiaryLightActive` | `PaletteKeys.ColorTertiaryLightActive` | Brush | #C6CACD |  |
| `SemiColorDanger` | `PaletteKeys.ColorDanger` | Brush | #F93920 |  |
| `SemiColorDangerPointerover` | `PaletteKeys.ColorDangerPointerover` | Brush | #D52515 |  |
| `SemiColorDangerActive` | `PaletteKeys.ColorDangerActive` | Brush | #B2140C |  |
| `SemiColorDangerLight` | `PaletteKeys.ColorDangerLight` | Brush | #FEF2ED |  |
| `SemiColorDangerLightPointerover` | `PaletteKeys.ColorDangerLightPointerover` | Brush | #FEDDD2 |  |
| `SemiColorDangerLightActive` | `PaletteKeys.ColorDangerLightActive` | Brush | #FDB7A5 |  |
| `SemiColorWarning` | `PaletteKeys.ColorWarning` | Brush | #FC8800 |  |
| `SemiColorWarningPointerover` | `PaletteKeys.ColorWarningPointerover` | Brush | #D26700 |  |
| `SemiColorWarningActive` | `PaletteKeys.ColorWarningActive` | Brush | #A84A00 |  |
| `SemiColorWarningLight` | `PaletteKeys.ColorWarningLight` | Brush | #FFF8EA |  |
| `SemiColorWarningLightPointerover` | `PaletteKeys.ColorWarningLightPointerover` | Brush | #FEEECC |  |
| `SemiColorWarningLightActive` | `PaletteKeys.ColorWarningLightActive` | Brush | #FED998 |  |
| `SemiColorSuccess` | `PaletteKeys.ColorSuccess` | Brush | #3BB346 |  |
| `SemiColorSuccessPointerover` | `PaletteKeys.ColorSuccessPointerover` | Brush | #30953B |  |
| `SemiColorSuccessActive` | `PaletteKeys.ColorSuccessActive` | Brush | #25772F |  |
| `SemiColorSuccessDisabled` | `PaletteKeys.ColorSuccessDisabled` | Brush | #A4E0A7 |  |
| `SemiColorSuccessLight` | `PaletteKeys.ColorSuccessLight` | Brush | #ECF7EC |  |
| `SemiColorSuccessLightPointerover` | `PaletteKeys.ColorSuccessLightPointerover` | Brush | #D0F0D1 |  |
| `SemiColorSuccessLightActive` | `PaletteKeys.ColorSuccessLightActive` | Brush | #A4E0A7 |  |
| `SemiColorInformation` | `PaletteKeys.ColorInformation` | Brush | #0064FA |  |
| `SemiColorInformationPointerover` | `PaletteKeys.ColorInformationPointerover` | Brush | #0062D6 |  |
| `SemiColorInformationActive` | `PaletteKeys.ColorInformationActive` | Brush | #004FB3 |  |
| `SemiColorInformationDisabled` | `PaletteKeys.ColorInformationDisabled` | Brush | #98CDFD |  |
| `SemiColorInformationLight` | `PaletteKeys.ColorInformationLight` | Brush | #EAF5FF |  |
| `SemiColorInformationLightPointerover` | `PaletteKeys.ColorInformationLightPointerover` | Brush | #CBE7FE |  |
| `SemiColorInformationLightActive` | `PaletteKeys.ColorInformationLightActive` | Brush | #98CDFD |  |
| `SemiColorText0` | `PaletteKeys.ColorText0` | Brush | #1C1F23 |  |
| `SemiColorText1` | `PaletteKeys.ColorText1` | Brush | ref:SemiGrey9Color @ 0.8 opacity |  |
| `SemiColorText2` | `PaletteKeys.ColorText2` | Brush | ref:SemiGrey9Color @ 0.62 opacity |  |
| `SemiColorText3` | `PaletteKeys.ColorText3` | Brush | ref:SemiGrey9Color @ 0.35 opacity |  |
| `SemiColorBackground0` | `PaletteKeys.ColorBackground0` | Brush | White |  |
| `SemiColorBackground1` | `PaletteKeys.ColorBackground1` | Brush | White |  |
| `SemiColorBackground2` | `PaletteKeys.ColorBackground2` | Brush | White |  |
| `SemiColorBackground3` | `PaletteKeys.ColorBackground3` | Brush | White |  |
| `SemiColorBackground4` | `PaletteKeys.ColorBackground4` | Brush | White |  |
| `SemiColorFill0` | `PaletteKeys.ColorFill0` | Brush | ref:SemiGrey8Color @ 0.05 opacity |  |
| `SemiColorFill1` | `PaletteKeys.ColorFill1` | Brush | ref:SemiGrey8Color @ 0.09 opacity |  |
| `SemiColorFill2` | `PaletteKeys.ColorFill2` | Brush | ref:SemiGrey8Color @ 0.13 opacity |  |
| `SemiColorBorder` | `PaletteKeys.ColorBorder` | Brush | ref:SemiGrey9Color @ 0.08 opacity |  |
| `SemiColorFocusBorder` | `PaletteKeys.ColorFocusBorder` | Brush | #0064FA |  |
| `SemiColorDisabledBackground` | `PaletteKeys.ColorDisabledBackground` | Brush | #E6E8EA |  |
| `SemiColorDisabledBorder` | `PaletteKeys.ColorDisabledBorder` | Brush | #E6E8EA |  |
| `SemiColorDisabledFill` | `PaletteKeys.ColorDisabledFill` | Brush | ref:SemiGrey8Color @ 0.02 opacity |  |
| `SemiColorDisabledText` | `PaletteKeys.ColorDisabledText` | Brush | ref:SemiGrey9Color @ 0.35 opacity |  |
| `SemiColorLink` | `PaletteKeys.ColorLink` | Brush | #0064FA |  |
| `SemiColorLinkPointerover` | `PaletteKeys.ColorLinkPointerover` | Brush | #0062D6 |  |
| `SemiColorLinkActive` | `PaletteKeys.ColorLinkActive` | Brush | #004FB3 |  |
| `SemiColorLinkVisited` | `PaletteKeys.ColorLinkVisited` | Brush | #0064FA |  |
| `SemiColorHighlight` | `PaletteKeys.ColorHighlight` | Brush | White |  |
| `SemiColorHighlightBackground` | `PaletteKeys.ColorHighlightBackground` | Brush | #FDF398 |  |
| `SemiColorOverlayBackground` | `PaletteKeys.ColorOverlayBackground` | Brush | #16161A @ 0.6 opacity |  |
| `SemiColorNavBackground` | `PaletteKeys.ColorNavBackground` | Brush | White |  |
| `SemiColorShadow` | `PaletteKeys.ColorShadow` | BoxShadows | 0 0 #0A000000 |  |
| `SemiShadowElevated` | `PaletteKeys.ShadowElevated` | BoxShadows | 0 0 1 #4A000000, 0 4 14 #1A000000 |  |
| `SemiColorAIGeneral` | `PaletteKeys.ColorAIGeneral` | Brush | gradient |  |
| `SemiColorAIGeneralPointerover` | `PaletteKeys.ColorAIGeneralPointerover` | Brush | gradient |  |
| `SemiColorAIGeneralActive` | `PaletteKeys.ColorAIGeneralActive` | Brush | gradient |  |
| `SemiColorAIGeneralDisabled` | `PaletteKeys.ColorAIGeneralDisabled` | Brush | gradient |  |
| `SemiColorAIPurple` | `PaletteKeys.ColorAIPurple` | Brush | #A647FF |  |
| `SemiColorAIPurplePointerover` | `PaletteKeys.ColorAIPurplePointerover` | Brush | #8636DB |  |
| `SemiColorAIPurpleActive` | `PaletteKeys.ColorAIPurpleActive` | Brush | #6928B8 |  |
| `SemiColorAIPurpleDisabled` | `PaletteKeys.ColorAIPurpleDisabled` | Brush | #E3B5FF |  |
| `SemiColorAIBackgroundTop` | `PaletteKeys.ColorAIBackgroundTop` | Brush | gradient |  |
| `SemiColorAIBackgroundTopPointerover` | `PaletteKeys.ColorAIBackgroundTopPointerover` | Brush | gradient |  |
| `SemiColorAIBackgroundTopActive` | `PaletteKeys.ColorAIBackgroundTopActive` | Brush | gradient |  |
| `SemiColorAIBackgroundBottom` | `PaletteKeys.ColorAIBackgroundBottom` | Brush | gradient |  |
| `SemiColorAIBackgroundBottomPointerover` | `PaletteKeys.ColorAIBackgroundBottomPointerover` | Brush | gradient |  |
| `SemiColorAIBackgroundBottomActive` | `PaletteKeys.ColorAIBackgroundBottomActive` | Brush | gradient |  |

## Palette

| Resource key | PaletteKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `SemiWhite` | `PaletteKeys.White` | Brush | White |  |
| `SemiWhiteColor` | `PaletteKeys.WhiteColor` | Color | White |  |
| `SemiBlack` | `PaletteKeys.Black` | Brush | Black |  |
| `SemiBlackColor` | `PaletteKeys.BlackColor` | Color | Black |  |
| `SemiBackground0Color` | `PaletteKeys.Background0Color` | Color | White |  |
| `SemiBackground1Color` | `PaletteKeys.Background1Color` | Color | White |  |
| `SemiBackground2Color` | `PaletteKeys.Background2Color` | Color | White |  |
| `SemiBackground3Color` | `PaletteKeys.Background3Color` | Color | White |  |
| `SemiBackground4Color` | `PaletteKeys.Background4Color` | Color | White |  |
| `SemiRed0` | `PaletteKeys.Red0` | Brush | #FEF2ED |  |
| `SemiRed0Color` | `PaletteKeys.Red0Color` | Color | #FEF2ED |  |
| `SemiRed1` | `PaletteKeys.Red1` | Brush | #FEDDD2 |  |
| `SemiRed1Color` | `PaletteKeys.Red1Color` | Color | #FEDDD2 |  |
| `SemiRed2` | `PaletteKeys.Red2` | Brush | #FDB7A5 |  |
| `SemiRed2Color` | `PaletteKeys.Red2Color` | Color | #FDB7A5 |  |
| `SemiRed3` | `PaletteKeys.Red3` | Brush | #FB9078 |  |
| `SemiRed3Color` | `PaletteKeys.Red3Color` | Color | #FB9078 |  |
| `SemiRed4` | `PaletteKeys.Red4` | Brush | #FA664C |  |
| `SemiRed4Color` | `PaletteKeys.Red4Color` | Color | #FA664C |  |
| `SemiRed5` | `PaletteKeys.Red5` | Brush | #F93920 |  |
| `SemiRed5Color` | `PaletteKeys.Red5Color` | Color | #F93920 |  |
| `SemiRed6` | `PaletteKeys.Red6` | Brush | #D52515 |  |
| `SemiRed6Color` | `PaletteKeys.Red6Color` | Color | #D52515 |  |
| `SemiRed7` | `PaletteKeys.Red7` | Brush | #B2140C |  |
| `SemiRed7Color` | `PaletteKeys.Red7Color` | Color | #B2140C |  |
| `SemiRed8` | `PaletteKeys.Red8` | Brush | #8E0805 |  |
| `SemiRed8Color` | `PaletteKeys.Red8Color` | Color | #8E0805 |  |
| `SemiRed9` | `PaletteKeys.Red9` | Brush | #6A0103 |  |
| `SemiRed9Color` | `PaletteKeys.Red9Color` | Color | #6A0103 |  |
| `SemiPink0` | `PaletteKeys.Pink0` | Brush | #FDECEF |  |
| `SemiPink0Color` | `PaletteKeys.Pink0Color` | Color | #FDECEF |  |
| `SemiPink1` | `PaletteKeys.Pink1` | Brush | #FBCFD8 |  |
| `SemiPink1Color` | `PaletteKeys.Pink1Color` | Color | #FBCFD8 |  |
| `SemiPink2` | `PaletteKeys.Pink2` | Brush | #F6A0B5 |  |
| `SemiPink2Color` | `PaletteKeys.Pink2Color` | Color | #F6A0B5 |  |
| `SemiPink3` | `PaletteKeys.Pink3` | Brush | #F27396 |  |
| `SemiPink3Color` | `PaletteKeys.Pink3Color` | Color | #F27396 |  |
| `SemiPink4` | `PaletteKeys.Pink4` | Brush | #ED487B |  |
| `SemiPink4Color` | `PaletteKeys.Pink4Color` | Color | #ED487B |  |
| `SemiPink5` | `PaletteKeys.Pink5` | Brush | #E91E63 |  |
| `SemiPink5Color` | `PaletteKeys.Pink5Color` | Color | #E91E63 |  |
| `SemiPink6` | `PaletteKeys.Pink6` | Brush | #C51356 |  |
| `SemiPink6Color` | `PaletteKeys.Pink6Color` | Color | #C51356 |  |
| `SemiPink7` | `PaletteKeys.Pink7` | Brush | #A20B48 |  |
| `SemiPink7Color` | `PaletteKeys.Pink7Color` | Color | #A20B48 |  |
| `SemiPink8` | `PaletteKeys.Pink8` | Brush | #7E053A |  |
| `SemiPink8Color` | `PaletteKeys.Pink8Color` | Color | #7E053A |  |
| `SemiPink9` | `PaletteKeys.Pink9` | Brush | #5A012B |  |
| `SemiPink9Color` | `PaletteKeys.Pink9Color` | Color | #5A012B |  |
| `SemiAmber0` | `PaletteKeys.Amber0` | Brush | #FEFBEB |  |
| `SemiAmber0Color` | `PaletteKeys.Amber0Color` | Color | #FEFBEB |  |
| `SemiAmber1` | `PaletteKeys.Amber1` | Brush | #FCF5CE |  |
| `SemiAmber1Color` | `PaletteKeys.Amber1Color` | Color | #FCF5CE |  |
| `SemiAmber2` | `PaletteKeys.Amber2` | Brush | #F9E89E |  |
| `SemiAmber2Color` | `PaletteKeys.Amber2Color` | Color | #F9E89E |  |
| `SemiAmber3` | `PaletteKeys.Amber3` | Brush | #F6D86F |  |
| `SemiAmber3Color` | `PaletteKeys.Amber3Color` | Color | #F6D86F |  |
| `SemiAmber4` | `PaletteKeys.Amber4` | Brush | #F3C641 |  |
| `SemiAmber4Color` | `PaletteKeys.Amber4Color` | Color | #F3C641 |  |
| `SemiAmber5` | `PaletteKeys.Amber5` | Brush | #F0B114 |  |
| `SemiAmber5Color` | `PaletteKeys.Amber5Color` | Color | #F0B114 |  |
| `SemiAmber6` | `PaletteKeys.Amber6` | Brush | #C88A0F |  |
| `SemiAmber6Color` | `PaletteKeys.Amber6Color` | Color | #C88A0F |  |
| `SemiAmber7` | `PaletteKeys.Amber7` | Brush | #A0660A |  |
| `SemiAmber7Color` | `PaletteKeys.Amber7Color` | Color | #A0660A |  |
| `SemiAmber8` | `PaletteKeys.Amber8` | Brush | #784606 |  |
| `SemiAmber8Color` | `PaletteKeys.Amber8Color` | Color | #784606 |  |
| `SemiAmber9` | `PaletteKeys.Amber9` | Brush | #502B03 |  |
| `SemiAmber9Color` | `PaletteKeys.Amber9Color` | Color | #502B03 |  |
| `SemiOrange0` | `PaletteKeys.Orange0` | Brush | #FFF8EA |  |
| `SemiOrange0Color` | `PaletteKeys.Orange0Color` | Color | #FFF8EA |  |
| `SemiOrange1` | `PaletteKeys.Orange1` | Brush | #FEEECC |  |
| `SemiOrange1Color` | `PaletteKeys.Orange1Color` | Color | #FEEECC |  |
| `SemiOrange2` | `PaletteKeys.Orange2` | Brush | #FED998 |  |
| `SemiOrange2Color` | `PaletteKeys.Orange2Color` | Color | #FED998 |  |
| `SemiOrange3` | `PaletteKeys.Orange3` | Brush | #FDC165 |  |
| `SemiOrange3Color` | `PaletteKeys.Orange3Color` | Color | #FDC165 |  |
| `SemiOrange4` | `PaletteKeys.Orange4` | Brush | #FDA633 |  |
| `SemiOrange4Color` | `PaletteKeys.Orange4Color` | Color | #FDA633 |  |
| `SemiOrange5` | `PaletteKeys.Orange5` | Brush | #FC8800 |  |
| `SemiOrange5Color` | `PaletteKeys.Orange5Color` | Color | #FC8800 |  |
| `SemiOrange6` | `PaletteKeys.Orange6` | Brush | #D26700 |  |
| `SemiOrange6Color` | `PaletteKeys.Orange6Color` | Color | #D26700 |  |
| `SemiOrange7` | `PaletteKeys.Orange7` | Brush | #A84A00 |  |
| `SemiOrange7Color` | `PaletteKeys.Orange7Color` | Color | #A84A00 |  |
| `SemiOrange8` | `PaletteKeys.Orange8` | Brush | #7E3100 |  |
| `SemiOrange8Color` | `PaletteKeys.Orange8Color` | Color | #7E3100 |  |
| `SemiOrange9` | `PaletteKeys.Orange9` | Brush | #541D00 |  |
| `SemiOrange9Color` | `PaletteKeys.Orange9Color` | Color | #541D00 |  |
| `SemiYellow0` | `PaletteKeys.Yellow0` | Brush | #FFFDEA |  |
| `SemiYellow0Color` | `PaletteKeys.Yellow0Color` | Color | #FFFDEA |  |
| `SemiYellow1` | `PaletteKeys.Yellow1` | Brush | #FEFBCB |  |
| `SemiYellow1Color` | `PaletteKeys.Yellow1Color` | Color | #FEFBCB |  |
| `SemiYellow2` | `PaletteKeys.Yellow2` | Brush | #FDF398 |  |
| `SemiYellow2Color` | `PaletteKeys.Yellow2Color` | Color | #FDF398 |  |
| `SemiYellow3` | `PaletteKeys.Yellow3` | Brush | #FCE865 |  |
| `SemiYellow3Color` | `PaletteKeys.Yellow3Color` | Color | #FCE865 |  |
| `SemiYellow4` | `PaletteKeys.Yellow4` | Brush | #FBDA32 |  |
| `SemiYellow4Color` | `PaletteKeys.Yellow4Color` | Color | #FBDA32 |  |
| `SemiYellow5` | `PaletteKeys.Yellow5` | Brush | #FAC800 |  |
| `SemiYellow5Color` | `PaletteKeys.Yellow5Color` | Color | #FAC800 |  |
| `SemiYellow6` | `PaletteKeys.Yellow6` | Brush | #D0AA00 |  |
| `SemiYellow6Color` | `PaletteKeys.Yellow6Color` | Color | #D0AA00 |  |
| `SemiYellow7` | `PaletteKeys.Yellow7` | Brush | #A78B00 |  |
| `SemiYellow7Color` | `PaletteKeys.Yellow7Color` | Color | #A78B00 |  |
| `SemiYellow8` | `PaletteKeys.Yellow8` | Brush | #7D6A00 |  |
| `SemiYellow8Color` | `PaletteKeys.Yellow8Color` | Color | #7D6A00 |  |
| `SemiYellow9` | `PaletteKeys.Yellow9` | Brush | #534800 |  |
| `SemiYellow9Color` | `PaletteKeys.Yellow9Color` | Color | #534800 |  |
| `SemiLime0` | `PaletteKeys.Lime0` | Brush | #F2FAE6 |  |
| `SemiLime0Color` | `PaletteKeys.Lime0Color` | Color | #F2FAE6 |  |
| `SemiLime1` | `PaletteKeys.Lime1` | Brush | #E3F6C5 |  |
| `SemiLime1Color` | `PaletteKeys.Lime1Color` | Color | #E3F6C5 |  |
| `SemiLime2` | `PaletteKeys.Lime2` | Brush | #CBED8E |  |
| `SemiLime2Color` | `PaletteKeys.Lime2Color` | Color | #CBED8E |  |
| `SemiLime3` | `PaletteKeys.Lime3` | Brush | #B7E35B |  |
| `SemiLime3Color` | `PaletteKeys.Lime3Color` | Color | #B7E35B |  |
| `SemiLime4` | `PaletteKeys.Lime4` | Brush | #A7DA2C |  |
| `SemiLime4Color` | `PaletteKeys.Lime4Color` | Color | #A7DA2C |  |
| `SemiLime5` | `PaletteKeys.Lime5` | Brush | #9BD100 |  |
| `SemiLime5Color` | `PaletteKeys.Lime5Color` | Color | #9BD100 |  |
| `SemiLime6` | `PaletteKeys.Lime6` | Brush | #7EAE00 |  |
| `SemiLime6Color` | `PaletteKeys.Lime6Color` | Color | #7EAE00 |  |
| `SemiLime7` | `PaletteKeys.Lime7` | Brush | #638B00 |  |
| `SemiLime7Color` | `PaletteKeys.Lime7Color` | Color | #638B00 |  |
| `SemiLime8` | `PaletteKeys.Lime8` | Brush | #486800 |  |
| `SemiLime8Color` | `PaletteKeys.Lime8Color` | Color | #486800 |  |
| `SemiLime9` | `PaletteKeys.Lime9` | Brush | #2F4600 |  |
| `SemiLime9Color` | `PaletteKeys.Lime9Color` | Color | #2F4600 |  |
| `SemiLightGreen0` | `PaletteKeys.LightGreen0` | Brush | #F3F8EC |  |
| `SemiLightGreen0Color` | `PaletteKeys.LightGreen0Color` | Color | #F3F8EC |  |
| `SemiLightGreen1` | `PaletteKeys.LightGreen1` | Brush | #E3F0D0 |  |
| `SemiLightGreen1Color` | `PaletteKeys.LightGreen1Color` | Color | #E3F0D0 |  |
| `SemiLightGreen2` | `PaletteKeys.LightGreen2` | Brush | #C8E2A5 |  |
| `SemiLightGreen2Color` | `PaletteKeys.LightGreen2Color` | Color | #C8E2A5 |  |
| `SemiLightGreen3` | `PaletteKeys.LightGreen3` | Brush | #ADD37E |  |
| `SemiLightGreen3Color` | `PaletteKeys.LightGreen3Color` | Color | #ADD37E |  |
| `SemiLightGreen4` | `PaletteKeys.LightGreen4` | Brush | #93C55B |  |
| `SemiLightGreen4Color` | `PaletteKeys.LightGreen4Color` | Color | #93C55B |  |
| `SemiLightGreen5` | `PaletteKeys.LightGreen5` | Brush | #7BB63C |  |
| `SemiLightGreen5Color` | `PaletteKeys.LightGreen5Color` | Color | #7BB63C |  |
| `SemiLightGreen6` | `PaletteKeys.LightGreen6` | Brush | #649830 |  |
| `SemiLightGreen6Color` | `PaletteKeys.LightGreen6Color` | Color | #649830 |  |
| `SemiLightGreen7` | `PaletteKeys.LightGreen7` | Brush | #4E7926 |  |
| `SemiLightGreen7Color` | `PaletteKeys.LightGreen7Color` | Color | #4E7926 |  |
| `SemiLightGreen8` | `PaletteKeys.LightGreen8` | Brush | #395B1B |  |
| `SemiLightGreen8Color` | `PaletteKeys.LightGreen8Color` | Color | #395B1B |  |
| `SemiLightGreen9` | `PaletteKeys.LightGreen9` | Brush | #253D12 |  |
| `SemiLightGreen9Color` | `PaletteKeys.LightGreen9Color` | Color | #253D12 |  |
| `SemiGreen0` | `PaletteKeys.Green0` | Brush | #ECF7EC |  |
| `SemiGreen0Color` | `PaletteKeys.Green0Color` | Color | #ECF7EC |  |
| `SemiGreen1` | `PaletteKeys.Green1` | Brush | #D0F0D1 |  |
| `SemiGreen1Color` | `PaletteKeys.Green1Color` | Color | #D0F0D1 |  |
| `SemiGreen2` | `PaletteKeys.Green2` | Brush | #A4E0A7 |  |
| `SemiGreen2Color` | `PaletteKeys.Green2Color` | Color | #A4E0A7 |  |
| `SemiGreen3` | `PaletteKeys.Green3` | Brush | #7DD182 |  |
| `SemiGreen3Color` | `PaletteKeys.Green3Color` | Color | #7DD182 |  |
| `SemiGreen4` | `PaletteKeys.Green4` | Brush | #5AC262 |  |
| `SemiGreen4Color` | `PaletteKeys.Green4Color` | Color | #5AC262 |  |
| `SemiGreen5` | `PaletteKeys.Green5` | Brush | #3BB346 |  |
| `SemiGreen5Color` | `PaletteKeys.Green5Color` | Color | #3BB346 |  |
| `SemiGreen6` | `PaletteKeys.Green6` | Brush | #30953B |  |
| `SemiGreen6Color` | `PaletteKeys.Green6Color` | Color | #30953B |  |
| `SemiGreen7` | `PaletteKeys.Green7` | Brush | #25772F |  |
| `SemiGreen7Color` | `PaletteKeys.Green7Color` | Color | #25772F |  |
| `SemiGreen8` | `PaletteKeys.Green8` | Brush | #1B5924 |  |
| `SemiGreen8Color` | `PaletteKeys.Green8Color` | Color | #1B5924 |  |
| `SemiGreen9` | `PaletteKeys.Green9` | Brush | #113C18 |  |
| `SemiGreen9Color` | `PaletteKeys.Green9Color` | Color | #113C18 |  |
| `SemiCyan0` | `PaletteKeys.Cyan0` | Brush | #E5F7F8 |  |
| `SemiCyan0Color` | `PaletteKeys.Cyan0Color` | Color | #E5F7F8 |  |
| `SemiCyan1` | `PaletteKeys.Cyan1` | Brush | #C2EFF0 |  |
| `SemiCyan1Color` | `PaletteKeys.Cyan1Color` | Color | #C2EFF0 |  |
| `SemiCyan2` | `PaletteKeys.Cyan2` | Brush | #8ADDE2 |  |
| `SemiCyan2Color` | `PaletteKeys.Cyan2Color` | Color | #8ADDE2 |  |
| `SemiCyan3` | `PaletteKeys.Cyan3` | Brush | #58CBD3 |  |
| `SemiCyan3Color` | `PaletteKeys.Cyan3Color` | Color | #58CBD3 |  |
| `SemiCyan4` | `PaletteKeys.Cyan4` | Brush | #2CB8C5 |  |
| `SemiCyan4Color` | `PaletteKeys.Cyan4Color` | Color | #2CB8C5 |  |
| `SemiCyan5` | `PaletteKeys.Cyan5` | Brush | #05A4B6 |  |
| `SemiCyan5Color` | `PaletteKeys.Cyan5Color` | Color | #05A4B6 |  |
| `SemiCyan6` | `PaletteKeys.Cyan6` | Brush | #038698 |  |
| `SemiCyan6Color` | `PaletteKeys.Cyan6Color` | Color | #038698 |  |
| `SemiCyan7` | `PaletteKeys.Cyan7` | Brush | #016979 |  |
| `SemiCyan7Color` | `PaletteKeys.Cyan7Color` | Color | #016979 |  |
| `SemiCyan8` | `PaletteKeys.Cyan8` | Brush | #004D5B |  |
| `SemiCyan8Color` | `PaletteKeys.Cyan8Color` | Color | #004D5B |  |
| `SemiCyan9` | `PaletteKeys.Cyan9` | Brush | #00323D |  |
| `SemiCyan9Color` | `PaletteKeys.Cyan9Color` | Color | #00323D |  |
| `SemiTeal0` | `PaletteKeys.Teal0` | Brush | #E4F7F4 |  |
| `SemiTeal0Color` | `PaletteKeys.Teal0Color` | Color | #E4F7F4 |  |
| `SemiTeal1` | `PaletteKeys.Teal1` | Brush | #C0F0E8 |  |
| `SemiTeal1Color` | `PaletteKeys.Teal1Color` | Color | #C0F0E8 |  |
| `SemiTeal2` | `PaletteKeys.Teal2` | Brush | #87E0D3 |  |
| `SemiTeal2Color` | `PaletteKeys.Teal2Color` | Color | #87E0D3 |  |
| `SemiTeal3` | `PaletteKeys.Teal3` | Brush | #54D1C1 |  |
| `SemiTeal3Color` | `PaletteKeys.Teal3Color` | Color | #54D1C1 |  |
| `SemiTeal4` | `PaletteKeys.Teal4` | Brush | #27C2B0 |  |
| `SemiTeal4Color` | `PaletteKeys.Teal4Color` | Color | #27C2B0 |  |
| `SemiTeal5` | `PaletteKeys.Teal5` | Brush | #00B3A1 |  |
| `SemiTeal5Color` | `PaletteKeys.Teal5Color` | Color | #00B3A1 |  |
| `SemiTeal6` | `PaletteKeys.Teal6` | Brush | #009589 |  |
| `SemiTeal6Color` | `PaletteKeys.Teal6Color` | Color | #009589 |  |
| `SemiTeal7` | `PaletteKeys.Teal7` | Brush | #00776F |  |
| `SemiTeal7Color` | `PaletteKeys.Teal7Color` | Color | #00776F |  |
| `SemiTeal8` | `PaletteKeys.Teal8` | Brush | #005955 |  |
| `SemiTeal8Color` | `PaletteKeys.Teal8Color` | Color | #005955 |  |
| `SemiTeal9` | `PaletteKeys.Teal9` | Brush | #003C3A |  |
| `SemiTeal9Color` | `PaletteKeys.Teal9Color` | Color | #003C3A |  |
| `SemiLightBlue0` | `PaletteKeys.LightBlue0` | Brush | #E9F7FD |  |
| `SemiLightBlue0Color` | `PaletteKeys.LightBlue0Color` | Color | #E9F7FD |  |
| `SemiLightBlue1` | `PaletteKeys.LightBlue1` | Brush | #C9ECFC |  |
| `SemiLightBlue1Color` | `PaletteKeys.LightBlue1Color` | Color | #C9ECFC |  |
| `SemiLightBlue2` | `PaletteKeys.LightBlue2` | Brush | #95D8F8 |  |
| `SemiLightBlue2Color` | `PaletteKeys.LightBlue2Color` | Color | #95D8F8 |  |
| `SemiLightBlue3` | `PaletteKeys.LightBlue3` | Brush | #62C3F5 |  |
| `SemiLightBlue3Color` | `PaletteKeys.LightBlue3Color` | Color | #62C3F5 |  |
| `SemiLightBlue4` | `PaletteKeys.LightBlue4` | Brush | #30ACF1 |  |
| `SemiLightBlue4Color` | `PaletteKeys.LightBlue4Color` | Color | #30ACF1 |  |
| `SemiLightBlue5` | `PaletteKeys.LightBlue5` | Brush | #0095EE |  |
| `SemiLightBlue5Color` | `PaletteKeys.LightBlue5Color` | Color | #0095EE |  |
| `SemiLightBlue6` | `PaletteKeys.LightBlue6` | Brush | #007BCA |  |
| `SemiLightBlue6Color` | `PaletteKeys.LightBlue6Color` | Color | #007BCA |  |
| `SemiLightBlue7` | `PaletteKeys.LightBlue7` | Brush | #0063A7 |  |
| `SemiLightBlue7Color` | `PaletteKeys.LightBlue7Color` | Color | #0063A7 |  |
| `SemiLightBlue8` | `PaletteKeys.LightBlue8` | Brush | #004B83 |  |
| `SemiLightBlue8Color` | `PaletteKeys.LightBlue8Color` | Color | #004B83 |  |
| `SemiLightBlue9` | `PaletteKeys.LightBlue9` | Brush | #00355F |  |
| `SemiLightBlue9Color` | `PaletteKeys.LightBlue9Color` | Color | #00355F |  |
| `SemiBlue0` | `PaletteKeys.Blue0` | Brush | #EAF5FF |  |
| `SemiBlue0Color` | `PaletteKeys.Blue0Color` | Color | #EAF5FF |  |
| `SemiBlue1` | `PaletteKeys.Blue1` | Brush | #CBE7FE |  |
| `SemiBlue1Color` | `PaletteKeys.Blue1Color` | Color | #CBE7FE |  |
| `SemiBlue2` | `PaletteKeys.Blue2` | Brush | #98CDFD |  |
| `SemiBlue2Color` | `PaletteKeys.Blue2Color` | Color | #98CDFD |  |
| `SemiBlue3` | `PaletteKeys.Blue3` | Brush | #65B2FC |  |
| `SemiBlue3Color` | `PaletteKeys.Blue3Color` | Color | #65B2FC |  |
| `SemiBlue4` | `PaletteKeys.Blue4` | Brush | #3295FB |  |
| `SemiBlue4Color` | `PaletteKeys.Blue4Color` | Color | #3295FB |  |
| `SemiBlue5` | `PaletteKeys.Blue5` | Brush | #0064FA |  |
| `SemiBlue5Color` | `PaletteKeys.Blue5Color` | Color | #0064FA |  |
| `SemiBlue6` | `PaletteKeys.Blue6` | Brush | #0062D6 |  |
| `SemiBlue6Color` | `PaletteKeys.Blue6Color` | Color | #0062D6 |  |
| `SemiBlue7` | `PaletteKeys.Blue7` | Brush | #004FB3 |  |
| `SemiBlue7Color` | `PaletteKeys.Blue7Color` | Color | #004FB3 |  |
| `SemiBlue8` | `PaletteKeys.Blue8` | Brush | #003D8F |  |
| `SemiBlue8Color` | `PaletteKeys.Blue8Color` | Color | #003D8F |  |
| `SemiBlue9` | `PaletteKeys.Blue9` | Brush | #002C6B |  |
| `SemiBlue9Color` | `PaletteKeys.Blue9Color` | Color | #002C6B |  |
| `SemiIndigo0` | `PaletteKeys.Indigo0` | Brush | #ECEFF8 |  |
| `SemiIndigo0Color` | `PaletteKeys.Indigo0Color` | Color | #ECEFF8 |  |
| `SemiIndigo1` | `PaletteKeys.Indigo1` | Brush | #D1D8F0 |  |
| `SemiIndigo1Color` | `PaletteKeys.Indigo1Color` | Color | #D1D8F0 |  |
| `SemiIndigo2` | `PaletteKeys.Indigo2` | Brush | #A7B3E1 |  |
| `SemiIndigo2Color` | `PaletteKeys.Indigo2Color` | Color | #A7B3E1 |  |
| `SemiIndigo3` | `PaletteKeys.Indigo3` | Brush | #8090D3 |  |
| `SemiIndigo3Color` | `PaletteKeys.Indigo3Color` | Color | #8090D3 |  |
| `SemiIndigo4` | `PaletteKeys.Indigo4` | Brush | #5E6FC4 |  |
| `SemiIndigo4Color` | `PaletteKeys.Indigo4Color` | Color | #5E6FC4 |  |
| `SemiIndigo5` | `PaletteKeys.Indigo5` | Brush | #3F51B5 |  |
| `SemiIndigo5Color` | `PaletteKeys.Indigo5Color` | Color | #3F51B5 |  |
| `SemiIndigo6` | `PaletteKeys.Indigo6` | Brush | #3342A1 |  |
| `SemiIndigo6Color` | `PaletteKeys.Indigo6Color` | Color | #3342A1 |  |
| `SemiIndigo7` | `PaletteKeys.Indigo7` | Brush | #28348C |  |
| `SemiIndigo7Color` | `PaletteKeys.Indigo7Color` | Color | #28348C |  |
| `SemiIndigo8` | `PaletteKeys.Indigo8` | Brush | #1F2878 |  |
| `SemiIndigo8Color` | `PaletteKeys.Indigo8Color` | Color | #1F2878 |  |
| `SemiIndigo9` | `PaletteKeys.Indigo9` | Brush | #171D63 |  |
| `SemiIndigo9Color` | `PaletteKeys.Indigo9Color` | Color | #171D63 |  |
| `SemiViolet0` | `PaletteKeys.Violet0` | Brush | #F3EDF9 |  |
| `SemiViolet0Color` | `PaletteKeys.Violet0Color` | Color | #F3EDF9 |  |
| `SemiViolet1` | `PaletteKeys.Violet1` | Brush | #E2D1F4 |  |
| `SemiViolet1Color` | `PaletteKeys.Violet1Color` | Color | #E2D1F4 |  |
| `SemiViolet2` | `PaletteKeys.Violet2` | Brush | #C4A7E9 |  |
| `SemiViolet2Color` | `PaletteKeys.Violet2Color` | Color | #C4A7E9 |  |
| `SemiViolet3` | `PaletteKeys.Violet3` | Brush | #A67FDD |  |
| `SemiViolet3Color` | `PaletteKeys.Violet3Color` | Color | #A67FDD |  |
| `SemiViolet4` | `PaletteKeys.Violet4` | Brush | #885BD2 |  |
| `SemiViolet4Color` | `PaletteKeys.Violet4Color` | Color | #885BD2 |  |
| `SemiViolet5` | `PaletteKeys.Violet5` | Brush | #6A3AC7 |  |
| `SemiViolet5Color` | `PaletteKeys.Violet5Color` | Color | #6A3AC7 |  |
| `SemiViolet6` | `PaletteKeys.Violet6` | Brush | #572FB3 |  |
| `SemiViolet6Color` | `PaletteKeys.Violet6Color` | Color | #572FB3 |  |
| `SemiViolet7` | `PaletteKeys.Violet7` | Brush | #46259E |  |
| `SemiViolet7Color` | `PaletteKeys.Violet7Color` | Color | #46259E |  |
| `SemiViolet8` | `PaletteKeys.Violet8` | Brush | #361C8A |  |
| `SemiViolet8Color` | `PaletteKeys.Violet8Color` | Color | #361C8A |  |
| `SemiViolet9` | `PaletteKeys.Violet9` | Brush | #281475 |  |
| `SemiViolet9Color` | `PaletteKeys.Violet9Color` | Color | #281475 |  |
| `SemiPurple0` | `PaletteKeys.Purple0` | Brush | #F7E9F7 |  |
| `SemiPurple0Color` | `PaletteKeys.Purple0Color` | Color | #F7E9F7 |  |
| `SemiPurple1` | `PaletteKeys.Purple1` | Brush | #EFCAF0 |  |
| `SemiPurple1Color` | `PaletteKeys.Purple1Color` | Color | #EFCAF0 |  |
| `SemiPurple2` | `PaletteKeys.Purple2` | Brush | #DD9BE0 |  |
| `SemiPurple2Color` | `PaletteKeys.Purple2Color` | Color | #DD9BE0 |  |
| `SemiPurple3` | `PaletteKeys.Purple3` | Brush | #C96FD1 |  |
| `SemiPurple3Color` | `PaletteKeys.Purple3Color` | Color | #C96FD1 |  |
| `SemiPurple4` | `PaletteKeys.Purple4` | Brush | #B449C2 |  |
| `SemiPurple4Color` | `PaletteKeys.Purple4Color` | Color | #B449C2 |  |
| `SemiPurple5` | `PaletteKeys.Purple5` | Brush | #9E28B3 |  |
| `SemiPurple5Color` | `PaletteKeys.Purple5Color` | Color | #9E28B3 |  |
| `SemiPurple6` | `PaletteKeys.Purple6` | Brush | #871E9E |  |
| `SemiPurple6Color` | `PaletteKeys.Purple6Color` | Color | #871E9E |  |
| `SemiPurple7` | `PaletteKeys.Purple7` | Brush | #71168A |  |
| `SemiPurple7Color` | `PaletteKeys.Purple7Color` | Color | #71168A |  |
| `SemiPurple8` | `PaletteKeys.Purple8` | Brush | #5C0F75 |  |
| `SemiPurple8Color` | `PaletteKeys.Purple8Color` | Color | #5C0F75 |  |
| `SemiPurple9` | `PaletteKeys.Purple9` | Brush | #490A61 |  |
| `SemiPurple9Color` | `PaletteKeys.Purple9Color` | Color | #490A61 |  |
| `SemiGrey0` | `PaletteKeys.Grey0` | Brush | #F9F9F9 |  |
| `SemiGrey0Color` | `PaletteKeys.Grey0Color` | Color | #F9F9F9 |  |
| `SemiGrey1` | `PaletteKeys.Grey1` | Brush | #E6E8EA |  |
| `SemiGrey1Color` | `PaletteKeys.Grey1Color` | Color | #E6E8EA |  |
| `SemiGrey2` | `PaletteKeys.Grey2` | Brush | #C6CACD |  |
| `SemiGrey2Color` | `PaletteKeys.Grey2Color` | Color | #C6CACD |  |
| `SemiGrey3` | `PaletteKeys.Grey3` | Brush | #A7ABB0 |  |
| `SemiGrey3Color` | `PaletteKeys.Grey3Color` | Color | #A7ABB0 |  |
| `SemiGrey4` | `PaletteKeys.Grey4` | Brush | #888D92 |  |
| `SemiGrey4Color` | `PaletteKeys.Grey4Color` | Color | #888D92 |  |
| `SemiGrey5` | `PaletteKeys.Grey5` | Brush | #6B7075 |  |
| `SemiGrey5Color` | `PaletteKeys.Grey5Color` | Color | #6B7075 |  |
| `SemiGrey6` | `PaletteKeys.Grey6` | Brush | #555B61 |  |
| `SemiGrey6Color` | `PaletteKeys.Grey6Color` | Color | #555B61 |  |
| `SemiGrey7` | `PaletteKeys.Grey7` | Brush | #41464C |  |
| `SemiGrey7Color` | `PaletteKeys.Grey7Color` | Color | #41464C |  |
| `SemiGrey8` | `PaletteKeys.Grey8` | Brush | #2E3238 |  |
| `SemiGrey8Color` | `PaletteKeys.Grey8Color` | Color | #2E3238 |  |
| `SemiGrey9` | `PaletteKeys.Grey9` | Brush | #1C1F23 |  |
| `SemiGrey9Color` | `PaletteKeys.Grey9Color` | Color | #1C1F23 |  |
| `SemiAIPurple0` | `PaletteKeys.AIPurple0` | Brush | #F8EDFF |  |
| `SemiAIPurple0Color` | `PaletteKeys.AIPurple0Color` | Color | #F8EDFF |  |
| `SemiAIPurple1` | `PaletteKeys.AIPurple1` | Brush | #F2DAFF |  |
| `SemiAIPurple1Color` | `PaletteKeys.AIPurple1Color` | Color | #F2DAFF |  |
| `SemiAIPurple2` | `PaletteKeys.AIPurple2` | Brush | #E3B5FF |  |
| `SemiAIPurple2Color` | `PaletteKeys.AIPurple2Color` | Color | #E3B5FF |  |
| `SemiAIPurple3` | `PaletteKeys.AIPurple3` | Brush | #D191FF |  |
| `SemiAIPurple3Color` | `PaletteKeys.AIPurple3Color` | Color | #D191FF |  |
| `SemiAIPurple4` | `PaletteKeys.AIPurple4` | Brush | #BD6CFF |  |
| `SemiAIPurple4Color` | `PaletteKeys.AIPurple4Color` | Color | #BD6CFF |  |
| `SemiAIPurple5` | `PaletteKeys.AIPurple5` | Brush | #A647FF |  |
| `SemiAIPurple5Color` | `PaletteKeys.AIPurple5Color` | Color | #A647FF |  |
| `SemiAIPurple6` | `PaletteKeys.AIPurple6` | Brush | #8636DB |  |
| `SemiAIPurple6Color` | `PaletteKeys.AIPurple6Color` | Color | #8636DB |  |
| `SemiAIPurple7` | `PaletteKeys.AIPurple7` | Brush | #6928B8 |  |
| `SemiAIPurple7Color` | `PaletteKeys.AIPurple7Color` | Color | #6928B8 |  |
| `SemiAIPurple8` | `PaletteKeys.AIPurple8` | Brush | #4E1C94 |  |
| `SemiAIPurple8Color` | `PaletteKeys.AIPurple8Color` | Color | #4E1C94 |  |
| `SemiAIPurple9` | `PaletteKeys.AIPurple9` | Brush | #361270 |  |
| `SemiAIPurple9Color` | `PaletteKeys.AIPurple9Color` | Color | #361270 |  |
| `SemiAIGeneral0` | `PaletteKeys.AIGeneral0` | Brush | gradient |  |
| `SemiAIGeneral1` | `PaletteKeys.AIGeneral1` | Brush | gradient |  |
| `SemiAIGeneral2` | `PaletteKeys.AIGeneral2` | Brush | gradient |  |
| `SemiAIGeneral3` | `PaletteKeys.AIGeneral3` | Brush | gradient |  |
| `SemiAIGeneral4` | `PaletteKeys.AIGeneral4` | Brush | gradient |  |
| `SemiAIGeneral5` | `PaletteKeys.AIGeneral5` | Brush | gradient |  |
| `SemiAIGeneral6` | `PaletteKeys.AIGeneral6` | Brush | gradient |  |
| `SemiAIGeneral7` | `PaletteKeys.AIGeneral7` | Brush | gradient |  |
| `SemiAIGeneral8` | `PaletteKeys.AIGeneral8` | Brush | gradient |  |
| `SemiAIGeneral9` | `PaletteKeys.AIGeneral9` | Brush | gradient |  |

## Brushes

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

## Colors

| Resource key | HighContrastKeys member | Type | Value | Description (zh) |
|---|---|---|---|---|
| `WindowColor` | `HighContrastKeys.WindowColor` | Color | high-contrast presets only, e.g. #202020 |  |
| `WindowTextColor` | `HighContrastKeys.WindowTextColor` | Color | high-contrast presets only, e.g. #FFFFFF |  |
| `HotlightColor` | `HighContrastKeys.HotlightColor` | Color | high-contrast presets only, e.g. #75E9FC |  |
| `GrayTextColor` | `HighContrastKeys.GrayTextColor` | Color | high-contrast presets only, e.g. #A6A6A6 |  |
| `HighlightTextColor` | `HighContrastKeys.HighlightTextColor` | Color | high-contrast presets only, e.g. #263B50 |  |
| `HighlightColor` | `HighContrastKeys.HighlightColor` | Color | high-contrast presets only, e.g. #8EE3F0 |  |
| `ButtonTextColor` | `HighContrastKeys.ButtonTextColor` | Color | high-contrast presets only, e.g. #FFFFFF |  |
| `ButtonFaceColor` | `HighContrastKeys.ButtonFaceColor` | Color | high-contrast presets only, e.g. #202020 |  |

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
