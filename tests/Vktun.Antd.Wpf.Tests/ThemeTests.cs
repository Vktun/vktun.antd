using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class ThemeTests
{
    [TestMethod]
    public void ThemeResources_ProjectEverySharedResourceAcrossModesAndSeeds()
    {
        WpfTestHost.Run(() =>
        {
            var resources = new AntdThemeResources();
            foreach (var seed in new[] { AntdSeedToken.Default, AntdSeedToken.Default with
                { PrimaryColor = AntdColor.Parse("#13C2C2"), FontSizeBase = 17, BorderRadius = 12 } })
            foreach (var mode in Enum.GetValues<AntdThemeMode>())
            {
                resources.ApplyTheme(mode, seed);
                foreach (var entry in AntdThemeResourceMap.Create(mode, seed))
                {
                    resources.Contains(entry.Key).Should().BeTrue("resource {0} must exist", entry.Key);
                    var value = resources[entry.Key];
                    switch (entry.Kind)
                    {
                        case AntdThemeResourceKind.Color:
                            var color = (AntdColor)entry.Value;
                            value.Should().Be(Color.FromArgb(color.A, color.R, color.G, color.B));
                            break;
                        case AntdThemeResourceKind.Brush:
                            var brush = (AntdColor)entry.Value;
                            value.Should().BeOfType<SolidColorBrush>().Subject.Color
                                .Should().Be(Color.FromArgb(brush.A, brush.R, brush.G, brush.B));
                            break;
                        case AntdThemeResourceKind.Metric:
                            value.Should().Be(entry.Value);
                            break;
                        case AntdThemeResourceKind.CornerRadius:
                            value.Should().Be(new CornerRadius((double)entry.Value));
                            break;
                        case AntdThemeResourceKind.Shadow:
                            var spec = (AntdShadowSpec)entry.Value;
                            var shadow = value.Should().BeOfType<System.Windows.Media.Effects.DropShadowEffect>().Subject;
                            shadow.BlurRadius.Should().Be(spec.BlurRadius);
                            shadow.ShadowDepth.Should().Be(spec.OffsetY);
                            shadow.Opacity.Should().Be(spec.Opacity);
                            break;
                    }
                }
            }
        });
    }

    [TestMethod]
    public void InvalidThemeUpdate_ShouldPreserveResourcesAndAllowRecovery()
    {
        WpfTestHost.Run(() =>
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
        });
    }

    [TestMethod]
    public void ThemeManager_ShouldCombineDarkColorAndCompactDensity()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            var resources = new AntdThemeResources();
            Application.Current.Resources.MergedDictionaries.Add(resources);

            AntdThemeManager.Current.Apply(Application.Current, new AntdThemeOptions
            {
                ColorMode = AntdColorMode.Dark,
                Density = AntdDensity.Compact,
            });

            resources.Theme.Should().Be(AntdThemeMode.Dark);
            resources[AntdResourceKeys.ControlHeightMiddle].Should().Be(36d);
            resources[AntdResourceKeys.TableRowHeightMiddle].Should().Be(44d);
        });
    }

    [TestMethod]
    public void ThemeResources_ShouldExposeCoreKeys()
    {
        WpfTestHost.Run(() =>
        {
            var resources = new AntdThemeResources();

            resources.Contains(AntdResourceKeys.BrushPrimary).Should().BeTrue();
            resources.Contains(AntdResourceKeys.BrushText).Should().BeTrue();
            resources.Contains(AntdResourceKeys.ControlHeightMiddle).Should().BeTrue();
            resources.Contains(AntdResourceKeys.ShadowPopup).Should().BeTrue();
            resources[AntdResourceKeys.BorderRadiusMiddle].Should().BeOfType<CornerRadius>();
        });
    }


    [TestMethod]
    public void ThemeManager_ShouldUpdateExistingThemeResources()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            var themeResources = new AntdThemeResources();
            Application.Current.Resources.MergedDictionaries.Add(themeResources);

            AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Dark, new AntdSeedToken { PrimaryColor = AntdColor.FromRgb(255, 105, 180) });

            themeResources.Theme.Should().Be(AntdThemeMode.Dark);
            ((SolidColorBrush)themeResources[AntdResourceKeys.BrushPrimary]).Color.Should().Be(Colors.HotPink);
        });
    }


    [TestMethod]
    public void GeekPreset_ShouldKeepBodyTextDistinctFromPrimaryAccent()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/Vktun.Antd.Wpf.Sample;component/Resources/CatalogResources.xaml", UriKind.Relative),
            });

            var window = new Vktun.Antd.Wpf.Sample.MainWindow();

            try
            {
                var geekPreset = window._themePresets.First(static preset => preset.Kind.ToString() == "Geek");

                window.ApplyPreset(geekPreset);

                var bodyText = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushText]).Color;
                var secondaryText = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushTextSecondary]).Color;
                var tertiaryText = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushTextTertiary]).Color;
                var primary = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushPrimary]).Color;
                var defaultTagText = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushTagDefaultForeground]).Color;

                bodyText.Should().Be(Color.FromRgb(0xE7, 0xF5, 0xE5));
                secondaryText.Should().Be(Color.FromRgb(0xA7, 0xB9, 0xA3));
                tertiaryText.Should().Be(Color.FromRgb(0x6D, 0x81, 0x6A));
                defaultTagText.Should().Be(Color.FromRgb(0xD8, 0xEF, 0xD4));
                bodyText.Should().NotBe(primary);
                secondaryText.Should().NotBe(primary);
                tertiaryText.Should().NotBe(primary);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void ThemeResources_ShouldLoadFromXaml()
    {
        WpfTestHost.Run(() =>
        {
            const string xaml = """
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:antd="clr-namespace:Vktun.Antd.Wpf;assembly=Vktun.Antd.Wpf">
    <ResourceDictionary.MergedDictionaries>
        <antd:AntdThemeResources Theme="Light" />
    </ResourceDictionary.MergedDictionaries>
</ResourceDictionary>
""";

            var resources = XamlReader.Parse(xaml).Should().BeOfType<ResourceDictionary>().Subject;
            resources.MergedDictionaries.Should().ContainSingle();
            resources.MergedDictionaries[0].Should().BeOfType<AntdThemeResources>();
        });
    }

    #pragma warning disable CS0618


    [TestMethod]
    public void AttachedProperties_ShouldRoundTrip()
    {
        WpfTestHost.Run(() =>
        {
            var button = new Button();
            var textBox = new TextBox();

            ButtonAssist.SetType(button, AntdButtonType.Primary);
            ControlAssist.SetSize(button, AntdControlSize.Large);
            InputAssist.SetPrefix(textBox, "@");
            InputAssist.SetSuffix(textBox, ".com");
            StatusAssist.SetStatus(textBox, AntdStatus.Success);

            ButtonAssist.GetType(button).Should().Be(AntdButtonType.Primary);
            ControlAssist.GetSize(button).Should().Be(AntdControlSize.Large);
            InputAssist.GetPrefix(textBox).Should().Be("@");
            InputAssist.GetSuffix(textBox).Should().Be(".com");
            StatusAssist.GetStatus(textBox).Should().Be(AntdStatus.Success);
        });
    }
    #pragma warning restore CS0618
}
