using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// An inline (accordion style) menu. Items are <see cref="MenuItem"/> controls;
/// items with children expand in place, leaf items select. Submenu flyouts of
/// the WPF version are not ported yet.
/// </summary>
public class Menu : ItemsControl
{
    public static readonly StyledProperty<AntdMenuMode> ModeProperty =
        AntdProperty.Register<Menu, AntdMenuMode>(nameof(Mode), AntdMenuMode.Vertical);

    // Named MenuTheme instead of Theme: TemplatedControl already defines Theme
    // (ControlTheme), and hiding it broke ControlTheme assignment on menus.
    public static readonly StyledProperty<AntdMenuTheme> MenuThemeProperty =
        AntdProperty.Register<Menu, AntdMenuTheme>(nameof(MenuTheme), AntdMenuTheme.Light);

    public static readonly StyledProperty<string?> SelectedKeyProperty =
        AntdProperty.Register<Menu, string?>(nameof(SelectedKey));

    /// <summary>
    /// Occurs after a leaf item is selected through interaction or <see cref="Select"/>.
    /// </summary>
    public event EventHandler<MenuItem>? SelectionChanged;

    public AntdMenuMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public AntdMenuTheme MenuTheme
    {
        get => GetValue(MenuThemeProperty);
        set => SetValue(MenuThemeProperty, value);
    }

    public string? SelectedKey
    {
        get => GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        // Resolve the deepest menu item under the hit and act on it: items with
        // children toggle their expansion, leaves become the selection.
        if (e.Source is Visual source && FindAncestorItem(source) is { } item && !item.IsDisabled)
        {
            if (item.HasSubmenu)
            {
                item.IsExpanded = !item.IsExpanded;
            }
            else
            {
                Select(item);
            }
        }
    }

    /// <summary>
    /// Selects a leaf item, deselecting every other item in the menu tree.
    /// </summary>
    /// <param name="item">The item to select.</param>
    public void Select(MenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        foreach (var other in EnumerateItems().Where(other => !ReferenceEquals(other, item)))
        {
            other.SetCurrentValue(MenuItem.IsSelectedProperty, false);
        }

        item.SetCurrentValue(MenuItem.IsSelectedProperty, true);
        if (item.Key is { } key)
        {
            SetCurrentValue(SelectedKeyProperty, key);
        }

        SelectionChanged?.Invoke(this, item);
    }

    private MenuItem? FindAncestorItem(Visual source)
    {
        var node = source;
        while (node is not null)
        {
            if (node is MenuItem item)
            {
                return item;
            }

            node = node.GetVisualParent() as Visual;
        }

        return null;
    }

    private IEnumerable<MenuItem> EnumerateItems()
    {
        foreach (var item in Items.OfType<MenuItem>())
        {
            yield return item;
            foreach (var descendant in EnumerateDescendants(item))
            {
                yield return descendant;
            }
        }
    }

    private static IEnumerable<MenuItem> EnumerateDescendants(MenuItem item)
    {
        foreach (var child in item.Items.OfType<MenuItem>())
        {
            yield return child;
            foreach (var descendant in EnumerateDescendants(child))
            {
                yield return descendant;
            }
        }
    }
}
