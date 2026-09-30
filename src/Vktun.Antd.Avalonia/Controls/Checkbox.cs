using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design checkbox.
/// </summary>
public class Checkbox : CheckBox
{
    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<Checkbox, AntdStatus>(nameof(Status), AntdStatus.None);

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
}
