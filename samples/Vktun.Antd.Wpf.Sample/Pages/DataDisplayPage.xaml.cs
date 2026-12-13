using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf.Sample.Pages;

public partial class DataDisplayPage : UserControl, INotifyPropertyChanged
{
    public DataDisplayPage()
    {
        ProSearchCommand = new DemoCommand(() =>
        {
            _appliedQuery = ProQuery.Trim();
            _proPage = 1;
            ReloadProRows();
        });
        ProResetCommand = new DemoCommand(() =>
        {
            ProQuery = string.Empty;
            _appliedQuery = string.Empty;
            _proPage = 1;
            ReloadProRows();
        });
        ProRefreshCommand = new DemoCommand(ReloadProRows);
        ReloadProRows();
        InitializeComponent();
        DataContext = this;
    }

    public ObservableCollection<ReleaseRow> Releases { get; } =
    [
        new("v1.0.0", "Released", "2026-04-09"),
        new("v0.9.0", "Beta", "2026-03-28"),
        new("v0.8.1", "Archived", "2026-03-12"),
    ];

    public ObservableCollection<string> ReportingPeriods { get; } =
    [
        "日报",
        "周报",
        "月报",
    ];

    private readonly ReleaseRow[] _allRows = Enumerable.Range(1, 32)
        .Select(i => new ReleaseRow($"v1.0.{i}", i % 3 == 0 ? "Beta" : "Released",
            new DateTime(2026, 4, 1).AddDays(i - 1).ToString("yyyy-MM-dd")))
        .ToArray();
    private string _appliedQuery = string.Empty;
    private string _proQuery = string.Empty;
    private int _proPage = 1;
    private int _proPageSize = 10;
    private int _proTotal;

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<ReleaseRow> ProRows { get; } = [];
    public ICommand ProSearchCommand { get; }
    public ICommand ProResetCommand { get; }
    public ICommand ProRefreshCommand { get; }

    public string ProQuery
    {
        get => _proQuery;
        set { _proQuery = value ?? string.Empty; Notify(nameof(ProQuery)); }
    }

    public int ProPage
    {
        get => _proPage;
        set
        {
            if (_proPage == Math.Max(1, value)) return;
            _proPage = Math.Max(1, value);
            ReloadProRows();
        }
    }

    public int ProPageSize
    {
        get => _proPageSize;
        set
        {
            if (_proPageSize == Math.Max(1, value)) return;
            _proPageSize = Math.Max(1, value);
            _proPage = 1;
            ReloadProRows();
        }
    }

    public int ProTotal => _proTotal;

    private void ReloadProRows()
    {
        var matching = _allRows.Where(row => row.Version.Contains(_appliedQuery, StringComparison.OrdinalIgnoreCase)
            || row.Status.Contains(_appliedQuery, StringComparison.OrdinalIgnoreCase)).ToArray();
        _proTotal = matching.Length;
        _proPage = Math.Clamp(_proPage, 1, Math.Max(1, (int)Math.Ceiling(_proTotal / (double)_proPageSize)));
        ProRows.Clear();
        foreach (var row in matching.Skip((_proPage - 1) * _proPageSize).Take(_proPageSize))
            ProRows.Add(row);

        Notify(nameof(ProTotal));
        Notify(nameof(ProPage));
        Notify(nameof(ProPageSize));
    }

    private void Notify(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private sealed class DemoCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
    }

    public sealed record ReleaseRow(string Version, string Status, string Date);
}
