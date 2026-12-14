using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>Searchable single or multiple selection with independently committed options.</summary>
[TemplatePart(Name = "PART_Toggle", Type = typeof(Button))]
[TemplatePart(Name = "PART_Clear", Type = typeof(Button))]
[TemplatePart(Name = "PART_Tags", Type = typeof(WrapPanel))]
public class Select : TemplatedControl
{
    /// <summary>Identifies the available options property.</summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<Select, IEnumerable?>(nameof(ItemsSource));

    /// <summary>Gets or sets the available options.</summary>
    public IEnumerable? ItemsSource { get => GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }

    /// <summary>Identifies the single selection property.</summary>
    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<Select, object?>(nameof(SelectedItem), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the single selection.</summary>
    public object? SelectedItem { get => GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }

    /// <summary>Identifies the multiple selection property.</summary>
    public static readonly StyledProperty<IList?> SelectedItemsProperty =
        AvaloniaProperty.Register<Select, IList?>(nameof(SelectedItems), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the multiple selection.</summary>
    public IList? SelectedItems { get => GetValue(SelectedItemsProperty); set => SetValue(SelectedItemsProperty, value); }

    /// <summary>Identifies the multiple-selection flag property.</summary>
    public static readonly StyledProperty<bool> IsMultipleProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(IsMultiple));

    /// <summary>Gets or sets the multiple-selection flag.</summary>
    public bool IsMultiple { get => GetValue(IsMultipleProperty); set => SetValue(IsMultipleProperty, value); }

    /// <summary>Identifies the search query property.</summary>
    public static readonly StyledProperty<string> SearchTextProperty =
        AvaloniaProperty.Register<Select, string>(nameof(SearchText), string.Empty, defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the search query.</summary>
    public string SearchText { get => GetValue(SearchTextProperty); set => SetValue(SearchTextProperty, value); }

    /// <summary>Identifies the local filtering flag property.</summary>
    public static readonly StyledProperty<bool> FilterLocallyProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(FilterLocally), true);

    /// <summary>Gets or sets the local filtering flag.</summary>
    public bool FilterLocally { get => GetValue(FilterLocallyProperty); set => SetValue(FilterLocallyProperty, value); }

    /// <summary>Identifies the search visibility flag property.</summary>
    public static readonly StyledProperty<bool> ShowSearchProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(ShowSearch), true);

    /// <summary>Gets or sets the search visibility flag.</summary>
    public bool ShowSearch { get => GetValue(ShowSearchProperty); set => SetValue(ShowSearchProperty, value); }

    /// <summary>Identifies the display property path property.</summary>
    public static readonly StyledProperty<string> DisplayMemberPathProperty =
        AvaloniaProperty.Register<Select, string>(nameof(DisplayMemberPath), string.Empty);

    /// <summary>Gets or sets the display property path.</summary>
    public string DisplayMemberPath { get => GetValue(DisplayMemberPathProperty); set => SetValue(DisplayMemberPathProperty, value); }

    /// <summary>Identifies the boolean disabled property path property.</summary>
    public static readonly StyledProperty<string> DisabledMemberPathProperty =
        AvaloniaProperty.Register<Select, string>(nameof(DisabledMemberPath), string.Empty);

    /// <summary>Gets or sets the boolean disabled property path.</summary>
    public string DisabledMemberPath { get => GetValue(DisabledMemberPathProperty); set => SetValue(DisabledMemberPathProperty, value); }

    /// <summary>Identifies the option content template property.</summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<Select, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>Gets or sets the option content template.</summary>
    public IDataTemplate? ItemTemplate { get => GetValue(ItemTemplateProperty); set => SetValue(ItemTemplateProperty, value); }

    /// <summary>Identifies the placeholder property.</summary>
    public static readonly StyledProperty<string> PlaceholderProperty =
        AvaloniaProperty.Register<Select, string>(nameof(Placeholder), "Select");

    /// <summary>Gets or sets the placeholder.</summary>
    public string Placeholder { get => GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }

    /// <summary>Identifies the clear action visibility flag property.</summary>
    public static readonly StyledProperty<bool> AllowClearProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(AllowClear), true);

    /// <summary>Gets or sets the clear action visibility flag.</summary>
    public bool AllowClear { get => GetValue(AllowClearProperty); set => SetValue(AllowClearProperty, value); }

    /// <summary>Identifies the loading flag property.</summary>
    public static readonly StyledProperty<bool> LoadingProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(Loading));

    /// <summary>Gets or sets the loading flag.</summary>
    public bool Loading { get => GetValue(LoadingProperty); set => SetValue(LoadingProperty, value); }

    /// <summary>Identifies the drop-down state property.</summary>
    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<Select, bool>(nameof(IsDropDownOpen), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the drop-down state.</summary>
    public bool IsDropDownOpen { get => GetValue(IsDropDownOpenProperty); set => SetValue(IsDropDownOpenProperty, value); }

    /// <summary>Identifies the maximum option-list height property.</summary>
    public static readonly StyledProperty<double> MaxDropDownHeightProperty =
        AvaloniaProperty.Register<Select, double>(nameof(MaxDropDownHeight), 320d, validate: height => double.IsFinite(height) && height > 0);

    /// <summary>Gets or sets the maximum option-list height.</summary>
    public double MaxDropDownHeight { get => GetValue(MaxDropDownHeightProperty); set => SetValue(MaxDropDownHeightProperty, value); }

    /// <summary>Identifies the empty message property.</summary>
    public static readonly StyledProperty<string> EmptyTextProperty =
        AvaloniaProperty.Register<Select, string>(nameof(EmptyText), "No options");

    /// <summary>Gets or sets the empty message.</summary>
    public string EmptyText { get => GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }

    /// <summary>Identifies the semantic status property.</summary>
    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AvaloniaProperty.Register<Select, AntdStatus>(nameof(Status), AntdStatus.None);

    /// <summary>Gets or sets the semantic status.</summary>
    public AntdStatus Status { get => GetValue(StatusProperty); set => SetValue(StatusProperty, value); }

    /// <summary>Identifies the control size property.</summary>
    public static readonly StyledProperty<AntdControlSize> SizeProperty =
        AvaloniaProperty.Register<Select, AntdControlSize>(nameof(Size), AntdControlSize.Middle);

    /// <summary>Gets or sets the control size.</summary>
    public AntdControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }


    /// <summary>Occurs when the committed selection changes.</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>Gets options matching the current query.</summary>
    public IReadOnlyList<object> VisibleItems { get; private set; } = Array.Empty<object>();

    /// <summary>Gets a read-only snapshot of committed selections.</summary>
    public IReadOnlyList<object> CommittedItems { get; private set; } = Array.Empty<object>();

    private Button? _toggle;
    private Button? _clear;
    private WrapPanel? _tags;
    private Flyout? _flyout;
    private Input? _search;
    private StackPanel? _rows;
    private ScrollViewer? _scroll;
    private bool _updatingSearch;
    private bool _updatingSelection;
    private IDisposable? _sourceSubscription;
    private IDisposable? _selectionSubscription;

    /// <summary>Commits an available enabled item; toggles it in multiple mode.</summary>
    public void CommitItem(object? item)
    {
        if (item is null || Loading || !IsEffectivelyEnabled ||
            IsDisabled(item) || !(ItemsSource?.Cast<object?>().Contains(item) ?? false))
            return;

        if (!IsMultiple)
        {
            SetCurrentValue(SelectedItemProperty, item);
            Close();
            _toggle?.Focus();
            return;
        }

        if (CommittedItems.Contains(item))
            RemoveItem(item);
        else
            ChangeMultiple(values => values.Add(item));
    }

    /// <summary>Removes a committed item, even if it is absent from filtered options.</summary>
    public void RemoveItem(object? item)
    {
        if (item is null || Loading || !IsEffectivelyEnabled)
            return;
        if (!IsMultiple)
        {
            if (Equals(item, SelectedItem))
                SetCurrentValue(SelectedItemProperty, null);
            return;
        }

        if (CommittedItems.Contains(item))
            ChangeMultiple(values =>
            {
                while (values.Contains(item))
                    values.Remove(item);
            });
    }

    /// <summary>Clears the active selection while preserving mutable bound collections.</summary>
    public void ClearSelection()
    {
        if (!IsEffectivelyEnabled || Loading)
            return;
        if (IsMultiple)
        {
            if (CommittedItems.Count > 0)
                ChangeMultiple(values => values.Clear());
        }
        else
            SetCurrentValue(SelectedItemProperty, null);
    }

    /// <summary>Requests the popup to open; detached controls defer opening until attached.</summary>
    public void Open()
    {
        if (IsEffectivelyEnabled)
            SetCurrentValue(IsDropDownOpenProperty, true);
    }

    /// <summary>Closes the popup.</summary>
    public void Close() => SetCurrentValue(IsDropDownOpenProperty, false);

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_toggle is not null) _toggle.Click -= ToggleClick;
        if (_clear is not null) _clear.Click -= ClearClick;
        if (_tags is not null) _tags.Children.Clear();
        base.OnApplyTemplate(e);
        _toggle = e.NameScope.Find<Button>("PART_Toggle");
        _clear = e.NameScope.Find<Button>("PART_Clear");
        _tags = e.NameScope.Find<WrapPanel>("PART_Tags");
        if (_toggle is not null) _toggle.Click += ToggleClick;
        if (_clear is not null) _clear.Click += ClearClick;
        RefreshPresentation();
    }

    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (IsDropDownOpen)
            Dispatcher.UIThread.Post(SyncPopup);
    }

    /// <inheritdoc/>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Close();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled && (e.Key == Key.F4 || (e.Key == Key.Down && e.KeyModifiers.HasFlag(KeyModifiers.Alt))))
        {
            if (IsDropDownOpen) Close(); else Open();
            e.Handled = true;
        }
        else if (!e.Handled && e.Key == Key.Escape && IsDropDownOpen)
        {
            Close();
            _toggle?.Focus();
            e.Handled = true;
        }
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var p = change.Property;
        if (p == ItemsSourceProperty)
        {
            _sourceSubscription?.Dispose();
            _sourceSubscription = Observe(ItemsSource as INotifyCollectionChanged, this, static owner => owner.RefreshOptions());
            RefreshOptions();
        }
        else if (p == SearchTextProperty || p == FilterLocallyProperty || p == DisplayMemberPathProperty)
        {
            RefreshOptions();
            RefreshPresentation();
        }
        else if (p == SelectedItemsProperty || p == SelectedItemProperty || p == IsMultipleProperty)
        {
            if (p == SelectedItemsProperty)
            {
                _selectionSubscription?.Dispose();
                _selectionSubscription = Observe(SelectedItems as INotifyCollectionChanged, this,
                    static owner => owner.RefreshSelection());
            }
            if (!_updatingSelection)
                RefreshSelection();
        }
        else if (p == IsDropDownOpenProperty)
            SyncPopup();
        else if (p == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled)
            Close();
        else if (p == AllowClearProperty || p == PlaceholderProperty || p == LoadingProperty ||
                 p == EmptyTextProperty || p == DisabledMemberPathProperty || p == ItemTemplateProperty ||
                 p == ShowSearchProperty || p == MaxDropDownHeightProperty)
        {
            RefreshPresentation();
            RefreshRows();
        }
    }

    private void ChangeMultiple(Action<IList> change)
    {
        _updatingSelection = true;
        try
        {
            var list = SelectedItems;
            if (list is null || list.IsReadOnly || list.IsFixedSize)
            {
                list = new ArrayList(CommittedItems.ToArray());
                change(list);
                SetCurrentValue(SelectedItemsProperty, list);
            }
            else
                change(list);
        }
        finally { _updatingSelection = false; }
        RefreshSelection();
    }

    private void RefreshSelection()
    {
        if (_updatingSelection)
            return;
        var next = IsMultiple
            ? SelectedItems?.Cast<object?>().OfType<object>().Distinct().ToArray() ?? Array.Empty<object>()
            : SelectedItem is { } item ? new[] { item } : Array.Empty<object>();
        bool changed = !CommittedItems.SequenceEqual(next);
        CommittedItems = Array.AsReadOnly(next);
        RefreshPresentation();
        RefreshRows();
        if (changed)
            SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void RefreshOptions()
    {
        var query = SearchText?.Trim() ?? string.Empty;
        VisibleItems = Array.AsReadOnly((ItemsSource?.Cast<object?>().OfType<object>() ?? Enumerable.Empty<object>())
            .Where(item => !FilterLocally || query.Length == 0 ||
                DisplayText(item).Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToArray());
        RefreshRows();
    }

    private string DisplayText(object item) =>
        Convert.ToString(ReadPath(item, DisplayMemberPath), System.Globalization.CultureInfo.CurrentCulture) ?? string.Empty;

    private bool IsDisabled(object item) =>
        !string.IsNullOrWhiteSpace(DisabledMemberPath) && ReadPath(item, DisabledMemberPath) is true;

    private static object? ReadPath(object? item, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return item;
        foreach (var segment in path.Split('.'))
        {
            if (item is null) return null;
            item = TypeDescriptor.GetProperties(item).Find(segment, false)?.GetValue(item);
        }
        return item;
    }

    private void RefreshPresentation()
    {
        if (_toggle is not null)
            _toggle.Content = (CommittedItems.Count == 0 ? Placeholder
                : IsMultiple ? $"{CommittedItems.Count} selected" : DisplayText(CommittedItems[0])) + "  ▾";
        if (_clear is not null)
        {
            _clear.IsVisible = AllowClear && CommittedItems.Count > 0;
            _clear.IsEnabled = !Loading;
        }
        if (_tags is null)
            return;
        _tags.Children.Clear();
        _tags.IsVisible = IsMultiple && CommittedItems.Count > 0;
        if (IsMultiple)
            foreach (var item in CommittedItems)
            {
                var tag = new Button
                {
                    Content = DisplayText(item) + "  ×", Size = AntdControlSize.Small,
                    Margin = new Thickness(0, 0, 4, 4), IsEnabled = !Loading,
                };
                tag.Click += (_, _) => RemoveItem(item);
                _tags.Children.Add(tag);
            }
    }

    private void ToggleClick(object? sender, RoutedEventArgs e)
    {
        if (IsDropDownOpen) Close(); else Open();
    }

    private void ClearClick(object? sender, RoutedEventArgs e) => ClearSelection();

    private void SyncPopup()
    {
        if (!IsDropDownOpen)
        {
            if (_flyout?.IsOpen == true) _flyout.Hide();
            return;
        }
        if (!IsEffectivelyEnabled)
        {
            Close();
            return;
        }
        if (this.GetVisualRoot() is null)
            return;

        var popup = EnsureFlyout();
        if (!popup.IsOpen)
        {
            RefreshRows();
            popup.ShowAt(this);
            if (ShowSearch)
                Dispatcher.UIThread.Post(() => { if (IsDropDownOpen) _search?.Focus(); });
        }
    }

    private Flyout EnsureFlyout()
    {
        if (_flyout is not null)
            return _flyout;
        _search = new Input { Watermark = "Search" };
        _search.TextChanged += (_, _) =>
        {
            if (!_updatingSearch)
                SetCurrentValue(SearchTextProperty, _search.Text ?? string.Empty);
        };
        _rows = new StackPanel { Spacing = 4 };
        _scroll = new ScrollViewer { Content = _rows };
        var content = new StackPanel
        {
            Spacing = 8, MinWidth = 200,
            Children = { _search, _scroll },
        };
        _flyout = new Flyout { Content = content, Placement = PlacementMode.Bottom, ShowMode = FlyoutShowMode.Standard };
        _flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        _flyout.Closed += (_, _) => SetCurrentValue(IsDropDownOpenProperty, false);
        return _flyout;
    }

    private void RefreshRows()
    {
        if (_rows is null || _search is null || _scroll is null)
            return;
        _updatingSearch = true;
        try { _search.Text = SearchText ?? string.Empty; }
        finally { _updatingSearch = false; }
        _search.IsVisible = ShowSearch;
        _scroll.MaxHeight = MaxDropDownHeight;
        _rows.Children.Clear();
        if (Loading || VisibleItems.Count == 0)
        {
            _rows.Children.Add(new TextBlock { Text = Loading ? "Loading…" : EmptyText, Margin = new Thickness(8) });
            return;
        }
        foreach (var item in VisibleItems)
        {
            var marker = new TextBlock
            {
                Text = CommittedItems.Contains(item) ? "✓" : " ",
                Width = 16, VerticalAlignment = VerticalAlignment.Center,
            };
            Control label = ItemTemplate is { } template
                ? new ContentControl { Content = item, ContentTemplate = template }
                : new TextBlock { Text = DisplayText(item), VerticalAlignment = VerticalAlignment.Center };
            var row = new Button
            {
                Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { marker, label } },
                Type = CommittedItems.Contains(item) ? AntdButtonType.Primary : AntdButtonType.Text,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                IsEnabled = !IsDisabled(item),
            };
            row.Click += (_, _) =>
            {
                CommitItem(item);
                if (IsMultiple && ShowSearch)
                    _search.Focus();
            };
            _rows.Children.Add(row);
        }
    }

    // External observable collections may outlive the picker. Use a weak listener
    // and detach immediately when the bound collection is replaced.
    private static IDisposable? Observe(INotifyCollectionChanged? source, Select owner, Action<Select> action)
    {
        if (source is null) return null;
        var weak = new WeakReference<Select>(owner);
        NotifyCollectionChangedEventHandler? handler = null;
        handler = (sender, _) =>
        {
            if (weak.TryGetTarget(out var target)) action(target);
            else if (sender is INotifyCollectionChanged collection) collection.CollectionChanged -= handler;
        };
        source.CollectionChanged += handler;
        return new Subscription(() => source.CollectionChanged -= handler);
    }

    private sealed class Subscription(Action unsubscribe) : IDisposable
    {
        public void Dispose() => unsubscribe();
    }
}
