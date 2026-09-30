using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a compact status badge.
/// </summary>
public class Badge : ContentControl
{
    public static readonly StyledProperty<int> CountProperty =
        AntdProperty.Register<Badge, int>(nameof(Count));

    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<Badge, AntdStatus>(nameof(Status), AntdStatus.None);

    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
}
