using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design switch.
/// </summary>
public class Switch : ToggleButton
{
    public static readonly StyledProperty<AntdControlSize> SizeProperty =
        AntdProperty.Register<Switch, AntdControlSize>(nameof(Size), AntdControlSize.Middle);

    public AntdControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }
}
