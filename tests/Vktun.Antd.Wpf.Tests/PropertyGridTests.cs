using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Windows;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class PropertyGridTests
{
    [TestMethod]
    public void PropertyGrid_ShouldDiscoverGroupFilterAndValidateBeforeWrite()
    {
        WpfTestHost.Run(() =>
        {
            var model = new Settings();
            var grid = new PropertyGrid { SelectedObject = model };
            grid.Groups.Select(g => g.Name).Should().Contain(new[] { "Network", "Device" });
            grid.Entries.Select(p => p.Name).Should().NotContain(new[] { nameof(Settings.Hidden), nameof(Settings.Secret) });

            var port = grid.Entries.Single(p => p.Name == nameof(Settings.Port));
            port.DisplayName.Should().Be("TCP port");
            port.TextValue = "70000";
            model.Port.Should().Be(502);
            grid.HasErrors.Should().BeTrue();
            port.Error.Should().NotBeNullOrWhiteSpace();

            grid.SearchText = "Device";
            grid.Groups.Should().ContainSingle(g => g.Name == "Device");
            grid.HasErrors.Should().BeTrue();

            port.TextValue = "1502";
            model.Port.Should().Be(1502);
            grid.HasErrors.Should().BeFalse();
            port.TextValue = "invalid";
            model.Port.Should().Be(1502);
            grid.HasErrors.Should().BeTrue();
            grid.Refresh();
            grid.HasErrors.Should().BeFalse();

            var serial = grid.Entries.Single(p => p.Name == nameof(Settings.Serial));
            serial.IsReadOnly.Should().BeTrue();
            serial.TrySetValue("new").Should().BeFalse();
            model.Serial.Should().Be("P-001");
        });
    }

    [TestMethod]
    public void PropertyGrid_ShouldPreserveScalarPrecisionAndSupportTypedEditors()
    {
        WpfTestHost.Run(() =>
        {
            var model = new Settings();
            var grid = new PropertyGrid { SelectedObject = model };
            var precise = grid.Entries.Single(p => p.Name == nameof(Settings.Precise));
            var value = 9007199254740993.123456789m;
            precise.TextValue = value.ToString(CultureInfo.CurrentCulture);
            model.Precise.Should().Be(value);

            var enabled = grid.Entries.Single(p => p.Name == nameof(Settings.Enabled));
            enabled.EditorKind.Should().Be(PropertyGridEditorKind.Boolean);
            enabled.TrySetValue(false).Should().BeTrue();
            model.Enabled.Should().BeFalse();

            var mode = grid.Entries.Single(p => p.Name == nameof(Settings.Mode));
            mode.EditorKind.Should().Be(PropertyGridEditorKind.Enum);
            mode.TrySetValue(Mode.Manual).Should().BeTrue();
            model.Mode.Should().Be(Mode.Manual);

            grid.IsReadOnly = true;
            grid.Entries.Should().OnlyContain(p => p.IsReadOnly);
        });
    }

    [TestMethod]
    public void PropertyGrid_ShouldApplyTemplateAndShowEditors()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var grid = new PropertyGrid { SelectedObject = new Settings(), Height = 380 };
            var window = CreateWindow(grid, width: 600, height: 440);
            try
            {
                window.Show();
                grid.ApplyTemplate();
                WpfTestHost.Pump();
                grid.Template.FindName("PART_Groups", grid).Should().NotBeNull();
                FindVisualChildren<Input>(grid).Should().NotBeEmpty();
                FindVisualChildren<Checkbox>(grid).Should().NotBeEmpty();
                FindVisualChildren<ComboBox>(grid).Should().NotBeEmpty();
            }
            finally { window.Close(); }
        });
    }

    private enum Mode { Automatic, Manual }

    private sealed class Settings
    {
        [Category("Network"), DisplayName("TCP port"), Range(1, 65535)]
        public int Port { get; set; } = 502;

        [Category("Device"), ReadOnly(true)]
        public string Serial { get; } = "P-001";

        [Category("Device")]
        public decimal Precise { get; set; }

        [Category("Device")]
        public bool Enabled { get; set; } = true;

        [Category("Device")]
        public Mode Mode { get; set; }

        [Browsable(false)]
        public string Hidden { get; set; } = "hidden";

        [PasswordPropertyText(true)]
        public string Secret { get; set; } = "secret";
    }
}
