using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class ThemeVisualEvidenceTests
{
    [TestMethod]
    public void FourProfiles_RenderActualControlsToPng()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var directory = Environment.GetEnvironmentVariable("ANTD_VISUAL_ARTIFACTS");
            var temporary = string.IsNullOrWhiteSpace(directory);
            directory = temporary ? System.IO.Path.Combine(System.IO.Path.GetTempPath(), "antd-visual-" + Guid.NewGuid().ToString("N"))
                : System.IO.Path.Combine(directory!, "wpf");
            System.IO.Directory.CreateDirectory(directory);
            var hashes = new HashSet<string>();
            try
            {
                foreach (var (name, profile) in new[]
                {
                    ("Enterprise", AntdDesktopThemes.Enterprise),
                    ("IndustrialDark", AntdDesktopThemes.IndustrialDark),
                    ("ModernFluent", AntdDesktopThemes.ModernFluent),
                    ("Minimal", AntdDesktopThemes.Minimal),
                })
                {
                    AntdThemeManager.Current.Apply(Application.Current!, profile);
                    var button = new Button { Content = "Save configuration", Type = AntdButtonType.Primary,
                        HorizontalAlignment = HorizontalAlignment.Stretch };
                    var input = new Input { Text = "Circulation pump" };
                    var select = new Select { ItemsSource = new[] { "Online", "Offline" }, SelectedItem = "Online" };
                    var form = new Form { Layout = AntdFormLayout.Vertical, Items =
                    {
                        new FormItem { Label = "Device name", Content = input, Required = true },
                        new FormItem { Label = "Status", Content = select },
                    } };
                    var stack = new StackPanel { Children =
                    {
                        new TypographyTitle { Text = "Device configuration", Level = 2, Margin = new Thickness(0,0,0,12) },
                        form, button,
                    } };
                    var root = new Border
                    {
                        Width = 640, Height = 360, Padding = new Thickness(24),
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Top,
                        Background = (Brush)Application.Current!.Resources[AntdResourceKeys.BrushBgLayout],
                        Child = stack,
                    };
                    var window = CreateWindow(root, width: 680, height: 420);
                    try
                    {
                        window.Show();
                        root.UpdateLayout();
                        WpfTestHost.Pump();
                        button.Template.Should().NotBeNull();
                        input.Template.Should().NotBeNull();
                        select.Template.Should().NotBeNull();
                        button.ActualWidth.Should().BeGreaterThan(0);
                        input.ActualHeight.Should().BeGreaterThan(0);
                        // Verify the main action and inputs are inside the logical canvas.
                        foreach (var control in new FrameworkElement[] { input, select, button })
                        {
                            var bounds = control.TransformToAncestor(root).TransformBounds(new Rect(control.RenderSize));
                            bounds.Left.Should().BeGreaterThanOrEqualTo(-0.5);
                            bounds.Top.Should().BeGreaterThanOrEqualTo(-0.5);
                            bounds.Right.Should().BeLessThanOrEqualTo(640.5);
                            bounds.Bottom.Should().BeLessThanOrEqualTo(360.5);
                        }
                        // DIP layout remains fixed; vary output pixel density, not the native monitor DPI.
                        // Capture local coordinates rather than the element's window offset.
                        var drawing = new DrawingVisual();
                        using (var dc = drawing.RenderOpen())
                        {
                            var brush = new VisualBrush(root)
                            {
                                ViewboxUnits = BrushMappingMode.Absolute,
                                Viewbox = new Rect(0, 0, 640, 360),
                                Stretch = Stretch.Fill,
                            };
                            dc.DrawRectangle(brush, null, new Rect(0, 0, 640, 360));
                        }
                        foreach (var scale in new[] { 100, 125, 150, 200 })
                        {
                        var pixelWidth = 640 * scale / 100;
                        var pixelHeight = 360 * scale / 100;
                        var dpi = 96d * scale / 100;
                        var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi, dpi, PixelFormats.Pbgra32);
                        bitmap.Render(drawing);
                        bitmap.PixelWidth.Should().Be(pixelWidth);
                        bitmap.PixelHeight.Should().Be(pixelHeight);
                        foreach (var (x, y) in new[] { (0, 0), (pixelWidth - 1, 0), (0, pixelHeight - 1), (pixelWidth - 1, pixelHeight - 1) })
                        {
                            var pixel = new byte[4];
                            bitmap.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
                            pixel[3].Should().Be(255, "the canvas must be opaque at every corner");
                        }
                        var encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(bitmap));
                        var path = System.IO.Path.Combine(directory, name + "-" + scale + "pct.png");
                        using (var stream = System.IO.File.Create(path)) encoder.Save(stream);
                        new System.IO.FileInfo(path).Length.Should().BeGreaterThan(1000);
                        hashes.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.IO.File.ReadAllBytes(path))));
                        }
                    }
                    finally { window.Close(); }
                }
                hashes.Should().HaveCount(16);
            }
            finally { if (temporary) System.IO.Directory.Delete(directory, recursive: true); }
        });
    }
}
