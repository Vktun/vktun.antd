using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Vktun.Antd.Wpf;

/// <summary>Maps column visibility to a checkbox and back.</summary>
public sealed class ColumnVisibilityConverter : IValueConverter
{
    /// <inheritdoc />
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is Visibility.Visible;

    /// <inheritdoc />
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Visibility.Visible : Visibility.Collapsed;
}
