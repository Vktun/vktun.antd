using FluentAssertions;
using Vktun.Antd;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdTagPresetsTests
{
    [TestMethod]
    public void GetPalette_LightMode_CoversAllPresetColors()
    {
        var palette = AntdTagPresets.GetPalette(AntdThemeMode.Light);

        palette.Keys.Should().BeEquivalentTo(new[]
        {
            AntdTagColor.Blue,
            AntdTagColor.Green,
            AntdTagColor.Red,
            AntdTagColor.Orange,
            AntdTagColor.Yellow,
            AntdTagColor.Cyan,
            AntdTagColor.Purple,
            AntdTagColor.Pink,
            AntdTagColor.Magenta,
            AntdTagColor.Volcano,
            AntdTagColor.GeekBlue,
            AntdTagColor.Lime,
            AntdTagColor.Gold,
        });
    }

    [TestMethod]
    public void GetPalette_ExcludesSemanticColors()
    {
        var palette = AntdTagPresets.GetPalette(AntdThemeMode.Light);

        palette.Should().NotContainKey(AntdTagColor.Default);
        palette.Should().NotContainKey(AntdTagColor.Success);
        palette.Should().NotContainKey(AntdTagColor.Warning);
        palette.Should().NotContainKey(AntdTagColor.Error);
        palette.Should().NotContainKey(AntdTagColor.Info);
    }

    [TestMethod]
    public void GetPalette_LightMode_MatchesAntdV5Values()
    {
        var palette = AntdTagPresets.GetPalette(AntdThemeMode.Light);

        var blue = palette[AntdTagColor.Blue];
        blue.Background.Should().Be(AntdColor.Parse("#E6F4FF"));
        blue.Foreground.Should().Be(AntdColor.Parse("#1677FF"));
    }

    [TestMethod]
    public void GetPalette_DarkMode_DerivesDarkerBackgrounds()
    {
        var light = AntdTagPresets.GetPalette(AntdThemeMode.Light);
        var dark = AntdTagPresets.GetPalette(AntdThemeMode.Dark);

        var lightBlue = light[AntdTagColor.Blue];
        var darkBlue = dark[AntdTagColor.Blue];

        Brightness(darkBlue.Background).Should().BeLessThan(Brightness(lightBlue.Background));
        Brightness(darkBlue.Foreground).Should().BeGreaterThan(Brightness(lightBlue.Foreground));
    }

    [TestMethod]
    public void GetPalette_CachesPerMode()
    {
        AntdTagPresets.GetPalette(AntdThemeMode.Light).Should().BeSameAs(AntdTagPresets.GetPalette(AntdThemeMode.Light));
        AntdTagPresets.GetPalette(AntdThemeMode.Dark).Should().BeSameAs(AntdTagPresets.GetPalette(AntdThemeMode.Dark));
        AntdTagPresets.GetPalette(AntdThemeMode.Compact).Should().BeSameAs(AntdTagPresets.GetPalette(AntdThemeMode.Light));
    }

    [TestMethod]
    public void Keys_UseDocumentedPattern()
    {
        AntdTagPresets.BackgroundKey(AntdTagColor.Blue).Should().Be("Antd.Brush.Tag.Blue.Background");
        AntdTagPresets.ForegroundKey(AntdTagColor.GeekBlue).Should().Be("Antd.Brush.Tag.GeekBlue.Foreground");
    }

    private static int Brightness(AntdColor color)
    {
        return color.R + color.G + color.B;
    }
}
