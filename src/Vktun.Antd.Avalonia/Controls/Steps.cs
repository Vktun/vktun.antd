using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents steps.
/// </summary>
public class Steps : ItemsControl
{
    public static readonly StyledProperty<AntdStepsDirection> DirectionProperty =
        AntdProperty.Register<Steps, AntdStepsDirection>(nameof(Direction), AntdStepsDirection.Horizontal);

    public AntdStepsDirection Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }
}
