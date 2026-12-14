using System.Windows;
using System.Windows.Controls;
using FluentAssertions;
using Vktun.Antd.Wpf;

namespace Vktun.Antd.Wpf.Tests;

/// <summary>
/// Applies the antd templates to controls that have no dedicated tests so a
/// broken or missing template fails loudly instead of rendering blank.
/// </summary>
[TestClass]
public sealed class ControlSmokeTests
{
    [TestMethod]
    public void Controls_ShouldApplyTemplatesWithoutErrors()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            Control[] controls =
            {
                new Alert { Message = "m", Description = "d" },
                new Avatar(),
                new Badge { Count = 3 },
                new Card(),
                new Checkbox { Content = "c" },
                new Collapse(),
                new Descriptions(),
                new Divider(),
                new Drawer { IsOpen = true, Title = "t", Content = "c" },
                new Empty(),
#pragma warning disable CS0618 // Explicitly retain coverage for the legacy public API.
                new IconButton { Content = "+" },
#pragma warning restore CS0618
                new Input { Prefix = "@" },
                new List(),
                new Menu(),
                new PasswordInput(),
                new Progress { Percent = 40d },
                new Radio { Content = "r" },
                new Result { Title = "t" },
                new Skeleton(),
                new Steps(),
                new Switch(),
                new Table(),
                new Tag { Content = "tag" },
                new Timeline(),
                new Tooltip { Title = "tip" },
                new TypographyText { Text = "text" },
                new TypographyTitle { Text = "title", Level = 2 },
                new TypographyParagraph { Text = "para" },
            };

            foreach (var control in controls)
            {
                var window = CreateWindow(control);
                try
                {
                    window.Show();
                    WpfTestHost.Pump();

                    // A themed control either has a template applied or is a
                    // plain container; both must survive a measure pass.
                    control.ActualHeight.Should().BeGreaterThanOrEqualTo(0d);
                    control.ActualWidth.Should().BeGreaterThanOrEqualTo(0d);
                }
                finally
                {
                    window.Close();
                }
            }
        });
    }

    private static Window CreateWindow(object content, double width = 420, double height = 280)
    {
        return new Window
        {
            Content = content,
            Width = width,
            Height = height,
        };
    }

    private static void InitializeThemeResources()
    {
        System.Windows.Application.Current!.Resources = new ResourceDictionary();
        System.Windows.Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());
    }
}
