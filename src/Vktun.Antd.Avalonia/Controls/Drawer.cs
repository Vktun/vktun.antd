using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A drawer panel that slides over its layout container from a configurable
/// edge. Place it as the last child of its parent panel so it covers the
/// sibling content while open.
/// </summary>
public class Drawer : ContentControl
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Drawer, bool>(nameof(IsOpen), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<AntdDrawerPlacement> PlacementProperty =
        AntdProperty.Register<Drawer, AntdDrawerPlacement>(nameof(Placement), AntdDrawerPlacement.Right);

    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Drawer, object?>(nameof(Title));

    public static readonly StyledProperty<double> PanelWidthProperty =
        AntdProperty.Register<Drawer, double>(nameof(PanelWidth), 378d);

    public static readonly StyledProperty<double> PanelHeightProperty =
        AntdProperty.Register<Drawer, double>(nameof(PanelHeight), 378d);

    public static readonly StyledProperty<bool> ShowMaskProperty =
        AntdProperty.Register<Drawer, bool>(nameof(ShowMask), true);

    public static readonly StyledProperty<bool> MaskClosableProperty =
        AntdProperty.Register<Drawer, bool>(nameof(MaskClosable), true);

    private Border? _mask;

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public AntdDrawerPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the panel size used for left/right placements.
    /// </summary>
    public double PanelWidth
    {
        get => GetValue(PanelWidthProperty);
        set => SetValue(PanelWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the panel size used for top/bottom placements.
    /// </summary>
    public double PanelHeight
    {
        get => GetValue(PanelHeightProperty);
        set => SetValue(PanelHeightProperty, value);
    }

    public bool ShowMask
    {
        get => GetValue(ShowMaskProperty);
        set => SetValue(ShowMaskProperty, value);
    }

    public bool MaskClosable
    {
        get => GetValue(MaskClosableProperty);
        set => SetValue(MaskClosableProperty, value);
    }

    /// <summary>
    /// Opens the drawer.
    /// </summary>
    public void Open() => SetCurrentValue(IsOpenProperty, true);

    /// <summary>
    /// Closes the drawer.
    /// </summary>
    public void Close() => SetCurrentValue(IsOpenProperty, false);

    /// <summary>
    /// Toggles between the open and closed states.
    /// </summary>
    public void Toggle() => SetCurrentValue(IsOpenProperty, !IsOpen);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_mask is not null)
        {
            _mask.PointerPressed -= OnMaskPressed;
        }

        _mask = e.NameScope.Find<Border>("PART_Mask");

        if (_mask is not null)
        {
            _mask.PointerPressed += OnMaskPressed;
        }
    }

    private void OnMaskPressed(object? sender, PointerPressedEventArgs e)
    {
        if (MaskClosable)
        {
            e.Handled = true;
            Close();
        }
    }
}
