using FluentAssertions;
using Vktun.Antd;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdShadowsTests
{
    [TestMethod]
    public void Get_ShouldIncreaseWithElevation()
    {
        var card = AntdShadows.Get(AntdThemeMode.Light, AntdShadowLevel.Card);
        var popup = AntdShadows.Get(AntdThemeMode.Light, AntdShadowLevel.Popup);
        var modal = AntdShadows.Get(AntdThemeMode.Light, AntdShadowLevel.Modal);

        card.BlurRadius.Should().BeLessThan(popup.BlurRadius);
        popup.BlurRadius.Should().BeLessThan(modal.BlurRadius);
        card.OffsetY.Should().BeLessThan(modal.OffsetY);
        card.Opacity.Should().BeLessThan(modal.Opacity);
    }

    [TestMethod]
    public void Get_DarkMode_ShouldSoftenOpacity()
    {
        foreach (var level in System.Enum.GetValues<AntdShadowLevel>())
        {
            var light = AntdShadows.Get(AntdThemeMode.Light, level);
            var dark = AntdShadows.Get(AntdThemeMode.Dark, level);

            dark.Opacity.Should().BeApproximately(light.Opacity * 0.8d, 1e-9);
            dark.BlurRadius.Should().Be(light.BlurRadius);
        }
    }

    [TestMethod]
    public void Get_InvalidLevel_Throws()
    {
        var act = () => AntdShadows.Get(AntdThemeMode.Light, (AntdShadowLevel)99);
        act.Should().Throw<System.ArgumentOutOfRangeException>();
    }
}
