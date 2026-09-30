using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design radio button.
/// </summary>
public class Radio : RadioButton
{
    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<Radio, AntdStatus>(nameof(Status), AntdStatus.None);

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
}
