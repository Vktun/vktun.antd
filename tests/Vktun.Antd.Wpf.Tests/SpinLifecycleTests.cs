using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FluentAssertions;
using Vktun.Antd.Wpf;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class SpinLifecycleTests
{
    [TestMethod]
    public void Spin_ShouldToggleIndependentlyAndSurviveReload()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());
            var first = new Spin { IsSpinning = false, Tip = "First" };
            var second = new Spin { IsSpinning = true, Tip = "Second" };
            var panel = new StackPanel();
            panel.Children.Add(first);
            panel.Children.Add(second);
            var window = new Window { Content = panel, Width = 420, Height = 280 };

            void Verify(Spin spin, bool active)
            {
                spin.IsLoaded.Should().BeTrue();
                spin.ApplyTemplate();
                var overlay = (Border)spin.Template.FindName("LoadingOverlay", spin);
                overlay.Visibility.Should().Be(active ? Visibility.Visible : Visibility.Collapsed);
                var rotation = (RotateTransform)spin.Template.FindName("SpinnerRotate", spin);
                rotation.HasAnimatedProperties.Should().Be(active);
            }

            void Pump()
            {
                window.UpdateLayout();
                WpfTestHost.Pump();
            }

            try
            {
                window.Show();
                Pump();
                Verify(first, false);
                Verify(second, true);

                for (int i = 0; i < 3; i++)
                {
                    first.IsSpinning = true;
                    second.IsSpinning = false;
                    Pump();
                    Verify(first, true);
                    Verify(second, false);

                    first.IsSpinning = false;
                    second.IsSpinning = true;
                    Pump();
                    Verify(first, false);
                    Verify(second, true);
                }

                panel.Children.Remove(first);
                Pump();
                first.IsLoaded.Should().BeFalse();
                first.IsSpinning = true;
                panel.Children.Add(first);
                Pump();
                Verify(first, true);
                Verify(second, true);
                first.IsSpinning = false;
                Pump();
                Verify(first, false);
                Verify(second, true);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
