using Avalonia.Media;
using FluentAssertions;
using Vktun.Antd;
using Vktun.Antd.Avalonia;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class AntdThemeResourcesTests
{
    [TestMethod]
    public void ThemeResources_ProjectEverySharedResourceAcrossModesAndSeeds()
    {
        var resources = new AntdThemeResources();
        foreach (var seed in new[] { AntdSeedToken.Default, AntdSeedToken.Default with
            { PrimaryColor = AntdColor.Parse("#13C2C2"), FontSizeBase = 17, BorderRadius = 12 } })
        foreach (var mode in Enum.GetValues<AntdThemeMode>())
        {
            resources.ApplyTheme(mode, seed);
            foreach (var entry in AntdThemeResourceMap.Create(mode, seed))
            {
                resources.ContainsKey(entry.Key).Should().BeTrue("resource {0} must exist", entry.Key);
                var value = resources[entry.Key];
                switch (entry.Kind)
                {
                    case AntdThemeResourceKind.Color:
                        var color = (AntdColor)entry.Value;
                        value.Should().Be(Color.FromArgb(color.A, color.R, color.G, color.B));
                        break;
                    case AntdThemeResourceKind.Brush:
                        var brush = (AntdColor)entry.Value;
                        value.Should().BeAssignableTo<ISolidColorBrush>().Subject.Color
                            .Should().Be(Color.FromArgb(brush.A, brush.R, brush.G, brush.B));
                        break;
                    case AntdThemeResourceKind.Metric:
                        value.Should().Be(entry.Value);
                        break;
                    case AntdThemeResourceKind.CornerRadius:
                        value.Should().Be(new global::Avalonia.CornerRadius((double)entry.Value));
                        break;
                    case AntdThemeResourceKind.Shadow:
                        value.Should().BeOfType<BoxShadows>();
                        break;
                }
            }
        }
    }

    [TestMethod]
    public void InvalidThemeUpdate_ShouldPreserveResourcesAndAllowRecovery()
    {
        var resources = new AntdThemeResources();
        var originalSeed = resources.Seed;
        var originalBrush = resources[AntdResourceKeys.BrushPrimary];
        var invalidSeed = originalSeed with { FontSizeBase = double.NaN };

        Action setSeed = () => resources.Seed = invalidSeed;
        Action setTheme = () => resources.Theme = (AntdThemeMode)999;
        Action apply = () => resources.ApplyTheme(AntdThemeMode.Dark, invalidSeed);

        setSeed.Should().Throw<ArgumentOutOfRangeException>();
        setTheme.Should().Throw<ArgumentOutOfRangeException>();
        apply.Should().Throw<ArgumentOutOfRangeException>();
        resources.Theme.Should().Be(AntdThemeMode.Light);
        resources.Seed.Should().Be(originalSeed);
        resources[AntdResourceKeys.BrushPrimary].Should().BeSameAs(originalBrush);
        resources.ApplyTheme(AntdThemeMode.Light, originalSeed with { PrimaryColor = AntdColor.Parse("#FF69B4") });
        resources[AntdResourceKeys.BrushPrimary].Should().NotBeSameAs(originalBrush);
    }

    [TestMethod]
    public void Constructor_ShouldLoadBrushAndMetricResources()
    {
        var resources = new AntdThemeResources();

        resources.ContainsKey(AntdResourceKeys.BrushPrimary).Should().BeTrue();
        resources.ContainsKey(AntdResourceKeys.ControlHeightMiddle).Should().BeTrue();
        resources.ContainsKey(AntdResourceKeys.ShadowPopup).Should().BeTrue();
        resources[AntdResourceKeys.BrushPrimary].Should().BeAssignableTo<ISolidColorBrush>();
    }

    [TestMethod]
    public void Seed_ShouldReloadPrimaryBrush()
    {
        var resources = new AntdThemeResources
        {
            Seed = new AntdSeedToken { PrimaryColor = AntdColor.Parse("#FF69B4") },
        };

        var brush = resources[AntdResourceKeys.BrushPrimary].Should().BeAssignableTo<ISolidColorBrush>().Subject;
        brush.Color.Should().Be(Color.FromRgb(255, 105, 180));
    }
}
