namespace Vktun.Antd;

/// <summary>
/// Represents resolved Ant Design inspired theme tokens.
/// </summary>
public sealed class AntdTokenSet
{
    public required AntdColor ColorPrimary { get; init; }
    public required AntdColor ColorPrimaryHover { get; init; }
    public required AntdColor ColorPrimaryActive { get; init; }
    public required AntdColor ColorPrimaryBg { get; init; }
    public required AntdColor ColorPrimaryBorder { get; init; }
    public required AntdColor ColorInfoBg { get; init; }
    public required AntdColor ColorInfoBorder { get; init; }
    public required AntdColor ColorSuccess { get; init; }
    public required AntdColor ColorSuccessHover { get; init; }
    public required AntdColor ColorSuccessBg { get; init; }
    public required AntdColor ColorSuccessBorder { get; init; }
    public required AntdColor ColorWarning { get; init; }
    public required AntdColor ColorWarningHover { get; init; }
    public required AntdColor ColorWarningBg { get; init; }
    public required AntdColor ColorWarningBorder { get; init; }
    public required AntdColor ColorError { get; init; }
    public required AntdColor ColorErrorHover { get; init; }
    public required AntdColor ColorErrorActive { get; init; }
    public required AntdColor ColorErrorBg { get; init; }
    public required AntdColor ColorErrorBorder { get; init; }
    public required AntdColor ColorTooltipBg { get; init; }
    public required AntdColor ColorMarkBg { get; init; }
    public required AntdColor ColorText { get; init; }
    public required AntdColor ColorTextSecondary { get; init; }
    public required AntdColor ColorTextTertiary { get; init; }
    public required AntdColor ColorLink { get; init; }
    public required AntdColor ColorBgBase { get; init; }
    public required AntdColor ColorBgLayout { get; init; }
    public required AntdColor ColorBgContainer { get; init; }
    public required AntdColor ColorBgElevated { get; init; }
    public required AntdColor ColorBgSpotlight { get; init; }
    public required AntdColor ColorFillSecondary { get; init; }
    public required AntdColor ColorFillTertiary { get; init; }
    public required AntdColor ColorFillQuaternary { get; init; }
    public required AntdColor ColorBorder { get; init; }
    public required AntdColor ColorBorderSecondary { get; init; }
    public required AntdColor ColorFocusOutline { get; init; }
    public required AntdColor ColorMask { get; init; }
    public required AntdColor ColorTagDefaultBackground { get; init; }
    public required AntdColor ColorTagDefaultForeground { get; init; }
    public required AntdColor ColorBadgeBackground { get; init; }
    public required AntdColor ColorWhite { get; init; }
    public required AntdColor ColorTransparent { get; init; }
    public required double FontSizeBase { get; init; }
    public required double FontSizeSmall { get; init; }
    public required double FontSizeLarge { get; init; }
    public required double ControlHeightSmall { get; init; }
    public required double ControlHeightMiddle { get; init; }
    public required double ControlHeightLarge { get; init; }
    /// <summary>Gets the small table row height in device-independent units.</summary>
    public double TableRowHeightSmall { get; init; } = 39d;

    /// <summary>Gets the middle table row height in device-independent units.</summary>
    public double TableRowHeightMiddle { get; init; } = 48d;

    /// <summary>Gets the large table row height in device-independent units.</summary>
    public double TableRowHeightLarge { get; init; } = 71d;

    public required double BorderRadiusSmall { get; init; }
    public required double BorderRadiusMiddle { get; init; }
    public required double BorderRadiusLarge { get; init; }
    public required double PaddingXs { get; init; }
    public required double PaddingSm { get; init; }
    public required double PaddingMd { get; init; }
    public required double PaddingLg { get; init; }
}
