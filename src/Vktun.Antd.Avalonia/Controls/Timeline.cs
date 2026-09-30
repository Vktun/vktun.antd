using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a timeline.
/// </summary>
public class Timeline : ItemsControl
{
    public static readonly StyledProperty<AntdTimelineMode> ModeProperty =
        AntdProperty.Register<Timeline, AntdTimelineMode>(nameof(Mode), AntdTimelineMode.Left);

    public AntdTimelineMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }
}
