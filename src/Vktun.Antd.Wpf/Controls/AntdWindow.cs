using System.Windows;
using System.Windows.Input;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Opt-in token-themed desktop window. WindowChrome preserves the native
/// caption and resize hit-testing; this class supplies caption commands.
/// </summary>
public class AntdWindow : Window
{
    static AntdWindow() => DefaultStyleKeyProperty.OverrideMetadata(typeof(AntdWindow),
        new FrameworkPropertyMetadata(typeof(AntdWindow)));

    /// <summary>Initializes native caption command handlers.</summary>
    public AntdWindow()
    {
        CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand,
            (_, _) => SystemCommands.CloseWindow(this), (_, e) => e.CanExecute = true));
        CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand,
            (_, _) => SystemCommands.MinimizeWindow(this), (_, e) => e.CanExecute = ResizeMode != ResizeMode.NoResize));
        CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand,
            (_, _) => SystemCommands.MaximizeWindow(this), (_, e) => e.CanExecute =
                ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip && WindowState != WindowState.Maximized));
        CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand,
            (_, _) => SystemCommands.RestoreWindow(this), (_, e) => e.CanExecute = WindowState == WindowState.Maximized));
        StateChanged += (_, _) => CommandManager.InvalidateRequerySuggested();
    }

    /// <summary>Identifies custom interactive title-bar content.</summary>
    public static readonly DependencyProperty TitleBarContentProperty =
        DependencyProperty.Register(nameof(TitleBarContent), typeof(object), typeof(AntdWindow), new PropertyMetadata(null));

    /// <summary>Gets or sets content beside the caption buttons.</summary>
    public object? TitleBarContent
    {
        get => GetValue(TitleBarContentProperty);
        set => SetValue(TitleBarContentProperty, value);
    }
}
