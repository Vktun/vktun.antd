using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Shell;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class WindowFoundationTests
{
    [TestMethod]
    public void AntdWindow_ShouldExposeCaptionCommandsAndContentAdorner()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var window = new AntdWindow { Width = 420, Height = 300, Title = "Demo", Content = new System.Windows.Controls.TextBlock { Text = "Body" } };
            try
            {
                window.Show();
                window.ApplyTemplate();
                WpfTestHost.Pump();
                WindowChrome.GetWindowChrome(window).Should().NotBeNull();
                window.Template.FindName("PART_Close", window).Should().BeOfType<System.Windows.Controls.Button>();
                window.Template.FindName("PART_MaximizeRestore", window).Should().NotBeNull();
                SystemCommands.MaximizeWindowCommand.CanExecute(null, window).Should().BeTrue();
                FindVisualChildren<AdornerDecorator>(window).Should().NotBeEmpty();
                window.ResizeMode = ResizeMode.NoResize;
                WpfTestHost.Pump();
                ((System.Windows.Controls.Button)window.Template.FindName("PART_MaximizeRestore", window)).Visibility.Should().Be(Visibility.Collapsed);
                SystemCommands.MaximizeWindowCommand.CanExecute(null, window).Should().BeFalse();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void ScrollBar_ShouldUseCorrectTrackOrientationAndThickness()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var bar = new ScrollBar { Orientation = System.Windows.Controls.Orientation.Horizontal, Minimum = 0, Maximum = 100, ViewportSize = 20 };
            var window = CreateWindow(bar);
            try
            {
                window.Show();
                bar.ApplyTemplate();
                WpfTestHost.Pump();
                var track = (Track)bar.Template.FindName("PART_Track", bar);
                track.Orientation.Should().Be(System.Windows.Controls.Orientation.Horizontal);
                bar.Height.Should().Be(12d);
                bar.Orientation = System.Windows.Controls.Orientation.Vertical;
                bar.ApplyTemplate();
                WpfTestHost.Pump();
                ((Track)bar.Template.FindName("PART_Track", bar)).Orientation.Should().Be(System.Windows.Controls.Orientation.Vertical);
                bar.Width.Should().Be(12d);
            }
            finally { window.Close(); }
        });
    }
}
