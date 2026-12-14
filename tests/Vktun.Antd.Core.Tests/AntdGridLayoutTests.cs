using FluentAssertions;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdGridLayoutTests
{
    [TestMethod]
    public void Resolve_ResponsiveInheritsAndLegacyUsesExactBand()
    {
        AntdGridOverride[] options = [new(24), new(12, 0), new(8), new(0, -1), new(0, -1), new(0, -1)];
        AntdGridLayout.Resolve(576, new(6, 4), options, AntdGridLayoutMode.Responsive).Should().Be(new AntdGridColumn(12, 0));
        AntdGridLayout.Resolve(1440, new(6, 4), options, AntdGridLayoutMode.Responsive).Should().Be(new AntdGridColumn(8, 0));
        AntdGridLayout.Resolve(1440, new(6, 4), options, AntdGridLayoutMode.Legacy).Should().Be(new AntdGridColumn(6, 4));
        AntdGridLayout.Resolve(575, new(6, 4), options, AntdGridLayoutMode.Responsive).Should().Be(new AntdGridColumn(24, 0));
    }

    [TestMethod]
    public void Resolve_LegacyXxlFallsBackToXlIndependently()
    {
        AntdGridOverride[] options = [new(), new(), new(), new(), new(6, 3), new(0, 4)];
        AntdGridLayout.Resolve(1600, new(24), options, AntdGridLayoutMode.Legacy).Should().Be(new AntdGridColumn(6, 4));
    }

    [TestMethod]
    public void Plan_ResponsiveKeepsEqualTracksAcrossWrappedLines()
    {
        var plan = AntdGridLayout.Plan(252, 12, true, [new(12), new(12), new(12)], AntdGridLayoutMode.Responsive);
        plan.Should().HaveCount(2);
        plan[0].Cells[0].Width.Should().Be(120);
        plan[1].Cells[0].Width.Should().Be(120);
        plan[0].Width.Should().Be(252);
        plan[1].Width.Should().Be(120);
        var legacy = AntdGridLayout.Plan(252, 12, true, [new(12), new(12), new(12)], AntdGridLayoutMode.Legacy);
        legacy[1].Cells[0].Width.Should().Be(126);
    }

    [TestMethod]
    public void Plan_OffsetsAndNoWrapRespectBudget()
    {
        AntdGridColumn[] columns = [new(8, 4), new(12), new(6)];
        var wrapped = AntdGridLayout.Plan(240, 0, true, columns, AntdGridLayoutMode.Responsive);
        wrapped.Should().HaveCount(2);
        wrapped[0].Cells[0].OffsetWidth.Should().Be(40);
        wrapped[0].Width.Should().Be(240);
        AntdGridLayout.Plan(240, 0, false, columns, AntdGridLayoutMode.Responsive).Single().Width.Should().Be(300);
    }

    [TestMethod]
    public void Plan_ClampsNarrowGutterAndIntrinsicWidthIsFinite()
    {
        var line = AntdGridLayout.Plan(10, 100, true, [new(1), new(23)], AntdGridLayoutMode.Responsive).Single();
        line.Cells.Should().OnlyContain(cell => cell.Width >= 0 && double.IsFinite(cell.Width));
        line.Width.Should().BeApproximately(10, 0.00001);
        AntdGridLayout.IntrinsicWidth(80, 8, 8).Should().Be(256);
    }
}
