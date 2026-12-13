using FluentAssertions;
using Vktun.Antd;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdDesktopThemesTests
{
    [TestMethod]
    public void Profiles_ShouldResolveExpectedMetricsWithoutDoubleScaling()
    {
        var profiles = new[]
        {
            (AntdDesktopThemes.Enterprise, 34d, 40d, 6d, "#F5F7FA"),
            (AntdDesktopThemes.IndustrialDark, 36d, 40d, 4d, "#0B1118"),
            (AntdDesktopThemes.ModernFluent, 40d, 44d, 8d, "#EEF3FA"),
            (AntdDesktopThemes.Minimal, 32d, 36d, 3d, "#F5F5F5"),
        };
        foreach (var (profile, height, row, radius, background) in profiles)
        {
            var tokens = AntdTokenFactory.Create(profile);
            tokens.ControlHeightMiddle.Should().Be(height);
            tokens.TableRowHeightMiddle.Should().Be(row);
            tokens.BorderRadiusMiddle.Should().Be(radius);
            tokens.ColorBgLayout.Should().Be(AntdColor.Parse(background));
        }
    }

    [TestMethod]
    public void SurfaceStyle_ShouldRemainIndependentOfColorAndDensity()
    {
        var options = AntdDesktopThemes.ModernFluent;
        var original = AntdTokenFactory.Create(options);
        var compact = AntdTokenFactory.Create(options with { Density = AntdDensity.Compact });
        compact.ColorBgLayout.Should().Be(original.ColorBgLayout);
        compact.ControlHeightMiddle.Should().Be(original.ControlHeightMiddle - 4d);

        var dark = AntdTokenFactory.Create(options with { ColorMode = AntdColorMode.Dark });
        dark.ColorBgLayout.Should().Be(AntdColor.Parse("#0E1623"));
        dark.ColorText.R.Should().BeGreaterThan(200);

        var rebranded = AntdTokenFactory.Create(options with
        {
            Seed = options.Seed with { PrimaryColor = AntdColor.Parse("#13C2C2") },
        });
        rebranded.ColorBgLayout.Should().Be(original.ColorBgLayout);
        rebranded.ColorPrimary.Should().NotBe(original.ColorPrimary);
    }

    [TestMethod]
    public void DefaultSeed_ShouldKeepLegacyPaletteAndMetrics()
    {
        var tokens = AntdTokenFactory.Create(AntdThemeMode.Light, AntdSeedToken.Default);
        tokens.ColorBgLayout.Should().Be(AntdColor.Parse("#F5F7FA"));
        tokens.ControlHeightMiddle.Should().Be(40d);
        tokens.BorderRadiusMiddle.Should().Be(8d);
    }

    [TestMethod]
    public void InvalidSurfaceStyle_ShouldThrow()
    {
        Action action = () => AntdTokenFactory.Create(AntdThemeMode.Light,
            AntdSeedToken.Default with { SurfaceStyle = (AntdSurfaceStyle)999 });
        action.Should().Throw<ArgumentOutOfRangeException>();
    }
}
