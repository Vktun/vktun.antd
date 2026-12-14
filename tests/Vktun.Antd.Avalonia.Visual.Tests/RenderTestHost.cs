using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;

[assembly: DoNotParallelize]

namespace Vktun.Antd.Avalonia.Visual.Tests;

/// <summary>Skia-backed offscreen rendering for visual evidence, separate from fast input tests.</summary>
public sealed class RenderTestApplication : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new AntdTheme());
        Resources.MergedDictionaries.Add(new AntdThemeResources());
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<RenderTestApplication>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

internal static class HeadlessTestHost
{
    public static Task Run(Action action) => Task.Run(() =>
    {
        // Dispose on the caller worker, not on the headless dispatcher that
        // completes Dispatch. Dispose joins the dispatcher task.
        using var session = HeadlessUnitTestSession.StartNew(typeof(RenderTestApplication));
        session.Dispatch(action, CancellationToken.None).GetAwaiter().GetResult();
    });

    public static void Flush(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
