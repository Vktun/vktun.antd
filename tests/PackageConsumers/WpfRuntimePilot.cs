using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PackageConsumerPilot;
using Vktun.Antd;
using Antd = Vktun.Antd.Wpf;

[assembly: DoNotParallelize]

namespace WpfConsumer;

[TestClass]
public sealed class WpfRuntimePilot
{
    [TestMethod]
    public void PackagedDeviceFormLoadsAndPreservesBindingAcrossThemeAndModal()
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try { RunScenario(); }
            catch (Exception e) { failure = ExceptionDispatchInfo.Capture(e); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.IsTrue(thread.Join(TimeSpan.FromSeconds(45)), "WPF pilot timed out");
        failure?.Throw();
    }

    public sealed record BusyState(bool IsQuerying);

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,
            new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }

    private static void RunScenario()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new Antd.AntdThemeResources());
        var view = new WpfPackageView();
        var form = (Antd.Form)view.Content;
        var field = form.Items.OfType<Antd.FormItem>().Single();
        var select = (Antd.Select)field.Content;
        var source = new ObservableCollection<DeviceOption>
        {
            new("Supply pump"), new("Return pump"), new("Unavailable", true),
        };
        var settings = new DeviceSettings();
        select.ItemsSource = source;
        select.SetBinding(Antd.Select.SelectedItemProperty, new Binding(nameof(DeviceSettings.Device))
        {
            Source = settings, Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
        });
        var window = new Window { Width = 640, Height = 420, Content = view };
        try
        {
            window.Show();
            Pump();
            Assert.IsNotNull(select.Template);
            var spin = form.Items.OfType<Antd.Spin>().Single();
            form.DataContext = new BusyState(false);
            Pump();
            Assert.IsFalse(spin.IsSpinning);
            form.DataContext = new BusyState(true);
            Pump();
            Assert.IsTrue(spin.IsSpinning);
            form.DataContext = new BusyState(false);
            Pump();
            Assert.IsFalse(spin.IsSpinning);
            var search = form.Items.OfType<Antd.Input>().Single();
            Assert.AreEqual("Search devices", search.Placeholder);
            Assert.AreEqual(string.Empty, search.Text);
            search.ApplyTemplate();
            var hint = (System.Windows.Controls.TextBlock)search.Template.FindName("PART_Placeholder", search);
            Assert.AreEqual(Visibility.Visible, hint.Visibility);
            search.Text = "Pump";
            Assert.AreEqual(Visibility.Collapsed, hint.Visibility);
            search.Text = "";
            Assert.AreEqual(Visibility.Visible, hint.Visibility);
            Assert.IsFalse(form.Validate());
            select.CommitItem(source[2]);
            Assert.IsNull(settings.Device);
            select.SearchText = "return";
            Assert.AreEqual(1, select.VisibleItems.Cast<object>().Count());
            select.IsDropDownOpen = true;
            Pump();
            select.CommitItem(source[1]);
            Pump();
            Assert.AreSame(source[1], settings.Device);
            Assert.IsTrue(form.Validate());
            settings.Device = source[0];
            Pump();
            Assert.AreSame(source[0], select.SelectedItem);
            Antd.AntdThemeManagerExtensions.Apply(Antd.AntdThemeManager.Current, app, AntdDesktopThemes.IndustrialDark);
            Pump();
            Assert.AreSame(source[0], select.SelectedItem);

            var editor = new Antd.Input { Text = "Preserved" };
            using var cancel = new CancellationTokenSource();
            var modal = new Antd.ModalService().ShowAsync(window,
                new Antd.ModalRequest { Title = "Edit device", Content = editor }, cancel.Token);
            cancel.Cancel();
            Pump();
            Assert.IsTrue(modal.IsCompletedSuccessfully);
            Assert.IsNull(modal.Result);
            Assert.IsNull(editor.Parent);
            Assert.AreEqual("Preserved", editor.Text);
            Assert.IsTrue(BindingOperations.IsDataBound(select, Antd.Select.SelectedItemProperty));
        }
        finally
        {
            window.Close();
            app.Shutdown();
        }
    }
}
