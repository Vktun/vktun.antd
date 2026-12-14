using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vktun.Antd.Wpf;

namespace Vktun.Antd.Wpf.Sample.Pages;

public partial class DataEntryPage : UserControl
{
    public DataEntryPage()
    {
        InitializeComponent();
        DataContext = this;
    }

    public PumpSettings DeviceSettings { get; } = new();

    public enum CommunicationProtocol { ModbusTcp, ModbusRtu, OpcUa }

    public sealed class PumpSettings
    {
        [Category("基本信息"), DisplayName("设备编号"), ReadOnly(true)]
        public string DeviceCode { get; } = "P-001";

        [Category("基本信息"), DisplayName("设备名称"), Required]
        public string DeviceName { get; set; } = "循环水泵";

        [Category("通讯配置"), DisplayName("通讯协议")]
        public CommunicationProtocol Protocol { get; set; } = CommunicationProtocol.ModbusTcp;

        [Category("通讯配置"), DisplayName("IP 地址"), Required]
        public string Address { get; set; } = "192.168.1.100";

        [Category("通讯配置"), DisplayName("端口"), Range(1, 65535)]
        public int Port { get; set; } = 502;

        [Category("通讯配置"), DisplayName("采集周期 (ms)"), Range(100, 60000)]
        [Description("允许范围 100–60000 毫秒")]
        public int PollInterval { get; set; } = 1000;

        [Category("通讯配置"), DisplayName("启用通讯")]
        public bool Enabled { get; set; } = true;

        [Category("运行参数"), DisplayName("目标频率 (Hz)"), Range(0, 50)]
        public decimal TargetFrequency { get; set; } = 45.5m;
    }

    public sealed record DeviceOption(string Name);
    public DeviceOption[] DeviceOptions { get; } = Enumerable.Range(1, 1000)
        .Select(i => new DeviceOption($"设备 {i:D4}")).ToArray();
    public object? SelectedDevice { get; set; }
    public IList SelectedDevices { get; set; } = new ArrayList();

    public IList SelectedRegions { get; } = new ArrayList { "beijing", "shanghai" };

    public object SelectedChannel { get; set; } = "mail";

    public IDictionary<string, object?> FormModel { get; } = new Dictionary<string, object?>
    {
        ["name"] = "Antd WPF",
        ["environment"] = "Production",
    };

    private void ValidateFormButton_OnClick(object sender, RoutedEventArgs e)
    {
        var owner = Window.GetWindow(this);
        if (owner is null)
        {
            return;
        }

        var form = FindVisualDescendant<Form>(this);
        if (form is null)
        {
            return;
        }

        var isValid = form.Validate();
        AntdServices.Message.Show(
            owner,
            isValid ? "表单校验通过。" : "请检查必填项。",
            isValid ? MessageKind.Success : MessageKind.Warning);
    }

    private static T? FindVisualDescendant<T>(DependencyObject root)
        where T : DependencyObject
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < count; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (child is T typedChild)
            {
                return typedChild;
            }

            var nested = FindVisualDescendant<T>(child);
            if (nested is not null)
            {
                return nested;
            }
        }

        return null;
    }
}
