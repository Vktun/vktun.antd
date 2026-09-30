using System.Collections.Generic;

namespace Vktun.Antd;

/// <summary>
/// A tag preset color pair.
/// </summary>
public readonly record struct AntdTagPreset(AntdColor Background, AntdColor Foreground);

/// <summary>
/// Provides the preset palette for <see cref="AntdTagColor"/> tags.
/// Light values follow the Ant Design v5 presets; dark values are derived
/// from the light foreground hue (a black-tinted background and a lifted
/// foreground) so preset tags stay legible on dark container surfaces.
/// </summary>
public static class AntdTagPresets
{
    private static readonly AntdColor Black = AntdColor.FromRgb(0, 0, 0);
    private static readonly AntdColor White = AntdColor.FromRgb(255, 255, 255);

    private const double DarkBackgroundTintRatio = 0.16d;
    private const double DarkForegroundLiftRatio = 0.3d;

    private static readonly (AntdTagColor Color, string LightBackground, string LightForeground)[] LightPresets =
    {
        (AntdTagColor.Blue, "#E6F4FF", "#1677FF"),
        (AntdTagColor.Green, "#F6FFED", "#52C41A"),
        (AntdTagColor.Red, "#FFF2F0", "#FF4D4F"),
        (AntdTagColor.Orange, "#FFF7E6", "#FA8C16"),
        (AntdTagColor.Yellow, "#FEFFE6", "#FADB14"),
        (AntdTagColor.Cyan, "#E6FFFB", "#13C2C2"),
        (AntdTagColor.Purple, "#F9F0FF", "#722ED1"),
        (AntdTagColor.Pink, "#FFF0F6", "#EB2F96"),
        (AntdTagColor.Magenta, "#FFF0F6", "#EB2F96"),
        (AntdTagColor.Volcano, "#FFF1F0", "#FA541C"),
        (AntdTagColor.GeekBlue, "#F0F5FF", "#2F54EB"),
        (AntdTagColor.Lime, "#FCFFE6", "#73D13D"),
        (AntdTagColor.Gold, "#FFFBE6", "#FAAD14"),
    };

    private static IReadOnlyDictionary<AntdTagColor, AntdTagPreset>? _lightPalette;
    private static IReadOnlyDictionary<AntdTagColor, AntdTagPreset>? _darkPalette;

    /// <summary>
    /// Gets the preset palette for the given theme mode. Semantic colors
    /// (Default, Success, Warning, Error, Info) are not included; they are
    /// driven by the regular token set.
    /// </summary>
    /// <param name="mode">The theme mode.</param>
    /// <returns>The preset palette keyed by tag color.</returns>
    public static IReadOnlyDictionary<AntdTagColor, AntdTagPreset> GetPalette(AntdThemeMode mode)
    {
        if (mode == AntdThemeMode.Dark)
        {
            return _darkPalette ??= BuildDarkPalette();
        }

        return _lightPalette ??= BuildLightPalette();
    }

    /// <summary>
    /// Builds the resource key for a preset's background brush.
    /// </summary>
    /// <param name="color">The preset color.</param>
    /// <returns>The resource key, e.g. "Antd.Brush.Tag.Blue.Background".</returns>
    public static string BackgroundKey(AntdTagColor color) => $"Antd.Brush.Tag.{color}.Background";

    /// <summary>
    /// Builds the resource key for a preset's foreground brush.
    /// </summary>
    /// <param name="color">The preset color.</param>
    /// <returns>The resource key, e.g. "Antd.Brush.Tag.Blue.Foreground".</returns>
    public static string ForegroundKey(AntdTagColor color) => $"Antd.Brush.Tag.{color}.Foreground";

    private static IReadOnlyDictionary<AntdTagColor, AntdTagPreset> BuildLightPalette()
    {
        var palette = new Dictionary<AntdTagColor, AntdTagPreset>(LightPresets.Length);
        foreach (var (color, lightBackground, lightForeground) in LightPresets)
        {
            palette[color] = new AntdTagPreset(AntdColor.Parse(lightBackground), AntdColor.Parse(lightForeground));
        }

        return palette;
    }

    private static IReadOnlyDictionary<AntdTagColor, AntdTagPreset> BuildDarkPalette()
    {
        var palette = new Dictionary<AntdTagColor, AntdTagPreset>(LightPresets.Length);
        foreach (var (color, _, lightForeground) in LightPresets)
        {
            var foreground = AntdColor.Parse(lightForeground);
            palette[color] = new AntdTagPreset(
                AntdColorMath.Blend(Black, foreground, DarkBackgroundTintRatio),
                AntdColorMath.Blend(foreground, White, DarkForegroundLiftRatio));
        }

        return palette;
    }
}
