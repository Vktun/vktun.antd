using Avalonia;
using Avalonia.Controls;

namespace Vktun.Antd.Avalonia;

/// <summary>A column in a 24-unit responsive grid.</summary>
public class Col : ContentControl
{
    /// <summary>Identifies the default column span (1–24).</summary>
    public static readonly StyledProperty<int> SpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(Span), 24, coerce: (_, value) => Math.Clamp(value, 1, 24));

    /// <summary>Gets or sets the default column span (1–24).</summary>
    public int Span { get => GetValue(SpanProperty); set => SetValue(SpanProperty, value); }

    /// <summary>Identifies the default column offset.</summary>
    public static readonly StyledProperty<int> OffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(Offset), 0, coerce: (_, value) => Math.Clamp(value, 0, 23));

    /// <summary>Gets or sets the default column offset.</summary>
    public int Offset { get => GetValue(OffsetProperty); set => SetValue(OffsetProperty, value); }

    /// <summary>Identifies the span at Xs (zero inherits the smaller breakpoint or Span).</summary>
    public static readonly StyledProperty<int> XsSpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(XsSpan), 0, coerce: (_, value) => Math.Clamp(value, 0, 24));

    /// <summary>Gets or sets the span at Xs (zero inherits the smaller breakpoint or Span).</summary>
    public int XsSpan { get => GetValue(XsSpanProperty); set => SetValue(XsSpanProperty, value); }

    /// <summary>Identifies the offset at Xs (-1 inherits; zero explicitly clears an offset).</summary>
    public static readonly StyledProperty<int> XsOffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(XsOffset), -1, coerce: (_, value) => Math.Clamp(value, -1, 23));

    /// <summary>Gets or sets the offset at Xs (-1 inherits; zero explicitly clears an offset).</summary>
    public int XsOffset { get => GetValue(XsOffsetProperty); set => SetValue(XsOffsetProperty, value); }

    /// <summary>Identifies the span at Sm (zero inherits the smaller breakpoint or Span).</summary>
    public static readonly StyledProperty<int> SmSpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(SmSpan), 0, coerce: (_, value) => Math.Clamp(value, 0, 24));

    /// <summary>Gets or sets the span at Sm (zero inherits the smaller breakpoint or Span).</summary>
    public int SmSpan { get => GetValue(SmSpanProperty); set => SetValue(SmSpanProperty, value); }

    /// <summary>Identifies the offset at Sm (-1 inherits; zero explicitly clears an offset).</summary>
    public static readonly StyledProperty<int> SmOffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(SmOffset), -1, coerce: (_, value) => Math.Clamp(value, -1, 23));

    /// <summary>Gets or sets the offset at Sm (-1 inherits; zero explicitly clears an offset).</summary>
    public int SmOffset { get => GetValue(SmOffsetProperty); set => SetValue(SmOffsetProperty, value); }

    /// <summary>Identifies the span at Md (zero inherits the smaller breakpoint or Span).</summary>
    public static readonly StyledProperty<int> MdSpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(MdSpan), 0, coerce: (_, value) => Math.Clamp(value, 0, 24));

    /// <summary>Gets or sets the span at Md (zero inherits the smaller breakpoint or Span).</summary>
    public int MdSpan { get => GetValue(MdSpanProperty); set => SetValue(MdSpanProperty, value); }

    /// <summary>Identifies the offset at Md (-1 inherits; zero explicitly clears an offset).</summary>
    public static readonly StyledProperty<int> MdOffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(MdOffset), -1, coerce: (_, value) => Math.Clamp(value, -1, 23));

    /// <summary>Gets or sets the offset at Md (-1 inherits; zero explicitly clears an offset).</summary>
    public int MdOffset { get => GetValue(MdOffsetProperty); set => SetValue(MdOffsetProperty, value); }

    /// <summary>Identifies the span at Lg (zero inherits the smaller breakpoint or Span).</summary>
    public static readonly StyledProperty<int> LgSpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(LgSpan), 0, coerce: (_, value) => Math.Clamp(value, 0, 24));

    /// <summary>Gets or sets the span at Lg (zero inherits the smaller breakpoint or Span).</summary>
    public int LgSpan { get => GetValue(LgSpanProperty); set => SetValue(LgSpanProperty, value); }

    /// <summary>Identifies the offset at Lg (-1 inherits; zero explicitly clears an offset).</summary>
    public static readonly StyledProperty<int> LgOffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(LgOffset), -1, coerce: (_, value) => Math.Clamp(value, -1, 23));

    /// <summary>Gets or sets the offset at Lg (-1 inherits; zero explicitly clears an offset).</summary>
    public int LgOffset { get => GetValue(LgOffsetProperty); set => SetValue(LgOffsetProperty, value); }

    /// <summary>Identifies the span at Xl (zero inherits the smaller breakpoint or Span).</summary>
    public static readonly StyledProperty<int> XlSpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(XlSpan), 0, coerce: (_, value) => Math.Clamp(value, 0, 24));

    /// <summary>Gets or sets the span at Xl (zero inherits the smaller breakpoint or Span).</summary>
    public int XlSpan { get => GetValue(XlSpanProperty); set => SetValue(XlSpanProperty, value); }

    /// <summary>Identifies the offset at Xl (-1 inherits; zero explicitly clears an offset).</summary>
    public static readonly StyledProperty<int> XlOffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(XlOffset), -1, coerce: (_, value) => Math.Clamp(value, -1, 23));

    /// <summary>Gets or sets the offset at Xl (-1 inherits; zero explicitly clears an offset).</summary>
    public int XlOffset { get => GetValue(XlOffsetProperty); set => SetValue(XlOffsetProperty, value); }

    /// <summary>Identifies the span at Xxl (zero inherits the smaller breakpoint or Span).</summary>
    public static readonly StyledProperty<int> XxlSpanProperty =
        AvaloniaProperty.Register<Col, int>(nameof(XxlSpan), 0, coerce: (_, value) => Math.Clamp(value, 0, 24));

    /// <summary>Gets or sets the span at Xxl (zero inherits the smaller breakpoint or Span).</summary>
    public int XxlSpan { get => GetValue(XxlSpanProperty); set => SetValue(XxlSpanProperty, value); }

    /// <summary>Identifies the offset at Xxl (-1 inherits; zero explicitly clears an offset).</summary>
    public static readonly StyledProperty<int> XxlOffsetProperty =
        AvaloniaProperty.Register<Col, int>(nameof(XxlOffset), -1, coerce: (_, value) => Math.Clamp(value, -1, 23));

    /// <summary>Gets or sets the offset at Xxl (-1 inherits; zero explicitly clears an offset).</summary>
    public int XxlOffset { get => GetValue(XxlOffsetProperty); set => SetValue(XxlOffsetProperty, value); }


    internal AntdGridColumn Resolve(double width, AntdGridLayoutMode mode) =>
        AntdGridLayout.Resolve(width, new(Span, Offset),
            [new(XsSpan, XsOffset), new(SmSpan, SmOffset), new(MdSpan, MdOffset), new(LgSpan, LgOffset), new(XlSpan, XlOffset), new(XxlSpan, XxlOffset)], mode);
}
