using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using FluentAssertions;
using Vktun.Antd.Wpf;

namespace Vktun.Antd.Wpf.Tests;

/// <summary>
/// Shared helpers for the WPF control tests.
/// </summary>
internal static class WpfTestHelpers
{
    internal static Window CreateWindow(object content, double width = 420, double height = 280)
    {
        return new Window
        {
            Content = content,
            Width = width,
            Height = height,
        };
    }

    internal static void InitializeThemeResources()
    {
        Application.Current!.Resources = new ResourceDictionary();
        Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());
    }

    internal static void CommitInputNumberText(InputNumber inputNumber)
    {
        inputNumber.CommitText();

        WpfTestHost.Pump();
    }

    internal static void InvokeToggleBlockMouseDown(ToggleBlock toggle)
    {
        var onMouseLeftButtonDown = typeof(ToggleBlock).GetMethod("OnMouseLeftButtonDown", BindingFlags.Instance | BindingFlags.NonPublic);
        onMouseLeftButtonDown.Should().NotBeNull();

        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = UIElement.MouseLeftButtonDownEvent,
            Source = toggle,
        };

        onMouseLeftButtonDown!.Invoke(toggle, new object[] { args });
    }

    internal static void InvokePopconfirmPreviewMouseDown(Popconfirm popconfirm)
    {
        var onPreviewMouseLeftButtonDown = typeof(Popconfirm).GetMethod("OnPreviewMouseLeftButtonDown", BindingFlags.Instance | BindingFlags.NonPublic);
        onPreviewMouseLeftButtonDown.Should().NotBeNull();

        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent,
            Source = popconfirm,
        };

        onPreviewMouseLeftButtonDown!.Invoke(popconfirm, new object[] { args });
    }

    internal static IEnumerable<T> FindVisualChildren<T>(DependencyObject root)
        where T : DependencyObject
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < count; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (child is T typedChild)
            {
                yield return typedChild;
            }

            foreach (var nestedChild in FindVisualChildren<T>(child))
            {
                yield return nestedChild;
            }
        }
    }
}
