using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf;

/// <summary>Groups visible property entries by category.</summary>
public sealed record PropertyGridGroup(string Name, IReadOnlyList<PropertyGridEntry> Entries);

/// <summary>
/// Displays and edits a selected object's browsable scalar properties.
/// Writes occur on editor commit; this is not a transactional configuration editor.
/// </summary>
public class PropertyGrid : Control
{
    private IReadOnlyList<PropertyGridEntry> _entries = Array.Empty<PropertyGridEntry>();

    static PropertyGrid()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyGrid),
            new FrameworkPropertyMetadata(typeof(PropertyGrid)));
    }

    /// <summary>Identifies the object to inspect.</summary>
    public static readonly DependencyProperty SelectedObjectProperty =
        DependencyProperty.Register(nameof(SelectedObject), typeof(object), typeof(PropertyGrid),
            new PropertyMetadata(null, OnRebuild));

    /// <summary>Gets or sets the object being inspected.</summary>
    public object? SelectedObject
    {
        get => GetValue(SelectedObjectProperty);
        set => SetValue(SelectedObjectProperty, value);
    }

    /// <summary>Identifies the filter text.</summary>
    public static readonly DependencyProperty SearchTextProperty =
        DependencyProperty.Register(nameof(SearchText), typeof(string), typeof(PropertyGrid),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnFilter));

    /// <summary>Gets or sets the search query.</summary>
    public string SearchText
    {
        get => (string?)GetValue(SearchTextProperty) ?? string.Empty;
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Identifies the search bar visibility.</summary>
    public static readonly DependencyProperty ShowSearchProperty =
        DependencyProperty.Register(nameof(ShowSearch), typeof(bool), typeof(PropertyGrid), new PropertyMetadata(true));

    /// <summary>Gets or sets whether to show the search bar.</summary>
    public bool ShowSearch
    {
        get => (bool)GetValue(ShowSearchProperty);
        set => SetValue(ShowSearchProperty, value);
    }

    /// <summary>Identifies the read-only mode.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(PropertyGrid),
            new PropertyMetadata(false, OnRebuild));

    /// <summary>Gets or sets whether all properties are read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Identifies the property editor template selector.</summary>
    public static readonly DependencyProperty EditorTemplateSelectorProperty =
        DependencyProperty.Register(nameof(EditorTemplateSelector), typeof(DataTemplateSelector), typeof(PropertyGrid),
            new PropertyMetadata(null));

    /// <summary>Gets or sets a selector for custom property editors.</summary>
    public DataTemplateSelector? EditorTemplateSelector
    {
        get => (DataTemplateSelector?)GetValue(EditorTemplateSelectorProperty);
        set => SetValue(EditorTemplateSelectorProperty, value);
    }

    private static readonly DependencyPropertyKey GroupsPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(Groups), typeof(IReadOnlyList<PropertyGridGroup>), typeof(PropertyGrid),
            new PropertyMetadata(Array.Empty<PropertyGridGroup>()));

    /// <summary>Identifies the read-only visible group collection.</summary>
    public static readonly DependencyProperty GroupsProperty = GroupsPropertyKey.DependencyProperty;

    /// <summary>Gets the currently visible groups.</summary>
    public IReadOnlyList<PropertyGridGroup> Groups => (IReadOnlyList<PropertyGridGroup>)GetValue(GroupsProperty);

    private static readonly DependencyPropertyKey HasErrorsPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasErrors), typeof(bool), typeof(PropertyGrid), new PropertyMetadata(false));

    /// <summary>Identifies whether any discovered entry has an error.</summary>
    public static readonly DependencyProperty HasErrorsProperty = HasErrorsPropertyKey.DependencyProperty;

    /// <summary>Gets whether any entry, including a filtered-out entry, has an error.</summary>
    public bool HasErrors => (bool)GetValue(HasErrorsProperty);

    /// <summary>Gets all discovered entries, including entries hidden by search.</summary>
    public IReadOnlyList<PropertyGridEntry> Entries => _entries;

    /// <summary>Refreshes values from the object and discards invalid pending text.</summary>
    public void Refresh()
    {
        foreach (var entry in _entries)
            entry.Refresh();
        UpdateErrors();
    }

    private static void OnRebuild(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PropertyGrid)d).Rebuild();
    private static void OnFilter(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PropertyGrid)d).Filter();

    private void Rebuild()
    {
        foreach (var entry in _entries)
            entry.PropertyChanged -= OnEntryChanged;

        _entries = SelectedObject is { } owner
            ? TypeDescriptor.GetProperties(owner).Cast<PropertyDescriptor>()
                .Where(p => p.IsBrowsable && p.Attributes[typeof(PasswordPropertyTextAttribute)] is not PasswordPropertyTextAttribute { Password: true })
                .Select(p => new PropertyGridEntry(owner, p, IsReadOnly))
                .OrderBy(p => p.Category, StringComparer.CurrentCulture)
                .ThenBy(p => p.DisplayName, StringComparer.CurrentCulture)
                .ToArray()
            : Array.Empty<PropertyGridEntry>();

        foreach (var entry in _entries)
            entry.PropertyChanged += OnEntryChanged;

        Filter();
        UpdateErrors();
    }

    private void Filter()
    {
        var text = SearchText.Trim();
        var visible = _entries.Where(p => text.Length == 0 ||
            p.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
            p.DisplayName.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
            p.Category.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
            p.Description.Contains(text, StringComparison.CurrentCultureIgnoreCase));

        SetValue(GroupsPropertyKey, visible.GroupBy(p => p.Category)
            .Select(g => new PropertyGridGroup(g.Key, g.ToArray())).ToArray());
    }

    private void OnEntryChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PropertyGridEntry.HasError))
            UpdateErrors();
    }

    private void UpdateErrors() => SetValue(HasErrorsPropertyKey, _entries.Any(p => p.HasError));
}

/// <summary>Selects a built-in editor from property metadata.</summary>
public class PropertyGridEditorTemplateSelector : DataTemplateSelector
{
    /// <summary>Gets or sets the text editor template.</summary>
    public DataTemplate? TextTemplate { get; set; }

    /// <summary>Gets or sets the Boolean editor template.</summary>
    public DataTemplate? BooleanTemplate { get; set; }

    /// <summary>Gets or sets the enumeration editor template.</summary>
    public DataTemplate? EnumTemplate { get; set; }

    /// <summary>Gets or sets the read-only editor template.</summary>
    public DataTemplate? ReadOnlyTemplate { get; set; }

    /// <inheritdoc />
    public override DataTemplate? SelectTemplate(object item, DependencyObject container) =>
        item is PropertyGridEntry entry ? entry.EditorKind switch
        {
            PropertyGridEditorKind.Text => TextTemplate,
            PropertyGridEditorKind.Boolean => BooleanTemplate,
            PropertyGridEditorKind.Enum => EnumTemplate,
            _ => ReadOnlyTemplate,
        } : base.SelectTemplate(item, container);
}
