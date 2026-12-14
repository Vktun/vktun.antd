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

internal static class HeadlessTestHost
{
    public static async Task Run(Action action)
    {
        using var session = HeadlessUnitTestSession.StartNew(typeof(TestApplication));
        await session.Dispatch(action, CancellationToken.None);
    }

    public static void Flush(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
