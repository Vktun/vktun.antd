using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

// Isolate the main mixed-soak operations rather than guessing which one retains memory.
// The shared test dispatcher and process caches remain common, so compare post-warmup
// slopes within a scenario, not absolute heap sizes across scenarios.
[TestClass]
public sealed class WpfRetentionIsolationTests
{
    [TestMethod]
    [TestCategory("RetentionIsolation")]
    public void SeparateWindowThemeSelectModalAndToastWorkloads()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var options = Enumerable.Range(0, 10000).Select(i => $"Device {i:D5}").ToArray();
            var scenarios = new[] { "window-only", "select-filter", "theme-switch", "modal", "toast", "select-open-filter" };
            var selectedScenario = Environment.GetEnvironmentVariable("ANTD_RETENTION_SCENARIO");
            if (!string.IsNullOrWhiteSpace(selectedScenario))
            {
                if (!scenarios.Contains(selectedScenario, StringComparer.Ordinal))
                    throw new ArgumentException($"Unknown retention scenario: {selectedScenario}");
                scenarios = [selectedScenario];
            }
            var cycles = Environment.GetEnvironmentVariable("ANTD_SOAK_EXTENDED") == "1" ? 25 : 10;
            var cycleOverride = Environment.GetEnvironmentVariable("ANTD_RETENTION_CYCLES");
            if (!string.IsNullOrWhiteSpace(cycleOverride))
            {
                if (!int.TryParse(cycleOverride, out cycles) || cycles < 5 || cycles > 500 || cycles % 5 != 0)
                    throw new ArgumentException("ANTD_RETENTION_CYCLES must be a multiple of 5 between 5 and 500.");
            }
            var samples = new List<object>();
            var watch = Stopwatch.StartNew();
            bool completed = false;
            try
            {
                foreach (var scenario in scenarios)
                {
                    var references = new List<(string Kind, WeakReference Reference)>();
                    Capture(samples, scenario, 0, references, watch);
                    for (int cycle = 0; cycle < cycles; cycle++)
                    {
                        RunCycle(scenario, options, cycle, references);
                        WpfTestHost.Pump();
                        if ((cycle + 1) % 5 == 0)
                            Capture(samples, scenario, cycle + 1, references, watch);
                    }
                }
                completed = true;
            }
            finally
            {
                var report = JsonSerializer.Serialize(new
                {
                    schemaVersion = 2,
                    scenarios,
                    processId = Environment.ProcessId,
                    runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
                    os = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
                    architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
                    sourceCommit = Environment.GetEnvironmentVariable("GITHUB_SHA"),
                    pullRequestHead = Environment.GetEnvironmentVariable("ANTD_PR_HEAD"),
                    completed,
                    cyclesPerScenario = cycles,
                    samples,
                    notes = "Forced-GC, process-wide, sequential workload isolation. Weak-reference counts and slopes are diagnostics, not leak certification."
                }, new JsonSerializerOptions { WriteIndented = true });
                var directory = Environment.GetEnvironmentVariable("ANTD_SOAK_ARTIFACTS");
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                    var name = string.IsNullOrWhiteSpace(selectedScenario)
                        ? "wpf-retention-isolation.json"
                        : $"wpf-retention-{selectedScenario}.json";
                    File.WriteAllText(Path.Combine(directory, name), report);
                }
                Console.WriteLine(report);
            }
        });
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RunCycle(string scenario, string[] options, int cycle,
        List<(string Kind, WeakReference Reference)> references)
    {
        var root = new Grid();
        var window = CreateWindow(root, 480, 320);
        Track(references, "window", window);
        Track(references, "root", root);
        Select? select = null;
        if (scenario is "select-filter" or "select-open-filter")
        {
            select = new Select { ItemsSource = options, SelectedItem = options[0] };
            root.Children.Add(select);
            Track(references, "select", select);
        }
        try
        {
            window.Show();
            WpfTestHost.Pump();
            switch (scenario)
            {
                case "select-filter":
                case "select-open-filter":
                    select!.ApplyTemplate();
                    var list = (ListBox)select.Template.FindName("PART_List", select);
                    list.ItemsSource.Should().BeNull();
                    if (scenario == "select-open-filter")
                    {
                        select.IsDropDownOpen = true;
                        WpfTestHost.Pump();
                        list.ItemsSource.Should().BeSameAs(select.VisibleItemsView);
                        Track(references, "option-view", select.VisibleItemsView);
                    }
                    Track(references, "committed-view", select.CommittedItemsView);
                    for (int i = 0; i < 10; i++)
                    {
                        select!.SearchText = (9999 - i).ToString("D5");
                        select.VisibleItems.Cast<object>().Should().ContainSingle()
                            .Which.Should().Be(options[9999 - i]);
                        select.SelectedItem.Should().Be(options[0]);
                        if (scenario == "select-open-filter")
                            list.Items.Cast<object>().Should().Equal(options[9999 - i]);
                        else
                            list.ItemsSource.Should().BeNull();
                    }
                    select.IsDropDownOpen = false;
                    WpfTestHost.Pump();
                    list.ItemsSource.Should().BeNull();
                    break;
                case "theme-switch":
                    var resources = Application.Current!.Resources.MergedDictionaries
                        .OfType<AntdThemeResources>().Single();
                    var profiles = new[] { AntdDesktopThemes.Enterprise, AntdDesktopThemes.IndustrialDark,
                        AntdDesktopThemes.ModernFluent, AntdDesktopThemes.Minimal };
                    for (int i = 0; i < 5; i++)
                    {
                        Track(references, "previous-token-dictionary", resources.MergedDictionaries.Last());
                        AntdThemeManager.Current.Apply(Application.Current!, profiles[(cycle + i) % profiles.Length]);
                    }
                    break;
                case "modal":
                    var modalHost = OverlayHost.Attach(window);
                    var editor = new Input { Text = "Preserve" };
                    Track(references, "overlay-host", modalHost);
                    Track(references, "modal-editor", editor);
                    for (int i = 0; i < 10; i++)
                    {
                        using var cancellation = new CancellationTokenSource();
                        var modal = modalHost.ShowModalAsync(window,
                            new ModalRequest { Title = "Edit", Content = editor }, cancellation.Token);
                        cancellation.Cancel();
                        WpfTestHost.Pump();
                        modal.IsCompletedSuccessfully.Should().BeTrue();
                        modal.Result.Should().BeNull();
                        editor.Parent.Should().BeNull();
                        Track(references, "completed-modal-task", modal);
                    }
                    break;
                case "toast":
                    var toastHost = OverlayHost.Attach(window);
                    Track(references, "overlay-host", toastHost);
                    var toast = toastHost.ShowMessage(window, "Pending", MessageKind.Info, TimeSpan.FromHours(1));
                    Track(references, "toast", toast);
                    break;
            }
        }
        finally
        {
            window.Close();
            WpfTestHost.Pump();
            if (OverlayHost.Get(window) is { } host)
                host.ActiveToastCount.Should().Be(0);
        }
    }

    private static void Track(List<(string Kind, WeakReference Reference)> references, string kind, object value)
        => references.Add((kind, new WeakReference(value)));

    private static void Capture(List<object> samples, string scenario, int cycles,
        List<(string Kind, WeakReference Reference)> references, Stopwatch watch)
    {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        using var process = Process.GetCurrentProcess();
        process.Refresh();
        samples.Add(new
        {
            scenario,
            cycles,
            elapsedMs = watch.ElapsedMilliseconds,
            managedBytesAfterForcedGc = GC.GetTotalMemory(false),
            heapSizeBytes = GC.GetGCMemoryInfo().HeapSizeBytes,
            fragmentedBytes = GC.GetGCMemoryInfo().FragmentedBytes,
            allocatedBytes = GC.GetTotalAllocatedBytes(precise: false),
            gen0 = GC.CollectionCount(0),
            gen1 = GC.CollectionCount(1),
            gen2 = GC.CollectionCount(2),
            privateBytes = process.PrivateMemorySize64,
            workingSetBytes = process.WorkingSet64,
            handleCount = process.HandleCount,
            threadCount = process.Threads.Count,
            references = references.GroupBy(r => r.Kind).ToDictionary(g => g.Key,
                g => new { tracked = g.Count(), alive = g.Count(x => x.Reference.IsAlive) }),
        });
    }
}
