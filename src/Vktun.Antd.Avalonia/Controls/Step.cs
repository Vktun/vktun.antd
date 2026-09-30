using Avalonia;
using Avalonia.Controls;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A single step inside a <see cref="Steps"/>. Index, IsCurrent, and IsLast
/// are maintained by the owning <see cref="Steps"/>.
/// </summary>
public class Step : ContentControl
{
    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Step, object?>(nameof(Title));

    public static readonly StyledProperty<object?> DescriptionProperty =
        AntdProperty.Register<Step, object?>(nameof(Description));

    public static readonly StyledProperty<object?> SubTitleProperty =
        AntdProperty.Register<Step, object?>(nameof(SubTitle));

    public static readonly StyledProperty<object?> IconProperty =
        AntdProperty.Register<Step, object?>(nameof(Icon));

    public static readonly StyledProperty<AntdStepStatus> StatusProperty =
        AntdProperty.Register<Step, AntdStepStatus>(nameof(Status), AntdStepStatus.Wait);

    public static readonly StyledProperty<int> IndexProperty =
        AntdProperty.Register<Step, int>(nameof(Index), -1);

    public static readonly StyledProperty<int> NumberProperty =
        AntdProperty.Register<Step, int>(nameof(Number), 1);

    public static readonly StyledProperty<bool> IsCurrentProperty =
        AntdProperty.Register<Step, bool>(nameof(IsCurrent));

    public static readonly StyledProperty<bool> IsLastProperty =
        AntdProperty.Register<Step, bool>(nameof(IsLast));

    public static readonly StyledProperty<bool> DisabledProperty =
        AntdProperty.Register<Step, bool>(nameof(Disabled));

    public static readonly StyledProperty<bool> ClickableProperty =
        AntdProperty.Register<Step, bool>(nameof(Clickable), true);

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public object? SubTitle
    {
        get => GetValue(SubTitleProperty);
        set => SetValue(SubTitleProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public AntdStepStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public int Index
    {
        get => GetValue(IndexProperty);
        set => SetValue(IndexProperty, value);
    }

    /// <summary>
    /// Gets the one-based display number, maintained by <see cref="Steps"/>.
    /// </summary>
    public int Number
    {
        get => GetValue(NumberProperty);
        set => SetValue(NumberProperty, value);
    }

    public bool IsCurrent
    {
        get => GetValue(IsCurrentProperty);
        set => SetValue(IsCurrentProperty, value);
    }

    public bool IsLast
    {
        get => GetValue(IsLastProperty);
        set => SetValue(IsLastProperty, value);
    }

    public bool Disabled
    {
        get => GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    public bool Clickable
    {
        get => GetValue(ClickableProperty);
        set => SetValue(ClickableProperty, value);
    }
}
