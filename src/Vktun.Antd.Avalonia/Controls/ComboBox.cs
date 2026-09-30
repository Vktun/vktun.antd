using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design ComboBox.
/// </summary>
public class ComboBox : global::Avalonia.Controls.ComboBox
{
    public static readonly StyledProperty<AntdComboBoxVariant> VariantProperty =
        AntdProperty.Register<ComboBox, AntdComboBoxVariant>(nameof(Variant), AntdComboBoxVariant.Outlined);

    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<ComboBox, AntdStatus>(nameof(Status), AntdStatus.None);

    public static readonly StyledProperty<AntdControlSize> SizeProperty =
        AntdProperty.Register<ComboBox, AntdControlSize>(nameof(Size), AntdControlSize.Middle);

    public AntdComboBoxVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public AntdControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }
}
