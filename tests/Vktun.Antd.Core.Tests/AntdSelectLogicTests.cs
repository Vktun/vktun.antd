using System.Collections;
using System.Collections.ObjectModel;
using FluentAssertions;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdSelectLogicTests
{
    private sealed record Label(string Name);
    private sealed record Option(int Id, Label? Details, bool Disabled = false);

    [TestMethod]
    public void Filter_ResolvesNestedPathsAndPreservesOrder()
    {
        var a = new Option(1, new Label("Pump"));
        var b = new Option(2, new Label("Valve"));
        var c = new Option(3, null);
        object?[] source = [a, null, b, c];
        AntdSelectLogic.Filter(source, " VAL ", true, "Details.Name").Should().Equal(b);
        AntdSelectLogic.Filter(source, "VAL", false, "Details.Name").Should().Equal(a, b, c);
        AntdSelectLogic.DisplayText(c, "Details.Name").Should().BeEmpty();
        AntdSelectLogic.ReadPath(a, "Missing.Name").Should().BeNull();
    }

    [TestMethod]
    public void Snapshot_IndependentOfFilteredOptionsAndDeduplicated()
    {
        var values = new ArrayList { "A", null, "B", "A" };
        var snapshot = AntdSelectLogic.Snapshot(true, null, values);
        values.Clear();
        snapshot.Should().Equal("A", "B");
        AntdSelectLogic.Snapshot(false, "C", values).Should().Equal("C");
    }

    [TestMethod]
    public void Resolve_UsesActualSourceOptionAndChecksDisabled()
    {
        var a = new Option(1, new Label("A"));
        var b = new Option(2, new Label("B"), true);
        AntdSelectLogic.TryResolveOption(new[] { a, b }, a with { }, "Disabled", out var found).Should().BeTrue();
        found.Should().BeSameAs(a);
        AntdSelectLogic.TryResolveOption(new[] { a, b }, b, "Disabled", out _).Should().BeFalse();
        AntdSelectLogic.TryResolveOption(new[] { a, b }, "unknown", "Disabled", out _).Should().BeFalse();
    }

    [TestMethod]
    public void Toggle_PreservesTypedCollectionAndRemovesAllDuplicates()
    {
        var values = new ObservableCollection<string> { "A", "A", "B" };
        AntdSelectLogic.Toggle(values, "A");
        values.Should().Equal("B");
        AntdSelectLogic.Toggle(values, "C");
        values.Should().Equal("B", "C");
        AntdSelectLogic.ToggleSnapshot(values, "B").Should().Equal("C");
        values.Should().Equal("B", "C");
    }
}
