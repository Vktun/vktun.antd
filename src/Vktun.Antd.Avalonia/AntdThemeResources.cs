using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A mergeable resource dictionary that exposes Vktun.Antd tokens as Avalonia resources.
/// </summary>
public sealed class AntdThemeResources : ResourceDictionary
{
    private AntdThemeMode _theme = AntdThemeMode.Light;
    private AntdSeedToken _seed = AntdSeedToken.Default;

    /// <summary>
    /// Initializes a new instance of the <see cref="AntdThemeResources"/> class.
    /// </summary>
    public AntdThemeResources()
    {
        ReloadTokens(AntdTokenFactory.Create(_theme, _seed));
    }

    /// <summary>
    /// Gets or sets the active theme mode.
    /// </summary>
    public AntdThemeMode Theme
    {
        get => _theme;
        set
        {
            if (_theme == value)
            {
                return;
            }

            UpdateTokens(value, _seed, syncVariant: true);
        }
    }

    /// <summary>
    /// Applies theme mode and seed token in a single update so the token
    /// dictionary is rebuilt at most once; a no-op when both values are unchanged.
    /// </summary>
    /// <param name="theme">The theme mode.</param>
    /// <param name="seed">The seed token, or null to use the default.</param>
    public void ApplyTheme(AntdThemeMode theme, AntdSeedToken? seed)
    {
        var effectiveSeed = seed ?? AntdSeedToken.Default;
        if (_theme == theme && _seed.Equals(effectiveSeed))
        {
            return;
        }

        UpdateTokens(theme, effectiveSeed, syncVariant: true);
    }

    /// <summary>
    /// Mirrors the antd theme mode onto the platform theme variant so
    /// FluentTheme-styled native controls (scrollbars, combo popups, text
    /// carets) follow the same light/dark switch as the antd tokens.
    /// Compact shares the Light color scheme and maps to Light.
    /// </summary>
    private void SyncPlatformThemeVariant()
    {
        var application = Application.Current;
        if (application is null)
        {
            return;
        }

        application.RequestedThemeVariant = _theme == AntdThemeMode.Dark ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    /// <summary>
    /// Gets or sets the seed token used to generate runtime resources.
    /// </summary>
    public AntdSeedToken Seed
    {
        get => _seed;
        set
        {
            var effectiveSeed = value ?? AntdSeedToken.Default;
            if (_seed.Equals(effectiveSeed))
            {
                return;
            }

            UpdateTokens(_theme, effectiveSeed, syncVariant: false);
        }
    }

    private void UpdateTokens(AntdThemeMode theme, AntdSeedToken seed, bool syncVariant)
    {
        // Reject invalid input before clearing existing resources or changing the platform variant.
        var tokens = AntdTokenFactory.Create(theme, seed);
        _theme = theme;
        _seed = seed;
        ReloadTokens(tokens);
        if (syncVariant)
            SyncPlatformThemeVariant();
    }

    private void ReloadTokens(AntdTokenSet tokens)
    {
        Clear();

        AddColor(AntdResourceKeys.ColorPrimary, tokens.ColorPrimary);
        AddColor(AntdResourceKeys.ColorSuccess, tokens.ColorSuccess);
        AddColor(AntdResourceKeys.ColorWarning, tokens.ColorWarning);
        AddColor(AntdResourceKeys.ColorError, tokens.ColorError);

        AddBrush(AntdResourceKeys.BrushPrimary, tokens.ColorPrimary);
        AddBrush(AntdResourceKeys.BrushPrimaryHover, tokens.ColorPrimaryHover);
        AddBrush(AntdResourceKeys.BrushPrimaryActive, tokens.ColorPrimaryActive);
        AddBrush(AntdResourceKeys.BrushPrimaryBg, tokens.ColorPrimaryBg);
        AddBrush(AntdResourceKeys.BrushPrimaryBorder, tokens.ColorPrimaryBorder);
        AddBrush(AntdResourceKeys.BrushInfoBg, tokens.ColorInfoBg);
        AddBrush(AntdResourceKeys.BrushInfoBorder, tokens.ColorInfoBorder);
        AddBrush(AntdResourceKeys.BrushSuccess, tokens.ColorSuccess);
        AddBrush(AntdResourceKeys.BrushSuccessHover, tokens.ColorSuccessHover);
        AddBrush(AntdResourceKeys.BrushSuccessBg, tokens.ColorSuccessBg);
        AddBrush(AntdResourceKeys.BrushSuccessBorder, tokens.ColorSuccessBorder);
        AddBrush(AntdResourceKeys.BrushWarning, tokens.ColorWarning);
        AddBrush(AntdResourceKeys.BrushWarningHover, tokens.ColorWarningHover);
        AddBrush(AntdResourceKeys.BrushWarningBg, tokens.ColorWarningBg);
        AddBrush(AntdResourceKeys.BrushWarningBorder, tokens.ColorWarningBorder);
        AddBrush(AntdResourceKeys.BrushError, tokens.ColorError);
        AddBrush(AntdResourceKeys.BrushErrorHover, tokens.ColorErrorHover);
        AddBrush(AntdResourceKeys.BrushErrorActive, tokens.ColorErrorActive);
        AddBrush(AntdResourceKeys.BrushErrorBg, tokens.ColorErrorBg);
        AddBrush(AntdResourceKeys.BrushErrorBorder, tokens.ColorErrorBorder);
        AddBrush(AntdResourceKeys.BrushTooltipBg, tokens.ColorTooltipBg);
        AddBrush(AntdResourceKeys.BrushMarkBg, tokens.ColorMarkBg);
        AddBrush(AntdResourceKeys.BrushText, tokens.ColorText);
        AddBrush(AntdResourceKeys.BrushTextSecondary, tokens.ColorTextSecondary);
        AddBrush(AntdResourceKeys.BrushTextTertiary, tokens.ColorTextTertiary);
        AddBrush(AntdResourceKeys.BrushLink, tokens.ColorLink);
        AddBrush(AntdResourceKeys.BrushBgBase, tokens.ColorBgBase);
        AddBrush(AntdResourceKeys.BrushBgLayout, tokens.ColorBgLayout);
        AddBrush(AntdResourceKeys.BrushBgContainer, tokens.ColorBgContainer);
        AddBrush(AntdResourceKeys.BrushBgElevated, tokens.ColorBgElevated);
        AddBrush(AntdResourceKeys.BrushBgSpotlight, tokens.ColorBgSpotlight);
        AddBrush(AntdResourceKeys.BrushFillSecondary, tokens.ColorFillSecondary);
        AddBrush(AntdResourceKeys.BrushFillTertiary, tokens.ColorFillTertiary);
        AddBrush(AntdResourceKeys.BrushFillQuaternary, tokens.ColorFillQuaternary);
        AddBrush(AntdResourceKeys.BrushBorder, tokens.ColorBorder);
        AddBrush(AntdResourceKeys.BrushBorderSecondary, tokens.ColorBorderSecondary);
        AddBrush(AntdResourceKeys.BrushFocusOutline, tokens.ColorFocusOutline);
        AddBrush(AntdResourceKeys.BrushMask, tokens.ColorMask);
        AddBrush(AntdResourceKeys.BrushTagDefaultBackground, tokens.ColorTagDefaultBackground);
        AddBrush(AntdResourceKeys.BrushTagDefaultForeground, tokens.ColorTagDefaultForeground);
        AddBrush(AntdResourceKeys.BrushBadgeBackground, tokens.ColorBadgeBackground);
        AddBrush(AntdResourceKeys.BrushWhite, tokens.ColorWhite);
        AddBrush(AntdResourceKeys.BrushTransparent, tokens.ColorTransparent);

        foreach (var (color, preset) in AntdTagPresets.GetPalette(_theme))
        {
            AddBrush(AntdTagPresets.BackgroundKey(color), preset.Background);
            AddBrush(AntdTagPresets.ForegroundKey(color), preset.Foreground);
        }

        this[AntdResourceKeys.FontSizeBase] = tokens.FontSizeBase;
        this[AntdResourceKeys.FontSizeSmall] = tokens.FontSizeSmall;
        this[AntdResourceKeys.FontSizeLarge] = tokens.FontSizeLarge;
        this[AntdResourceKeys.ControlHeightSmall] = tokens.ControlHeightSmall;
        this[AntdResourceKeys.ControlHeightMiddle] = tokens.ControlHeightMiddle;
        this[AntdResourceKeys.ControlHeightLarge] = tokens.ControlHeightLarge;
        this[AntdResourceKeys.TableRowHeightSmall] = tokens.TableRowHeightSmall;
        this[AntdResourceKeys.TableRowHeightMiddle] = tokens.TableRowHeightMiddle;
        this[AntdResourceKeys.TableRowHeightLarge] = tokens.TableRowHeightLarge;
        this[AntdResourceKeys.BorderRadiusSmall] = new CornerRadius(tokens.BorderRadiusSmall);
        this[AntdResourceKeys.BorderRadiusMiddle] = new CornerRadius(tokens.BorderRadiusMiddle);
        this[AntdResourceKeys.BorderRadiusLarge] = new CornerRadius(tokens.BorderRadiusLarge);
        this[AntdResourceKeys.PaddingXs] = tokens.PaddingXs;
        this[AntdResourceKeys.PaddingSm] = tokens.PaddingSm;
        this[AntdResourceKeys.PaddingMd] = tokens.PaddingMd;
        this[AntdResourceKeys.PaddingLg] = tokens.PaddingLg;
        this[AntdResourceKeys.ShadowCard] = CreateShadow(_theme, AntdShadowLevel.Card);
        this[AntdResourceKeys.ShadowPopup] = CreateShadow(_theme, AntdShadowLevel.Popup);
        this[AntdResourceKeys.ShadowModal] = CreateShadow(_theme, AntdShadowLevel.Modal);
    }

    private void AddColor(string key, AntdColor color)
    {
        this[key] = AntdColorHelper.ToAvaloniaColor(color);
    }

    private void AddBrush(string key, AntdColor color)
    {
        this[key] = AntdColorHelper.Brush(color);
    }

    private static BoxShadows CreateShadow(AntdThemeMode mode, AntdShadowLevel level)
    {
        // Shared Core spec so both platforms render matching elevations.
        var spec = AntdShadows.Get(mode, level);
        return new BoxShadows(new BoxShadow
        {
            Color = Color.FromArgb((byte)Math.Clamp(spec.Opacity * 255d, 0d, 255d), 0, 0, 0),
            OffsetY = spec.OffsetY,
            Blur = spec.BlurRadius,
        });
    }
}
