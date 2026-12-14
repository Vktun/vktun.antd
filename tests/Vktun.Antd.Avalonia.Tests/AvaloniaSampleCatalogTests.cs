using Avalonia.Controls;
using Avalonia.VisualTree;
using FluentAssertions;
using Vktun.Antd.Avalonia.Sample.Catalog;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class AvaloniaSampleCatalogTests
{
    [TestMethod]
    public void Catalog_ShouldListEveryControlShownByWpfSample()
    {
        var expectedNames = new[]
        {
            "Button",
            "FloatButton",
            "TypographyTitle",
            "TypographyText",
            "TypographyParagraph",
            "Divider",
            "Row",
            "Col",
            "Space",
            "Flex",
            "Layout",
            "LayoutHeader",
            "LayoutSider",
            "LayoutContent",
            "LayoutFooter",
            "Splitter",
            "Breadcrumb",
            "BreadcrumbItem",
            "Dropdown",
            "DropdownMenu",
            "DropdownItem",
            "DropdownButton",
            "Menu",
            "Pagination",
            "Steps",
            "Step",
            "Tabs",
            "Checkbox",
            "CheckboxGroup",
            "Input",
            "PasswordInput",
            "ComboBox",
            "Select",
            "Form",
            "FormItem",
            "Radio",
            "RadioGroup",
            "DatePicker",
            "RangePicker",
            "Switch",
            "InputNumber",
            "Slider",
            "Avatar",
            "Badge",
            "Card",
            "Collapse",
            "CollapsePanel",
            "Descriptions",
            "DescriptionItem",
            "Empty",
            "List",
            "ListItem",
            "Tooltip",
            "Popover",
            "Table",
            "Tag",
            "Timeline",
            "Calendar",
            "Segmented",
            "Statistic",
            "Alert",
            "Drawer",
            "Message",
            "Modal",
            "Notification",
            "Popconfirm",
            "Progress",
            "Result",
            "Skeleton",
            "Spin",
            "Watermark",
        };

        CatalogControlCatalog.Items.Select(static item => item.Name)
            .Should()
            .Contain(expectedNames);
    }

    [TestMethod]
    public void Catalog_ShouldAdaptUnsupportedWpfOnlyControlsWithNativeAvaloniaControls()
    {
        var adaptedNames = new[]
        {
            "LayoutHeader",
            "LayoutSider",
            "LayoutContent",
            "LayoutFooter",
            "BreadcrumbItem",
            "DropdownButton",
            "DescriptionItem",
            "ListItem",
            "Message",
            "Modal",
            "Notification",
        };

        var adaptedItems = CatalogControlCatalog.Items
            .Where(item => adaptedNames.Contains(item.Name))
            .ToArray();

        adaptedItems
            .Should()
            .HaveCount(adaptedNames.Length)
            .And
            .OnlyContain(static item => item.Status == CatalogSupportStatus.NativeAdaptation);

        adaptedItems.Should().OnlyContain(static item => item.PreviewFactory != null);
        adaptedItems.Select(static item => item.PreviewFactory!.Invoke())
            .Should()
            .OnlyContain(static preview => preview != null);
        CatalogControlCatalog.Items.Should().NotContain(static item => item.Status == CatalogSupportStatus.Incompatible);
    }

    [TestMethod]
    public void CatalogPage_ShouldUseScrollableContentWithoutFixedPreviewHeights()
    {
        var page = CatalogControlCatalog.CreatePage("data-display");
        var wrapPanels = FindControlDescendants<WrapPanel>(page).ToArray();

        page.Should().BeOfType<ScrollViewer>();
        wrapPanels.Should().NotBeEmpty();
        wrapPanels.Should().OnlyContain(static panel => double.IsNaN(panel.ItemHeight));
    }

    [TestMethod]
    public void Catalog_SelectionGroupsShouldUseActualAntdControls()
    {
        var checkbox = CatalogControlCatalog.Items.Single(item => item.Name == "CheckboxGroup");
        var radio = CatalogControlCatalog.Items.Single(item => item.Name == "RadioGroup");
        checkbox.Status.Should().Be(CatalogSupportStatus.Compatible);
        radio.Status.Should().Be(CatalogSupportStatus.Compatible);
        checkbox.PreviewFactory!.Invoke().Should().BeOfType<CheckboxGroup>();
        radio.PreviewFactory!.Invoke().Should().BeOfType<RadioGroup>();
    }

    [TestMethod]
    public void Catalog_FormItemUsesActualAntdControl()
    {
        var item = CatalogControlCatalog.Items.Single(entry => entry.Name == "FormItem");
        item.Status.Should().Be(CatalogSupportStatus.Compatible);
        item.PreviewFactory!.Invoke().Should().BeOfType<FormItem>();
    }

    [TestMethod]
    public void Catalog_SelectUsesActualAntdControl()
    {
        var entry = CatalogControlCatalog.Items.Single(item => item.Name == "Select");
        entry.Status.Should().Be(CatalogSupportStatus.Compatible);
        FindControlDescendants<Select>(entry.PreviewFactory!.Invoke()).Should().HaveCount(2);
    }

    [TestMethod]
    public void Catalog_RangePickerUsesActualAntdControl()
    {
        var entry = CatalogControlCatalog.Items.Single(item => item.Name == "RangePicker");
        entry.Status.Should().Be(CatalogSupportStatus.Compatible);
        entry.PreviewFactory!.Invoke().Should().BeOfType<RangePicker>();
    }

    [TestMethod]
    public void Catalog_PopoverUsesActualAntdControlForAllTriggers()
    {
        var entry = CatalogControlCatalog.Items.Single(item => item.Name == "Popover");
        entry.Status.Should().Be(CatalogSupportStatus.Compatible);
        FindControlDescendants<Popover>(entry.PreviewFactory!.Invoke()).Should().HaveCount(3);
    }

    [TestMethod]
    public void Catalog_ResponsiveGridUsesActualRowAndCol()
    {
        foreach (var name in new[] { "Row", "Col" })
        {
            var entry = CatalogControlCatalog.Items.Single(item => item.Name == name);
            entry.Status.Should().Be(CatalogSupportStatus.Compatible);
            var row = (Row)entry.PreviewFactory!.Invoke();
            row.Children.OfType<Col>().Should().HaveCount(3);
        }
    }

    [TestMethod]
    public void Catalog_TypographyUsesActualAntdControls()
    {
        var title = CatalogControlCatalog.Items.Single(item => item.Name == "TypographyTitle");
        var text = CatalogControlCatalog.Items.Single(item => item.Name == "TypographyText");
        var paragraph = CatalogControlCatalog.Items.Single(item => item.Name == "TypographyParagraph");
        new[] { title, text, paragraph }.Should().OnlyContain(item => item.Status == CatalogSupportStatus.Compatible);
        FindControlDescendants<TypographyTitle>(title.PreviewFactory!.Invoke()).Should().HaveCount(5);
        FindControlDescendants<TypographyText>(text.PreviewFactory!.Invoke()).Should().NotBeEmpty();
        FindControlDescendants<TypographyParagraph>(paragraph.PreviewFactory!.Invoke()).Should().HaveCount(2);
    }

    private static IEnumerable<T> FindControlDescendants<T>(Control root)
        where T : Control
    {
        if (root is T matched)
        {
            yield return matched;
        }

        foreach (var child in GetControlChildren(root))
        {
            foreach (var descendant in FindControlDescendants<T>(child))
            {
                yield return descendant;
            }
        }
    }

    private static IEnumerable<Control> GetControlChildren(Control root)
    {
        if (root is Panel panel)
        {
            return panel.Children.OfType<Control>();
        }

        if (root is Border { Child: Control borderChild })
        {
            return [borderChild];
        }

        if (root is ContentControl { Content: Control contentChild })
        {
            return [contentChild];
        }

        return root.GetVisualChildren().OfType<Control>();
    }
}
