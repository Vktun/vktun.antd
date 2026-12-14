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
        var dictionary = new ResourceDictionary();
        foreach (var resource in AntdThemeResourceMap.Create(mode, seed))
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
