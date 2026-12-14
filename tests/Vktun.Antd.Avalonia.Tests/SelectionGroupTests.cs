using System.Collections.ObjectModel;
using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class SelectionGroupTests
{
    [TestMethod]
    public void CheckboxGroup_SynchronizesCollectionAndUntracksRemovedItems()
    {
        var values = new ObservableCollection<string> { "a" };
        var a = new Checkbox { Tag = "a" };
        var b = new Checkbox { Tag = "b" };
        var group = new CheckboxGroup { Value = values };
        group.Items.Add(a);
        group.Items.Add(b);
        a.IsChecked.Should().BeTrue();
        b.IsChecked.Should().BeFalse();

        int notifications = 0;
        group.ValueChanged += (_, _) => notifications++;
        b.IsChecked = true;
        values.Should().Equal("a", "b");
        notifications.Should().Be(1);
        values.Remove("a");
        a.IsChecked.Should().BeFalse();

        group.Items.Remove(b);
        b.IsChecked = false;
        values.Should().Equal("b");
        group.IsDisabled = true;
        group.IsEffectivelyEnabled.Should().BeFalse();
    }

    [TestMethod]
    public void RadioGroup_SynchronizesSingleSelectionAndButtonStyle()
    {
        var a = new Radio { Tag = "a" };
        var b = new Radio { Tag = "b" };
        var group = new RadioGroup { Value = "a" };
        group.Items.Add(a);
        group.Items.Add(b);
        a.IsChecked.Should().BeTrue();
        b.IsChecked.Should().BeFalse();

        b.IsChecked = true;
        group.Value.Should().Be("b");
        a.IsChecked.Should().BeFalse();
        group.Value = null;
        b.IsChecked.Should().BeFalse();

        group.IsButtonStyle = true;
        a.ButtonStyle.Should().Be(AntdRadioButtonStyle.Outline);
        group.ButtonStyle = AntdRadioButtonStyle.Solid;
        b.ButtonStyle.Should().Be(AntdRadioButtonStyle.Solid);

        group.Items.Remove(b);
        b.IsChecked = true;
        group.Value.Should().BeNull();
    }

    [TestMethod]
    public void SelectionGroups_OptionsCanBeReplacedAndCleared()
    {
        var checkbox = new CheckboxGroup { Options = new[] { "a", "b" } };
        checkbox.Items.Should().HaveCount(2);
        checkbox.Options = new[] { "c" };
        checkbox.Items.Should().HaveCount(1);
        checkbox.Options = null;
        checkbox.Items.Should().BeEmpty();

        var radio = new RadioGroup { Options = new[] { "a", "b" }, Value = "a" };
        radio.Items.Should().HaveCount(2);
        radio.Options = null;
        radio.Items.Should().BeEmpty();
    }
}
