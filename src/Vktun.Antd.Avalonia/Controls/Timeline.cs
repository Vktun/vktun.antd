using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A vertical timeline of <see cref="TimelineItem"/> entries with an optional
/// pending tail node. Alternate and Right modes are not styled yet.
/// </summary>
public class Timeline : ItemsControl
{
    public static readonly StyledProperty<AntdTimelineMode> ModeProperty =
        AntdProperty.Register<Timeline, AntdTimelineMode>(nameof(Mode), AntdTimelineMode.Left);

    public static readonly StyledProperty<object?> PendingProperty =
        AntdProperty.Register<Timeline, object?>(nameof(Pending));

    private INotifyCollectionChanged? _observedItems;

    public AntdTimelineMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the content of the pending (in-progress) tail node;
    /// null hides the tail.
    /// </summary>
    public object? Pending
    {
        get => GetValue(PendingProperty);
        set => SetValue(PendingProperty, value);
    }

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

        SyncItems();
    }

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e) => SyncItems();

    private void SyncItems()
    {
        var items = Items.OfType<TimelineItem>().ToList();
        for (var i = 0; i < items.Count; i++)
        {
            items[i].SetCurrentValue(TimelineItem.IsLastProperty, i == items.Count - 1);
        }
    }
}
