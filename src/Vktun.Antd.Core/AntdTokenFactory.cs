using System;
using System.Collections.Concurrent;

namespace Vktun.Antd;

/// <summary>
/// Creates resolved theme tokens from a seed token and theme mode.
/// </summary>
public static class AntdTokenFactory
{
    private static readonly AntdColor Black = AntdColor.FromRgb(0, 0, 0);
    private static readonly AntdColor White = AntdColor.FromRgb(255, 255, 255);
    private static readonly AntdColor Transparent = AntdColor.FromArgb(0, 255, 255, 255);

    private const double DarkHoverBlendRatio = 0.12d;
    private const double LightHoverBlendRatio = 0.2d;
    private const double DarkActiveBlendRatio = 0.18d;
    private const double LightActiveBlendRatio = 0.12d;
    private const double DarkSemanticBgBlendRatio = 0.16d;
    private const double LightSemanticBgBlendRatio = 0.9d;
    private const double DarkSemanticBorderBlendRatio = 0.36d;
    private const double LightSemanticBorderBlendRatio = 0.62d;
    private const double LightTooltipOpacity = 0.85d;
    private static readonly AntdColor DarkTooltipBg = AntdColor.Parse("#424242");
    private static readonly AntdColor LightMarkBg = AntdColor.Parse("#FFE58F");
    private static readonly AntdColor DarkMarkBg = AntdColor.Parse("#594214");
    private const double DarkSpotlightBlendRatio = 0.45d;
    private const double LightSpotlightBlendRatio = 0.9d;
    private const double DarkFocusOutlineBlendRatio = 0.18d;
    private const double LightFocusOutlineBlendRatio = 0.4d;
    private const double DarkMaskOpacity = 0.55d;
    private const double LightMaskOpacity = 0.35d;
    private const double DarkTagBgBlendRatio = 0.08d;
    private const double LightTagBgBlendRatio = 0.92d;
    private const double CompactHeightOffset = 4d;
    private const double CompactPaddingOffset = 2d;
    private const double TouchHeightOffset = 8d;
    private const double TouchPaddingOffset = 4d;
    private const double RadiusSmallOffset = 2d;
    private const double RadiusLargeOffset = 4d;
    private const double FontSizeSmallOffset = 1d;
    private const double FontSizeLargeOffset = 2d;
    private const double MinimumControlHeight = 1d;
    private const double MinimumFontSize = 1d;
    private const int MaxCacheEntries = 64;

    private static readonly ConcurrentDictionary<(AntdThemeMode, AntdSeedToken), AntdTokenSet> _cache = new();

    /// <summary>
    /// Creates a resolved token set. Results are cached by mode and seed token
    /// until the cache reaches <see cref="MaxCacheEntries"/> entries, after which
    /// new seeds are resolved without being cached.
    /// </summary>
    /// <param name="mode">The theme mode.</param>
    /// <param name="seed">The seed token.</param>
    /// <returns>The resolved token set.</returns>
    public static AntdTokenSet Create(AntdThemeMode mode, AntdSeedToken seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        ValidateSeed(seed);

        var key = (mode, seed);
        if (_cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var created = CreateCore(mode, seed);
        if (_cache.Count < MaxCacheEntries)
        {
            _cache.TryAdd(key, created);
        }

        return created;
    }

    /// <summary>Creates tokens from independent color and density options.</summary>
    public static AntdTokenSet Create(AntdThemeOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var configuration = options.Resolve();
        return Create(configuration.Mode, configuration.Seed);
    }

    private static void ValidateSeed(AntdSeedToken seed)
    {
        if (!Enum.IsDefined(seed.SurfaceStyle))
            throw new ArgumentOutOfRangeException(nameof(seed.SurfaceStyle), seed.SurfaceStyle, "Unsupported surface style.");
        if (seed.Density is { } density && !Enum.IsDefined(density))
            throw new ArgumentOutOfRangeException(nameof(seed.Density), density, "Unsupported layout density.");
        // NaN bypasses plain comparisons (NaN <= 0 is false), so finiteness must be checked explicitly.
        if (!double.IsFinite(seed.FontSizeBase) || seed.FontSizeBase <= 0d)
            throw new ArgumentOutOfRangeException(nameof(seed.FontSizeBase), seed.FontSizeBase, "FontSizeBase must be a positive finite number.");
        if (!double.IsFinite(seed.ControlHeightSmall) || !double.IsFinite(seed.ControlHeightMiddle) || !double.IsFinite(seed.ControlHeightLarge)
            || seed.ControlHeightSmall <= 0d || seed.ControlHeightMiddle <= 0d || seed.ControlHeightLarge <= 0d)
            throw new ArgumentOutOfRangeException(nameof(seed), seed, "Control heights must be positive finite numbers.");
        if (seed.ControlHeightSmall >= seed.ControlHeightMiddle || seed.ControlHeightMiddle >= seed.ControlHeightLarge)
            throw new ArgumentOutOfRangeException(nameof(seed), seed, "Control heights must satisfy Small < Middle < Large.");
        if (!double.IsFinite(seed.TableRowHeightSmall) || !double.IsFinite(seed.TableRowHeightMiddle) || !double.IsFinite(seed.TableRowHeightLarge)
            || seed.TableRowHeightSmall <= 0d || seed.TableRowHeightSmall >= seed.TableRowHeightMiddle || seed.TableRowHeightMiddle >= seed.TableRowHeightLarge)
            throw new ArgumentOutOfRangeException(nameof(seed), seed, "Table row heights must be finite and satisfy 0 < Small < Middle < Large.");
        if (!double.IsFinite(seed.BorderRadius) || seed.BorderRadius < 0d)
            throw new ArgumentOutOfRangeException(nameof(seed.BorderRadius), seed.BorderRadius, "BorderRadius must be a non-negative finite number.");
    }

    /// <summary>
    /// Clears the token cache.
    /// </summary>
    public static void ClearCache() => _cache.Clear();

    private static AntdTokenSet CreateCore(AntdThemeMode mode, AntdSeedToken seed)
    {
        var alias = CreateAlias(mode, seed);
        var density = AntdThemeOptions.GetDensity(mode, seed);
        var component = CreateComponent(seed, density);
        var heightOffset = density switch
        {
            AntdDensity.Compact => -CompactHeightOffset,
            AntdDensity.Touch => TouchHeightOffset,
            _ => 0d,
        };

        var isDark = mode == AntdThemeMode.Dark;
        var hoverRatio = isDark ? DarkHoverBlendRatio : LightHoverBlendRatio;
        var activeRatio = isDark ? DarkActiveBlendRatio : LightActiveBlendRatio;
        var primaryBg = CreateSemanticBg(seed.PrimaryColor, alias.ColorBgContainer, isDark);
        var primaryBorder = CreateSemanticBorder(seed.PrimaryColor, alias.ColorBgContainer, isDark);

        return new AntdTokenSet
        {
            ColorPrimary = seed.PrimaryColor,
            ColorPrimaryHover = AntdColorMath.Blend(seed.PrimaryColor, White, hoverRatio),
            ColorPrimaryActive = AntdColorMath.Blend(seed.PrimaryColor, Black, activeRatio),
            ColorPrimaryBg = primaryBg,
            ColorPrimaryBorder = primaryBorder,
            ColorInfoBg = primaryBg,
            ColorInfoBorder = primaryBorder,
            ColorSuccess = seed.SuccessColor,
            ColorSuccessHover = AntdColorMath.Blend(seed.SuccessColor, White, hoverRatio),
            ColorSuccessBg = CreateSemanticBg(seed.SuccessColor, alias.ColorBgContainer, isDark),
            ColorSuccessBorder = CreateSemanticBorder(seed.SuccessColor, alias.ColorBgContainer, isDark),
            ColorWarning = seed.WarningColor,
            ColorWarningHover = AntdColorMath.Blend(seed.WarningColor, White, hoverRatio),
            ColorWarningBg = CreateSemanticBg(seed.WarningColor, alias.ColorBgContainer, isDark),
            ColorWarningBorder = CreateSemanticBorder(seed.WarningColor, alias.ColorBgContainer, isDark),
            ColorError = seed.ErrorColor,
            ColorErrorHover = AntdColorMath.Blend(seed.ErrorColor, White, hoverRatio),
            ColorErrorActive = AntdColorMath.Blend(seed.ErrorColor, Black, activeRatio),
            ColorErrorBg = CreateSemanticBg(seed.ErrorColor, alias.ColorBgContainer, isDark),
            ColorErrorBorder = CreateSemanticBorder(seed.ErrorColor, alias.ColorBgContainer, isDark),
            ColorTooltipBg = isDark ? DarkTooltipBg : AntdColorMath.WithOpacity(Black, LightTooltipOpacity),
            ColorMarkBg = isDark ? DarkMarkBg : LightMarkBg,
            ColorText = alias.ColorText,
            ColorTextSecondary = alias.ColorTextSecondary,
            ColorTextTertiary = alias.ColorTextTertiary,
            ColorLink = seed.PrimaryColor,
            ColorBgBase = alias.ColorBgBase,
            ColorBgLayout = alias.ColorBgLayout,
            ColorBgContainer = alias.ColorBgContainer,
            ColorBgElevated = alias.ColorBgElevated,
            ColorBgSpotlight = alias.ColorBgSpotlight,
            ColorFillSecondary = alias.ColorFillSecondary,
            ColorFillTertiary = alias.ColorFillTertiary,
            ColorFillQuaternary = alias.ColorFillQuaternary,
            ColorBorder = alias.ColorBorder,
            ColorBorderSecondary = alias.ColorBorderSecondary,
            ColorFocusOutline = alias.ColorFocusOutline,
            ColorMask = alias.ColorMask,
            ColorTagDefaultBackground = mode == AntdThemeMode.Dark
                ? AntdColorMath.Blend(alias.ColorBgContainer, White, DarkTagBgBlendRatio)
                : AntdColorMath.Blend(seed.PrimaryColor, White, LightTagBgBlendRatio),
            ColorTagDefaultForeground = mode == AntdThemeMode.Dark ? alias.ColorText : seed.PrimaryColor,
            ColorBadgeBackground = seed.ErrorColor,
            ColorWhite = White,
            ColorTransparent = Transparent,
            FontSizeBase = seed.FontSizeBase,
            FontSizeSmall = component.FontSizeSmall,
            FontSizeLarge = component.FontSizeLarge,
            ControlHeightSmall = heightOffset == 0d ? seed.ControlHeightSmall : Math.Max(MinimumControlHeight, seed.ControlHeightSmall + heightOffset),
            ControlHeightMiddle = heightOffset == 0d ? seed.ControlHeightMiddle : Math.Max(MinimumControlHeight, seed.ControlHeightMiddle + heightOffset),
            ControlHeightLarge = heightOffset == 0d ? seed.ControlHeightLarge : Math.Max(MinimumControlHeight, seed.ControlHeightLarge + heightOffset),
            TableRowHeightSmall = heightOffset == 0d ? seed.TableRowHeightSmall : Math.Max(MinimumControlHeight, seed.TableRowHeightSmall + heightOffset),
            TableRowHeightMiddle = heightOffset == 0d ? seed.TableRowHeightMiddle : Math.Max(MinimumControlHeight, seed.TableRowHeightMiddle + heightOffset),
            TableRowHeightLarge = heightOffset == 0d ? seed.TableRowHeightLarge : Math.Max(MinimumControlHeight, seed.TableRowHeightLarge + heightOffset),
            BorderRadiusSmall = component.BorderRadiusSmall,
            BorderRadiusMiddle = component.BorderRadiusMiddle,
            BorderRadiusLarge = component.BorderRadiusLarge,
            PaddingXs = component.PaddingXs,
            PaddingSm = component.PaddingSm,
            PaddingMd = component.PaddingMd,
            PaddingLg = component.PaddingLg,
        };
    }

    // Constant alias palettes are parsed once; only ColorBgSpotlight and
    // ColorFocusOutline derive from the seed and are filled per call.
    private static readonly AntdAliasToken DarkAliasTemplate = new(
        ColorText: AntdColor.Parse("#F3F5F7"),
        ColorTextSecondary: AntdColor.Parse("#C5CDD5"),
        ColorTextTertiary: AntdColor.Parse("#95A0AD"),
        ColorBgBase: AntdColor.Parse("#111A22"),
        ColorBgLayout: AntdColor.Parse("#0B1118"),
        ColorBgContainer: AntdColor.Parse("#16202B"),
        ColorBgElevated: AntdColor.Parse("#1C2936"),
        ColorBgSpotlight: Black,
        ColorFillSecondary: AntdColor.Parse("#243241"),
        ColorFillTertiary: AntdColor.Parse("#21303E"),
        ColorFillQuaternary: AntdColor.Parse("#1B2733"),
        ColorBorder: AntdColor.Parse("#304050"),
        ColorBorderSecondary: AntdColor.Parse("#22303D"),
        ColorMask: AntdColorMath.WithOpacity(Black, DarkMaskOpacity),
        ColorFocusOutline: Black);

    private static readonly AntdAliasToken LightAliasTemplate = new(
        ColorText: AntdColor.Parse("#1F2329"),
        ColorTextSecondary: AntdColor.Parse("#5B6470"),
        ColorTextTertiary: AntdColor.Parse("#88919D"),
        ColorBgBase: White,
        ColorBgLayout: AntdColor.Parse("#F5F7FA"),
        ColorBgContainer: White,
        ColorBgElevated: White,
        ColorBgSpotlight: White,
        ColorFillSecondary: AntdColor.Parse("#F0F4F8"),
        ColorFillTertiary: AntdColor.Parse("#E8EDF3"),
        ColorFillQuaternary: AntdColor.Parse("#DEE5EE"),
        ColorBorder: AntdColor.Parse("#D0D7E2"),
        ColorBorderSecondary: AntdColor.Parse("#E2E8F0"),
        ColorMask: AntdColorMath.WithOpacity(Black, LightMaskOpacity),
        ColorFocusOutline: White);

    private static AntdAliasToken CreateAlias(AntdThemeMode mode, AntdSeedToken seed)
    {
        var isDark = mode switch
        {
            AntdThemeMode.Dark => true,
            AntdThemeMode.Light or AntdThemeMode.Compact => false,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported theme mode."),
        };
        var palette = AntdDesktopThemes.GetSurface(seed.SurfaceStyle, isDark,
            isDark ? DarkAliasTemplate : LightAliasTemplate);
        return palette with
        {
            ColorBgSpotlight = AntdColorMath.Blend(seed.PrimaryColor, isDark ? Black : White,
                isDark ? DarkSpotlightBlendRatio : LightSpotlightBlendRatio),
            ColorFocusOutline = AntdColorMath.EnsureFocusContrast(
                AntdColorMath.Blend(seed.PrimaryColor, White,
                    isDark ? DarkFocusOutlineBlendRatio : LightFocusOutlineBlendRatio),
                palette.ColorBgContainer, palette.ColorBgLayout),
        };
    }

    private static AntdColor CreateSemanticBg(AntdColor semanticColor, AntdColor darkSurface, bool isDark)
    {
        return isDark
            ? AntdColorMath.Blend(darkSurface, semanticColor, DarkSemanticBgBlendRatio)
            : AntdColorMath.Blend(semanticColor, White, LightSemanticBgBlendRatio);
    }

    private static AntdColor CreateSemanticBorder(AntdColor semanticColor, AntdColor darkSurface, bool isDark)
    {
        return isDark
            ? AntdColorMath.Blend(darkSurface, semanticColor, DarkSemanticBorderBlendRatio)
            : AntdColorMath.Blend(semanticColor, White, LightSemanticBorderBlendRatio);
    }

    private static AntdComponentToken CreateComponent(AntdSeedToken seed, AntdDensity density)
    {
        var paddingOffset = density switch
        {
            AntdDensity.Compact => -CompactPaddingOffset,
            AntdDensity.Touch => TouchPaddingOffset,
            _ => 0d,
        };
        return new AntdComponentToken(
            // Derived values are clamped: a radius of 0/1 must not produce negative
            // CornerRadius values, which throw on the platform side.
            BorderRadiusSmall: Math.Max(0d, seed.BorderRadius - RadiusSmallOffset),
            BorderRadiusMiddle: seed.BorderRadius,
            BorderRadiusLarge: seed.BorderRadius + RadiusLargeOffset,
            PaddingXs: 4d,
            PaddingSm: 8d + paddingOffset,
            PaddingMd: 12d + paddingOffset,
            PaddingLg: 16d + paddingOffset,
            FontSizeSmall: Math.Max(MinimumFontSize, seed.FontSizeBase - FontSizeSmallOffset),
            FontSizeLarge: seed.FontSizeBase + FontSizeLargeOffset);
    }
}
