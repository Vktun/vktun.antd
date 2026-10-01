using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Overlays its content with a tiled, rotated watermark text driven by
/// <see cref="Text"/>, <see cref="Angle"/>, and the gap properties.
/// </summary>
public class Watermark : ContentControl
{
    public static readonly StyledProperty<string> TextProperty =
        AntdProperty.Register<Watermark, string>(nameof(Text), string.Empty);

    public static readonly StyledProperty<double> AngleProperty =
        AntdProperty.Register<Watermark, double>(nameof(Angle), -24d);

    public static readonly StyledProperty<double> GapXProperty =
        AntdProperty.Register<Watermark, double>(nameof(GapX), 180d);

    public static readonly StyledProperty<double> GapYProperty =
        AntdProperty.Register<Watermark, double>(nameof(GapY), 120d);

    private Border? _watermarkLayer;

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public double Angle
    {
        get => GetValue(AngleProperty);
        set => SetValue(AngleProperty, value);
    }

    public double GapX
    {
        get => GetValue(GapXProperty);
        set => SetValue(GapXProperty, value);
    }

    public double GapY
    {
        get => GetValue(GapYProperty);
        set => SetValue(GapYProperty, value);
    }

    static Watermark()
    {
        OpacityProperty.OverrideDefaultValue<Watermark>(0.12d);
        FontSizeProperty.OverrideDefaultValue<Watermark>(18d);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _watermarkLayer = e.NameScope.Find<Border>("PART_WatermarkLayer");
        UpdateWatermarkBrush();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == TextProperty || p == AngleProperty || p == GapXProperty
                || p == GapYProperty || p == ForegroundProperty || p == FontSizeProperty:
                UpdateWatermarkBrush();
                break;
        }
    }

    private void UpdateWatermarkBrush()
    {
        if (_watermarkLayer is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            _watermarkLayer.Background = Brushes.Transparent;
            return;
        }

        var width = System.Math.Max(120d, GapX);
        var height = System.Math.Max(80d, GapY);

        var tile = new Panel
        {
            Width = width,
            Height = height,
        };

        tile.Children.Add(new global::Avalonia.Controls.TextBlock
        {
            Text = Text,
            FontSize = FontSize,
            FontWeight = FontWeight.SemiBold,
            Foreground = Foreground,
            HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center,
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = new RotateTransform(Angle),
        });

        var tileRect = new RelativeRect(0, 0, width, height, RelativeUnit.Absolute);
        _watermarkLayer.Background = new VisualBrush(tile)
        {
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = tileRect,
            DestinationRect = tileRect,
        };
    }
}
