using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using FluentAssertions;
using Vktun.Antd.Testing;

namespace Vktun.Antd.Avalonia.Headless.Tests;

[TestClass]
public sealed class DesktopSoakTests
{
    [TestMethod]
    [TestCategory("Soak")]
    public Task RepeatedWindowThemeModalAndFilterCycles() => HeadlessTestHost.Run(() =>
    {
        var diagnostics = new DesktopSoakDiagnostics("avalonia");
        var options = Enumerable.Range(0, 10000).Select(i => $"Device {i:D5}").ToArray();
        var weakWindows = new List<WeakReference>();
        bool completed = false;
        try
        {
            diagnostics.Sample("baseline", weakWindows);
            for (int i = 0; i < diagnostics.WindowCycles; i++)
            {
                weakWindows.Add(RunWindow(options, diagnostics, i));
                global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                if ((i + 1) % 5 == 0) diagnostics.Sample($"batch-{i + 1}", weakWindows);
            }
            diagnostics.CompletedWindows.Should().Be(diagnostics.WindowCycles);
            diagnostics.ThemeSwitches.Should().Be(diagnostics.WindowCycles * 5);
            diagnostics.ModalCycles.Should().Be(diagnostics.WindowCycles * 10);
            diagnostics.FilterCycles.Should().Be(diagnostics.WindowCycles * 10);
            completed = true;
        }
        finally { diagnostics.Write(completed); }
    });

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference RunWindow(string[] options, DesktopSoakDiagnostics diagnostics, int cycle)
    {
        var select = new Select { ItemsSource = options, SelectedItem = options[0], MaxDropDownHeight = 240 };
        var editor = new Input { Text = "Preserve" };
        var root = new global::Avalonia.Controls.Grid { Children = { select } };
        var window = new Window { Width = 480, Height = 320, Content = root };
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            var profiles = new[] { AntdDesktopThemes.Enterprise, AntdDesktopThemes.IndustrialDark,
                AntdDesktopThemes.ModernFluent, AntdDesktopThemes.Minimal };
            for (int i = 0; i < 5; i++)
            {
                AntdThemeManager.Current.Apply(Application.Current!, profiles[(cycle + i) % profiles.Length]);
                diagnostics.ThemeSwitched();
            }
            select.Open();
            HeadlessTestHost.Flush(window);
            select.RealizedOptionCount.Should().BeGreaterThan(0).And.BeLessThan(500);
            select.OptionList!.ScrollIntoView(9999);
            HeadlessTestHost.Flush(window);
            select.OptionList.ContainerFromIndex(9999).Should().NotBeNull();
            select.Close();
            HeadlessTestHost.Flush(window);
            select.RealizedOptionCount.Should().Be(0);
            var host = OverlayHost.Attach(root);
            for (int i = 0; i < 10; i++)
            {
                select.SearchText = (9999 - i).ToString("D5");
                select.VisibleItems.Should().ContainSingle().Which.Should().Be(options[9999 - i]);
                select.SelectedItem.Should().Be(options[0]);
                diagnostics.FilterCompleted();
                var modal = host.ShowModalAsync(new ModalRequest { Title = "Edit", Content = editor });
                host.CloseLatestModal(true);
                modal.IsCompletedSuccessfully.Should().BeTrue();
                modal.Result.Should().BeTrue();
                editor.Parent.Should().BeNull();
                diagnostics.ModalCompleted();
            }
            editor.Text.Should().Be("Preserve");
            host.ShowMessage("Pending", MessageKind.Info, TimeSpan.FromHours(1));
            window.Close();
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            host.Items.Should().BeEmpty();
            diagnostics.WindowCompleted();
            return new WeakReference(window);
        }
        finally { if (window.IsVisible) window.Close(); }
    }
}
