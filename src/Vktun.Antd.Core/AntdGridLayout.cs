namespace Vktun.Antd;

/// <summary>Determines responsive breakpoint inheritance and horizontal track geometry.</summary>
public enum AntdGridLayoutMode
{
    /// <summary>Preserves the historical WPF breakpoint and per-line gutter behavior.</summary>
    Legacy,
    /// <summary>Uses mobile-first overrides and consistent tracks across wrapped lines.</summary>
    Responsive,
}

/// <summary>A column span and offset in the 24-column grid.</summary>
public readonly record struct AntdGridColumn(int Span, int Offset = 0);

/// <summary>Optional breakpoint override: zero span and negative offset inherit.</summary>
public readonly record struct AntdGridOverride(int Span = 0, int Offset = -1);

/// <summary>Horizontal geometry of one column, before justification.</summary>
public readonly record struct AntdGridCell(int Index, double Width, double OffsetWidth);

/// <summary>Horizontal geometry of a wrapped line, before justification.</summary>
public sealed record AntdGridLine(IReadOnlyList<AntdGridCell> Cells, double Width, double Gutter);

/// <summary>Framework-neutral 24-column layout calculations. UI adapters own measurement and arrangement.</summary>
public static class AntdGridLayout
{
    private static readonly int[] Breakpoints = [0, 576, 768, 992, 1200, 1600];

    /// <summary>Resolves breakpoint overrides from XS through XXL. Missing entries inherit.</summary>
    public static AntdGridColumn Resolve(double width, AntdGridColumn fallback,
        IReadOnlyList<AntdGridOverride> overrides, AntdGridLayoutMode mode)
    {
        ArgumentNullException.ThrowIfNull(overrides);
        int span = Math.Clamp(fallback.Span, 1, 24);
        int offset = Math.Clamp(fallback.Offset, 0, 24);
        if (mode == AntdGridLayoutMode.Legacy)
        {
            // Apply lower-priority eligible overrides first. WPF 1.0 resolves
            // span and offset independently, falling through from XS toward LG.
            if (!double.IsFinite(width)) width = 0;
            if (width >= 1200)
            {
                ApplyLegacy(4);
                if (width >= 1600) ApplyLegacy(5);
            }
            else
            {
                ApplyLegacy(3);
                if (width < 992) ApplyLegacy(2);
                if (width < 768) ApplyLegacy(1);
                if (width < 576) ApplyLegacy(0);
            }
            return new(span, offset);
        }

        if (double.IsFinite(width))
            for (int i = 0; i < Math.Min(Breakpoints.Length, overrides.Count); i++)
            {
                if (width < Breakpoints[i]) break;
                var option = overrides[i];
                if (option.Span > 0) span = Math.Clamp(option.Span, 1, 24);
                if (option.Offset >= 0) offset = Math.Clamp(option.Offset, 0, 23);
            }

        return new(span, Math.Min(offset, 24 - span));

        void ApplyLegacy(int index)
        {
            if (index >= overrides.Count) return;
            var option = overrides[index];
            if (option.Span > 0) span = Math.Clamp(option.Span, 1, 24);
            if (option.Offset > 0) offset = Math.Clamp(option.Offset, 0, 24);
        }
    }

    /// <summary>Partitions columns by span and offset and computes their horizontal geometry.</summary>
    public static IReadOnlyList<AntdGridLine> Plan(double width, double gutter, bool wrap,
        IReadOnlyList<AntdGridColumn> columns, AntdGridLayoutMode mode)
    {
        ArgumentNullException.ThrowIfNull(columns);
        width = double.IsFinite(width) ? Math.Max(0, width) : 0;
        gutter = double.IsFinite(gutter) ? Math.Max(0, gutter) : 0;
        var normalized = columns.Select(c =>
        {
            int span = Math.Clamp(c.Span, 1, 24);
            int offset = Math.Clamp(c.Offset, 0, mode == AntdGridLayoutMode.Legacy ? 24 : 24 - span);
            return new AntdGridColumn(span, offset);
        }).ToArray();
        var lines = new List<AntdGridLine>();
        if (normalized.Length == 0) return lines;

        // Responsive tracks use the same gutter for all lines; shrink it only if a narrow span would become negative.
        if (mode == AntdGridLayoutMode.Responsive)
        {
            int minSpan = normalized.Min(c => c.Span);
            if (minSpan < 24) gutter = Math.Min(gutter, width * minSpan / (24d - minSpan));
        }

        int start = 0, units = 0;
        for (int i = 0; i < normalized.Length; i++)
        {
            int next = normalized[i].Span + normalized[i].Offset;
            if (wrap && i > start && units + next > 24)
            {
                AddLine(start, i);
                start = i;
                units = 0;
            }
            units += next;
        }
        AddLine(start, normalized.Length);
        return lines;

        void AddLine(int first, int end)
        {
            var gap = gutter;
            var track = mode == AntdGridLayoutMode.Legacy
                ? Math.Max(0, width - gap * (end - first - 1)) / 24d
                : (width + gap) / 24d;
            var cells = new List<AntdGridCell>(end - first);
            double occupied = 0;
            for (int i = first; i < end; i++)
            {
                var c = normalized[i];
                var cellWidth = Math.Max(0, c.Span * track - (mode == AntdGridLayoutMode.Responsive ? gap : 0));
                var offsetWidth = c.Offset * track;
                cells.Add(new(i, cellWidth, offsetWidth));
                occupied += cellWidth + offsetWidth + (i == first ? 0 : gap);
            }
            lines.Add(new(cells.AsReadOnly(), occupied, gap));
        }
    }

    /// <summary>Computes a finite responsive width from a child's unconstrained width and span.</summary>
    public static double IntrinsicWidth(double desiredWidth, int span, double gutter)
    {
        desiredWidth = double.IsFinite(desiredWidth) ? Math.Max(0, desiredWidth) : 0;
        gutter = double.IsFinite(gutter) ? Math.Max(0, gutter) : 0;
        return Math.Max(0, 24 * Math.Max(gutter, (desiredWidth + gutter) / Math.Clamp(span, 1, 24)) - gutter);
    }
}
