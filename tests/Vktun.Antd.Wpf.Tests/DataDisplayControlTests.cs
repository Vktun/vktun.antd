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
public sealed class DataDisplayControlTests
{
    [TestMethod]
    public void Segmented_ShouldSwitchSelectionAndPreserveDisabledItems()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var segmented = new Segmented
            {
                Block = true,
                SelectedIndex = 0,
            };
            segmented.Items.Add(new ListBoxItem { Content = "Daily" });
            segmented.Items.Add(new ListBoxItem { Content = "Weekly", IsEnabled = false });
            segmented.Items.Add(new ListBoxItem { Content = "Monthly" });

            var window = CreateWindow(segmented);

            try
            {
                window.Show();
                segmented.ApplyTemplate();
                WpfTestHost.Pump();

                segmented.Block.Should().BeTrue();
                segmented.ItemContainerStyle.Should().NotBeNull();
                ((ListBoxItem)segmented.Items[1]).IsEnabled.Should().BeFalse();

                segmented.SelectedIndex = 2;

                segmented.SelectedIndex.Should().Be(2);
                segmented.SelectedItem.Should().BeSameAs(segmented.Items[2]);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Statistic_ShouldFormatValueAndRenderPrefixSuffix()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var statistic = new Statistic
            {
                Title = "Conversion",
                Value = 0.2734,
                ValueFormat = "{0:P1}",
                Prefix = "+",
                Suffix = "pts",
            };

            var window = CreateWindow(statistic);

            try
            {
                window.Show();
                statistic.ApplyTemplate();
                WpfTestHost.Pump();

                statistic.FormattedValue.Should().Be(string.Format(CultureInfo.InvariantCulture, "{0:P1}", 0.2734));

                var texts = FindVisualChildren<TextBlock>(statistic).Select(static textBlock => textBlock.Text).ToList();
                texts.Should().Contain("Conversion");
                texts.Should().Contain(statistic.FormattedValue);
                texts.Should().Contain("+");
                texts.Should().Contain("pts");
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Watermark_ShouldLoadTemplateAndCreateBrush()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var watermark = new Watermark
            {
                Text = "Ant Design WPF",
                Content = new Border
                {
                    Width = 200,
                    Height = 80,
                    Background = Brushes.White,
                },
            };

            var window = CreateWindow(watermark);

            try
            {
                window.Show();
                watermark.ApplyTemplate();
                WpfTestHost.Pump();

                watermark.WatermarkBrush.Should().NotBeSameAs(Brushes.Transparent);

                var overlay = FindVisualChildren<Rectangle>(watermark).FirstOrDefault();
                overlay.Should().NotBeNull();
                overlay!.Fill.Should().BeSameAs(watermark.WatermarkBrush);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Calendar_ShouldApplyStandaloneCalendarStyles()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var calendar = new Vktun.Antd.Wpf.Calendar
            {
                SelectedDate = new DateTime(2026, 4, 9),
                DisplayDate = new DateTime(2026, 4, 9),
            };

            var window = CreateWindow(calendar, height: 360);

            try
            {
                window.Show();
                calendar.ApplyTemplate();
                WpfTestHost.Pump();

                calendar.CalendarItemStyle.Should().NotBeNull();
                calendar.CalendarButtonStyle.Should().NotBeNull();
                calendar.CalendarDayButtonStyle.Should().NotBeNull();
                calendar.Template.FindName("PART_CalendarItem", calendar).Should().BeOfType<CalendarItem>();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Slider_ShouldExposeTrackFromTemplate()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var slider = new Vktun.Antd.Wpf.Slider
            {
                Minimum = 0,
                Maximum = 100,
                Value = 64,
            };

            var window = CreateWindow(slider);

            try
            {
                window.Show();
                slider.ApplyTemplate();
                WpfTestHost.Pump();

                slider.Template.FindName("PART_Track", slider).Should().BeOfType<Track>();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Splitter_ShouldApplyTemplateAndRenderGrip()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            var splitter = new Splitter
            {
                ResizeDirection = GridResizeDirection.Columns,
                ResizeBehavior = GridResizeBehavior.PreviousAndNext,
            };
            Grid.SetColumn(splitter, 1);
            grid.Children.Add(new Border());
            grid.Children.Add(splitter);
            grid.Children.Add(new Border { });
            Grid.SetColumn(grid.Children[2], 2);

            var window = CreateWindow(grid);

            try
            {
                window.Show();
                splitter.ApplyTemplate();
                WpfTestHost.Pump();

                splitter.Template.Should().NotBeNull();
                VisualTreeHelper.GetChildrenCount(splitter).Should().BeGreaterThan(0);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [TestMethod]
    public void Tag_PresetColors_ShouldApplyTokenBrushesFromTemplate()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var tag = new Tag { Content = "preset" };
            var window = CreateWindow(tag);
            try
            {
                window.Show();
                WpfTestHost.Pump();

                var root = FindVisualChildren<Border>(tag).FirstOrDefault(static b => b.Name == "Root");
                root.Should().NotBeNull("the antd template defines Root");

                foreach (var (color, key) in new (AntdTagColor, string)[]
                         {
                             (AntdTagColor.Blue, "Antd.Brush.Tag.Blue.Background"),
                             (AntdTagColor.Green, "Antd.Brush.Tag.Green.Background"),
                             (AntdTagColor.Red, "Antd.Brush.Tag.Red.Background"),
                             (AntdTagColor.Gold, "Antd.Brush.Tag.Gold.Background"),
                             (AntdTagColor.Volcano, "Antd.Brush.Tag.Volcano.Background"),
                         })
                {
                    tag.Color = color;
                    WpfTestHost.Pump();

                    var expected = (SolidColorBrush)System.Windows.Application.Current.Resources[key];
                    var actual = root!.Background.Should().BeOfType<SolidColorBrush>().Subject;
                    actual.Color.Should().Be(expected.Color, $"preset {color} should paint from token {key}");
                }
            }
            finally
            {
                window.Close();
            }
        });
    }
}
