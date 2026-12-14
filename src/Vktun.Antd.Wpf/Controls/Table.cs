using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Represents a table column definition.
/// </summary>
public class TableColumn : DependencyObject
{
    /// <summary>
    /// Gets or sets the column title.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Title"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(TableColumn),
            new PropertyMetadata(string.Empty));

    /// <summary>
    /// Gets or sets the data field name.
    /// </summary>
    public string DataIndex
    {
        get => (string)GetValue(DataIndexProperty);
        set => SetValue(DataIndexProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="DataIndex"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty DataIndexProperty =
        DependencyProperty.Register(nameof(DataIndex), typeof(string), typeof(TableColumn),
            new PropertyMetadata(string.Empty));

    /// <summary>
    /// Gets or sets the column width.
    /// </summary>
    public DataGridLength Width
    {
        get => (DataGridLength)GetValue(WidthProperty);
        set => SetValue(WidthProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Width"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty WidthProperty =
        DependencyProperty.Register(nameof(Width), typeof(DataGridLength), typeof(TableColumn),
            new PropertyMetadata(DataGridLength.Auto));

    /// <summary>
    /// Gets or sets whether the column is sortable.
    /// </summary>
    public bool Sortable
    {
        get => (bool)GetValue(SortableProperty);
        set => SetValue(SortableProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Sortable"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SortableProperty =
        DependencyProperty.Register(nameof(Sortable), typeof(bool), typeof(TableColumn),
            new PropertyMetadata(false));
}

/// <summary>
/// Represents a table component with Ant Design styling.
/// </summary>
public class Table : DataGrid
{
    private AdornerLayer? _stateLayer;
    private TableStateAdorner? _stateAdorner;

    static Table()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Table), new FrameworkPropertyMetadata(typeof(Table)));
        // Default metadata preserves behavior without imposing local values
        // that would override styles, bindings and Bordered triggers.
        AutoGenerateColumnsProperty.OverrideMetadata(typeof(Table), new FrameworkPropertyMetadata(false));
        IsReadOnlyProperty.OverrideMetadata(typeof(Table), new FrameworkPropertyMetadata(true));
        HeadersVisibilityProperty.OverrideMetadata(typeof(Table), new FrameworkPropertyMetadata(DataGridHeadersVisibility.Column));
        GridLinesVisibilityProperty.OverrideMetadata(typeof(Table), new FrameworkPropertyMetadata(DataGridGridLinesVisibility.None));
        BorderThicknessProperty.OverrideMetadata(typeof(Table), new FrameworkPropertyMetadata(new Thickness(0)));
    }

    /// <summary>Initializes the table state lifecycle.</summary>
    public Table()
    {
        Loaded += (_, _) => UpdateStateOverlay();
        Unloaded += (_, _) => RemoveStateOverlay();
        IsVisibleChanged += (_, _) => UpdateStateOverlay();
    }

    /// <summary>
    /// Gets or sets the table size.
    /// </summary>
    public AntdTableSize TableSize
    {
        get => (AntdTableSize)GetValue(TableSizeProperty);
        set => SetValue(TableSizeProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="TableSize"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TableSizeProperty =
        DependencyProperty.Register(nameof(TableSize), typeof(AntdTableSize), typeof(Table),
            new PropertyMetadata(AntdTableSize.Middle));

    /// <summary>
    /// Gets or sets whether the table has borders.
    /// </summary>
    public bool Bordered
    {
        get => (bool)GetValue(BorderedProperty);
        set => SetValue(BorderedProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Bordered"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty BorderedProperty =
        DependencyProperty.Register(nameof(Bordered), typeof(bool), typeof(Table),
            new PropertyMetadata(false));

    /// <summary>
    /// Gets or sets the loading state.
    /// </summary>
    public bool Loading
    {
        get => (bool)GetValue(LoadingProperty);
        set => SetValue(LoadingProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Loading"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LoadingProperty =
        DependencyProperty.Register(nameof(Loading), typeof(bool), typeof(Table),
            new PropertyMetadata(false));

    /// <summary>Identifies the <see cref="ShowEmptyState"/> dependency property.</summary>
    public static readonly DependencyProperty ShowEmptyStateProperty =
        DependencyProperty.Register(nameof(ShowEmptyState), typeof(bool), typeof(Table), new PropertyMetadata(true));

    /// <summary>Gets or sets whether empty data displays a message.</summary>
    public bool ShowEmptyState
    {
        get => (bool)GetValue(ShowEmptyStateProperty);
        set => SetValue(ShowEmptyStateProperty, value);
    }

    /// <summary>Identifies the <see cref="EmptyText"/> dependency property.</summary>
    public static readonly DependencyProperty EmptyTextProperty =
        DependencyProperty.Register(nameof(EmptyText), typeof(string), typeof(Table), new PropertyMetadata("暂无数据"));

    /// <summary>Gets or sets the empty-data message.</summary>
    public string EmptyText
    {
        get => (string)GetValue(EmptyTextProperty);
        set => SetValue(EmptyTextProperty, value);
    }

    /// <summary>Identifies the <see cref="LoadingText"/> dependency property.</summary>
    public static readonly DependencyProperty LoadingTextProperty =
        DependencyProperty.Register(nameof(LoadingText), typeof(string), typeof(Table), new PropertyMetadata("正在加载…"));

    /// <summary>Gets or sets the loading message.</summary>
    public string LoadingText
    {
        get => (string)GetValue(LoadingTextProperty);
        set => SetValue(LoadingTextProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == LoadingProperty || e.Property == HasItemsProperty || e.Property == ShowEmptyStateProperty)
            UpdateStateOverlay();
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStateOverlay();
    }

    private void UpdateStateOverlay()
    {
        if (!IsLoaded || !IsVisible || (!Loading && (!ShowEmptyState || HasItems)))
        {
            RemoveStateOverlay();
            return;
        }

        var layer = AdornerLayer.GetAdornerLayer(this);
        if (layer is null)
        {
            RemoveStateOverlay();
            return;
        }

        if (_stateAdorner is null || !ReferenceEquals(layer, _stateLayer))
        {
            RemoveStateOverlay();
            if (TryFindResource("Antd.Table.StateOverlay") is not Style style)
                return;

            _stateAdorner = new TableStateAdorner(this, style);
            _stateLayer = layer;
            layer.Add(_stateAdorner);
        }

        _stateAdorner.IsHitTestVisible = Loading;
    }

    private void RemoveStateOverlay()
    {
        if (_stateAdorner is not null)
            _stateLayer?.Remove(_stateAdorner);
        _stateAdorner = null;
        _stateLayer = null;
    }
}
