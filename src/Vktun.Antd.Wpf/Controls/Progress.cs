using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Represents a progress bar component.
/// </summary>
[TemplatePart(Name = "PART_Track", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_ProgressBar", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_PercentText", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_TrackArc", Type = typeof(Path))]
[TemplatePart(Name = "PART_ProgressArc", Type = typeof(Path))]
public class Progress : Control
{
    private FrameworkElement? _track;
    private FrameworkElement? _progressBar;
    private TextBlock? _percentText;
    private Path? _trackArc;
    private Path? _progressArc;

    static Progress()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Progress),
            new FrameworkPropertyMetadata(typeof(Progress)));
    }

    /// <summary>
    /// Identifies the <see cref="Percent"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PercentProperty =
        DependencyProperty.Register(nameof(Percent), typeof(double), typeof(Progress),
            new PropertyMetadata(0d, OnPercentChanged));

    /// <summary>
    /// Identifies the <see cref="Type"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TypeProperty =
        DependencyProperty.Register(nameof(Type), typeof(AntdProgressType), typeof(Progress),
            new PropertyMetadata(AntdProgressType.Line, OnVisualPropertyChanged));

    /// <summary>
    /// Identifies the <see cref="Status"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(AntdProgressStatus), typeof(Progress),
            new PropertyMetadata(AntdProgressStatus.Normal, OnPercentChanged));

    /// <summary>
    /// Identifies the <see cref="ShowInfo"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ShowInfoProperty =
        DependencyProperty.Register(nameof(ShowInfo), typeof(bool), typeof(Progress),
            new PropertyMetadata(true));

    /// <summary>
    /// Identifies the <see cref="StrokeWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StrokeWidthProperty =
        DependencyProperty.Register(nameof(StrokeWidth), typeof(double), typeof(Progress),
            new PropertyMetadata(8d, OnVisualPropertyChanged));

    /// <summary>
    /// Identifies the <see cref="StrokeColor"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StrokeColorProperty =
        DependencyProperty.Register(nameof(StrokeColor), typeof(Brush), typeof(Progress),
            new PropertyMetadata(null));

    /// <summary>
    /// Identifies the <see cref="TrailColor"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TrailColorProperty =
        DependencyProperty.Register(nameof(TrailColor), typeof(Brush), typeof(Progress),
            new PropertyMetadata(null));

    /// <summary>
    /// Identifies the <see cref="CircleWidth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty CircleWidthProperty =
        DependencyProperty.Register(nameof(CircleWidth), typeof(double), typeof(Progress),
            new PropertyMetadata(120d, OnVisualPropertyChanged));

    /// <summary>
    /// Gets or sets the current progress percentage (0-100).
    /// </summary>
    public double Percent
    {
        get => (double)GetValue(PercentProperty);
        set => SetValue(PercentProperty, value);
    }

    /// <summary>
    /// Gets or sets the progress bar type.
    /// </summary>
    public AntdProgressType Type
    {
        get => (AntdProgressType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the progress status.
    /// </summary>
    public AntdProgressStatus Status
    {
        get => (AntdProgressStatus)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// Gets or sets whether to show the percentage info.
    /// </summary>
    public bool ShowInfo
    {
        get => (bool)GetValue(ShowInfoProperty);
        set => SetValue(ShowInfoProperty, value);
    }

    /// <summary>
    /// Gets or sets the stroke line width.
    /// </summary>
    public double StrokeWidth
    {
        get => (double)GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the stroke color.
    /// </summary>
    public Brush? StrokeColor
    {
        get => (Brush?)GetValue(StrokeColorProperty);
        set => SetValue(StrokeColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the trail (background) color.
    /// </summary>
    public Brush? TrailColor
    {
        get => (Brush?)GetValue(TrailColorProperty);
        set => SetValue(TrailColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the circle diameter for Circle/Dashboard types.
    /// </summary>
    public double CircleWidth
    {
        get => (double)GetValue(CircleWidthProperty);
        set => SetValue(CircleWidthProperty, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (_track is not null)
        {
            _track.SizeChanged -= OnTrackSizeChanged;
        }

        base.OnApplyTemplate();

        _track = GetTemplateChild("PART_Track") as FrameworkElement;
        _progressBar = GetTemplateChild("PART_ProgressBar") as FrameworkElement;
        _percentText = GetTemplateChild("PART_PercentText") as TextBlock;
        _trackArc = GetTemplateChild("PART_TrackArc") as Path;
        _progressArc = GetTemplateChild("PART_ProgressArc") as Path;

        if (_track is not null)
        {
            _track.SizeChanged += OnTrackSizeChanged;
        }

        UpdateVisuals();
    }

    private void OnTrackSizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateVisuals();
    }

    private static void OnPercentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var progress = (Progress)d;
        var percent = progress.Percent;

        // Auto-set status based on percent
        if (percent >= 100)
        {
            if (progress.Status != AntdProgressStatus.Exception)
            {
                progress.SetCurrentValue(StatusProperty, AntdProgressStatus.Success);
            }
        }

        progress.UpdateVisuals();
    }

    private static void OnVisualPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Progress)d).UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        var clamped = double.IsFinite(Percent) ? Math.Clamp(Percent, 0d, 100d) : 0d;

        if (_percentText is not null)
        {
            _percentText.Text = $"{Math.Round(clamped)}%";
        }

        if (_track is not null && _progressBar is not null && _track.ActualWidth > 0d)
        {
            _progressBar.Width = _track.ActualWidth * (clamped / 100d);
        }

        if (_trackArc is not null)
        {
            _trackArc.Data = BuildArcGeometry(100d);
        }

        if (_progressArc is not null)
        {
            _progressArc.Data = BuildArcGeometry(clamped);
        }
    }

    private Geometry? BuildArcGeometry(double clampedPercent)
    {
        if (clampedPercent <= 0d)
        {
            return Geometry.Empty;
        }

        var size = Math.Max(16d, CircleWidth);
        var stroke = Math.Clamp(StrokeWidth, 1d, size / 2d);
        var radius = (size - stroke) / 2d;
        var center = new Point(size / 2d, size / 2d);

        var maxSweep = Type == AntdProgressType.Dashboard ? 270d : 359.99d;
        var startAngleDeg = Type == AntdProgressType.Dashboard ? 135d : -90d;
        var sweepDeg = Math.Min(maxSweep, maxSweep * (clampedPercent / 100d));
        var endAngleDeg = startAngleDeg + sweepDeg;

        var startRad = startAngleDeg * Math.PI / 180d;
        var endRad = endAngleDeg * Math.PI / 180d;

        var startPoint = new Point(
            center.X + radius * Math.Cos(startRad),
            center.Y + radius * Math.Sin(startRad));
        var endPoint = new Point(
            center.X + radius * Math.Cos(endRad),
            center.Y + radius * Math.Sin(endRad));

        var figure = new PathFigure
        {
            StartPoint = startPoint,
            IsClosed = false,
            IsFilled = false,
        };
        figure.Segments.Add(new ArcSegment
        {
            Point = endPoint,
            Size = new Size(radius, radius),
            IsLargeArc = sweepDeg > 180d,
            SweepDirection = SweepDirection.Clockwise,
        });

        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);
        geometry.Freeze();
        return geometry;
    }
}
