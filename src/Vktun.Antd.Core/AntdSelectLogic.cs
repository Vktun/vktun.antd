using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Vktun.Antd;

/// <summary>Framework-independent selection and local filtering rules for desktop pickers.</summary>
public static class AntdSelectLogic
{
    /// <summary>Reads a dotted property path; a missing segment resolves to null.</summary>
    public static object? ReadPath(object? item, string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return item;
        foreach (var segment in path.Split('.'))
        {
            if (item is null) return null;
            item = TypeDescriptor.GetProperties(item).Find(segment, false)?.GetValue(item);
        }
        return item;
    }

    /// <summary>Converts an option's display member using the supplied or current culture.</summary>
    public static string DisplayText(object? item, string? path, CultureInfo? culture = null) =>
        Convert.ToString(ReadPath(item, path), culture ?? CultureInfo.CurrentCulture) ?? string.Empty;

    /// <summary>Checks the optional boolean disabled member.</summary>
    public static bool IsDisabled(object? item, string? path) =>
        !string.IsNullOrWhiteSpace(path) && ReadPath(item, path) is true;

    /// <summary>Produces a filtered, ordered snapshot. Remote filtering bypasses the local query.</summary>
    public static IReadOnlyList<object> Filter(IEnumerable? source, string? query, bool filterLocally, string? displayPath)
    {
        var text = query?.Trim() ?? string.Empty;
        return Array.AsReadOnly((source?.Cast<object?>().OfType<object>() ?? Enumerable.Empty<object>())
            .Where(item => !filterLocally || text.Length == 0 ||
                DisplayText(item, displayPath).Contains(text, StringComparison.CurrentCultureIgnoreCase)).ToArray());
    }

    /// <summary>Creates an ordered, distinct selection snapshot, independent of the option source.</summary>
    public static IReadOnlyList<object> Snapshot(bool multiple, object? selectedItem, IEnumerable? selectedItems) =>
        Array.AsReadOnly(multiple
            ? selectedItems?.Cast<object?>().OfType<object>().Distinct().ToArray() ?? Array.Empty<object>()
            : selectedItem is null ? Array.Empty<object>() : new[] { selectedItem });

    /// <summary>Resolves a candidate to the actual source item and rejects disabled or unavailable options.</summary>
    public static bool TryResolveOption(IEnumerable? source, object? candidate, string? disabledPath, out object? option)
    {
        option = null;
        if (candidate is null || source is null) return false;
        foreach (var item in source)
        {
            if (item is null || !Equals(item, candidate)) continue;
            if (IsDisabled(item, disabledPath)) return false;
            option = item;
            return true;
        }
        return false;
    }

    /// <summary>Toggles a value in a writable collection, preserving its type and notifications.</summary>
    public static void Toggle(IList values, object item)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(item);
        if (values.Contains(item)) Remove(values, item);
        else values.Add(item);
    }

    /// <summary>Removes every occurrence of the value, including duplicate selections.</summary>
    public static void Remove(IList values, object item)
    {
        ArgumentNullException.ThrowIfNull(values);
        while (values.Contains(item)) values.Remove(item);
    }

    /// <summary>Returns a new ordered selection after a toggle, without modifying the source collection.</summary>
    public static object[] ToggleSnapshot(IEnumerable? values, object item)
    {
        var result = Snapshot(true, null, values).ToList();
        Toggle(result, item);
        return result.ToArray();
    }
}
