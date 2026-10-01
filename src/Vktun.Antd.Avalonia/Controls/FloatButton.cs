using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A floating action button. With <see cref="IsGlobal"/> it moves itself into
/// the <see cref="OverlayHost"/> floating layer of its topmost ancestor panel,
/// pinned to a window edge, and restores its original parent when disabled or
/// detached.
/// </summary>
public class FloatButton : Button
{
    public static readonly StyledProperty<AntdFloatButtonShape> ShapeProperty =
        AntdProperty.Register<FloatButton, AntdFloatButtonShape>(nameof(Shape), AntdFloatButtonShape.Circle);

    public static readonly StyledProperty<AntdFloatButtonPlacement> PlacementProperty =
        AntdProperty.Register<FloatButton, AntdFloatButtonPlacement>(nameof(Placement), AntdFloatButtonPlacement.BottomRight);

    public static readonly StyledProperty<bool> IsGlobalProperty =
        AntdProperty.Register<FloatButton, bool>(nameof(IsGlobal));

    public static readonly StyledProperty<Thickness> GlobalMarginProperty =
        AntdProperty.Register<FloatButton, Thickness>(nameof(GlobalMargin), new Thickness(24));

    private Panel? _originalParent;
    private int _originalIndex;
    private OverlayHost? _host;

    public AntdFloatButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    public AntdFloatButtonPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public bool IsGlobal
    {
        get => GetValue(IsGlobalProperty);
        set => SetValue(IsGlobalProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin from the window edge while hosted globally.
    /// </summary>
    public Thickness GlobalMargin
    {
        get => GetValue(GlobalMarginProperty);
        set => SetValue(GlobalMarginProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (IsGlobal)
        {
            AttachToOverlay();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        RestoreFromOverlay();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == IsGlobalProperty:
                if (GetValue(IsGlobalProperty) && Parent is not null)
                {
                    AttachToOverlay();
                }
                else
                {
                    RestoreFromOverlay();
                }

                break;
            case var p when (p == PlacementProperty || p == GlobalMarginProperty) && _host is not null:
                _host.UpdateFloatButton(this);
                break;
        }
    }

    private void AttachToOverlay()
    {
        if (_host is not null)
        {
            return;
        }

        // The overlay host attaches to the topmost ancestor panel (usually the
        // window content root); without one there is nothing to float above.
        var rootPanel = this.GetVisualAncestors().OfType<Panel>().LastOrDefault()
            ?? this.GetVisualRoot() as Panel;
        if (rootPanel is null)
        {
            return;
        }

        if (Parent is Panel original)
        {
            _originalParent = original;
            _originalIndex = original.Children.IndexOf(this);
        }

        _host = OverlayHost.Attach(rootPanel);
        _host.AddFloatButton(this);
    }

    private void RestoreFromOverlay()
    {
        if (_host is null)
        {
            return;
        }

        _host.RemoveFloatButton(this);
        _host = null;

        if (_originalParent is { } parent)
        {
            var index = System.Math.Clamp(_originalIndex, 0, parent.Children.Count);
            if (!parent.Children.Contains(this))
            {
                parent.Children.Insert(index, this);
            }

            _originalParent = null;
        }
    }
}
