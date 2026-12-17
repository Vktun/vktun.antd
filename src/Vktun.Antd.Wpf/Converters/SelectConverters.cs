using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Vktun.Antd.Wpf;

/// <summary>Checks whether an option is in the committed selection snapshot.</summary>
public sealed class SelectContainsConverter : IMultiValueConverter
{
    /// <inheritdoc />
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values.Length == 2 && values[0] is IEnumerable items && items.Cast<object>().Contains(values[1])
            ? Visibility.Visible : Visibility.Collapsed;

    /// <inheritdoc />
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        targetTypes.Select(_ => Binding.DoNothing).ToArray();
}

/// <summary>Resolves an option's display label without changing the source object.</summary>
public sealed class SelectDisplayConverter : IMultiValueConverter
{
    /// <inheritdoc />
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values.Length == 2 && values[0] is { } item && item != DependencyProperty.UnsetValue
            ? Select.GetDisplayText(item, values[1] as string) : string.Empty;

    /// <inheritdoc />
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        targetTypes.Select(_ => Binding.DoNothing).ToArray();
}


/// <summary>Disables options according to the picker's optional boolean member path.</summary>
public sealed class SelectOptionEnabledConverter : IMultiValueConverter
{
    /// <inheritdoc/>
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values.Length == 2 && values[0] is { } item && item != DependencyProperty.UnsetValue &&
        !AntdSelectLogic.IsDisabled(item, values[1] as string);

    /// <inheritdoc/>
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        targetTypes.Select(_ => Binding.DoNothing).ToArray();
}
