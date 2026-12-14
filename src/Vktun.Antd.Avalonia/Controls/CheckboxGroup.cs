using System;
using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace Vktun.Antd.Avalonia;

/// <summary>Groups checkbox selections and synchronizes an IList with the child controls.</summary>
public class CheckboxGroup : ItemsControl
{
    /// <summary>Identifies the selected value property (two-way by default).</summary>
    public static readonly StyledProperty<IList?> ValueProperty =
        AvaloniaProperty.Register<CheckboxGroup, IList?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the optional data source property.</summary>
    public static readonly StyledProperty<IEnumerable?> OptionsProperty =
        AvaloniaProperty.Register<CheckboxGroup, IEnumerable?>(nameof(Options));

    /// <summary>Identifies the group disabled property.</summary>
    public static readonly StyledProperty<bool> IsDisabledProperty =
        AvaloniaProperty.Register<CheckboxGroup, bool>(nameof(IsDisabled));

    /// <summary>Gets or sets the selected values. Item keys use Tag, falling back to Content.</summary>
    public IList? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the options; an alias-like convenience for ItemsSource.</summary>
    public IEnumerable? Options
    {
        get => GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    /// <summary>Disables user interaction with the whole group without overwriting child enabled values.</summary>
    public bool IsDisabled
    {
        get => GetValue(IsDisabledProperty);
        set => SetValue(IsDisabledProperty, value);
    }

    /// <summary>Occurs after the selection changes.</summary>
    public event EventHandler? ValueChanged;

    private readonly GroupItems<Checkbox> _items;
    private bool _syncing;

    /// <summary>Initializes a selection group.</summary>
    public CheckboxGroup() => _items = new(this, OnChildChanged, Sync);

    protected override bool IsEnabledCore => base.IsEnabledCore && !IsDisabled;

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<Checkbox>(item, out recycleKey);

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new Checkbox();

    private INotifyCollectionChanged? _observed;
    private NotifyCollectionChangedEventHandler? _observer;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            ObserveValue();
            if (!_syncing)
            {
                Sync();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        else if (change.Property == OptionsProperty)
            SetCurrentValue(ItemsSourceProperty, Options);
        else if (change.Property == IsDisabledProperty)
            UpdateIsEffectivelyEnabled();
    }

    private void ObserveValue()
    {
        if (_observed is not null)
            _observed.CollectionChanged -= _observer;
        _observed = Value as INotifyCollectionChanged;
        if (_observed is null)
            return;

        // The VM collection may outlive the control. Do not keep the group alive.
        var weak = new WeakReference<CheckboxGroup>(this);
        NotifyCollectionChangedEventHandler? handler = null;
        handler = (sender, _) =>
        {
            if (weak.TryGetTarget(out var group))
            {
                if (!group._syncing)
                {
                    group.Sync();
                    group.ValueChanged?.Invoke(group, EventArgs.Empty);
                }
            }
            else if (sender is INotifyCollectionChanged source)
                source.CollectionChanged -= handler;
        };
        _observer = handler;
        _observed.CollectionChanged += handler;
    }

    private void Sync()
    {
        if (_syncing || _items is null)
            return;
        _syncing = true;
        try
        {
            foreach (var child in _items.Children)
                child.SetCurrentValue(ToggleButton.IsCheckedProperty,
                    Value?.Contains(GroupItems<Checkbox>.Key(child)) == true);
        }
        finally { _syncing = false; }
    }

    private void OnChildChanged(Checkbox child)
    {
        if (_syncing || child.IsChecked is null)
            return;

        var key = GroupItems<Checkbox>.Key(child);
        bool selected = child.IsChecked == true;
        if ((Value?.Contains(key) == true) == selected)
            return;

        _syncing = true;
        try
        {
            // Preserve mutable typed collections and their collection notifications.
            var values = Value;
            if (values is null || values.IsReadOnly || values.IsFixedSize)
            {
                values = values is null ? new ArrayList() : new ArrayList(values);
                if (selected) values.Add(key); else values.Remove(key);
                SetCurrentValue(ValueProperty, values);
            }
            else if (selected) values.Add(key);
            else values.Remove(key);
        }
        finally { _syncing = false; }
        Sync();
        ValueChanged?.Invoke(this, EventArgs.Empty);
    }
}
