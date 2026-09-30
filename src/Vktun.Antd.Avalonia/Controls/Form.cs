using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design form container.
/// </summary>
public class Form : StackPanel
{
    public static readonly StyledProperty<AntdFormLayout> LayoutProperty =
        AntdProperty.Register<Form, AntdFormLayout>(nameof(Layout), AntdFormLayout.Vertical);

    public AntdFormLayout Layout
    {
        get => GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }
}
