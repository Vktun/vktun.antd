using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a table.
/// </summary>
public class Table : ItemsControl
{
    public static readonly StyledProperty<AntdTableSize> SizeProperty =
        AntdProperty.Register<Table, AntdTableSize>(nameof(Size), AntdTableSize.Middle);

    public AntdTableSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }
}
