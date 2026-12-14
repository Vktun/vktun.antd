using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class GridLayoutTests
{
    private static void Layout(Row row, double width)
    {
        row.Measure(new Size(width, double.PositiveInfinity));
        row.Arrange(new Rect(0, 0, width, row.DesiredSize.Height));
    }

    private static Col Column(int span, double height = 20) => new() { Span = span, Height = height };

    [TestMethod]
    public void Row_LegacyModePreservesPerLineTrackWidths()
    {
        var a = Column(12);
        var b = Column(12);
        var c = Column(12);
        var row = new Row { LayoutMode = AntdGridLayoutMode.Legacy, Gutter = 12, Children = { a, b, c } };
        Layout(row, 252);
        a.Bounds.Width.Should().Be(120);
        c.Bounds.Width.Should().Be(126);
        row.LayoutMode = AntdGridLayoutMode.Responsive;
        Layout(row, 252);
        c.Bounds.Width.Should().Be(120);
    }

    [TestMethod]
    public void Row_ThreeEqualColumnsFitWithGutter()
    {
        var a = Column(8);
        var b = Column(8);
        var c = Column(8);
        var row = new Row { Gutter = 12, Children = { a, b, c } };
        Layout(row, 240);
        a.Bounds.Width.Should().BeApproximately(72, 0.01);
        b.Bounds.X.Should().BeApproximately(84, 0.01);
        c.Bounds.Right.Should().BeApproximately(240, 0.01);
        c.Bounds.Y.Should().Be(0);
    }

    [TestMethod]
    public void Row_WrapsOnSpanBudgetAndRetainsAlignedTracks()
    {
        var a = Column(12);
        var b = Column(12);
        var c = Column(12);
        var row = new Row { Gutter = 12, RowGutter = 8, Children = { a, b, c } };
        Layout(row, 252);
        c.Bounds.Y.Should().Be(28);
        c.Bounds.Width.Should().Be(a.Bounds.Width);
        row.DesiredSize.Height.Should().Be(48);
    }

    [TestMethod]
    public void Row_RespondsToBreakpointsAndInheritedOverrides()
    {
        var a = new Col { Span = 8, XsSpan = 24, SmSpan = 12, MdSpan = 8, Height = 20 };
        var b = new Col { Span = 8, XsSpan = 24, SmSpan = 12, MdSpan = 8, Height = 20 };
        var c = new Col { Span = 8, XsSpan = 24, SmSpan = 12, MdSpan = 8, Height = 20 };
        var row = new Row { Children = { a, b, c } };
        Layout(row, 575);
        c.Bounds.Y.Should().Be(40);
        Layout(row, 576);
        c.Bounds.Y.Should().Be(20);
        Layout(row, 768);
        c.Bounds.Y.Should().Be(0);
        Layout(row, 1200);
        c.Bounds.Width.Should().Be(400);
    }

    [TestMethod]
    public void Row_OffsetsCanBeExplicitlyResetAndInvalidateLayout()
    {
        var child = new Col { Span = 8, Offset = 4, SmOffset = 0, Height = 20 };
        var row = new Row { Children = { child } };
        Layout(row, 240);
        child.Bounds.X.Should().Be(40);
        Layout(row, 600);
        child.Bounds.X.Should().Be(0);
        child.SmOffset = 2;
        Layout(row, 600);
        child.Bounds.X.Should().Be(50);
        child.Span = 99;
        child.Span.Should().Be(24);
        Layout(row, 600);
        child.Bounds.X.Should().Be(0);
    }

    [TestMethod]
    public void Row_AlignsAndSkipsInvisibleChildren()
    {
        var a = Column(6);
        var b = Column(6, 40);
        var hidden = Column(24);
        hidden.IsVisible = false;
        var row = new Row { Justify = HorizontalAlignment.Center, Align = VerticalAlignment.Bottom, Children = { a, hidden, b } };
        Layout(row, 240);
        a.Bounds.X.Should().Be(60);
        a.Bounds.Y.Should().Be(20);
        b.Bounds.Y.Should().Be(0);
    }

    [TestMethod]
    public void Row_UnconstrainedMeasureAndNarrowGutterStayFinite()
    {
        var child = new Col { Width = 80, Height = 20, Span = 8 };
        var row = new Row { Gutter = 8, Children = { child } };
        row.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        double.IsFinite(row.DesiredSize.Width).Should().BeTrue();
        row.DesiredSize.Width.Should().BeGreaterThan(0);
        var narrow = new Row { Gutter = 100, Children = { Column(1), Column(23) } };
        Layout(narrow, 10);
        narrow.Children.Should().OnlyContain(c => double.IsFinite(c.Bounds.Width) && c.Bounds.Width >= 0);
    }
}
