using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class SpinLifecycleTests
{
    [TestMethod]
    public void Spin_BoundBusyStateTogglesWithoutCrossNamescopeExceptions()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var spin = new Spin { Width = 100, Height = 100 };
            spin.SetBinding(Spin.IsSpinningProperty, new Binding(nameof(BusyState.IsQuerying)));
            spin.SetBinding(UIElement.VisibilityProperty, new Binding(nameof(BusyState.IsQuerying))
            {
                Converter = new BooleanToVisibilityConverter(),
            });
            var root = new Grid { Children = { spin } };
            var window = CreateWindow(root);
            try
            {
                window.Show();
                spin.ApplyTemplate();
                WpfTestHost.Pump();

                // Real downstream reproduction: default true while DataContext
                // is unresolved, followed by a false busy/visibility binding.
                root.DataContext = new BusyState(false);
                WpfTestHost.Pump();
                spin.IsSpinning.Should().BeFalse();
                spin.Visibility.Should().Be(Visibility.Collapsed);

                for (int i = 0; i < 5; i++)
                {
                    root.DataContext = new BusyState(true);
                    WpfTestHost.Pump();
                    spin.IsSpinning.Should().BeTrue();
                    spin.IsVisible.Should().BeTrue();
                    var overlay = (Border)spin.Template.FindName("LoadingOverlay", spin);
                    overlay.Visibility.Should().Be(Visibility.Visible);
                    var arc = (Path)spin.Template.FindName("SpinnerArc", spin);
                    ((RotateTransform)arc.RenderTransform).HasAnimatedProperties.Should().BeTrue();

                    root.DataContext = new BusyState(false);
                    WpfTestHost.Pump();
                    overlay.Visibility.Should().Be(Visibility.Collapsed);
                    spin.IsVisible.Should().BeFalse();
                    ((RotateTransform)arc.RenderTransform).HasAnimatedProperties.Should().BeFalse();
                }
                BindingOperations.IsDataBound(spin, Spin.IsSpinningProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void Spin_DefaultClockStopsOnCustomIndicatorHideAndDetach()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var spin = new Spin { Width = 100, Height = 100 };
            var root = new Grid { Children = { spin } };
            var window = CreateWindow(root);
            try
            {
                window.Show();
                spin.ApplyTemplate();
                WpfTestHost.Pump();
                var arc = (Path)spin.Template.FindName("SpinnerArc", spin);
                bool Animated() => ((RotateTransform)arc.RenderTransform).HasAnimatedProperties;
                Animated().Should().BeTrue();
                spin.Indicator = "Loading";
                WpfTestHost.Pump();
                ((Viewbox)spin.Template.FindName("DefaultSpinner", spin)).Visibility.Should().Be(Visibility.Collapsed);
                Animated().Should().BeFalse();
                spin.Indicator = null;
                WpfTestHost.Pump();
                Animated().Should().BeTrue();

                spin.Visibility = Visibility.Hidden;
                WpfTestHost.Pump();
                Animated().Should().BeFalse();
                spin.Visibility = Visibility.Visible;
                WpfTestHost.Pump();
                Animated().Should().BeTrue();

                root.Children.Remove(spin);
                WpfTestHost.Pump();
                Animated().Should().BeFalse();
                root.Children.Add(spin);
                WpfTestHost.Pump();
                arc = (Path)spin.Template.FindName("SpinnerArc", spin);
                Animated().Should().BeTrue();
                spin.IsSpinning = false;
                WpfTestHost.Pump();
                Animated().Should().BeFalse();
            }
            finally { window.Close(); }
        });
    }

    public sealed record BusyState(bool IsQuerying);
}
