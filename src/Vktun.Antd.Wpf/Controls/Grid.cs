using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Represents a row container in the Ant Design grid system.
/// </summary>
public class Row : Panel
{
    static Row()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Row), new FrameworkPropertyMetadata(typeof(Row)));
    }

    /// <summary>
    /// Gets or sets the gutter spacing between columns.
    /// </summary>
    public double Gutter
    {
        get => (double)GetValue(GutterProperty);
        set => SetValue(GutterProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Gutter"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty GutterProperty =
        DependencyProperty.Register(nameof(Gutter), typeof(double), typeof(Row),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsMeasure, null, CoerceNonNegative));

    /// <summary>
    /// Gets or sets whether the row should wrap to next line.
    /// </summary>
    public bool Wrap
    {
        get => (bool)GetValue(WrapProperty);
        set => SetValue(WrapProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Wrap"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty WrapProperty =
        DependencyProperty.Register(nameof(Wrap), typeof(bool), typeof(Row),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>
    /// Gets or sets the horizontal alignment of columns.
    /// </summary>
    public HorizontalAlignment Justify
    {
        get => (HorizontalAlignment)GetValue(JustifyProperty);
        set => SetValue(JustifyProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Justify"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty JustifyProperty =
        DependencyProperty.Register(nameof(Justify), typeof(HorizontalAlignment), typeof(Row),
            new FrameworkPropertyMetadata(HorizontalAlignment.Left, FrameworkPropertyMetadataOptions.AffectsArrange));

    /// <summary>
    /// Gets or sets the vertical alignment of columns.
    /// </summary>
    public VerticalAlignment Align
    {
        get => (VerticalAlignment)GetValue(AlignProperty);
        set => SetValue(AlignProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Align"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty AlignProperty =
        DependencyProperty.Register(nameof(Align), typeof(VerticalAlignment), typeof(Row),
            new FrameworkPropertyMetadata(VerticalAlignment.Top, FrameworkPropertyMetadataOptions.AffectsArrange));

    /// <summary>Identifies the compatibility mode. Legacy is the default for existing layouts.</summary>
    public static readonly DependencyProperty LayoutModeProperty =
        DependencyProperty.Register(nameof(LayoutMode), typeof(AntdGridLayoutMode), typeof(Row),
            new FrameworkPropertyMetadata(AntdGridLayoutMode.Legacy, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>Gets or sets the grid compatibility mode.</summary>
    public AntdGridLayoutMode LayoutMode
    {
        get => (AntdGridLayoutMode)GetValue(LayoutModeProperty);
        set => SetValue(LayoutModeProperty, value);
    }

    /// <summary>Identifies vertical spacing between wrapped lines.</summary>
    public static readonly DependencyProperty RowGutterProperty =
        DependencyProperty.Register(nameof(RowGutter), typeof(double), typeof(Row),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsMeasure, null, CoerceNonNegative));

    /// <summary>Gets or sets vertical spacing between wrapped lines.</summary>
    public double RowGutter
    {
        get => (double)GetValue(RowGutterProperty);
        set => SetValue(RowGutterProperty, value);
    }

    private List<RowLine>? _measuredLines;
    private double _measuredWidth;

    protected override Size MeasureOverride(Size availableSize)
    {
        var lines = BuildLines(availableSize, measureChildren: true);

        // Cache the measured line layout: arrange runs right after measure with
        // the same width, so rebuilding all lines on every arrange pass (e.g.
        // during window resize) is wasted allocation. Width mismatches fall
        // back to a rebuild below.
        _measuredLines = lines;
        _measuredWidth = double.IsInfinity(availableSize.Width) ? double.PositiveInfinity : availableSize.Width;

        var desiredHeight = 0d;
        foreach (var line in lines)
        {
            desiredHeight += line.Height;
        }

        desiredHeight += RowGutter * Math.Max(0, lines.Count - 1);
        return new Size(double.IsInfinity(availableSize.Width) ? GetMaxLineWidth(lines) : availableSize.Width, desiredHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var arrangeWidth = double.IsInfinity(finalSize.Width) ? double.PositiveInfinity : finalSize.Width;
        var lines = _measuredLines is not null && _measuredWidth == arrangeWidth
            ? _measuredLines
            : BuildLines(finalSize, measureChildren: LayoutMode == AntdGridLayoutMode.Responsive);
        var y = 0d;
        foreach (var line in lines)
        {
            var gap = line.Gutter;
            var availableExtra = Math.Max(0d, finalSize.Width - line.Width);
            var x = GetLineStart(availableExtra);

            if (Justify == HorizontalAlignment.Stretch && line.Items.Count > 1)
            {
                gap += availableExtra / (line.Items.Count - 1);
                x = 0d;
            }

            foreach (var item in line.Items)
            {
                var childHeight = Align == VerticalAlignment.Stretch ? line.Height : item.Child.DesiredSize.Height;
                var childY = y + GetChildTop(line.Height, childHeight);
                item.Child.Arrange(new Rect(x + item.OffsetWidth, childY, item.Width, childHeight));
                x += item.OffsetWidth + item.Width + gap;
            }

            y += line.Height + RowGutter;
        }

        return finalSize;
    }

    private List<RowLine> BuildLines(Size availableSize, bool measureChildren)
    {
        var lines = new List<RowLine>();
        var width = availableSize.Width;
        var children = new List<UIElement>();
        var columns = new List<AntdGridColumn>();
        foreach (UIElement child in InternalChildren)
        {
            if (LayoutMode == AntdGridLayoutMode.Legacy && child is not Col) continue;
            if (LayoutMode == AntdGridLayoutMode.Responsive && child.Visibility == Visibility.Collapsed) continue;
            children.Add(child);
            columns.Add(child is Col col ? ResolveColumn(col, width) : new(24));
        }
        if (!double.IsFinite(width))
        {
            width = 0;
            if (LayoutMode == AntdGridLayoutMode.Responsive)
                for (int i = 0; i < children.Count; i++)
                {
                    if (measureChildren)
                        children[i].Measure(new Size(double.PositiveInfinity, availableSize.Height));
                    width = Math.Max(width, AntdGridLayout.IntrinsicWidth(children[i].DesiredSize.Width, columns[i].Span, Gutter));
                }
        }
        foreach (var plan in AntdGridLayout.Plan(width, Gutter, Wrap, columns, LayoutMode))
        {
            var line = new RowLine { Width = plan.Width, Gutter = plan.Gutter };
            foreach (var cell in plan.Cells)
            {
                var child = children[cell.Index];
                if (measureChildren)
                    child.Measure(new Size(cell.Width, availableSize.Height));
                line.Items.Add(new RowItem(child, cell.OffsetWidth, cell.Width));
                line.Height = Math.Max(line.Height, child.DesiredSize.Height);
            }
            lines.Add(line);
        }
        return lines;
    }

    private AntdGridColumn ResolveColumn(Col col, double width)
    {
        // WPF historical zero defaults must remain zero for binary/XAML compatibility.
        // In Responsive mode a locally assigned/styled/bound zero explicitly resets the offset.
        int Offset(DependencyProperty property, int value) =>
            LayoutMode == AntdGridLayoutMode.Responsive &&
            DependencyPropertyHelper.GetValueSource(col, property).BaseValueSource == BaseValueSource.Default
                ? -1 : value;

        return AntdGridLayout.Resolve(width, new(col.Span, col.Offset),
            [new(col.XsSpan, Offset(Col.XsOffsetProperty, col.XsOffset)),
             new(col.SmSpan, Offset(Col.SmOffsetProperty, col.SmOffset)),
             new(col.MdSpan, Offset(Col.MdOffsetProperty, col.MdOffset)),
             new(col.LgSpan, Offset(Col.LgOffsetProperty, col.LgOffset)),
             new(col.XlSpan, Offset(Col.XlOffsetProperty, col.XlOffset)),
             new(col.XxlSpan, Offset(Col.XxlOffsetProperty, col.XxlOffset))], LayoutMode);
    }

    private double GetLineStart(double availableExtra)
    {
        return Justify switch
        {
            HorizontalAlignment.Center => availableExtra / 2d,
            HorizontalAlignment.Right => availableExtra,
            _ => 0d,
        };
    }

    private double GetChildTop(double lineHeight, double childHeight)
    {
        var extra = Math.Max(0d, lineHeight - childHeight);
        return Align switch
        {
            VerticalAlignment.Center => extra / 2d,
            VerticalAlignment.Bottom => extra,
            _ => 0d,
        };
    }

    private static double GetMaxLineWidth(IReadOnlyList<RowLine> lines)
    {
        var maxWidth = 0d;
        foreach (var line in lines)
        {
            maxWidth = Math.Max(maxWidth, line.Width);
        }

        return maxWidth;
    }

    private static object CoerceNonNegative(DependencyObject dependencyObject, object baseValue)
    {
        return baseValue is double value && double.IsFinite(value) && value > 0d ? value : 0d;
    }

    private sealed class RowLine
    {
        public List<RowItem> Items { get; } = [];

        public double Width { get; set; }

        public double Gutter { get; set; }

        public double Height { get; set; }
    }

    private sealed record RowItem(UIElement Child, double OffsetWidth, double Width);
}

/// <summary>
/// Represents a column in the Ant Design grid system.
/// </summary>
public class Col : ContentControl
{
    static Col()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Col), new FrameworkPropertyMetadata(typeof(Col)));
    }

    /// <summary>
    /// Gets or sets the number of columns to span (1-24).
    /// </summary>
    public int Span
    {
        get => (int)GetValue(SpanProperty);
        set => SetValue(SpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Span"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SpanProperty =
        DependencyProperty.Register(nameof(Span), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(24, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceSpan));

    /// <summary>
    /// Gets or sets the number of columns to offset.
    /// </summary>
    public int Offset
    {
        get => (int)GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Offset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OffsetProperty =
        DependencyProperty.Register(nameof(Offset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    /// <summary>
    /// Gets or sets the span for extra small screens (&lt;576px).
    /// </summary>
    public int XsSpan
    {
        get => (int)GetValue(XsSpanProperty);
        set => SetValue(XsSpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="XsSpan"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty XsSpanProperty =
        DependencyProperty.Register(nameof(XsSpan), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOptionalSpan));

    /// <summary>
    /// Gets or sets the offset for extra small screens (&lt;576px).
    /// </summary>
    public int XsOffset
    {
        get => (int)GetValue(XsOffsetProperty);
        set => SetValue(XsOffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="XsOffset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty XsOffsetProperty =
        DependencyProperty.Register(nameof(XsOffset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    /// <summary>
    /// Gets or sets the span for small screens (≥576px).
    /// </summary>
    public int SmSpan
    {
        get => (int)GetValue(SmSpanProperty);
        set => SetValue(SmSpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="SmSpan"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SmSpanProperty =
        DependencyProperty.Register(nameof(SmSpan), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOptionalSpan));

    /// <summary>
    /// Gets or sets the offset for small screens (≥576px).
    /// </summary>
    public int SmOffset
    {
        get => (int)GetValue(SmOffsetProperty);
        set => SetValue(SmOffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="SmOffset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SmOffsetProperty =
        DependencyProperty.Register(nameof(SmOffset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    /// <summary>
    /// Gets or sets the span for medium screens (≥768px).
    /// </summary>
    public int MdSpan
    {
        get => (int)GetValue(MdSpanProperty);
        set => SetValue(MdSpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="MdSpan"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MdSpanProperty =
        DependencyProperty.Register(nameof(MdSpan), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOptionalSpan));

    /// <summary>
    /// Gets or sets the offset for medium screens (≥768px).
    /// </summary>
    public int MdOffset
    {
        get => (int)GetValue(MdOffsetProperty);
        set => SetValue(MdOffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="MdOffset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MdOffsetProperty =
        DependencyProperty.Register(nameof(MdOffset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    /// <summary>
    /// Gets or sets the span for large screens (≥992px).
    /// </summary>
    public int LgSpan
    {
        get => (int)GetValue(LgSpanProperty);
        set => SetValue(LgSpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="LgSpan"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LgSpanProperty =
        DependencyProperty.Register(nameof(LgSpan), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOptionalSpan));

    /// <summary>
    /// Gets or sets the offset for large screens (≥992px).
    /// </summary>
    public int LgOffset
    {
        get => (int)GetValue(LgOffsetProperty);
        set => SetValue(LgOffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="LgOffset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LgOffsetProperty =
        DependencyProperty.Register(nameof(LgOffset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    /// <summary>
    /// Gets or sets the span for extra large screens (≥1200px).
    /// </summary>
    public int XlSpan
    {
        get => (int)GetValue(XlSpanProperty);
        set => SetValue(XlSpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="XlSpan"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty XlSpanProperty =
        DependencyProperty.Register(nameof(XlSpan), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOptionalSpan));

    /// <summary>
    /// Gets or sets the offset for extra large screens (≥1200px).
    /// </summary>
    public int XlOffset
    {
        get => (int)GetValue(XlOffsetProperty);
        set => SetValue(XlOffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="XlOffset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty XlOffsetProperty =
        DependencyProperty.Register(nameof(XlOffset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    /// <summary>
    /// Gets or sets the span for extra extra large screens (≥1600px).
    /// </summary>
    public int XxlSpan
    {
        get => (int)GetValue(XxlSpanProperty);
        set => SetValue(XxlSpanProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="XxlSpan"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty XxlSpanProperty =
        DependencyProperty.Register(nameof(XxlSpan), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOptionalSpan));

    /// <summary>
    /// Gets or sets the offset for extra extra large screens (≥1600px).
    /// </summary>
    public int XxlOffset
    {
        get => (int)GetValue(XxlOffsetProperty);
        set => SetValue(XxlOffsetProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="XxlOffset"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty XxlOffsetProperty =
        DependencyProperty.Register(nameof(XxlOffset), typeof(int), typeof(Col),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsParentMeasure, null, CoerceOffset));

    private static object CoerceSpan(DependencyObject dependencyObject, object baseValue)
    {
        return baseValue is int value ? Math.Clamp(value, 1, 24) : 24;
    }

    private static object CoerceOptionalSpan(DependencyObject dependencyObject, object baseValue)
    {
        return baseValue is int value ? Math.Clamp(value, 0, 24) : 0;
    }

    private static object CoerceOffset(DependencyObject dependencyObject, object baseValue)
    {
        return baseValue is int value ? Math.Clamp(value, 0, 24) : 0;
    }
}
