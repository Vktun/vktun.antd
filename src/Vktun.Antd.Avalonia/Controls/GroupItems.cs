using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Vktun.Antd.Avalonia;

// Tracks both explicit child controls and generated item containers. Removed/recycled
// containers must not continue to change the selection of their former group.
internal sealed class GroupItems<T> where T : ToggleButton
{
    private readonly ItemsControl _owner;
    private readonly Action<T> _changed;
    private readonly Action _sync;
    private readonly HashSet<T> _direct = new();
    private readonly HashSet<T> _generated = new();
    private readonly HashSet<T> _tracked = new();

    public GroupItems(ItemsControl owner, Action<T> changed, Action sync)
    {
        _owner = owner;
        _changed = changed;
        _sync = sync;
        owner.Items.CollectionChanged += (_, _) => Refresh();
        owner.ContainerPrepared += (_, e) =>
        {
            if (e.Container is T child)
            {
                if (!_direct.Contains(child))
                    _generated.Add(child);
                Track(child);
                _sync();
            }
        };
        owner.ContainerClearing += (_, e) =>
        {
            if (e.Container is T child && _generated.Remove(child) && !_direct.Contains(child))
                Untrack(child);
        };
        Refresh();
    }

    // Property updates can cause container preparation/clearing during synchronization.
    public IEnumerable<T> Children => _tracked.ToArray();

    public static object? Key(T child) => child.Tag ?? child.Content;

    private void Refresh()
    {
        var next = _owner.Items.OfType<T>().ToHashSet();
        foreach (var removed in _direct.Except(next).ToArray())
        {
            if (!_generated.Contains(removed))
                Untrack(removed);
        }

        _direct.Clear();
        foreach (var child in next)
        {
            _direct.Add(child);
            Track(child);
        }

        _sync();
    }

    private void Track(T child)
    {
        if (_tracked.Add(child))
            child.PropertyChanged += OnChildPropertyChanged;
    }

    private void Untrack(T child)
    {
        if (_tracked.Remove(child))
            child.PropertyChanged -= OnChildPropertyChanged;
    }

    private void OnChildPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not T child)
            return;
        if (e.Property == ToggleButton.IsCheckedProperty)
            _changed(child);
        else if (e.Property == Control.TagProperty || e.Property == ContentControl.ContentProperty)
            _sync();
    }
}
