using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A small confirmation bubble shown over its content when pressed.
/// </summary>
public class Popconfirm : ContentControl
{
    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Popconfirm, object?>(nameof(Title));

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Popconfirm, bool>(nameof(IsOpen), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string> OkTextProperty =
        AntdProperty.Register<Popconfirm, string>(nameof(OkText), "OK");

    public static readonly StyledProperty<string> CancelTextProperty =
        AntdProperty.Register<Popconfirm, string>(nameof(CancelText), "Cancel");

    public static readonly StyledProperty<global::Avalonia.Controls.PlacementMode> PlacementProperty =
        AntdProperty.Register<Popconfirm, global::Avalonia.Controls.PlacementMode>(nameof(Placement), global::Avalonia.Controls.PlacementMode.Top);

    /// <summary>
    /// Occurs when the confirm action is chosen.
    /// </summary>
    public event EventHandler? Confirm;

    /// <summary>
    /// Occurs when the cancel action is chosen or the popup is dismissed.
    /// </summary>
    public event EventHandler? Cancel;

    private Flyout? _flyout;

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public string OkText
    {
        get => GetValue(OkTextProperty);
        set => SetValue(OkTextProperty, value);
    }

    public string CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public global::Avalonia.Controls.PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Opens the confirmation popup.
    /// </summary>
    public void Open()
    {
        if (IsOpen || this.GetVisualRoot() is null)
        {
            return;
        }

        EnsureFlyout().ShowAt(this);
        SetCurrentValue(IsOpenProperty, true);
    }

    /// <summary>
    /// Closes the confirmation popup without raising an event.
    /// </summary>
    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        _flyout?.Hide();
    }

    /// <summary>
    /// Raises <see cref="Confirm"/> and closes the popup.
    /// </summary>
    public void RaiseConfirm()
    {
        Close();
        Confirm?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Raises <see cref="Cancel"/> and closes the popup.
    /// </summary>
    public void RaiseCancel()
    {
        Close();
        Cancel?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        if (_flyout?.IsOpen == true)
        {
            _flyout.Hide();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == TitleProperty || p == OkTextProperty || p == CancelTextProperty:
                if (_flyout is not null)
                {
                    _flyout.Content = BuildPopupContent();
                }

                break;
            case var p when p == PlacementProperty && _flyout is not null:
                _flyout.Placement = Placement;
                break;
        }
    }

    private Flyout EnsureFlyout()
    {
        if (_flyout is not null)
        {
            return _flyout;
        }

        _flyout = new Flyout
        {
            Content = BuildPopupContent(),
            Placement = Placement,
            ShowMode = FlyoutShowMode.Standard,
        };
        _flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        _flyout.Closed += (_, _) =>
        {
            SetCurrentValue(IsOpenProperty, false);
        };
        return _flyout;
    }

    private Control BuildPopupContent()
    {
        var cancelButton = new Button { Content = CancelText, MinWidth = 72, MinHeight = 28 };
        cancelButton.Click += (_, _) => RaiseCancel();

        var okButton = new Button { Content = OkText, MinWidth = 72, MinHeight = 28, Type = AntdButtonType.Primary };
        okButton.Click += (_, _) => RaiseConfirm();

        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children =
            {
                cancelButton,
                okButton,
            },
        };

        var title = new TextBlock
        {
            Text = Title?.ToString() ?? string.Empty,
            TextWrapping = TextWrapping.Wrap,
        };
        title.Bind(TextBlock.ForegroundProperty, new global::Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension(AntdResourceKeys.BrushText));

        var popup = new StackPanel
        {
            Spacing = 12,
            MinWidth = 220,
            Margin = new Thickness(4),
            Children =
            {
                title,
                actions,
            },
        };
        return popup;
    }
}
