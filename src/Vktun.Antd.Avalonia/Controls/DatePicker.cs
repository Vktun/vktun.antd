using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design DatePicker.
/// </summary>
public class DatePicker : global::Avalonia.Controls.DatePicker
{
    public static readonly StyledProperty<AntdInputVariant> VariantProperty =
        AntdProperty.Register<DatePicker, AntdInputVariant>(nameof(Variant), AntdInputVariant.Outlined);

    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<DatePicker, AntdStatus>(nameof(Status), AntdStatus.None);

    public AntdInputVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
}
