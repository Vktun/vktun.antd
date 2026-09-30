using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design progress indicator.
/// </summary>
/// <remarks>
/// Derives from the native <see cref="global::Avalonia.Controls.ProgressBar"/> so it renders with a
/// default theme and inherits Value/Minimum/Maximum clamping; styling it as a bare
/// TemplatedControl left it blank.
/// </remarks>
public class Progress : global::Avalonia.Controls.ProgressBar
{
    public static readonly StyledProperty<AntdProgressType> TypeProperty =
        AntdProperty.Register<Progress, AntdProgressType>(nameof(Type), AntdProgressType.Line);

    public static readonly StyledProperty<AntdProgressStatus> StatusProperty =
        AntdProperty.Register<Progress, AntdProgressStatus>(nameof(Status), AntdProgressStatus.Normal);

    public static readonly StyledProperty<bool> ShowInfoProperty =
        AntdProperty.Register<Progress, bool>(nameof(ShowInfo), true);

    public AntdProgressType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public AntdProgressStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public bool ShowInfo
    {
        get => GetValue(ShowInfoProperty);
        set => SetValue(ShowInfoProperty, value);
    }
}
