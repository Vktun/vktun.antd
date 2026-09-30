using Avalonia;
using Avalonia.Controls;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A single entry inside a <see cref="Timeline"/>. The owning timeline
/// maintains <see cref="IsLast"/>.
/// </summary>
public class TimelineItem : ContentControl
{
    public static readonly StyledProperty<AntdTimelineColor> ColorProperty =
        AntdProperty.Register<TimelineItem, AntdTimelineColor>(nameof(Color), AntdTimelineColor.Blue);

    public static readonly StyledProperty<object?> DotProperty =
        AntdProperty.Register<TimelineItem, object?>(nameof(Dot));

    public static readonly StyledProperty<object?> LabelProperty =
        AntdProperty.Register<TimelineItem, object?>(nameof(Label));

    public static readonly StyledProperty<AntdTimelinePosition> PositionProperty =
        AntdProperty.Register<TimelineItem, AntdTimelinePosition>(nameof(Position), AntdTimelinePosition.Left);

    public static readonly StyledProperty<bool> IsLastProperty =
        AntdProperty.Register<TimelineItem, bool>(nameof(IsLast));

    public AntdTimelineColor Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public object? Dot
    {
        get => GetValue(DotProperty);
        set => SetValue(DotProperty, value);
    }

    public object? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public AntdTimelinePosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    public bool IsLast
    {
        get => GetValue(IsLastProperty);
        set => SetValue(IsLastProperty, value);
    }
}
