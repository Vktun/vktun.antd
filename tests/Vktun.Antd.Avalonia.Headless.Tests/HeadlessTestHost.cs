using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;

[assembly: DoNotParallelize]

namespace Vktun.Antd.Avalonia.Headless.Tests;

/// <summary>Uses the production Fluent + Antd style stack, without starting a native desktop.</summary>
public sealed class TestApplication : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new AntdTheme());
        Resources.MergedDictionaries.Add(new AntdThemeResources());
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<TestApplication>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true });
}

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
    public static Task Run(Action action, Type? applicationType = null) => Task.Run(() =>
    {
        // Dispose on the caller worker, not on the headless dispatcher that
        // completes Dispatch. Dispose joins the dispatcher task.
        using var session = HeadlessUnitTestSession.StartNew(applicationType ?? typeof(TestApplication));
        session.Dispatch(action, CancellationToken.None).GetAwaiter().GetResult();
    });

    public static void Flush(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
