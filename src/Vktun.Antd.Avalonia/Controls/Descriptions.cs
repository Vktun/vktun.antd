using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents descriptions.
/// </summary>
public class Descriptions : ItemsControl
{
    public static readonly StyledProperty<AntdDescriptionsLayout> LayoutProperty =
        AntdProperty.Register<Descriptions, AntdDescriptionsLayout>(nameof(Layout), AntdDescriptionsLayout.Horizontal);

    public AntdDescriptionsLayout Layout
    {
        get => GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }
}
