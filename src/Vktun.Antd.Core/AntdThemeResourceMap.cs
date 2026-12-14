namespace Vktun.Antd;

/// <summary>Platform-neutral resource categories; adapters convert values into native objects.</summary>
public enum AntdThemeResourceKind
{
    /// <summary>ARGB color.</summary>
    Color,
    /// <summary>Solid brush described by an ARGB color.</summary>
    Brush,
    /// <summary>Scalar dimension in device-independent units.</summary>
    Metric,
    /// <summary>Uniform corner radius in device-independent units.</summary>
    CornerRadius,
    /// <summary>Shadow specification.</summary>
    Shadow,
}

/// <summary>A resolved resource key, category and framework-neutral value.</summary>
public readonly record struct AntdThemeResource(string Key, AntdThemeResourceKind Kind, object Value);

/// <summary>Single source of truth for the public theme resource projections.</summary>
public static class AntdThemeResourceMap
{
    /// <summary>Resolves every fixed key and tag preset using the supplied mode and seed.</summary>
    public static IReadOnlyList<AntdThemeResource> Create(AntdThemeMode mode, AntdSeedToken? seed = null) =>
        Create(AntdTokenFactory.Create(mode, seed ?? AntdSeedToken.Default), mode);

    /// <summary>Projects an already resolved token set for the corresponding theme mode.</summary>
    public static IReadOnlyList<AntdThemeResource> Create(AntdTokenSet tokens, AntdThemeMode mode)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(nameof(mode));

        var resources = new List<AntdThemeResource>
        {
            new(AntdResourceKeys.ColorPrimary, AntdThemeResourceKind.Color, tokens.ColorPrimary),
            new(AntdResourceKeys.ColorSuccess, AntdThemeResourceKind.Color, tokens.ColorSuccess),
            new(AntdResourceKeys.ColorWarning, AntdThemeResourceKind.Color, tokens.ColorWarning),
            new(AntdResourceKeys.ColorError, AntdThemeResourceKind.Color, tokens.ColorError),
            new(AntdResourceKeys.BrushPrimary, AntdThemeResourceKind.Brush, tokens.ColorPrimary),
            new(AntdResourceKeys.BrushPrimaryHover, AntdThemeResourceKind.Brush, tokens.ColorPrimaryHover),
            new(AntdResourceKeys.BrushPrimaryActive, AntdThemeResourceKind.Brush, tokens.ColorPrimaryActive),
            new(AntdResourceKeys.BrushPrimaryBg, AntdThemeResourceKind.Brush, tokens.ColorPrimaryBg),
            new(AntdResourceKeys.BrushPrimaryBorder, AntdThemeResourceKind.Brush, tokens.ColorPrimaryBorder),
            new(AntdResourceKeys.BrushInfoBg, AntdThemeResourceKind.Brush, tokens.ColorInfoBg),
            new(AntdResourceKeys.BrushInfoBorder, AntdThemeResourceKind.Brush, tokens.ColorInfoBorder),
            new(AntdResourceKeys.BrushSuccess, AntdThemeResourceKind.Brush, tokens.ColorSuccess),
            new(AntdResourceKeys.BrushSuccessHover, AntdThemeResourceKind.Brush, tokens.ColorSuccessHover),
            new(AntdResourceKeys.BrushSuccessBg, AntdThemeResourceKind.Brush, tokens.ColorSuccessBg),
            new(AntdResourceKeys.BrushSuccessBorder, AntdThemeResourceKind.Brush, tokens.ColorSuccessBorder),
            new(AntdResourceKeys.BrushWarning, AntdThemeResourceKind.Brush, tokens.ColorWarning),
            new(AntdResourceKeys.BrushWarningHover, AntdThemeResourceKind.Brush, tokens.ColorWarningHover),
            new(AntdResourceKeys.BrushWarningBg, AntdThemeResourceKind.Brush, tokens.ColorWarningBg),
            new(AntdResourceKeys.BrushWarningBorder, AntdThemeResourceKind.Brush, tokens.ColorWarningBorder),
            new(AntdResourceKeys.BrushError, AntdThemeResourceKind.Brush, tokens.ColorError),
            new(AntdResourceKeys.BrushErrorHover, AntdThemeResourceKind.Brush, tokens.ColorErrorHover),
            new(AntdResourceKeys.BrushErrorActive, AntdThemeResourceKind.Brush, tokens.ColorErrorActive),
            new(AntdResourceKeys.BrushErrorBg, AntdThemeResourceKind.Brush, tokens.ColorErrorBg),
            new(AntdResourceKeys.BrushErrorBorder, AntdThemeResourceKind.Brush, tokens.ColorErrorBorder),
            new(AntdResourceKeys.BrushTooltipBg, AntdThemeResourceKind.Brush, tokens.ColorTooltipBg),
            new(AntdResourceKeys.BrushMarkBg, AntdThemeResourceKind.Brush, tokens.ColorMarkBg),
            new(AntdResourceKeys.BrushText, AntdThemeResourceKind.Brush, tokens.ColorText),
            new(AntdResourceKeys.BrushTextSecondary, AntdThemeResourceKind.Brush, tokens.ColorTextSecondary),
            new(AntdResourceKeys.BrushTextTertiary, AntdThemeResourceKind.Brush, tokens.ColorTextTertiary),
            new(AntdResourceKeys.BrushLink, AntdThemeResourceKind.Brush, tokens.ColorLink),
            new(AntdResourceKeys.BrushBgBase, AntdThemeResourceKind.Brush, tokens.ColorBgBase),
            new(AntdResourceKeys.BrushBgLayout, AntdThemeResourceKind.Brush, tokens.ColorBgLayout),
            new(AntdResourceKeys.BrushBgContainer, AntdThemeResourceKind.Brush, tokens.ColorBgContainer),
            new(AntdResourceKeys.BrushBgElevated, AntdThemeResourceKind.Brush, tokens.ColorBgElevated),
            new(AntdResourceKeys.BrushBgSpotlight, AntdThemeResourceKind.Brush, tokens.ColorBgSpotlight),
            new(AntdResourceKeys.BrushFillSecondary, AntdThemeResourceKind.Brush, tokens.ColorFillSecondary),
            new(AntdResourceKeys.BrushFillTertiary, AntdThemeResourceKind.Brush, tokens.ColorFillTertiary),
            new(AntdResourceKeys.BrushFillQuaternary, AntdThemeResourceKind.Brush, tokens.ColorFillQuaternary),
            new(AntdResourceKeys.BrushBorder, AntdThemeResourceKind.Brush, tokens.ColorBorder),
            new(AntdResourceKeys.BrushBorderSecondary, AntdThemeResourceKind.Brush, tokens.ColorBorderSecondary),
            new(AntdResourceKeys.BrushFocusOutline, AntdThemeResourceKind.Brush, tokens.ColorFocusOutline),
            new(AntdResourceKeys.BrushMask, AntdThemeResourceKind.Brush, tokens.ColorMask),
            new(AntdResourceKeys.BrushTagDefaultBackground, AntdThemeResourceKind.Brush, tokens.ColorTagDefaultBackground),
            new(AntdResourceKeys.BrushTagDefaultForeground, AntdThemeResourceKind.Brush, tokens.ColorTagDefaultForeground),
            new(AntdResourceKeys.BrushBadgeBackground, AntdThemeResourceKind.Brush, tokens.ColorBadgeBackground),
            new(AntdResourceKeys.BrushOnPrimary, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorPrimary, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnPrimaryHover, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorPrimaryHover, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnPrimaryActive, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorPrimaryActive, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnSuccess, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorSuccess, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnSuccessHover, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorSuccessHover, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnWarning, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorWarning, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnWarningHover, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorWarningHover, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnError, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorError, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnErrorHover, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorErrorHover, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushOnErrorActive, AntdThemeResourceKind.Brush, AntdColorMath.ContrastingForeground(tokens.ColorErrorActive, tokens.ColorBgContainer)),
            new(AntdResourceKeys.BrushWhite, AntdThemeResourceKind.Brush, tokens.ColorWhite),
            new(AntdResourceKeys.BrushTransparent, AntdThemeResourceKind.Brush, tokens.ColorTransparent),
            new(AntdResourceKeys.FontSizeBase, AntdThemeResourceKind.Metric, tokens.FontSizeBase),
            new(AntdResourceKeys.FontSizeSmall, AntdThemeResourceKind.Metric, tokens.FontSizeSmall),
            new(AntdResourceKeys.FontSizeLarge, AntdThemeResourceKind.Metric, tokens.FontSizeLarge),
            new(AntdResourceKeys.ControlHeightSmall, AntdThemeResourceKind.Metric, tokens.ControlHeightSmall),
            new(AntdResourceKeys.ControlHeightMiddle, AntdThemeResourceKind.Metric, tokens.ControlHeightMiddle),
            new(AntdResourceKeys.ControlHeightLarge, AntdThemeResourceKind.Metric, tokens.ControlHeightLarge),
            new(AntdResourceKeys.TableRowHeightSmall, AntdThemeResourceKind.Metric, tokens.TableRowHeightSmall),
            new(AntdResourceKeys.TableRowHeightMiddle, AntdThemeResourceKind.Metric, tokens.TableRowHeightMiddle),
            new(AntdResourceKeys.TableRowHeightLarge, AntdThemeResourceKind.Metric, tokens.TableRowHeightLarge),
            new(AntdResourceKeys.PaddingXs, AntdThemeResourceKind.Metric, tokens.PaddingXs),
            new(AntdResourceKeys.PaddingSm, AntdThemeResourceKind.Metric, tokens.PaddingSm),
            new(AntdResourceKeys.PaddingMd, AntdThemeResourceKind.Metric, tokens.PaddingMd),
            new(AntdResourceKeys.PaddingLg, AntdThemeResourceKind.Metric, tokens.PaddingLg),
            new(AntdResourceKeys.BorderRadiusSmall, AntdThemeResourceKind.CornerRadius, tokens.BorderRadiusSmall),
            new(AntdResourceKeys.BorderRadiusMiddle, AntdThemeResourceKind.CornerRadius, tokens.BorderRadiusMiddle),
            new(AntdResourceKeys.BorderRadiusLarge, AntdThemeResourceKind.CornerRadius, tokens.BorderRadiusLarge),
            new(AntdResourceKeys.ShadowCard, AntdThemeResourceKind.Shadow, AntdShadows.Get(mode, AntdShadowLevel.Card)),
            new(AntdResourceKeys.ShadowPopup, AntdThemeResourceKind.Shadow, AntdShadows.Get(mode, AntdShadowLevel.Popup)),
            new(AntdResourceKeys.ShadowModal, AntdThemeResourceKind.Shadow, AntdShadows.Get(mode, AntdShadowLevel.Modal)),
        };

        foreach (var (color, preset) in AntdTagPresets.GetPalette(mode))
        {
            resources.Add(new(AntdTagPresets.BackgroundKey(color), AntdThemeResourceKind.Brush, preset.Background));
            resources.Add(new(AntdTagPresets.ForegroundKey(color), AntdThemeResourceKind.Brush, preset.Foreground));
        }

        return resources.AsReadOnly();
    }
}
