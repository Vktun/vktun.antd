using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Shapes;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class VisualUnificationTests
{
    [TestMethod]
    public void InputClear_ShouldPreserveBindingAndRespectReadOnly()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new TextModel();
            var input = new Input { AllowClear = true };
            input.SetBinding(Input.TextProperty, new Binding(nameof(TextModel.Text))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });
            var window = CreateWindow(input);
            try
            {
                window.Show();
                input.ApplyTemplate();
                WpfTestHost.Pump();
                var clear = (ButtonBase)input.Template.FindName("PART_ClearButton", input);
                clear.Visibility.Should().Be(Visibility.Visible);
                clear.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                WpfTestHost.Pump();
                input.Text.Should().BeEmpty();
                model.Text.Should().BeEmpty();
                BindingOperations.IsDataBound(input, Input.TextProperty).Should().BeTrue();
                clear.Visibility.Should().Be(Visibility.Collapsed);

                input.SetCurrentValue(Input.TextProperty, "protected");
                input.IsReadOnly = true;
                clear.Visibility.Should().Be(Visibility.Collapsed);
                clear.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                input.Text.Should().Be("protected");
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void VisualMetrics_ShouldFollowThemeAndDashedRadius()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var button = new Vktun.Antd.Wpf.Button { Type = AntdButtonType.Dashed, Content = "Action" };
            var input = new Input();
            var menuItem = new Vktun.Antd.Wpf.MenuItem { Header = "Devices" };
            var panel = new StackPanel();
            panel.Children.Add(button);
            panel.Children.Add(input);
            panel.Children.Add(menuItem);
            var window = CreateWindow(panel);
            try
            {
                window.Show();
                WpfTestHost.Pump();
                button.ApplyTemplate();
                input.ApplyTemplate();
                button.Padding.Left.Should().Be(15d);
                input.Padding.Left.Should().Be(11d);
                menuItem.Padding.Left.Should().Be(12d);

                AntdThemeManager.Current.Apply(Application.Current!, AntdThemeMode.Compact,
                    AntdSeedToken.Default with { BorderRadius = 3d });
                WpfTestHost.Pump();
                button.Padding.Left.Should().Be(13d);
                input.Padding.Left.Should().Be(9d);
                menuItem.Padding.Left.Should().Be(10d);
                var root = (Border)button.Template.FindName("RootBorder", button);
                var dashed = (Rectangle)button.Template.FindName("DashedOutline", button);
                root.CornerRadius.TopLeft.Should().Be(3d);
                dashed.RadiusX.Should().Be(3d);
                dashed.RadiusY.Should().Be(3d);
            }
            finally { window.Close(); }
        });
    }

    public sealed class TextModel
    {
        public string Text { get; set; } = "initial";
    }
}
