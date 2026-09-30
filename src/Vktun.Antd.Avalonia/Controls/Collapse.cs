using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A collapse/accordion container for <see cref="CollapsePanel"/> items.
/// </summary>
public class Collapse : ItemsControl
{
    public static readonly StyledProperty<bool> AccordionProperty =
        AntdProperty.Register<Collapse, bool>(nameof(Accordion));

    private readonly List<CollapsePanel> _panels = [];
    private INotifyCollectionChanged? _observedItems;

    public bool Accordion
    {
        get => GetValue(AccordionProperty);
        set => SetValue(AccordionProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            ObserveItems(change.NewValue as IEnumerable);
        }
    }

    protected override void OnDetachedFromLogicalTree(global::Avalonia.LogicalTree.LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        DetachPanels();
    }

    private void ObserveItems(IEnumerable? items)
    {
        if (_observedItems is not null)
        {
            _observedItems.CollectionChanged -= OnItemsChanged;
            _observedItems = null;
        }

        DetachPanels();

        if (items is not null)
        {
            if (items is INotifyCollectionChanged observable)
            {
                _observedItems = observable;
                observable.CollectionChanged += OnItemsChanged;
            }

            AttachPanels(items);
        }
    }

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (sender is IEnumerable items)
        {
            AttachPanels(items);
        }
    }

    private void AttachPanels(IEnumerable items)
    {
        DetachPanels();
        foreach (var panel in items.OfType<CollapsePanel>())
        {
            panel.IsExpandedChanged += OnPanelExpandedChanged;
            _panels.Add(panel);
        }
    }

    private void DetachPanels()
    {
        foreach (var panel in _panels)
        {
            panel.IsExpandedChanged -= OnPanelExpandedChanged;
        }

        _panels.Clear();
    }

    private void OnPanelExpandedChanged(object? sender, EventArgs e)
    {
        // Accordion mode: expanding one panel collapses its siblings.
        if (!Accordion || sender is not CollapsePanel { IsExpanded: true } expanded)
        {
            return;
        }

        foreach (var sibling in _panels)
        {
            if (!ReferenceEquals(sibling, expanded) && sibling.IsExpanded)
            {
                sibling.IsExpanded = false;
            }
        }
    }
}
