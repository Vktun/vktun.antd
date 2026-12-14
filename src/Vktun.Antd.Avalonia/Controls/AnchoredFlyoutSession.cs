using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>Owns a native flyout and reports actual visibility transitions once per open cycle.</summary>
internal sealed class AnchoredFlyoutSession(
    Control owner, Func<Flyout> factory, Action<bool> visibilityChanged)
{
    private Flyout? _flyout;
    private bool _visible;
    private bool _releasing;

    public bool IsVisible => _visible;
    public Flyout? Current => _flyout;

    public bool Show()
    {
        if (_releasing || !owner.IsEffectivelyEnabled || owner.GetVisualRoot() is null)
            return false;

        if (_flyout is null)
        {
            _flyout = factory();
            _flyout.Opened += Opened;
            _flyout.Closed += Closed;
        }
        if (!_flyout.IsOpen)
            _flyout.ShowAt(owner);
        return _flyout?.IsOpen == true;
    }

    public void Hide() => _flyout?.Hide();

    public void Release()
    {
        if (_releasing) return;
        _releasing = true;
        try
        {
            var flyout = _flyout;
            if (flyout is null) return;
            flyout.Hide();
            flyout.Opened -= Opened;
            flyout.Closed -= Closed;
            flyout.Content = null;
            _flyout = null;
            Publish(false);
        }
        finally { _releasing = false; }
    }

    private void Opened(object? sender, EventArgs args) => Publish(true);
    private void Closed(object? sender, EventArgs args) => Publish(false);

    private void Publish(bool visible)
    {
        if (_visible == visible) return;
        _visible = visible;
        visibilityChanged(visible);
    }
}
