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


    static Row()
    {
        AffectsMeasure<Row>(GutterProperty, RowGutterProperty, WrapProperty);
        AffectsArrange<Row>(JustifyProperty, AlignProperty);
        AffectsParentMeasure<Row>(Col.SpanProperty, Col.OffsetProperty,
            Col.XsSpanProperty, Col.XsOffsetProperty,
            Col.SmSpanProperty, Col.SmOffsetProperty,
            Col.MdSpanProperty, Col.MdOffsetProperty,
            Col.LgSpanProperty, Col.LgOffsetProperty,
            Col.XlSpanProperty, Col.XlOffsetProperty,
            Col.XxlSpanProperty, Col.XxlOffsetProperty);
    }

    private sealed record Entry(Control Child, int Span, int Offset);
    private sealed class Line
    {
        public List<Entry> Entries { get; } = new();
        public int Units { get; set; }
        public double Height { get; set; }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = availableSize.Width;
        var lines = Partition(width);
        if (lines.Count == 0) return new Size(0, 0);

        if (!double.IsFinite(width))
        {
            // Under an unconstrained parent, derive a finite width from the largest
            // intrinsic width per span. Use base spans until a finite width exists.
            double track = Gutter;
            foreach (var line in lines)
                foreach (var entry in line.Entries)
                {
                    entry.Child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
                    track = Math.Max(track, (entry.Child.DesiredSize.Width + Gutter) / entry.Span);
                }
            width = Math.Max(0, 24 * track - Gutter);
        }

        var gap = EffectiveGutter(width, lines);
        var unit = (width + gap) / 24d;
        MeasureLines(lines, unit, gap, availableSize.Height);
        return new Size(width, lines.Sum(line => line.Height) + RowGutter * Math.Max(0, lines.Count - 1));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = Math.Max(0, finalSize.Width);
        var lines = Partition(width);
        var gap = EffectiveGutter(width, lines);
        var unit = (width + gap) / 24d;
        // Arrange may receive a different width than Measure (e.g. split-pane resize).
        // Re-measure only when the constraint changes; Avalonia caches equal measures.
        MeasureLines(lines, unit, gap, double.PositiveInfinity);
        double y = 0;
        foreach (var line in lines)
        {
            double occupied = Math.Max(0, unit * line.Units - gap);
            double extra = Math.Max(0, width - occupied);
            double x = Justify == HorizontalAlignment.Center ? extra / 2
                : Justify == HorizontalAlignment.Right ? extra : 0;
            double spacing = gap;
            if (Justify == HorizontalAlignment.Stretch && line.Entries.Count > 1)
                spacing += extra / (line.Entries.Count - 1);

            foreach (var entry in line.Entries)
            {
                x += entry.Offset * unit;
                double itemWidth = Math.Max(0, entry.Span * unit - gap);
                double itemHeight = Align == VerticalAlignment.Stretch ? line.Height : entry.Child.DesiredSize.Height;
                double top = Align == VerticalAlignment.Center ? (line.Height - itemHeight) / 2
                    : Align == VerticalAlignment.Bottom ? line.Height - itemHeight : 0;
                entry.Child.Arrange(new Rect(x, y + Math.Max(0, top), itemWidth, itemHeight));
                x += itemWidth + spacing;
            }
            y += line.Height + RowGutter;
        }
        return finalSize;
    }

    private double EffectiveGutter(double width, List<Line> lines)
    {
        int minSpan = lines.SelectMany(line => line.Entries).Select(entry => entry.Span).DefaultIfEmpty(24).Min();
        // Require span * (width + gap) / 24 - gap >= 0 for every column.
        return minSpan == 24 ? Gutter : Math.Min(Gutter, width * minSpan / (24d - minSpan));
    }

    private List<Line> Partition(double width)
    {
        var lines = new List<Line>();
        var line = new Line();
        foreach (var child in Children)
        {
            if (!child.IsVisible) continue;
            // Non-Col direct children occupy a full line rather than disappearing.
            var (span, offset) = child is Col col ? col.Resolve(width) : (24, 0);
            if (Wrap && line.Entries.Count > 0 && line.Units + span + offset > 24)
            {
                lines.Add(line);
                line = new Line();
            }
            line.Entries.Add(new Entry(child, span, offset));
            line.Units += span + offset;
        }
        if (line.Entries.Count > 0) lines.Add(line);
        return lines;
    }

    private static void MeasureLines(IEnumerable<Line> lines, double unit, double gap, double height)
    {
        foreach (var line in lines)
        {
            line.Height = 0;
            foreach (var entry in line.Entries)
            {
                entry.Child.Measure(new Size(Math.Max(0, entry.Span * unit - gap), height));
                line.Height = Math.Max(line.Height, entry.Child.DesiredSize.Height);
            }
        }
    }
}
