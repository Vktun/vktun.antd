using System;
using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace Vktun.Antd.Avalonia;

/// <summary>Groups radio buttons with a single two-way selection.</summary>
public class RadioGroup : ItemsControl
{
    /// <summary>Identifies the selected value property (two-way by default).</summary>
    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<RadioGroup, object?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the optional data source property.</summary>
    public static readonly StyledProperty<IEnumerable?> OptionsProperty =
        AvaloniaProperty.Register<RadioGroup, IEnumerable?>(nameof(Options));

    /// <summary>Identifies the group disabled property.</summary>
    public static readonly StyledProperty<bool> IsDisabledProperty =
        AvaloniaProperty.Register<RadioGroup, bool>(nameof(IsDisabled));

    /// <summary>Gets or sets the selected value. Item keys use Tag, falling back to Content.</summary>
    public object? Value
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

    private readonly GroupItems<Radio> _items;
    private bool _syncing;

    /// <summary>Initializes a selection group.</summary>
    public RadioGroup() => _items = new(this, OnChildChanged, Sync);

    protected override bool IsEnabledCore => base.IsEnabledCore && !IsDisabled;

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<Radio>(item, out recycleKey);

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new Radio();

    /// <summary>Identifies the button appearance property.</summary>
    public static readonly StyledProperty<AntdRadioButtonStyle> ButtonStyleProperty =
        AvaloniaProperty.Register<RadioGroup, AntdRadioButtonStyle>(nameof(ButtonStyle));

    /// <summary>Identifies the button-mode property.</summary>
    public static readonly StyledProperty<bool> IsButtonStyleProperty =
        AvaloniaProperty.Register<RadioGroup, bool>(nameof(IsButtonStyle));

    /// <summary>Gets or sets the appearance of button-mode radios.</summary>
    public AntdRadioButtonStyle ButtonStyle
    {
        get => GetValue(ButtonStyleProperty);
        set => SetValue(ButtonStyleProperty, value);
    }

    /// <summary>Uses an outlined button appearance when no explicit button style is set.</summary>
    public bool IsButtonStyle
    {
        get => GetValue(IsButtonStyleProperty);
        set => SetValue(IsButtonStyleProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            Sync();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
        else if (change.Property == OptionsProperty)
            SetCurrentValue(ItemsSourceProperty, Options);
        else if (change.Property == IsDisabledProperty)
            UpdateIsEffectivelyEnabled();
        else if (change.Property == ButtonStyleProperty || change.Property == IsButtonStyleProperty)
            Sync();
    }

    private void Sync()
    {
        if (_syncing || _items is null)
            return;
        _syncing = true;
        try
        {
            bool matched = false;
            foreach (var child in _items.Children)
            {
                var selected = !matched && Value is not null && Equals(Value, GroupItems<Radio>.Key(child));
                matched |= selected;
                child.SetCurrentValue(ToggleButton.IsCheckedProperty, selected);
                child.SetCurrentValue(Radio.ButtonStyleProperty, ButtonStyle != AntdRadioButtonStyle.Default
                    ? ButtonStyle : IsButtonStyle ? AntdRadioButtonStyle.Outline : AntdRadioButtonStyle.Default);
            }
        }
        finally { _syncing = false; }
    }

    private void OnChildChanged(Radio child)
    {
        if (_syncing || child.IsChecked != true)
            return;
        SetCurrentValue(ValueProperty, GroupItems<Radio>.Key(child));
        Sync();
    }
}
