using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>Arranges columns in responsive 24-unit lines with consistent grid tracks.</summary>
public class Row : Panel
{
    /// <summary>Identifies the horizontal gap.</summary>
    public static readonly StyledProperty<double> GutterProperty =
        AvaloniaProperty.Register<Row, double>(nameof(Gutter), 0d, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 0);

    /// <summary>Gets or sets the horizontal gap.</summary>
    public double Gutter { get => GetValue(GutterProperty); set => SetValue(GutterProperty, value); }

    /// <summary>Identifies the vertical gap between wrapped lines.</summary>
    public static readonly StyledProperty<double> RowGutterProperty =
        AvaloniaProperty.Register<Row, double>(nameof(RowGutter), 0d, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 0);

    /// <summary>Gets or sets the vertical gap between wrapped lines.</summary>
    public double RowGutter { get => GetValue(RowGutterProperty); set => SetValue(RowGutterProperty, value); }

    /// <summary>Identifies whether columns wrap after 24 units.</summary>
    public static readonly StyledProperty<bool> WrapProperty =
        AvaloniaProperty.Register<Row, bool>(nameof(Wrap), true);

    /// <summary>Gets or sets whether columns wrap after 24 units.</summary>
    public bool Wrap { get => GetValue(WrapProperty); set => SetValue(WrapProperty, value); }

    /// <summary>Identifies the alignment along each line (Stretch distributes remaining space).</summary>
    public static readonly StyledProperty<HorizontalAlignment> JustifyProperty =
        AvaloniaProperty.Register<Row, HorizontalAlignment>(nameof(Justify), HorizontalAlignment.Left);

    /// <summary>Gets or sets the alignment along each line (Stretch distributes remaining space).</summary>
    public HorizontalAlignment Justify { get => GetValue(JustifyProperty); set => SetValue(JustifyProperty, value); }

    /// <summary>Identifies the vertical alignment of children within each line.</summary>
    public static readonly StyledProperty<VerticalAlignment> AlignProperty =
        AvaloniaProperty.Register<Row, VerticalAlignment>(nameof(Align), VerticalAlignment.Top);

    /// <summary>Gets or sets the vertical alignment of children within each line.</summary>
    public VerticalAlignment Align { get => GetValue(AlignProperty); set => SetValue(AlignProperty, value); }


    /// <summary>Identifies the grid compatibility mode.</summary>
    public static readonly StyledProperty<AntdGridLayoutMode> LayoutModeProperty =
        AvaloniaProperty.Register<Row, AntdGridLayoutMode>(nameof(LayoutMode), AntdGridLayoutMode.Responsive);

    /// <summary>Gets or sets the grid compatibility mode.</summary>
    public AntdGridLayoutMode LayoutMode { get => GetValue(LayoutModeProperty); set => SetValue(LayoutModeProperty, value); }

    static Row()
    {
        AffectsMeasure<Row>(GutterProperty, RowGutterProperty, WrapProperty, LayoutModeProperty);
        AffectsArrange<Row>(JustifyProperty, AlignProperty);
        AffectsParentMeasure<Row>(Col.SpanProperty, Col.OffsetProperty,
            Col.XsSpanProperty, Col.XsOffsetProperty,
            Col.SmSpanProperty, Col.SmOffsetProperty,
            Col.MdSpanProperty, Col.MdOffsetProperty,
            Col.LgSpanProperty, Col.LgOffsetProperty,
            Col.XlSpanProperty, Col.XlOffsetProperty,
            Col.XxlSpanProperty, Col.XxlOffsetProperty);
    }

    private sealed record Entry(Control Child, AntdGridColumn Column);
    private sealed record MeasuredLine(AntdGridLine Plan, double Height);

    protected override Size MeasureOverride(Size availableSize)
    {
        double width = availableSize.Width;
        var entries = Entries(width);
        if (entries.Count == 0) return new Size(0, 0);

        if (!double.IsFinite(width))
        {
            width = 0;
            foreach (var entry in entries)
            {
                entry.Child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
                width = Math.Max(width, AntdGridLayout.IntrinsicWidth(entry.Child.DesiredSize.Width, entry.Column.Span, Gutter));
            }
        }

        var lines = MeasureLines(entries, width, availableSize.Height);
        return new Size(width, lines.Sum(line => line.Height) + RowGutter * Math.Max(0, lines.Count - 1));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double width = Math.Max(0, finalSize.Width);
        var entries = Entries(width);
        var lines = MeasureLines(entries, width, double.PositiveInfinity);
        double y = 0;
        foreach (var line in lines)
        {
            double extra = Math.Max(0, width - line.Plan.Width);
            double x = Justify == HorizontalAlignment.Center ? extra / 2
                : Justify == HorizontalAlignment.Right ? extra : 0;
            double gap = line.Plan.Gutter;
            if (Justify == HorizontalAlignment.Stretch && line.Plan.Cells.Count > 1)
                gap += extra / (line.Plan.Cells.Count - 1);
            foreach (var cell in line.Plan.Cells)
            {
                var child = entries[cell.Index].Child;
                x += cell.OffsetWidth;
                double height = Align == VerticalAlignment.Stretch ? line.Height : child.DesiredSize.Height;
                double top = Align == VerticalAlignment.Center ? (line.Height - height) / 2
                    : Align == VerticalAlignment.Bottom ? line.Height - height : 0;
                child.Arrange(new Rect(x, y + Math.Max(0, top), cell.Width, height));
                x += cell.Width + gap;
            }
            y += line.Height + RowGutter;
        }
        return finalSize;
    }

    private List<Entry> Entries(double width) => Children.Where(child => child.IsVisible)
        .Select(child => new Entry(child, child is Col col ? col.Resolve(width, LayoutMode) : new(24))).ToList();

    private List<MeasuredLine> MeasureLines(List<Entry> entries, double width, double height)
    {
        var lines = AntdGridLayout.Plan(width, Gutter, Wrap, entries.Select(e => e.Column).ToArray(), LayoutMode);
        var measured = new List<MeasuredLine>(lines.Count);
        foreach (var line in lines)
        {
            double lineHeight = 0;
            foreach (var cell in line.Cells)
            {
                var child = entries[cell.Index].Child;
                child.Measure(new Size(cell.Width, height));
                lineHeight = Math.Max(lineHeight, child.DesiredSize.Height);
            }
            measured.Add(new(line, lineHeight));
        }
        return measured;
    }
}
