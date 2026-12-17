using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Vktun.Antd.Wpf;

namespace Vktun.Antd.Wpf.Sample.Pages;

public partial class NavigationPage : UserControl, INotifyPropertyChanged
{
    public NavigationPage()
    {
        InitializeComponent();
        DataContext = this;
    }

    public sealed record OrganizationNode(string Name, IReadOnlyList<OrganizationNode> Children)
    {
        public override string ToString() => Name;
    }

    public IReadOnlyList<OrganizationNode> Organizations { get; } =
    [
        new("供热管理中心",
        [
            new("第一供热区域", [new("1号换热站", [new("循环水泵", []), new("补水水泵", [])]), new("2号换热站", [])]),
            new("第二供热区域", [new("3号换热站", []), new("4号换热站", [])]),
        ]),
    ];

    private string _organizationQuery = string.Empty;
    private OrganizationNode? _selectedOrganization;
    public event PropertyChangedEventHandler? PropertyChanged;

    public OrganizationNode? SelectedOrganization
    {
        get => _selectedOrganization;
        set
        {
            if (Equals(_selectedOrganization, value)) return;
            _selectedOrganization = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedOrganization)));
        }
    }

    public string OrganizationQuery
    {
        get => _organizationQuery;
        set
        {
            if (_organizationQuery == value) return;
            _organizationQuery = value ?? string.Empty;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OrganizationQuery)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilteredOrganizations)));
        }
    }

    // The sample returns original matching subtrees, retaining original item identity.
    // Matching descendants are promoted to roots so they can be chosen immediately.
    public IReadOnlyList<OrganizationNode> FilteredOrganizations =>
        string.IsNullOrWhiteSpace(OrganizationQuery) ? Organizations :
        FindMatches(Organizations, OrganizationQuery.Trim()).ToArray();

    private static IEnumerable<OrganizationNode> FindMatches(IEnumerable<OrganizationNode> nodes, string query)
    {
        foreach (var node in nodes)
        {
            if (node.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                yield return node;
            else
                foreach (var child in FindMatches(node.Children, query))
                    yield return child;
        }
    }

    public ObservableCollection<TabPane> DemoTabs { get; } =
    [
        new TabPane
        {
            Key = "design",
            Header = "Design",
            Content = new TextBlock
            {
                Text = "按官方分类驱动 sample 结构，先保证映射清晰，再扩展视觉细节。",
                TextWrapping = TextWrapping.Wrap,
            },
        },
        new TabPane
        {
            Key = "code",
            Header = "Code",
            Content = new TextBlock
            {
                Text = "Tabs 当前通过 Items 集合接入 TabPane，更适合在代码里组织页面内容。",
                TextWrapping = TextWrapping.Wrap,
            },
        },
    ];
}
