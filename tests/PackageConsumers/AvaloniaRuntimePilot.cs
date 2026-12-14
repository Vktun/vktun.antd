using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PackageConsumerPilot;
using Vktun.Antd;
using Antd = Vktun.Antd.Avalonia;

[assembly: DoNotParallelize]

namespace AvaloniaConsumer;

public sealed class PilotApplication : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new Antd.AntdTheme());
        Resources.MergedDictionaries.Add(new Antd.AntdThemeResources());
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<PilotApplication>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true });
}

[TestClass]
public sealed class AvaloniaRuntimePilot
{
    [TestMethod]
    public Task PackagedDeviceFormLoadsAndPreservesBindingAcrossThemeAndModal() => Task.Run(() =>
    {
        using var session = HeadlessUnitTestSession.StartNew(typeof(PilotApplication));
        session.Dispatch(RunScenario, CancellationToken.None).GetAwaiter().GetResult();
    });

    private static void Flush(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static void RunScenario()
    {
        var view = new AvaloniaPackageView();
        var form = (Antd.Form)view.Content!;
        var field = form.Children.OfType<Antd.FormItem>().Single();
        var select = (Antd.Select)field.Content!;
        var source = new ObservableCollection<DeviceOption>
        {
            new("Supply pump"), new("Return pump"), new("Unavailable", true),
        };
        var settings = new DeviceSettings();
        select.ItemsSource = source;
        using var binding = select.Bind(Antd.Select.SelectedItemProperty, new Binding(nameof(DeviceSettings.Device))
        {
            Source = settings, Mode = BindingMode.TwoWay,
        });
        var root = new Grid { Children = { view } };
        var window = new Window { Width = 640, Height = 420, Content = root };
        try
        {
            window.Show();
            Flush(window);
            Assert.IsNotNull(select.Template);
            Assert.IsFalse(form.Validate());
            select.CommitItem(source[2]);
            Assert.IsNull(settings.Device);
            select.SearchText = "return";
            Assert.HasCount(1, select.VisibleItems);
            select.Open();
            Flush(window);
            select.CommitItem(source[1]);
            Flush(window);
            Assert.AreSame(source[1], settings.Device);
            Assert.IsTrue(form.Validate());
            settings.Device = source[0];
            Flush(window);
            Assert.AreSame(source[0], select.SelectedItem);
            var theme = AntdDesktopThemes.IndustrialDark.Resolve();
            Antd.AntdThemeManager.Current.Apply(Application.Current!, theme.Mode, theme.Seed);
            Flush(window);
            Assert.AreSame(source[0], select.SelectedItem);

            var host = Antd.OverlayHost.Attach(root);
            var editor = new Antd.Input { Text = "Preserved" };
            var modal = host.ShowModalAsync(new Antd.ModalRequest { Title = "Edit device", Content = editor });
            host.CloseLatestModal(true);
            Assert.IsTrue(modal.IsCompletedSuccessfully);
            Assert.IsTrue(modal.Result);
            Assert.IsNull(editor.Parent);
            Assert.AreEqual("Preserved", editor.Text);
            Assert.IsEmpty(host.Items);
        }
        finally { window.Close(); }
    }
}
