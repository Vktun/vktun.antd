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
        foreach (var resource in AntdThemeResourceMap.Create(tokens, mode))
        {
            dictionary[resource.Key] = resource.Kind switch
            {
                AntdThemeResourceKind.Color => AntdColorHelper.ToWpfColor((AntdColor)resource.Value),
                AntdThemeResourceKind.Brush => AntdColorHelper.Brush((AntdColor)resource.Value),
                AntdThemeResourceKind.Metric => (double)resource.Value,
                AntdThemeResourceKind.CornerRadius => new CornerRadius((double)resource.Value),
                AntdThemeResourceKind.Shadow => CreateShadow((AntdShadowSpec)resource.Value),
                _ => throw new ArgumentOutOfRangeException(nameof(resource)),
            };
        }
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

        return dictionary;
    }

    private static DropShadowEffect CreateShadow(AntdShadowSpec spec)
    {
        var effect = new DropShadowEffect
        {
            BlurRadius = spec.BlurRadius,
            Direction = 270d,
            ShadowDepth = spec.OffsetY,
            Opacity = spec.Opacity,
            Color = Colors.Black,
        };

        effect.Freeze();
        return effect;
    }
}
