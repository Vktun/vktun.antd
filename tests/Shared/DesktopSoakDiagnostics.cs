using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Vktun.Antd.Testing;

// Shared, test-only diagnostics. Heap/working set/elapsed values are observations,
// not machine-independent pass/fail budgets. Forced collections are explicitly marked.
internal sealed class DesktopSoakDiagnostics
{
    private readonly string _platform;
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private readonly List<object> _samples = [];
    public int WindowCycles { get; } = Environment.GetEnvironmentVariable("ANTD_SOAK_EXTENDED") == "1" ? 100 : 20;
    public int ThemeSwitches { get; private set; }
    public int ModalCycles { get; private set; }
    public int FilterCycles { get; private set; }
    public int CompletedWindows { get; private set; }

    public DesktopSoakDiagnostics(string platform) => _platform = platform;
    public void ThemeSwitched() => ThemeSwitches++;
    public void ModalCompleted() => ModalCycles++;
    public void FilterCompleted() => FilterCycles++;
    public void WindowCompleted() => CompletedWindows++;

    public void Sample(string phase, IReadOnlyList<WeakReference> windows)
    {
        var beforeCollection = GC.GetTotalMemory(false);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        using var process = Process.GetCurrentProcess();
        process.Refresh();
        _samples.Add(new
        {
            phase,
            elapsedMs = _watch.ElapsedMilliseconds,
            completedWindows = CompletedWindows,
            themeSwitches = ThemeSwitches,
            modalCycles = ModalCycles,
            filterCycles = FilterCycles,
            managedBytesBeforeForcedGc = beforeCollection,
            managedBytesAfterForcedGc = GC.GetTotalMemory(false),
            heapSizeBytes = GC.GetGCMemoryInfo().HeapSizeBytes,
            fragmentedBytes = GC.GetGCMemoryInfo().FragmentedBytes,
            processAllocatedBytes = GC.GetTotalAllocatedBytes(precise: false),
            workingSetBytes = process.WorkingSet64,
            privateBytes = process.PrivateMemorySize64,
            handleCount = OperatingSystem.IsWindows() ? (int?)process.HandleCount : null,
            threadCount = process.Threads.Count,
            gen0 = GC.CollectionCount(0),
            gen1 = GC.CollectionCount(1),
            gen2 = GC.CollectionCount(2),
            weakWindowsAlive = windows.Count(w => w.IsAlive),
        });
    }

    public void Write(bool completed)
    {
        var json = JsonSerializer.Serialize(new
        {
            schemaVersion = 2,
            platform = _platform,
            os = RuntimeInformation.OSDescription,
            runtime = RuntimeInformation.FrameworkDescription,
            architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            sourceCommit = Environment.GetEnvironmentVariable("GITHUB_SHA"),
            pullRequestHead = Environment.GetEnvironmentVariable("ANTD_PR_HEAD"),
            extended = WindowCycles == 100,
            completed,
            targetWindowCycles = WindowCycles,
            completedWindows = CompletedWindows,
            themeSwitches = ThemeSwitches,
            modalCycles = ModalCycles,
            filterCycles = FilterCycles,
            samples = _samples,
            notes = "Process-wide diagnostics; forced GC at checkpoints. Weak window survival is diagnostic, not a leak assertion."
        }, new JsonSerializerOptions { WriteIndented = true });
        var directory = Environment.GetEnvironmentVariable("ANTD_SOAK_ARTIFACTS");
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, _platform + "-soak.json"), json);
        }
        Console.WriteLine(json);
    }
}
