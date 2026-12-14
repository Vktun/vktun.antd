using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Hosts and renders transient overlay entries for messages, notifications, and modals
/// on top of a root panel.
/// </summary>
public sealed class OverlayHost : Decorator
{
    private readonly Panel _root;
    private readonly StackPanel _messagePanel;
    private readonly StackPanel _notificationRightPanel;
    private readonly StackPanel _notificationLeftPanel;
    private readonly Grid _floatButtonLayer;
    private readonly Grid _modalLayer;
    private readonly List<DispatcherTimer> _timers = [];
    private readonly List<ModalEntry> _modals = [];

    private OverlayHost(Panel root)
    {
        _root = root;

        _messagePanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 24, 0, 0),
        };

        _notificationRightPanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 24, 24, 0),
            Spacing = 12,
        };

        _notificationLeftPanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(24, 24, 0, 0),
            Spacing = 12,
        };

        _floatButtonLayer = new Grid
        {
            IsHitTestVisible = true,
        };

        _modalLayer = new Grid
        {
            IsVisible = false,
        };

        var passiveOverlay = new Grid { IsHitTestVisible = false };
        passiveOverlay.Children.Add(_messagePanel);
        passiveOverlay.Children.Add(_notificationRightPanel);
        passiveOverlay.Children.Add(_notificationLeftPanel);

        Child = new Grid
        {
            Children =
            {
                passiveOverlay,
                _floatButtonLayer,
                _modalLayer,
            },
        };
    }

    /// <summary>
    /// Gets overlay entries currently shown by this host.
    /// </summary>
    public ObservableCollection<object> Items { get; } = [];

    /// <summary>
    /// Attaches an overlay host to a panel root.
    /// </summary>
    public static OverlayHost Attach(Panel root)
    {
        ArgumentNullException.ThrowIfNull(root);

        Dispatcher.UIThread.VerifyAccess();
        if (Get(root) is { } existing)
        {
            return existing;
        }

        // The panel owns the host. Avoid a process-wide strong reference to
        // windows/pages, and reuse the child after a visual-tree reattachment.
        var host = new OverlayHost(root);
        root.Children.Add(host);
        return host;
    }

    /// <summary>
    /// Gets an existing host for the root panel.
    /// </summary>
    public static OverlayHost? Get(Panel root)
    {
        ArgumentNullException.ThrowIfNull(root);
        Dispatcher.UIThread.VerifyAccess();
        return root.Children.OfType<OverlayHost>()
            .FirstOrDefault(host => ReferenceEquals(host._root, root));
    }

    /// <summary>
    /// Adds a message entry that removes itself after its duration.
    /// </summary>
    public void ShowMessage(string content, MessageKind kind, TimeSpan duration)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        if (duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration));
        var entry = new MessageEntry(content, kind, duration);
        var visual = CreateToast(entry.Content, entry.Kind, width: 320, showTitle: false);
        _messagePanel.Children.Add(visual);
        Items.Add(entry);
        ScheduleRemoval(entry, visual, _messagePanel, duration);
    }

    /// <summary>
    /// Adds a notification entry that removes itself after its duration.
    /// </summary>
    public void ShowNotification(NotificationRequest request)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title);
        if (request.Duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(request.Duration));
        var text = string.IsNullOrWhiteSpace(request.Description)
            ? request.Title
            : $"{request.Title}\n{request.Description}";
        var visual = CreateToast(text, request.Kind, width: 360, showTitle: true);
        var panel = request.Placement == NotificationPlacement.TopLeft ? _notificationLeftPanel : _notificationRightPanel;
        panel.Children.Add(visual);
        Items.Add(request);
        ScheduleRemoval(request, visual, panel, request.Duration);
    }

    /// <summary>
    /// Adds a modal entry and returns a completion task paired with this request.
    /// </summary>
    public Task<bool> ShowModalAsync(ModalRequest request)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title);
        var entry = new ModalEntry(request, new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously));
        var layer = CreateModalLayer(entry);
        _modals.Add(entry);
        Items.Add(request);
        _modalLayer.Children.Add(layer);
        _modalLayer.IsVisible = true;
        return entry.Completion.Task;
    }

    /// <summary>
    /// Hosts a <see cref="FloatButton"/> in the floating layer above the content.
    /// </summary>
    /// <param name="button">The button to host.</param>
    public void AddFloatButton(FloatButton button)
    {
        ArgumentNullException.ThrowIfNull(button);

        if (!_floatButtonLayer.Children.Contains(button))
        {
            _floatButtonLayer.Children.Add(button);
        }

        UpdateFloatButton(button);
    }

    /// <summary>
    /// Removes a <see cref="FloatButton"/> from the floating layer.
    /// </summary>
    /// <param name="button">The button to remove.</param>
    public void RemoveFloatButton(FloatButton button)
    {
        ArgumentNullException.ThrowIfNull(button);
        _floatButtonLayer.Children.Remove(button);
    }

    /// <summary>
    /// Re-applies placement and margin for a hosted floating button.
    /// </summary>
    /// <param name="button">The button to refresh.</param>
    public void UpdateFloatButton(FloatButton button)
    {
        ArgumentNullException.ThrowIfNull(button);

        button.Margin = button.GlobalMargin;
        (button.HorizontalAlignment, button.VerticalAlignment) = button.Placement switch
        {
            AntdFloatButtonPlacement.TopLeft => (HorizontalAlignment.Left, VerticalAlignment.Top),
            AntdFloatButtonPlacement.TopRight => (HorizontalAlignment.Right, VerticalAlignment.Top),
            AntdFloatButtonPlacement.BottomLeft => (HorizontalAlignment.Left, VerticalAlignment.Bottom),
            _ => (HorizontalAlignment.Right, VerticalAlignment.Bottom),
        };
    }

    /// <summary>
    /// Completes the topmost modal request with the given result.
    /// </summary>
    public void CloseLatestModal(bool result)
    {
        if (_modals.Count > 0)
        {
            CloseModal(_modals[^1], result);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ClearTransient();
    }

    /// <summary>
    /// Removes transient messages and notifications and completes outstanding
    /// modal requests as cancelled. Floating buttons remain hosted.
    /// </summary>
    public void ClearTransient()
    {
        Dispatcher.UIThread.VerifyAccess();

        foreach (var timer in _timers)
        {
            timer.Stop();
        }

        _timers.Clear();

        foreach (var modal in _modals.ToArray())
            CloseModal(modal, false);
        _modalLayer.Children.Clear();
        _modalLayer.IsVisible = false;
        _messagePanel.Children.Clear();
        _notificationRightPanel.Children.Clear();
        _notificationLeftPanel.Children.Clear();
        Items.Clear();
    }

    private void CloseModal(ModalEntry entry, bool result)
    {
        if (!_modals.Remove(entry))
        {
            return;
        }

        if (entry.Layer is { } layer)
        {
            _modalLayer.Children.Remove(layer);
        }

        entry.ReleaseContent();
        _modalLayer.IsVisible = _modals.Count > 0;
        Items.Remove(entry.Request);
        entry.Completion.TrySetResult(result);
    }

    private void ScheduleRemoval(object entry, Control visual, Panel panel, TimeSpan duration)
    {
        var timer = new DispatcherTimer { Interval = duration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            _timers.Remove(timer);
            panel.Children.Remove(visual);
            Items.Remove(entry);
        };

        _timers.Add(timer);
        timer.Start();
    }

    private Grid CreateModalLayer(ModalEntry entry)
    {
        var request = entry.Request;

        var mask = new Border
        {
            Background = FindBrush(AntdResourceKeys.BrushMask, new SolidColorBrush(Color.FromArgb(120, 0, 0, 0))),
        };

        var title = new TextBlock
        {
            Text = request.Title,
            FontSize = 16,
            FontWeight = FontWeight.SemiBold,
            Margin = new Thickness(0, 0, 0, 12),
        };

        var content = request.Content as Control ?? new TextBlock
        {
            Text = request.Content?.ToString() ?? string.Empty,
            TextWrapping = TextWrapping.Wrap,
        };

        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
        };

        var layer = new Grid();
        layer.Children.Add(mask);

        void Close(bool result) => CloseModal(entry, result);

        if (request.ShowCancel)
        {
            var cancelButton = new Button { Content = request.CancelText, MinWidth = 88 };
            cancelButton.Click += (_, _) => Close(false);
            footer.Children.Add(cancelButton);
        }

        var okButton = new Button { Content = request.OkText, MinWidth = 88, Type = AntdButtonType.Primary };
        okButton.Click += (_, _) => Close(true);
        footer.Children.Add(okButton);

        var stack = new StackPanel { Spacing = 8 };
        stack.Children.Add(title);
        stack.Children.Add(content);
        stack.Children.Add(new Border { Height = 12 });
        stack.Children.Add(footer);

        var card = new Border
        {
            Width = request.Width,
            MaxWidth = request.MaxWidth,
            MinHeight = 40,
            Background = FindBrush(AntdResourceKeys.BrushBgElevated, Brushes.White),
            BorderBrush = FindBrush(AntdResourceKeys.BrushBorderSecondary, Brushes.LightGray),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(24),
            BoxShadow = TryFindResource(AntdResourceKeys.ShadowModal, out var shadow) && shadow is BoxShadows shadows
                ? shadows
                : default,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = stack,
        };

        layer.Children.Add(card);

        if (request.MaskClosable)
        {
            mask.PointerPressed += (_, _) => Close(false);
        }

        entry.Layer = layer;
        entry.ContentHost = stack;
        entry.Content = content;
        return layer;
    }

    private Border CreateToast(string content, MessageKind kind, double width, bool showTitle)
    {
        var accent = kind switch
        {
            MessageKind.Success => FindBrush(AntdResourceKeys.BrushSuccess, Brushes.LimeGreen),
            MessageKind.Warning => FindBrush(AntdResourceKeys.BrushWarning, Brushes.Orange),
            MessageKind.Error => FindBrush(AntdResourceKeys.BrushError, Brushes.Red),
            _ => FindBrush(AntdResourceKeys.BrushPrimary, Brushes.DodgerBlue),
        };

        var text = content.Replace("\r", string.Empty);
        var panel = new StackPanel();

        if (showTitle)
        {
            var separator = text.IndexOf('\n');
            if (separator > 0)
            {
                panel.Children.Add(new TextBlock
                {
                    Text = text[..separator],
                    FontWeight = FontWeight.SemiBold,
                    Margin = new Thickness(0, 0, 0, 4),
                });
                panel.Children.Add(new TextBlock
                {
                    Text = text[(separator + 1)..],
                    Opacity = 0.86,
                    TextWrapping = TextWrapping.Wrap,
                });
            }
            else
            {
                panel.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap });
            }
        }
        else
        {
            panel.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap });
        }

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        body.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        body.Children.Add(new Border
        {
            Width = 10,
            Height = 10,
            CornerRadius = new CornerRadius(5),
            Background = accent,
            Margin = new Thickness(0, 6, 12, 0),
            VerticalAlignment = VerticalAlignment.Top,
        });
        Grid.SetColumn(panel, 1);
        body.Children.Add(panel);

        return new Border
        {
            Width = width,
            Margin = new Thickness(0, 0, 0, 12),
            Padding = new Thickness(16, 14, 16, 14),
            Background = FindBrush(AntdResourceKeys.BrushBgElevated, Brushes.White),
            BorderBrush = FindBrush(AntdResourceKeys.BrushBorderSecondary, Brushes.LightGray),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            BoxShadow = TryFindResource(AntdResourceKeys.ShadowPopup, out var shadow) && shadow is BoxShadows shadows
                ? shadows
                : default,
            Child = body,
        };
    }

    private IBrush FindBrush(string key, IBrush fallback)
    {
        return TryFindResource(key, out var value) && value is IBrush brush ? brush : fallback;
    }

    private bool TryFindResource(string key, out object? value)
    {
        return this.TryGetResource(key, ActualThemeVariant, out value);
    }
}

/// <summary>
/// Pairs a modal request with its completion source and visual layer.
/// </summary>
internal sealed class ModalEntry(ModalRequest request, TaskCompletionSource<bool> completion)
{
    public ModalRequest Request { get; } = request;

    public TaskCompletionSource<bool> Completion { get; } = completion;

    public Grid? Layer { get; set; }

    public StackPanel? ContentHost { get; set; }

    public Control? Content { get; set; }

    public void ReleaseContent()
    {
        if (ContentHost is { } host && Content is { } content)
            host.Children.Remove(content);
        ContentHost = null;
        Content = null;
        Layer = null;
    }
}

/// <summary>
/// Represents a transient message entry.
/// </summary>
public sealed record MessageEntry(string Content, MessageKind Kind, TimeSpan Duration);

/// <summary>
/// Shows transient messages.
/// </summary>
public interface IMessageService
{
    /// <summary>
    /// Shows a message on the root panel.
    /// </summary>
    void Show(Panel root, string content, MessageKind kind = MessageKind.Info, TimeSpan? duration = null);
}

/// <summary>
/// Default message service.
/// </summary>
public sealed class MessageService : IMessageService
{
    /// <inheritdoc />
    public void Show(Panel root, string content, MessageKind kind = MessageKind.Info, TimeSpan? duration = null)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        OverlayHost.Attach(root).ShowMessage(content, kind, duration ?? TimeSpan.FromSeconds(2.5d));
    }
}

/// <summary>
/// Represents a notification request.
/// </summary>
public sealed class NotificationRequest
{
    /// <summary>
    /// Gets or sets the notification title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the notification description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the notification placement.
    /// </summary>
    public NotificationPlacement Placement { get; set; } = NotificationPlacement.TopRight;

    /// <summary>
    /// Gets or sets the semantic kind driving the accent color.
    /// </summary>
    public MessageKind Kind { get; set; } = MessageKind.Info;

    /// <summary>
    /// Gets or sets how long the notification stays visible.
    /// </summary>
    public TimeSpan Duration { get; set; } = TimeSpan.FromSeconds(4.5d);
}

/// <summary>
/// Shows notifications.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Shows a notification on the root panel.
    /// </summary>
    void Show(Panel root, NotificationRequest request);
}

/// <summary>
/// Default notification service.
/// </summary>
public sealed class NotificationService : INotificationService
{
    /// <inheritdoc />
    public void Show(Panel root, NotificationRequest request)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title);
        OverlayHost.Attach(root).ShowNotification(request);
    }
}

/// <summary>
/// Represents a modal request.
/// </summary>
public sealed class ModalRequest
{
    /// <summary>
    /// Gets or sets the modal title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the modal content.
    /// </summary>
    public object? Content { get; set; }

    /// <summary>
    /// Gets or sets the confirm button text.
    /// </summary>
    public string OkText { get; set; } = "OK";

    /// <summary>
    /// Gets or sets the cancel button text.
    /// </summary>
    public string CancelText { get; set; } = "Cancel";

    /// <summary>
    /// Gets or sets whether the cancel button is shown.
    /// </summary>
    public bool ShowCancel { get; set; } = true;

    /// <summary>
    /// Gets or sets whether clicking the mask closes the dialog.
    /// </summary>
    public bool MaskClosable { get; set; }

    /// <summary>
    /// Gets or sets the dialog card width.
    /// </summary>
    public double Width { get; set; } = 420d;

    /// <summary>
    /// Gets or sets the dialog card maximum width.
    /// </summary>
    public double MaxWidth { get; set; } = 560d;
}

/// <summary>
/// Shows modal dialogs.
/// </summary>
public interface IModalService
{
    /// <summary>
    /// Shows a modal and returns the result task.
    /// </summary>
    Task<bool> ShowAsync(Panel root, ModalRequest request);
}

/// <summary>
/// Default modal service.
/// </summary>
public sealed class ModalService : IModalService
{
    /// <inheritdoc />
    public Task<bool> ShowAsync(Panel root, ModalRequest request)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Title);
        return OverlayHost.Attach(root).ShowModalAsync(request);
    }
}
