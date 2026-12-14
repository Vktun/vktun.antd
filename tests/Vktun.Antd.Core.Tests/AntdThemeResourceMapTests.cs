using System.Reflection;
using FluentAssertions;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdThemeResourceMapTests
{
    [TestMethod]
    public void Map_ContainsEveryDeclaredKeyAndPresetExactlyOnce()
    {
        var fixedKeys = typeof(AntdResourceKeys).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!).ToArray();

        foreach (var mode in Enum.GetValues<AntdThemeMode>())
        {
            var resources = AntdThemeResourceMap.Create(mode);
            var expected = fixedKeys.Concat(AntdTagPresets.GetPalette(mode).Keys.SelectMany(color =>
                new[] { AntdTagPresets.BackgroundKey(color), AntdTagPresets.ForegroundKey(color) }));
            resources.Select(resource => resource.Key).Should().OnlyHaveUniqueItems()
                .And.BeEquivalentTo(expected);
            foreach (var resource in resources)
            {
                switch (resource.Kind)
                {
                    case AntdThemeResourceKind.Color:
                    case AntdThemeResourceKind.Brush:
                        resource.Value.Should().BeOfType<AntdColor>();
                        break;
                    case AntdThemeResourceKind.Metric:
                    case AntdThemeResourceKind.CornerRadius:
                        resource.Value.Should().BeOfType<double>().Which.Should().BeGreaterThanOrEqualTo(0);
                        break;
                    case AntdThemeResourceKind.Shadow:
                        resource.Value.Should().BeOfType<AntdShadowSpec>();
                        break;
                    default:
                        Assert.Fail("Unknown resource kind");
                        break;
                }
            }
        }
    }

    [TestMethod]
    public void Map_UsesResolvedSeedAndThemeValues()
    {
        var seed = AntdSeedToken.Default with { PrimaryColor = AntdColor.Parse("#13C2C2"), FontSizeBase = 17, BorderRadius = 12 };
        foreach (var mode in Enum.GetValues<AntdThemeMode>())
        {
            var tokens = AntdTokenFactory.Create(mode, seed);
            var map = AntdThemeResourceMap.Create(mode, seed).ToDictionary(resource => resource.Key);
            map[AntdResourceKeys.BrushPrimary].Value.Should().Be(tokens.ColorPrimary);
            map[AntdResourceKeys.ColorPrimary].Value.Should().Be(tokens.ColorPrimary);
            map[AntdResourceKeys.FontSizeBase].Value.Should().Be(tokens.FontSizeBase);
            map[AntdResourceKeys.BorderRadiusMiddle].Value.Should().Be(tokens.BorderRadiusMiddle);
            map[AntdResourceKeys.ShadowPopup].Value.Should().Be(AntdShadows.Get(mode, AntdShadowLevel.Popup));
        }
    }
    [TestMethod]
    public void SolidButtonForegrounds_MeetContrastTargetAcrossProfilesAndStates()
    {
        foreach (var profile in new[] { AntdDesktopThemes.Enterprise, AntdDesktopThemes.IndustrialDark,
            AntdDesktopThemes.ModernFluent, AntdDesktopThemes.Minimal,
            AntdDesktopThemes.Enterprise with { Seed = AntdSeedToken.Default with { PrimaryColor = AntdColor.Parse("#FFFF00") } } })
        {
            var configuration = profile.Resolve();
            var resources = AntdThemeResourceMap.Create(configuration.Mode, configuration.Seed)
                .ToDictionary(entry => entry.Key);
            foreach (var (background, foreground) in new[]
            {
                (AntdResourceKeys.BrushPrimary, AntdResourceKeys.BrushOnPrimary),
                (AntdResourceKeys.BrushPrimaryHover, AntdResourceKeys.BrushOnPrimaryHover),
                (AntdResourceKeys.BrushPrimaryActive, AntdResourceKeys.BrushOnPrimaryActive),
                (AntdResourceKeys.BrushSuccess, AntdResourceKeys.BrushOnSuccess),
                (AntdResourceKeys.BrushSuccessHover, AntdResourceKeys.BrushOnSuccessHover),
                (AntdResourceKeys.BrushWarning, AntdResourceKeys.BrushOnWarning),
                (AntdResourceKeys.BrushWarningHover, AntdResourceKeys.BrushOnWarningHover),
                (AntdResourceKeys.BrushError, AntdResourceKeys.BrushOnError),
                (AntdResourceKeys.BrushErrorHover, AntdResourceKeys.BrushOnErrorHover),
                (AntdResourceKeys.BrushErrorActive, AntdResourceKeys.BrushOnErrorActive),
            })
            {
                var bg = (AntdColor)resources[background].Value;
                var fg = (AntdColor)resources[foreground].Value;
                AntdColorMath.ContrastRatio(bg, fg).Should().BeGreaterThanOrEqualTo(4.5d,
                    "solid button text must contrast with {0}", background);
            }
        }
    }
}
