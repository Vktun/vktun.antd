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
}
