using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Vktun.Antd.Wpf;

internal sealed class OverlayHost
{
    private readonly StackPanel _messagePanel;
    private readonly StackPanel _notificationRightPanel;
    private readonly StackPanel _notificationLeftPanel;
    private readonly Grid _floatButtonLayer;
    private readonly Grid _modalLayer;
    private readonly Dictionary<FloatButton, ContentControl> _floatButtonHosts = [];
    private readonly Dictionary<Border, Action> _toastCleanup = [];
    internal int ActiveToastCount => _toastCleanup.Count;

    private OverlayHost(
        StackPanel messagePanel,
        StackPanel notificationRightPanel,
        StackPanel notificationLeftPanel,
        Grid floatButtonLayer,
        Grid modalLayer)
    {
        _messagePanel = messagePanel;
        _notificationRightPanel = notificationRightPanel;
        _notificationLeftPanel = notificationLeftPanel;
        _floatButtonLayer = floatButtonLayer;
        _modalLayer = modalLayer;
    }

    public static OverlayHost Attach(Window owner)
    {
        ArgumentNullException.ThrowIfNull(owner);

        if (owner.Content is Grid existingGrid && existingGrid.Tag is OverlayHost existingHost)
        {
            return existingHost;
        }

        var originalContent = owner.Content as UIElement ?? new Grid();
        var root = owner.Content as Grid;
        if (root is null || root.Tag is not OverlayHost)
        {
            root = new Grid();
            owner.Content = null;
            root.Children.Add(originalContent);
            owner.Content = root;
        }

        var passiveOverlay = new Grid
        {
            IsHitTestVisible = false,
        };

        var messagePanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0d, 24d, 0d, 0d),
        };

        var notificationRightPanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0d, 24d, 24d, 0d),
        };

        var notificationLeftPanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(24d, 24d, 0d, 0d),
        };

        var interactiveOverlay = new Grid();

        var floatButtonLayer = new Grid();

        var modalLayer = new Grid
        {
            Visibility = Visibility.Collapsed,
            IsHitTestVisible = false,
        };

        passiveOverlay.Children.Add(messagePanel);
        passiveOverlay.Children.Add(notificationRightPanel);
        passiveOverlay.Children.Add(notificationLeftPanel);

        interactiveOverlay.Children.Add(floatButtonLayer);
        interactiveOverlay.Children.Add(modalLayer);

        root.Children.Add(passiveOverlay);
        root.Children.Add(interactiveOverlay);

        var host = new OverlayHost(messagePanel, notificationRightPanel, notificationLeftPanel, floatButtonLayer, modalLayer);
        root.Tag = host;
        owner.Closed += OnOwnerClosed;
        void OnOwnerClosed(object? sender, EventArgs e)
        {
            owner.Closed -= OnOwnerClosed;
            host.ClearToasts();
        }
        return host;
    }

    public void AddFloatButton(FloatButton button)
    {
        ArgumentNullException.ThrowIfNull(button);

        if (_floatButtonHosts.TryGetValue(button, out var existingHost))
        {
            UpdateFloatButton(button);
            existingHost.Visibility = button.Visibility;
            return;
        }

        var host = new ContentControl
        {
            Content = button,
            Focusable = false,
        };

        _floatButtonHosts.Add(button, host);
        _floatButtonLayer.Children.Add(host);
        UpdateFloatButton(button);
    }

    public void UpdateFloatButton(FloatButton button)
    {
        ArgumentNullException.ThrowIfNull(button);

        if (!_floatButtonHosts.TryGetValue(button, out var host))
        {
            return;
        }

        host.Visibility = button.Visibility;
        host.Margin = button.GlobalMargin;

        switch (button.Placement)
        {
            case AntdFloatButtonPlacement.BottomLeft:
                host.HorizontalAlignment = HorizontalAlignment.Left;
                host.VerticalAlignment = VerticalAlignment.Bottom;
                break;
            case AntdFloatButtonPlacement.TopRight:
                host.HorizontalAlignment = HorizontalAlignment.Right;
                host.VerticalAlignment = VerticalAlignment.Top;
                break;
            case AntdFloatButtonPlacement.TopLeft:
                host.HorizontalAlignment = HorizontalAlignment.Left;
                host.VerticalAlignment = VerticalAlignment.Top;
                break;
            default:
                host.HorizontalAlignment = HorizontalAlignment.Right;
                host.VerticalAlignment = VerticalAlignment.Bottom;
                break;
        }
    }

    public void RemoveFloatButton(FloatButton button)
    {
        ArgumentNullException.ThrowIfNull(button);

        if (!_floatButtonHosts.Remove(button, out var host))
        {
            return;
        }

        _floatButtonLayer.Children.Remove(host);
        host.Content = null;
    }

    public Border ShowMessage(Window owner, string content, MessageKind kind, TimeSpan duration)
    {
        if (duration < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(duration));
        var item = CreateToast(owner, content, kind, width: double.NaN, showTitle: false);
        _messagePanel.Children.Add(item);
        ScheduleRemoval(item, _messagePanel, duration);
        return item;
    }

    public Border ShowNotification(Window owner, NotificationRequest request)
    {
        if (request.Duration < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(request.Duration));
        var text = string.IsNullOrWhiteSpace(request.Description)
            ? request.Title
            : $"{request.Title}{Environment.NewLine}{request.Description}";
        var item = CreateToast(owner, text, request.Kind, width: 384d, showTitle: true);
        var panel = request.Placement == NotificationPlacement.TopLeft ? _notificationLeftPanel : _notificationRightPanel;
        panel.Children.Add(item);
        ScheduleRemoval(item, panel, request.Duration);
        return item;
    }

    public Task<bool?> ShowModalAsync(Window owner, ModalRequest request, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested) return Task.FromResult<bool?>(null);
        var completionSource = new TaskCompletionSource<bool?>(TaskCreationOptions.RunContinuationsAsynchronously);
        Grid? layer = null;
        CancellationTokenRegistration registration = default;
        EventHandler onOwnerClosed = null!;
        var mask = new Border
        {
            Background = owner.TryFindResource(AntdResourceKeys.BrushMask) as Brush ?? new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)),
        };

        var textBrush = owner.TryFindResource(AntdResourceKeys.BrushText) as Brush ?? Brushes.Black;
        var titleText = new TextBlock
        {
            Text = request.Title,
            FontSize = owner.TryFindResource(AntdResourceKeys.FontSizeLarge) is double fontSize ? fontSize : 16d,
            FontWeight = FontWeights.SemiBold,
            Foreground = textBrush,
            Margin = new Thickness(0d, 0d, 0d, 12d),
        };

        var content = request.Content as UIElement ?? new TextBlock
        {
            Text = request.Content?.ToString() ?? string.Empty,
            Foreground = textBrush,
            TextWrapping = TextWrapping.Wrap,
        };

        var footer = new Space
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Gap = 8d,
        };

        StackPanel? contentHost = null;
        void Close(bool? result)
        {
            if (completionSource.Task.IsCompleted)
            {
                return;
            }

            registration.Dispose();
            owner.Closed -= onOwnerClosed;

            if (layer is null)
            {
                completionSource.TrySetResult(result);
                return;
            }

            _modalLayer.Children.Remove(layer);
            contentHost?.Children.Remove(content);
            contentHost = null;
            _modalLayer.Visibility = _modalLayer.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            _modalLayer.IsHitTestVisible = _modalLayer.Children.Count > 0;
            completionSource.TrySetResult(result);
        }

        var cancelButton = new Button
        {
            Content = request.CancelText,
            MinWidth = 88d,
        };
        cancelButton.Click += (_, _) => Close(false);

        var okButton = new Button
        {
            Content = request.OkText,
            MinWidth = 88d,
            Type = AntdButtonType.Primary,
        };
        okButton.Click += (_, _) => Close(true);

        if (request.ShowCancel)
        {
            footer.Children.Add(cancelButton);
        }

        footer.Children.Add(okButton);

        var stack = new StackPanel();
        contentHost = stack;
        stack.Children.Add(titleText);
        stack.Children.Add(content);
        stack.Children.Add(new Border { Height = 20d, Background = Brushes.Transparent });
        stack.Children.Add(footer);

        var card = new Border
        {
            Width = request.Width,
            MaxWidth = request.MaxWidth,
            Background = owner.TryFindResource(AntdResourceKeys.BrushBgElevated) as Brush ?? Brushes.White,
            BorderBrush = owner.TryFindResource(AntdResourceKeys.BrushBorderSecondary) as Brush ?? Brushes.LightGray,
            BorderThickness = new Thickness(1d),
            CornerRadius = owner.TryFindResource(AntdResourceKeys.BorderRadiusMiddle) is CornerRadius radius ? radius : new CornerRadius(8d),
            Padding = new Thickness(24d, 20d, 24d, 20d),
            Effect = owner.TryFindResource(AntdResourceKeys.ShadowModal) as Effect,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = stack,
        };

        layer = new Grid
        {
            IsHitTestVisible = true,
        };
        layer.Children.Add(mask);
        layer.Children.Add(card);

        if (request.MaskClosable)
        {
            mask.MouseLeftButtonDown += (_, _) => Close(null);
        }

        _modalLayer.Children.Add(layer);
        _modalLayer.Visibility = Visibility.Visible;
        _modalLayer.IsHitTestVisible = true;

        // Keep the registration so Close can dispose it; otherwise a long-lived
        // token source would retain the whole window tree via the callback closure.
        onOwnerClosed = (_, _) => Close(null);
        // Subscribe before registering; callbacks must never synchronously wait on the
        // dispatcher while Close disposes the registration on that same dispatcher.
        owner.Closed += onOwnerClosed;
        registration = cancellationToken.Register(() =>
        {
            if (!owner.Dispatcher.HasShutdownStarted && !owner.Dispatcher.HasShutdownFinished)
                owner.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() => Close(null)));
        });

        return completionSource.Task;
    }

    public static OverlayHost? Get(Window owner)
    {
        return owner.Content is Grid grid ? grid.Tag as OverlayHost : null;
    }

    private void ClearToasts()
    {
        foreach (var cleanup in _toastCleanup.Values.ToArray())
            cleanup();
    }

    private void ScheduleRemoval(Border item, Panel panel, TimeSpan duration)
    {
        var timer = new DispatcherTimer { Interval = duration };
        void Cleanup()
        {
            if (!_toastCleanup.Remove(item)) return;
            timer.Stop();
            timer.Tick -= OnTick;
            item.Unloaded -= OnUnloaded;
            panel.Children.Remove(item);
        }
        void OnTick(object? sender, EventArgs e) => Cleanup();
        void OnUnloaded(object sender, RoutedEventArgs e) => Cleanup();

        _toastCleanup.Add(item, Cleanup);
        timer.Tick += OnTick;
        item.Unloaded += OnUnloaded;
        timer.Start();
    }

    private static Border CreateToast(Window owner, string content, MessageKind kind, double width, bool showTitle)
    {
        var accent = kind switch
        {
            MessageKind.Success => owner.TryFindResource(AntdResourceKeys.BrushSuccess) as Brush,
            MessageKind.Warning => owner.TryFindResource(AntdResourceKeys.BrushWarning) as Brush,
            MessageKind.Error => owner.TryFindResource(AntdResourceKeys.BrushError) as Brush,
            _ => owner.TryFindResource(AntdResourceKeys.BrushPrimary) as Brush,
        } ?? Brushes.DodgerBlue;

        var iconData = kind switch
        {
            MessageKind.Success => "M512 64C264.6 64 64 264.6 64 512s200.6 448 448 448 448-200.6 448-448S759.4 64 512 64zm193.5 301.7l-210.6 292a31.8 31.8 0 0 1-51.7 0L318.5 484.9c-3.8-5.3 0-12.7 6.5-12.7h46.9c10.2 0 19.9 4.9 25.9 13.3l71.2 98.8 157.2-218c6-8.3 15.6-13.3 25.9-13.3H699c6.5 0 10.3 7.4 6.5 12.7z",
            MessageKind.Warning => "M512 64C264.6 64 64 264.6 64 512s200.6 448 448 448 448-200.6 448-448S759.4 64 512 64zm-32 232c0-4.4 3.6-8 8-8h48c4.4 0 8 3.6 8 8v272c0 4.4-3.6 8-8 8h-48c-4.4 0-8-3.6-8-8V296zm32 440a48 48 0 1 1 0-96 48 48 0 0 1 0 96z",
            MessageKind.Error => "M512 64C264.6 64 64 264.6 64 512s200.6 448 448 448 448-200.6 448-448S759.4 64 512 64zm165.4 618.2l-66-.3L512 563.4l-99.3 118.4-66.1.3c-4.4 0-8-3.5-8-8 0-1.9.7-3.7 1.9-5.2l130.1-155L340.5 359a8.32 8.32 0 0 1-1.9-5.2c0-4.4 3.6-8 8-8l66.1.3L512 464.6l99.3-118.4 66-.3c4.4 0 8 3.5 8 8 0 1.9-.7 3.7-1.9 5.2L553.5 514l130 155c1.2 1.5 1.9 3.3 1.9 5.2 0 4.4-3.6 8-8 8z",
            _ => "M512 64C264.6 64 64 264.6 64 512s200.6 448 448 448 448-200.6 448-448S759.4 64 512 64zm32 664c0 4.4-3.6 8-8 8h-48c-4.4 0-8-3.6-8-8V456c0-4.4 3.6-8 8-8h48c4.4 0 8 3.6 8 8v272zm-32-384a48 48 0 1 1 0-96 48 48 0 0 1 0 96z",
        };

        var textBrush = owner.TryFindResource(AntdResourceKeys.BrushText) as Brush ?? Brushes.Black;
        var secondaryBrush = owner.TryFindResource(AntdResourceKeys.BrushTextSecondary) as Brush ?? textBrush;
        var baseFontSize = owner.TryFindResource(AntdResourceKeys.FontSizeBase) is double fs ? fs : 14d;
        var largeFontSize = owner.TryFindResource(AntdResourceKeys.FontSizeLarge) is double lfs ? lfs : 16d;
        var radius = owner.TryFindResource(AntdResourceKeys.BorderRadiusMiddle) is CornerRadius r ? r : new CornerRadius(8d);

        var parts = content.Split(Environment.NewLine, StringSplitOptions.None);
        var panel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

        if (showTitle && parts.Length > 1)
        {
            panel.Children.Add(new TextBlock
            {
                Text = parts[0],
                FontSize = largeFontSize,
                FontWeight = FontWeights.SemiBold,
                Foreground = textBrush,
                Margin = new Thickness(0d, 0d, 0d, 6d),
            });

            panel.Children.Add(new TextBlock
            {
                Text = string.Join(Environment.NewLine, parts.Skip(1)),
                FontSize = baseFontSize,
                Foreground = secondaryBrush,
                TextWrapping = TextWrapping.Wrap,
            });
        }
        else
        {
            panel.Children.Add(new TextBlock
            {
                Text = content,
                FontSize = baseFontSize,
                Foreground = textBrush,
                TextWrapping = TextWrapping.Wrap,
            });
        }

        var iconSize = showTitle ? 20d : 16d;
        var iconViewbox = new Viewbox
        {
            Width = iconSize,
            Height = iconSize,
            Margin = new Thickness(0d, showTitle ? 2d : 0d, 10d, 0d),
            VerticalAlignment = showTitle ? VerticalAlignment.Top : VerticalAlignment.Center,
            Child = new Path
            {
                Fill = accent,
                Data = Geometry.Parse(iconData),
            },
        };

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        body.ColumnDefinitions.Add(new ColumnDefinition());

        body.Children.Add(iconViewbox);
        Grid.SetColumn(panel, 1);
        body.Children.Add(panel);

        var toast = new Border
        {
            Margin = new Thickness(0d, 0d, 0d, 10d),
            Padding = showTitle ? new Thickness(20d, 16d, 20d, 16d) : new Thickness(14d, 9d, 14d, 9d),
            Background = owner.TryFindResource(AntdResourceKeys.BrushBgElevated) as Brush ?? Brushes.White,
            BorderBrush = owner.TryFindResource(AntdResourceKeys.BrushBorderSecondary) as Brush ?? Brushes.LightGray,
            BorderThickness = new Thickness(1d),
            CornerRadius = radius,
            Effect = owner.TryFindResource(AntdResourceKeys.ShadowPopup) as Effect,
            HorizontalAlignment = showTitle ? HorizontalAlignment.Stretch : HorizontalAlignment.Center,
            Child = body,
        };

        if (!double.IsNaN(width))
        {
            toast.Width = width;
        }

        return toast;
    }
}
