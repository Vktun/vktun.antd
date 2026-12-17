namespace Vktun.Antd;

/// <summary>Specifies a neutral surface palette family.</summary>
public enum AntdSurfaceStyle
{
    /// <summary>Existing Antd desktop surfaces.</summary>
    Default,
    /// <summary>Cool blue-gray surfaces with distinct light and dark variants.</summary>
    Fluent,
    /// <summary>Neutral gray surfaces with distinct light and dark variants.</summary>
    Minimal,
}

/// <summary>Shared desktop theme profiles for WPF and Avalonia.</summary>
public static class AntdDesktopThemes
{
    /// <summary>Enterprise desktop theme profile.</summary>
    public static AntdThemeOptions Enterprise { get; } = new()
    {
        ColorMode = AntdColorMode.Light,
        Density = AntdDensity.Comfortable,
        Seed = AntdSeedToken.Default with
        {
            SurfaceStyle = AntdSurfaceStyle.Default,
            PrimaryColor = AntdColor.Parse("#1677FF"),
            SuccessColor = AntdColor.Parse("#15803D"),
            WarningColor = AntdColor.Parse("#B45309"),
            ErrorColor = AntdColor.Parse("#DC2626"),
            BorderRadius = 6d,
            FontSizeBase = 14d,
            ControlHeightSmall = 28d,
            ControlHeightMiddle = 34d,
            ControlHeightLarge = 44d,
            TableRowHeightSmall = 32d,
            TableRowHeightMiddle = 40d,
            TableRowHeightLarge = 56d,
        },
    };

    /// <summary>IndustrialDark desktop theme profile.</summary>
    public static AntdThemeOptions IndustrialDark { get; } = new()
    {
        ColorMode = AntdColorMode.Dark,
        Density = AntdDensity.Compact,
        Seed = AntdSeedToken.Default with
        {
            SurfaceStyle = AntdSurfaceStyle.Default,
            PrimaryColor = AntdColor.Parse("#22B8CF"),
            SuccessColor = AntdColor.Parse("#4ADE80"),
            WarningColor = AntdColor.Parse("#FBBF24"),
            ErrorColor = AntdColor.Parse("#F87171"),
            BorderRadius = 4d,
            FontSizeBase = 13d,
            ControlHeightSmall = 32d,
            ControlHeightMiddle = 40d,
            ControlHeightLarge = 48d,
            TableRowHeightSmall = 34d,
            TableRowHeightMiddle = 44d,
            TableRowHeightLarge = 60d,
        },
    };

    /// <summary>ModernFluent desktop theme profile.</summary>
    public static AntdThemeOptions ModernFluent { get; } = new()
    {
        ColorMode = AntdColorMode.Light,
        Density = AntdDensity.Comfortable,
        Seed = AntdSeedToken.Default with
        {
            SurfaceStyle = AntdSurfaceStyle.Fluent,
            PrimaryColor = AntdColor.Parse("#2563EB"),
            SuccessColor = AntdColor.Parse("#15803D"),
            WarningColor = AntdColor.Parse("#B45309"),
            ErrorColor = AntdColor.Parse("#DC2626"),
            BorderRadius = 8d,
            FontSizeBase = 14d,
            ControlHeightSmall = 32d,
            ControlHeightMiddle = 40d,
            ControlHeightLarge = 48d,
            TableRowHeightSmall = 36d,
            TableRowHeightMiddle = 44d,
            TableRowHeightLarge = 56d,
        },
    };

    /// <summary>Minimal desktop theme profile.</summary>
    public static AntdThemeOptions Minimal { get; } = new()
    {
        ColorMode = AntdColorMode.Light,
        Density = AntdDensity.Compact,
        Seed = AntdSeedToken.Default with
        {
            SurfaceStyle = AntdSurfaceStyle.Minimal,
            PrimaryColor = AntdColor.Parse("#475569"),
            SuccessColor = AntdColor.Parse("#15803D"),
            WarningColor = AntdColor.Parse("#B45309"),
            ErrorColor = AntdColor.Parse("#DC2626"),
            BorderRadius = 3d,
            FontSizeBase = 13d,
            ControlHeightSmall = 30d,
            ControlHeightMiddle = 36d,
            ControlHeightLarge = 44d,
            TableRowHeightSmall = 32d,
            TableRowHeightMiddle = 40d,
            TableRowHeightLarge = 52d,
        },
    };

    internal static AntdAliasToken GetSurface(AntdSurfaceStyle style, bool isDark, AntdAliasToken fallback) =>
        (style, isDark) switch
        {
            (AntdSurfaceStyle.Default, _) => fallback,
            (AntdSurfaceStyle.Fluent, false) => fallback with
            {
                ColorText = AntdColor.Parse("#334155"),
                ColorTextSecondary = AntdColor.Parse("#526478"),
                ColorTextTertiary = AntdColor.Parse("#6B7B90"),
                ColorBgBase = AntdColor.Parse("#FFFFFF"),
                ColorBgLayout = AntdColor.Parse("#EEF3FA"),
                ColorBgContainer = AntdColor.Parse("#FFFFFF"),
                ColorBgElevated = AntdColor.Parse("#FFFFFF"),
                ColorFillSecondary = AntdColor.Parse("#E7EDF6"),
                ColorFillTertiary = AntdColor.Parse("#DCE6F3"),
                ColorFillQuaternary = AntdColor.Parse("#D3E0EF"),
                ColorBorder = AntdColor.Parse("#BAC9DA"),
                ColorBorderSecondary = AntdColor.Parse("#DCE5F0"),
            },
            (AntdSurfaceStyle.Fluent, true) => fallback with
            {
                ColorText = AntdColor.Parse("#F1F5F9"),
                ColorTextSecondary = AntdColor.Parse("#BBC9DA"),
                ColorTextTertiary = AntdColor.Parse("#94A3B8"),
                ColorBgBase = AntdColor.Parse("#131B29"),
                ColorBgLayout = AntdColor.Parse("#0E1623"),
                ColorBgContainer = AntdColor.Parse("#192434"),
                ColorBgElevated = AntdColor.Parse("#223147"),
                ColorFillSecondary = AntdColor.Parse("#283A50"),
                ColorFillTertiary = AntdColor.Parse("#24354A"),
                ColorFillQuaternary = AntdColor.Parse("#213044"),
                ColorBorder = AntdColor.Parse("#42566D"),
                ColorBorderSecondary = AntdColor.Parse("#304157"),
            },
            (AntdSurfaceStyle.Minimal, false) => fallback with
            {
                ColorText = AntdColor.Parse("#262626"),
                ColorTextSecondary = AntdColor.Parse("#595959"),
                ColorTextTertiary = AntdColor.Parse("#737373"),
                ColorBgBase = AntdColor.Parse("#FFFFFF"),
                ColorBgLayout = AntdColor.Parse("#F5F5F5"),
                ColorBgContainer = AntdColor.Parse("#FFFFFF"),
                ColorBgElevated = AntdColor.Parse("#FFFFFF"),
                ColorFillSecondary = AntdColor.Parse("#F0F0F0"),
                ColorFillTertiary = AntdColor.Parse("#E6E6E6"),
                ColorFillQuaternary = AntdColor.Parse("#DCDCDC"),
                ColorBorder = AntdColor.Parse("#BFBFBF"),
                ColorBorderSecondary = AntdColor.Parse("#E2E2E2"),
            },
            (AntdSurfaceStyle.Minimal, true) => fallback with
            {
                ColorText = AntdColor.Parse("#F5F5F5"),
                ColorTextSecondary = AntdColor.Parse("#C6C6C6"),
                ColorTextTertiary = AntdColor.Parse("#A3A3A3"),
                ColorBgBase = AntdColor.Parse("#141414"),
                ColorBgLayout = AntdColor.Parse("#101010"),
                ColorBgContainer = AntdColor.Parse("#1B1B1B"),
                ColorBgElevated = AntdColor.Parse("#242424"),
                ColorFillSecondary = AntdColor.Parse("#303030"),
                ColorFillTertiary = AntdColor.Parse("#292929"),
                ColorFillQuaternary = AntdColor.Parse("#262626"),
                ColorBorder = AntdColor.Parse("#474747"),
                ColorBorderSecondary = AntdColor.Parse("#363636"),
            },
            _ => throw new ArgumentOutOfRangeException(nameof(style)),
        };
}
