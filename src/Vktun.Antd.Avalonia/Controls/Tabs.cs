using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design tabs control.
/// </summary>
public class Tabs : TemplatedControl
{
    public static readonly StyledProperty<System.Collections.IList?> ItemsProperty =
        AntdProperty.Register<Tabs, System.Collections.IList?>(nameof(Items));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AntdProperty.Register<Tabs, int>(nameof(SelectedIndex), -1);

    public static readonly StyledProperty<TabPane?> SelectedItemProperty =
        AntdProperty.Register<Tabs, TabPane?>(nameof(SelectedItem));

    public static readonly StyledProperty<string?> SelectedKeyProperty =
        AntdProperty.Register<Tabs, string?>(nameof(SelectedKey));

    private bool _updatingSelection;

    public Tabs()
    {
        SelectTabCommand = new DelegateCommand<TabPane>(SelectTab, static pane => pane is { IsEnabled: true });
    }

    public System.Collections.IList? Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public TabPane? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public string? SelectedKey
    {
        get => GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    public ICommand SelectTabCommand { get; }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_updatingSelection)
        {
            return;
        }

        switch (change.Property)
        {
            case var p when p == ItemsProperty:
                SelectFirstEnabledPane();
                break;
            case var p when p == SelectedIndexProperty:
                if (Items is { } items)
                {
                    var index = GetValue(SelectedIndexProperty);
                    if (index >= 0 && index < items.Count && items[index] is TabPane pane)
                    {
                        SelectTab(pane);
                    }
                }

                break;
            case var p when p == SelectedKeyProperty:
                var key = GetValue(SelectedKeyProperty);
                SelectTab(Items?.OfType<TabPane>().FirstOrDefault(pane => pane.Key == key));
                break;
        }
    }

    private void SelectFirstEnabledPane()
    {
        SelectTab(Items?.OfType<TabPane>().FirstOrDefault(static pane => pane.IsEnabled));
    }

    private void SelectTab(TabPane? pane)
    {
        if (pane is null || !pane.IsEnabled)
        {
            return;
        }

        _updatingSelection = true;
        try
        {
            foreach (var item in Items?.OfType<TabPane>() ?? Enumerable.Empty<TabPane>())
            {
                item.IsSelected = false;
            }

            pane.IsSelected = true;
            SetCurrentValue(SelectedItemProperty, pane);
            SetCurrentValue(SelectedKeyProperty, pane.Key);
            SetCurrentValue(SelectedIndexProperty, Items?.IndexOf(pane) ?? -1);
        }
        finally
        {
            _updatingSelection = false;
        }
    }
}
