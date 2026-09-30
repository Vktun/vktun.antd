using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a statistic value.
/// </summary>
public class Statistic : TemplatedControl
{
    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Statistic, object?>(nameof(Title));

    public static readonly StyledProperty<object?> ValueProperty =
        AntdProperty.Register<Statistic, object?>(nameof(Value));

    public static readonly StyledProperty<string?> ValueFormatProperty =
        AntdProperty.Register<Statistic, string?>(nameof(ValueFormat));

    public static readonly StyledProperty<object?> PrefixProperty =
        AntdProperty.Register<Statistic, object?>(nameof(Prefix));

    public static readonly StyledProperty<object?> SuffixProperty =
        AntdProperty.Register<Statistic, object?>(nameof(Suffix));

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string? ValueFormat
    {
        get => GetValue(ValueFormatProperty);
        set => SetValue(ValueFormatProperty, value);
    }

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

    public static readonly StyledProperty<string> FormattedValueProperty =
        AntdProperty.Register<Statistic, string>(nameof(FormattedValue), string.Empty);

    /// <summary>
    /// Gets the formatted value derived from <see cref="Value"/> and <see cref="ValueFormat"/>.
    /// </summary>
    public string FormattedValue => GetValue(FormattedValueProperty);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty || change.Property == ValueFormatProperty)
        {
            SetValue(FormattedValueProperty, FormatValue());
        }
    }

    private string FormatValue()
    {
        return ValueFormat is { Length: > 0 }
            ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ValueFormat, Value)
            : Convert.ToString(Value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
    }
}
