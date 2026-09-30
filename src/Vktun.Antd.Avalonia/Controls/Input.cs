using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an input box with prefix, suffix, size, variant, and status metadata.
/// </summary>
public class Input : TextBox
{
    public static readonly StyledProperty<object?> PrefixProperty =
        AntdProperty.Register<Input, object?>(nameof(Prefix));

    public static readonly StyledProperty<object?> SuffixProperty =
        AntdProperty.Register<Input, object?>(nameof(Suffix));

    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<Input, AntdStatus>(nameof(Status), AntdStatus.None);

    public static readonly StyledProperty<AntdControlSize> SizeProperty =
        AntdProperty.Register<Input, AntdControlSize>(nameof(Size), AntdControlSize.Middle);

    public static readonly StyledProperty<AntdInputVariant> VariantProperty =
        AntdProperty.Register<Input, AntdInputVariant>(nameof(Variant), AntdInputVariant.Outlined);

    public object? Prefix
    {
        get => GetValue(PrefixProperty);
        set => SetValue(PrefixProperty, value);
    }

    public object? Suffix
    {
        get => GetValue(SuffixProperty);
        set => SetValue(SuffixProperty, value);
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

    public AntdInputVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }
}
