using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using FluentAssertions;

namespace Vktun.Antd.Avalonia.Visual.Tests;

[TestClass]
public sealed class ThemeVisualEvidenceTests
{
    [TestMethod]
    public Task FourProfiles_RenderActualControlsToPng() => HeadlessTestHost.Run(() =>
    {
        var directory = Environment.GetEnvironmentVariable("ANTD_VISUAL_ARTIFACTS");
        var temporary = string.IsNullOrWhiteSpace(directory);
        directory = temporary ? Path.Combine(Path.GetTempPath(), "antd-visual-" + Guid.NewGuid().ToString("N"))
            : Path.Combine(directory!, "avalonia");
        Directory.CreateDirectory(directory);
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
                var resources = Application.Current!.Resources.MergedDictionaries.OfType<AntdThemeResources>().Single();
                var button = new Button { Content = "Save configuration", Type = AntdButtonType.Primary,
                    HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch };
                var input = new Input { Text = "Circulation pump", Watermark = "Device" };
                var select = new Select { ItemsSource = new[] { "Online", "Offline" }, SelectedItem = "Online" };
                var field = new FormItem { Label = "Device name", Content = input, Required = true };
                var form = new Form { Children = { field, new FormItem { Label = "Status", Content = select } } };
                var root = new Border
                {
                    Width = 640, Height = 360, Padding = new Thickness(24),
                    HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left,
                    VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top,
                    Background = (IBrush)resources[AntdResourceKeys.BrushBgLayout]!,
                    Child = new StackPanel { Spacing = 12, Children =
                    {
                        new TypographyTitle { Text = "Device configuration", Level = 2 },
                        form, button,
                    } },
                };
                var window = new Window { Width = 640, Height = 360, Content = root };
                try
                {
                    window.Show();
                    HeadlessTestHost.Flush(window);
                    button.Template.Should().NotBeNull();
                    input.Template.Should().NotBeNull();
                    select.Template.Should().NotBeNull();
                    button.Bounds.Width.Should().BeGreaterThan(0);
                    input.Bounds.Height.Should().BeGreaterThan(0);
                    foreach (var control in new Control[] { input, select, button })
                    {
                        var origin = control.TranslatePoint(new Point(0, 0), root);
                        origin.Should().NotBeNull();
                        origin!.Value.X.Should().BeGreaterThanOrEqualTo(-0.5);
                        origin.Value.Y.Should().BeGreaterThanOrEqualTo(-0.5);
                        (origin.Value.X + control.Bounds.Width).Should().BeLessThanOrEqualTo(640.5);
                        (origin.Value.Y + control.Bounds.Height).Should().BeLessThanOrEqualTo(360.5);
                    }
                    foreach (var scale in new[] { 100, 125, 150, 200 })
                    {
                    var pixelWidth = 640 * scale / 100;
                    var pixelHeight = 360 * scale / 100;
                    var dpi = 96d * scale / 100;
                    using var bitmap = new RenderTargetBitmap(new PixelSize(pixelWidth, pixelHeight), new Vector(dpi, dpi));
                    bitmap.Render(root);
                    var path = Path.Combine(directory, name + "-" + scale + "pct.png");
                    bitmap.Save(path);
                    using var decoded = SkiaSharp.SKBitmap.Decode(path);
                    decoded.Should().NotBeNull();
                    decoded.Width.Should().Be(pixelWidth);
                    decoded.Height.Should().Be(pixelHeight);
                    foreach (var (x, y) in new[] { (0, 0), (pixelWidth - 1, 0), (0, pixelHeight - 1), (pixelWidth - 1, pixelHeight - 1) })
                        decoded.GetPixel(x, y).Alpha.Should().Be(255, "the canvas must be opaque at every corner");
                    new FileInfo(path).Length.Should().BeGreaterThan(1000);
                    hashes.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))));
                    }
                }
                finally { window.Close(); }
            }
            hashes.Should().HaveCount(16, "each theme and output DPI should produce distinct rendered output");
        }
        finally { if (temporary) Directory.Delete(directory, recursive: true); }
    });
}
