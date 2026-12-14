using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using FluentAssertions;
using Vktun.Antd.Testing;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class DesktopSoakTests
{
    [TestMethod]
    [TestCategory("Soak")]
    public void RepeatedWindowThemeModalAndFilterCycles()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var diagnostics = new DesktopSoakDiagnostics("wpf");
            var options = Enumerable.Range(0, 10000).Select(i => $"Device {i:D5}").ToArray();
            var weakWindows = new List<WeakReference>();
            bool completed = false;
            try
            {
                diagnostics.Sample("baseline", weakWindows);
                for (int i = 0; i < diagnostics.WindowCycles; i++)
                {
                    weakWindows.Add(RunWindow(options, diagnostics, i));
                    WpfTestHost.Pump();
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
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference RunWindow(string[] options, DesktopSoakDiagnostics diagnostics, int cycle)
    {
        var select = new Select { ItemsSource = options, SelectedItem = options[0] };
        var editor = new Input { Text = "Preserve" };
        var root = new Grid { Children = { select } };
        var window = CreateWindow(root, 480, 320);
        try
        {
            window.Show();
            WpfTestHost.Pump();
            var profiles = new[] { AntdDesktopThemes.Enterprise, AntdDesktopThemes.IndustrialDark,
                AntdDesktopThemes.ModernFluent, AntdDesktopThemes.Minimal };
            for (int i = 0; i < 5; i++)
            {
                AntdThemeManager.Current.Apply(Application.Current!, profiles[(cycle + i) % profiles.Length]);
                diagnostics.ThemeSwitched();
            }
            var host = OverlayHost.Attach(window);
            for (int i = 0; i < 10; i++)
            {
                select.SearchText = (9999 - i).ToString("D5");
                select.VisibleItems.Cast<object>().Should().ContainSingle().Which.Should().Be(options[9999 - i]);
                select.SelectedItem.Should().Be(options[0]);
                diagnostics.FilterCompleted();
                using var cancel = new CancellationTokenSource();
                var modal = host.ShowModalAsync(window, new ModalRequest { Title = "Edit", Content = editor }, cancel.Token);
                cancel.Cancel();
                WpfTestHost.Pump();
                modal.IsCompletedSuccessfully.Should().BeTrue();
                modal.Result.Should().BeNull();
                editor.Parent.Should().BeNull();
                diagnostics.ModalCompleted();
            }
            editor.Text.Should().Be("Preserve");
            host.ShowMessage(window, "Pending", MessageKind.Info, TimeSpan.FromHours(1));
            window.Close();
            WpfTestHost.Pump();
            host.ActiveToastCount.Should().Be(0);
            diagnostics.WindowCompleted();
            return new WeakReference(window);
        }
        finally { if (window.IsVisible) window.Close(); }
    }
}
