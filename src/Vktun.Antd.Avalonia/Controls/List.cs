using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a list.
/// </summary>
public class List : ItemsControl
{
    public static readonly StyledProperty<AntdListLayout> LayoutProperty =
        AntdProperty.Register<List, AntdListLayout>(nameof(Layout), AntdListLayout.Vertical);

    public AntdListLayout Layout
    {
        get => GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }
}
