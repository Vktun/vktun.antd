using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Composes a Table with query, toolbar, column visibility and paging surfaces.
/// Data retrieval, filtering, sorting and export remain application responsibilities.
/// Supply an existing Table as Content to preserve its column and binding APIs.
/// </summary>
public class ProTable : HeaderedContentControl
{
    static ProTable()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ProTable),
            new FrameworkPropertyMetadata(typeof(ProTable)));
    }

    /// <summary>Identifies the <see cref="QueryContent"/> dependency property.</summary>
    public static readonly DependencyProperty QueryContentProperty =
        DependencyProperty.Register(nameof(QueryContent), typeof(object), typeof(ProTable),
            new PropertyMetadata(null));

    /// <summary>Optional query form content.</summary>
    public object? QueryContent
    {
        get => (object?)GetValue(QueryContentProperty);
        set => SetValue(QueryContentProperty, value);
    }

    /// <summary>Identifies the <see cref="ToolbarContent"/> dependency property.</summary>
    public static readonly DependencyProperty ToolbarContentProperty =
        DependencyProperty.Register(nameof(ToolbarContent), typeof(object), typeof(ProTable),
            new PropertyMetadata(null));

    /// <summary>Optional business actions and toolbar content.</summary>
    public object? ToolbarContent
    {
        get => (object?)GetValue(ToolbarContentProperty);
        set => SetValue(ToolbarContentProperty, value);
    }

    /// <summary>Identifies the <see cref="SearchCommand"/> dependency property.</summary>
    public static readonly DependencyProperty SearchCommandProperty =
        DependencyProperty.Register(nameof(SearchCommand), typeof(ICommand), typeof(ProTable),
            new PropertyMetadata(null));

    /// <summary>Command for applying query criteria.</summary>
    public ICommand? SearchCommand
    {
        get => (ICommand?)GetValue(SearchCommandProperty);
        set => SetValue(SearchCommandProperty, value);
    }

    /// <summary>Identifies the <see cref="ResetCommand"/> dependency property.</summary>
    public static readonly DependencyProperty ResetCommandProperty =
        DependencyProperty.Register(nameof(ResetCommand), typeof(ICommand), typeof(ProTable),
            new PropertyMetadata(null));

    /// <summary>Command for resetting query criteria.</summary>
    public ICommand? ResetCommand
    {
        get => (ICommand?)GetValue(ResetCommandProperty);
        set => SetValue(ResetCommandProperty, value);
    }

    /// <summary>Identifies the <see cref="RefreshCommand"/> dependency property.</summary>
    public static readonly DependencyProperty RefreshCommandProperty =
        DependencyProperty.Register(nameof(RefreshCommand), typeof(ICommand), typeof(ProTable),
            new PropertyMetadata(null));

    /// <summary>Command for reloading the current page.</summary>
    public ICommand? RefreshCommand
    {
        get => (ICommand?)GetValue(RefreshCommandProperty);
        set => SetValue(RefreshCommandProperty, value);
    }

    /// <summary>Identifies the <see cref="ExportCommand"/> dependency property.</summary>
    public static readonly DependencyProperty ExportCommandProperty =
        DependencyProperty.Register(nameof(ExportCommand), typeof(ICommand), typeof(ProTable),
            new PropertyMetadata(null));

    /// <summary>Optional export command supplied by the application.</summary>
    public ICommand? ExportCommand
    {
        get => (ICommand?)GetValue(ExportCommandProperty);
        set => SetValue(ExportCommandProperty, value);
    }

    /// <summary>Identifies the <see cref="Total"/> dependency property.</summary>
    public static readonly DependencyProperty TotalProperty =
        DependencyProperty.Register(nameof(Total), typeof(int), typeof(ProTable),
            new FrameworkPropertyMetadata(0, null, CoerceNonNegative));

    /// <summary>Total result count supplied by the application.</summary>
    public int Total
    {
        get => (int)GetValue(TotalProperty);
        set => SetValue(TotalProperty, value);
    }

    /// <summary>Identifies the <see cref="CurrentPage"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPageProperty =
        DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(ProTable),
            new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoercePositive));

    /// <summary>Current one-based page number.</summary>
    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    /// <summary>Identifies the <see cref="PageSize"/> dependency property.</summary>
    public static readonly DependencyProperty PageSizeProperty =
        DependencyProperty.Register(nameof(PageSize), typeof(int), typeof(ProTable),
            new FrameworkPropertyMetadata(10, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoercePositive));

    /// <summary>Number of results per page.</summary>
    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>Identifies the <see cref="ShowPagination"/> dependency property.</summary>
    public static readonly DependencyProperty ShowPaginationProperty =
        DependencyProperty.Register(nameof(ShowPagination), typeof(bool), typeof(ProTable),
            new PropertyMetadata(true));

    /// <summary>Whether to display pagination.</summary>
    public bool ShowPagination
    {
        get => (bool)GetValue(ShowPaginationProperty);
        set => SetValue(ShowPaginationProperty, value);
    }

    /// <summary>Identifies the <see cref="ShowColumnSettings"/> dependency property.</summary>
    public static readonly DependencyProperty ShowColumnSettingsProperty =
        DependencyProperty.Register(nameof(ShowColumnSettings), typeof(bool), typeof(ProTable),
            new PropertyMetadata(true));

    /// <summary>Whether to offer column visibility settings.</summary>
    public bool ShowColumnSettings
    {
        get => (bool)GetValue(ShowColumnSettingsProperty);
        set => SetValue(ShowColumnSettingsProperty, value);
    }

    private static object CoercePositive(DependencyObject owner, object value) => Math.Max(1, (int)value);
    private static object CoerceNonNegative(DependencyObject owner, object value) => Math.Max(0, (int)value);
}
