using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
namespace Vktun.Antd.Wpf;

/// <summary>
/// Projects a Core <see cref="global::Vktun.Antd.AntdTokenSet"/> into WPF
/// resources (brushes, corner radii, shadows). Named distinctly from the
/// Core factory so it no longer shadows it inside this namespace.
/// </summary>
internal static class AntdTokenResourceBuilder
{
    public static ResourceDictionary Create(AntdThemeMode mode, AntdSeedToken seed)
    {
        var tokens = global::Vktun.Antd.AntdTokenFactory.Create(mode, seed);
        var dictionary = new ResourceDictionary();

        AddColor(dictionary, AntdResourceKeys.ColorPrimary, tokens.ColorPrimary);
        AddColor(dictionary, AntdResourceKeys.ColorSuccess, tokens.ColorSuccess);
        AddColor(dictionary, AntdResourceKeys.ColorWarning, tokens.ColorWarning);
        AddColor(dictionary, AntdResourceKeys.ColorError, tokens.ColorError);

        AddBrush(dictionary, AntdResourceKeys.BrushPrimary, tokens.ColorPrimary);
        AddBrush(dictionary, AntdResourceKeys.BrushPrimaryHover, tokens.ColorPrimaryHover);
        AddBrush(dictionary, AntdResourceKeys.BrushPrimaryActive, tokens.ColorPrimaryActive);
        AddBrush(dictionary, AntdResourceKeys.BrushPrimaryBg, tokens.ColorPrimaryBg);
        AddBrush(dictionary, AntdResourceKeys.BrushPrimaryBorder, tokens.ColorPrimaryBorder);
        AddBrush(dictionary, AntdResourceKeys.BrushInfoBg, tokens.ColorInfoBg);
        AddBrush(dictionary, AntdResourceKeys.BrushInfoBorder, tokens.ColorInfoBorder);
        AddBrush(dictionary, AntdResourceKeys.BrushSuccess, tokens.ColorSuccess);
        AddBrush(dictionary, AntdResourceKeys.BrushSuccessHover, tokens.ColorSuccessHover);
        AddBrush(dictionary, AntdResourceKeys.BrushSuccessBg, tokens.ColorSuccessBg);
        AddBrush(dictionary, AntdResourceKeys.BrushSuccessBorder, tokens.ColorSuccessBorder);
        AddBrush(dictionary, AntdResourceKeys.BrushWarning, tokens.ColorWarning);
        AddBrush(dictionary, AntdResourceKeys.BrushWarningHover, tokens.ColorWarningHover);
        AddBrush(dictionary, AntdResourceKeys.BrushWarningBg, tokens.ColorWarningBg);
        AddBrush(dictionary, AntdResourceKeys.BrushWarningBorder, tokens.ColorWarningBorder);
        AddBrush(dictionary, AntdResourceKeys.BrushError, tokens.ColorError);
        AddBrush(dictionary, AntdResourceKeys.BrushErrorHover, tokens.ColorErrorHover);
        AddBrush(dictionary, AntdResourceKeys.BrushErrorActive, tokens.ColorErrorActive);
        AddBrush(dictionary, AntdResourceKeys.BrushErrorBg, tokens.ColorErrorBg);
        AddBrush(dictionary, AntdResourceKeys.BrushErrorBorder, tokens.ColorErrorBorder);
        AddBrush(dictionary, AntdResourceKeys.BrushTooltipBg, tokens.ColorTooltipBg);
        AddBrush(dictionary, AntdResourceKeys.BrushMarkBg, tokens.ColorMarkBg);
        AddBrush(dictionary, AntdResourceKeys.BrushText, tokens.ColorText);
        AddBrush(dictionary, AntdResourceKeys.BrushTextSecondary, tokens.ColorTextSecondary);
        AddBrush(dictionary, AntdResourceKeys.BrushTextTertiary, tokens.ColorTextTertiary);
        AddBrush(dictionary, AntdResourceKeys.BrushLink, tokens.ColorLink);
        AddBrush(dictionary, AntdResourceKeys.BrushBgBase, tokens.ColorBgBase);
        AddBrush(dictionary, AntdResourceKeys.BrushBgLayout, tokens.ColorBgLayout);
        AddBrush(dictionary, AntdResourceKeys.BrushBgContainer, tokens.ColorBgContainer);
        AddBrush(dictionary, AntdResourceKeys.BrushBgElevated, tokens.ColorBgElevated);
        AddBrush(dictionary, AntdResourceKeys.BrushBgSpotlight, tokens.ColorBgSpotlight);
        AddBrush(dictionary, AntdResourceKeys.BrushFillSecondary, tokens.ColorFillSecondary);
        AddBrush(dictionary, AntdResourceKeys.BrushFillTertiary, tokens.ColorFillTertiary);
        AddBrush(dictionary, AntdResourceKeys.BrushFillQuaternary, tokens.ColorFillQuaternary);
        AddBrush(dictionary, AntdResourceKeys.BrushBorder, tokens.ColorBorder);
        AddBrush(dictionary, AntdResourceKeys.BrushBorderSecondary, tokens.ColorBorderSecondary);
        AddBrush(dictionary, AntdResourceKeys.BrushFocusOutline, tokens.ColorFocusOutline);
        AddBrush(dictionary, AntdResourceKeys.BrushMask, tokens.ColorMask);
        AddBrush(dictionary, AntdResourceKeys.BrushTagDefaultBackground, tokens.ColorTagDefaultBackground);
        AddBrush(dictionary, AntdResourceKeys.BrushTagDefaultForeground, tokens.ColorTagDefaultForeground);
        AddBrush(dictionary, AntdResourceKeys.BrushBadgeBackground, tokens.ColorBadgeBackground);
        AddBrush(dictionary, AntdResourceKeys.BrushWhite, tokens.ColorWhite);
        AddBrush(dictionary, AntdResourceKeys.BrushTransparent, tokens.ColorTransparent);

        foreach (var (color, preset) in AntdTagPresets.GetPalette(mode))
        {
            AddBrush(dictionary, AntdTagPresets.BackgroundKey(color), preset.Background);
            AddBrush(dictionary, AntdTagPresets.ForegroundKey(color), preset.Foreground);
        }

        dictionary[AntdResourceKeys.FontSizeBase] = tokens.FontSizeBase;
        dictionary[AntdResourceKeys.FontSizeSmall] = tokens.FontSizeSmall;
        dictionary[AntdResourceKeys.FontSizeLarge] = tokens.FontSizeLarge;
        dictionary[AntdResourceKeys.ControlHeightSmall] = tokens.ControlHeightSmall;
        dictionary[AntdResourceKeys.ControlHeightMiddle] = tokens.ControlHeightMiddle;
        dictionary[AntdResourceKeys.ControlHeightLarge] = tokens.ControlHeightLarge;
        dictionary[AntdResourceKeys.TableRowHeightSmall] = tokens.TableRowHeightSmall;
        dictionary[AntdResourceKeys.TableRowHeightMiddle] = tokens.TableRowHeightMiddle;
        dictionary[AntdResourceKeys.TableRowHeightLarge] = tokens.TableRowHeightLarge;
        dictionary[AntdResourceKeys.BorderRadiusSmall] = new CornerRadius(tokens.BorderRadiusSmall);
        dictionary[AntdResourceKeys.BorderRadiusMiddle] = new CornerRadius(tokens.BorderRadiusMiddle);
        dictionary[AntdResourceKeys.BorderRadiusLarge] = new CornerRadius(tokens.BorderRadiusLarge);
        dictionary[AntdResourceKeys.PaddingXs] = tokens.PaddingXs;
        dictionary[AntdResourceKeys.PaddingSm] = tokens.PaddingSm;
        dictionary[AntdResourceKeys.PaddingMd] = tokens.PaddingMd;
        dictionary[AntdResourceKeys.PaddingLg] = tokens.PaddingLg;

        // Typed WPF metrics derived from the platform-neutral spacing scale.
        // Retain the legacy default button/input horizontal padding.
        dictionary["Antd.Wpf.Button.Padding.Sm"] = new Thickness(tokens.PaddingSm + 2d, 0d, tokens.PaddingSm + 2d, 0d);
        dictionary["Antd.Wpf.Button.Padding.Md"] = new Thickness(tokens.PaddingMd + 3d, 0d, tokens.PaddingMd + 3d, 0d);
        dictionary["Antd.Wpf.Button.Padding.Lg"] = new Thickness(tokens.PaddingLg + 2d, 0d, tokens.PaddingLg + 2d, 0d);
        dictionary["Antd.Wpf.Input.Padding.Sm"] = new Thickness(tokens.PaddingSm, 0d, tokens.PaddingSm, 0d);
        var inputMiddle = Math.Max(0d, tokens.PaddingMd - 1d);
        dictionary["Antd.Wpf.Input.Padding.Md"] = new Thickness(inputMiddle, 0d, inputMiddle, 0d);
        dictionary["Antd.Wpf.Input.Padding.Lg"] = new Thickness(tokens.PaddingMd, 0d, tokens.PaddingMd, 0d);
        dictionary["Antd.Wpf.Navigation.Padding"] = new Thickness(tokens.PaddingMd, 2d, tokens.PaddingMd, 2d);
        dictionary["Antd.Wpf.Navigation.Gap"] = new Thickness(0d, 0d, tokens.PaddingSm, 0d);
        dictionary["Antd.Wpf.Container.Padding"] = new Thickness(tokens.PaddingLg);
        dictionary["Antd.Wpf.Table.HeaderPadding"] = new Thickness(tokens.PaddingMd, tokens.PaddingSm, tokens.PaddingMd, tokens.PaddingSm);
        dictionary["Antd.Wpf.Table.CellPadding"] = new Thickness(tokens.PaddingMd, tokens.PaddingSm / 2d, tokens.PaddingMd, tokens.PaddingSm / 2d);
        dictionary["Antd.Wpf.ProTable.Padding"] = new Thickness(tokens.PaddingMd);
        dictionary["Antd.Wpf.ProTable.SectionGap"] = new Thickness(0d, 0d, 0d, tokens.PaddingMd);
        dictionary["Antd.Wpf.ProTable.ActionGap"] = new Thickness(tokens.PaddingSm, 0d, 0d, 0d);
        dictionary["Antd.Wpf.ProTable.FooterGap"] = new Thickness(0d, tokens.PaddingMd, 0d, 0d);
        AddShadow(dictionary, mode, AntdResourceKeys.ShadowCard, AntdShadowLevel.Card);
        AddShadow(dictionary, mode, AntdResourceKeys.ShadowPopup, AntdShadowLevel.Popup);
        AddShadow(dictionary, mode, AntdResourceKeys.ShadowModal, AntdShadowLevel.Modal);

        return dictionary;
    }

    private static void AddColor(ResourceDictionary dictionary, string key, AntdColor color)
    {
        dictionary[key] = AntdColorHelper.ToWpfColor(color);
    }

    private static void AddBrush(ResourceDictionary dictionary, string key, AntdColor color)
    {
        dictionary[key] = AntdColorHelper.Brush(color);
    }

    private static void AddShadow(ResourceDictionary dictionary, AntdThemeMode mode, string key, AntdShadowLevel level)
    {
        var spec = AntdShadows.Get(mode, level);
        var effect = new DropShadowEffect
        {
            BlurRadius = spec.BlurRadius,
            Direction = 270d,
            ShadowDepth = spec.OffsetY,
            Opacity = spec.Opacity,
            Color = Colors.Black,
        };

        effect.Freeze();
        dictionary[key] = effect;
    }
}
