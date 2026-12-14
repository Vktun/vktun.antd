using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class RangePickerTests
{
    private static readonly DateTime Day = new(2026, 12, 14);

    [TestMethod]
    public void RangePicker_RejectsInvertedAndOutOfBoundsRanges()
    {
        var picker = new RangePicker { MinDate = Day.AddDays(-10), MaxDate = Day };
        picker.TrySetRange(Day.AddDays(-2), Day).Should().BeTrue();
        picker.TrySetRange(Day, Day.AddDays(-1)).Should().BeFalse();
        picker.TrySetRange(Day.AddDays(-11), Day).Should().BeFalse();
        picker.TrySetRange(Day, Day.AddDays(1)).Should().BeFalse();
        picker.StartValue.Should().Be(Day.AddDays(-2));
        picker.EndValue.Should().Be(Day);
        picker.IsRangeValid.Should().BeTrue();
    }

    [TestMethod]
    public void RangePicker_ExternalValuesAreNotSilentlyRewritten()
    {
        var picker = new RangePicker { StartValue = Day };
        picker.IsRangeValid.Should().BeFalse();
        picker.EndValue = Day.AddDays(-1);
        picker.IsRangeValid.Should().BeFalse();
        picker.EndValue.Should().Be(Day.AddDays(-1));
        picker.EndValue = Day;
        picker.IsRangeValid.Should().BeTrue();
        picker.MaxDate = Day.AddDays(-1);
        picker.IsRangeValid.Should().BeFalse();
    }

    [TestMethod]
    public void RangePicker_PresetsAndClearNotifyOncePerOperation()
    {
        var picker = new RangePicker();
        int changes = 0;
        picker.ValueChanged += (_, _) => changes++;
        picker.TryApplyTrailingDays(7, Day).Should().BeTrue();
        picker.StartValue.Should().Be(Day.AddDays(-6));
        picker.EndValue.Should().Be(Day);
        changes.Should().Be(1);
        picker.Clear();
        changes.Should().Be(2);
        picker.StartValue.Should().BeNull();
        picker.EndValue.Should().BeNull();
        picker.IsRangeValid.Should().BeTrue();
        picker.TryApplyTrailingDays(0, Day).Should().BeFalse();
    }

    [TestMethod]
    public void RangePicker_FormRejectsIncompleteAndRequiredEmptyRanges()
    {
        var picker = new RangePicker();
        var field = new FormItem { Required = true, Content = picker };
        var form = new Form { Children = { field } };
        form.Validate().Should().BeFalse();
        picker.StartValue = Day;
        form.Validate().Should().BeFalse();
        picker.EndValue = Day;
        form.Validate().Should().BeTrue();
        picker.Clear();
        field.Required = false;
        form.Validate().Should().BeTrue();
        picker.EndValue = Day;
        form.Validate().Should().BeFalse();
    }

    [TestMethod]
    public void RangePicker_DisabledDoesNotCommitOrClear()
    {
        var picker = new RangePicker { StartValue = Day, EndValue = Day, IsDisabled = true };
        picker.TrySetRange(Day.AddDays(-1), Day).Should().BeFalse();
        picker.Clear();
        picker.StartValue.Should().Be(Day);
        picker.EndValue.Should().Be(Day);
    }
}
