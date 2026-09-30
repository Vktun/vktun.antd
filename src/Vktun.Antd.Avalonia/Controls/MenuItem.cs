using System;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A menu entry with optional child items rendered inline below the header.
/// </summary>
public class MenuItem : ItemsControl
{
    public static readonly StyledProperty<object?> HeaderProperty =
        AntdProperty.Register<MenuItem, object?>(nameof(Header));

    public static readonly StyledProperty<string?> KeyProperty =
        AntdProperty.Register<MenuItem, string?>(nameof(Key));

    public static readonly StyledProperty<object?> IconProperty =
        AntdProperty.Register<MenuItem, object?>(nameof(Icon));

    public static readonly StyledProperty<bool> IsDisabledProperty =
        AntdProperty.Register<MenuItem, bool>(nameof(IsDisabled));

    public static readonly StyledProperty<bool> DangerProperty =
        AntdProperty.Register<MenuItem, bool>(nameof(Danger));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<MenuItem, bool>(nameof(IsSelected), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<MenuItem, bool>(nameof(IsExpanded), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> HasSubmenuProperty =
        AntdProperty.Register<MenuItem, bool>(nameof(HasSubmenu));

    private INotifyCollectionChanged? _observedItems;

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public string? Key
    {
        get => GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IsDisabled
    {
        get => GetValue(IsDisabledProperty);
        set => SetValue(IsDisabledProperty, value);
    }

    public bool Danger
    {
        get => GetValue(DangerProperty);
        set => SetValue(DangerProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>
    /// Gets a value indicating whether this item has child items and expands
    /// instead of selecting.
    /// </summary>
    public bool HasSubmenu => GetValue(HasSubmenuProperty);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            ObserveItems(change.NewValue as IEnumerable);
        }
    }

    private void ObserveItems(IEnumerable? items)
    {
        if (_observedItems is not null)
        {
            _observedItems.CollectionChanged -= OnItemsChanged;
            _observedItems = null;
        }

        if (items is INotifyCollectionChanged observable)
        {
            _observedItems = observable;
            observable.CollectionChanged += OnItemsChanged;
        }

        UpdateHasSubmenu(items);
    }

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateHasSubmenu(sender as IEnumerable);
    }

    private void UpdateHasSubmenu(IEnumerable? items)
    {
        SetCurrentValue(HasSubmenuProperty, items?.OfType<object>().Any() == true);
    }
}
