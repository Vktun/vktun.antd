using System;
using System.Windows;
using System.Windows.Controls;
using FluentAssertions;
using Vktun.Antd.Wpf;
using Vktun.Antd.Wpf.Sample;
using Vktun.Antd.Wpf.Sample.Controls;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class StudioIntegrationTests
{
    [TestMethod]
    public void Studio_ShouldInspectPreviewAndClearWhenNavigating()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/Vktun.Antd.Wpf.Sample;component/Resources/CatalogResources.xaml", UriKind.Relative),
            });
            var window = new MainWindow();
            try
            {
                window.Show();
                WpfTestHost.Pump();
                var button = new Vktun.Antd.Wpf.Button { Content = "Preview", FontSize = 14 };
                var demo = new ComponentDemo { Title = "Button", PreviewContent = button, XamlCode = "<antd:Button />" };
                window.ShowStudioInspector(demo);
                var inspector = (PropertyGrid)window.FindName("StudioPropertyGrid");
                var rail = (FrameworkElement)window.FindName("InspectorRail");
                var code = (TextBox)window.FindName("StudioCodeBox");
                rail.Visibility.Should().Be(Visibility.Visible);
                code.Text.Should().Be(demo.XamlCode);
                inspector.Entries.Single(e => e.Name == "FontSize").TrySetValue(18d).Should().BeTrue();
                button.FontSize.Should().Be(18d);

                var nav = (ListBox)window.FindName("NavigationListBox");
                nav.SelectedIndex = 1;
                WpfTestHost.Pump();
                rail.Visibility.Should().Be(Visibility.Collapsed);
                inspector.SelectedObject.Should().BeNull();

                var search = (Input)window.FindName("ComponentSearchBox");
                search.Text = "PropertyGrid";
                WpfTestHost.Pump();
                var results = (ListBox)window.FindName("ComponentSearchResults");
                results.Items.Count.Should().BeGreaterThan(0);
            }
            finally { window.Close(); }
        });
    }
}
