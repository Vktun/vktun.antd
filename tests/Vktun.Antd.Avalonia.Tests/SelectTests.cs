using System.Collections.ObjectModel;
using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class SelectTests
{
    private sealed record Option(string Name, bool Disabled = false);

    [TestMethod]
    public void Select_FiltersByDisplayPathWithoutLosingCommittedSelection()
    {
        var a = new Option("Beijing");
        var b = new Option("Shanghai");
        var source = new ObservableCollection<Option> { a, b };
        var select = new Select { ItemsSource = source, DisplayMemberPath = "Name" };
        select.CommitItem(a);
        select.SearchText = "shang";
        select.VisibleItems.Should().Equal(b);
        select.CommittedItems.Should().Equal(a);
        source.Add(new Option("Shangrao"));
        select.VisibleItems.Should().HaveCount(2);
        select.FilterLocally = false;
        select.VisibleItems.Should().HaveCount(3);
        select.ItemsSource = new[] { b };
        select.CommittedItems.Should().Equal(a);
        source.Clear();
        select.VisibleItems.Should().Equal(b);
    }

    [TestMethod]
    public void Select_MultipleChangesPreserveTypedObservableCollection()
    {
        var a = new Option("A");
        var b = new Option("B");
        var values = new ObservableCollection<Option> { a };
        var select = new Select { ItemsSource = new[] { a, b }, IsMultiple = true, SelectedItems = values };
        int changes = 0;
        select.SelectionChanged += (_, _) => changes++;
        select.CommitItem(b);
        select.SelectedItems.Should().BeSameAs(values);
        values.Should().Equal(a, b);
        changes.Should().Be(1);
        select.CommitItem(a);
        values.Should().Equal(b);
        values.Add(a);
        select.CommittedItems.Should().Equal(b, a);
        select.ItemsSource = Array.Empty<Option>();
        select.RemoveItem(b);
        values.Should().Equal(a);
        select.ClearSelection();
        values.Should().BeEmpty();
    }

    [TestMethod]
    public void Select_RejectsDisabledLoadingAndUnknownOptions()
    {
        var enabled = new Option("A");
        var disabled = new Option("B", true);
        var select = new Select { ItemsSource = new[] { enabled, disabled }, DisabledMemberPath = "Disabled" };
        select.CommitItem(disabled);
        select.CommitItem(new Option("Unknown"));
        select.SelectedItem.Should().BeNull();
        select.Loading = true;
        select.CommitItem(enabled);
        select.SelectedItem.Should().BeNull();
        select.Loading = false;
        select.CommitItem(enabled);
        select.SelectedItem.Should().Be(enabled);
        select.IsEnabled = false;
        select.ClearSelection();
        select.SelectedItem.Should().Be(enabled);
    }

    [TestMethod]
    public void Select_IntegratesWithRequiredFormField()
    {
        var select = new Select { ItemsSource = new[] { "A", "B" }, IsMultiple = true };
        var form = new Form { Children = { new FormItem { Required = true, Content = select } } };
        form.Validate().Should().BeFalse();
        select.CommitItem("A");
        form.Validate().Should().BeTrue();
        select.ClearSelection();
        form.Validate().Should().BeFalse();
    }
    [TestMethod]
    public void Select_TenThousandOptionsRetainsSelectionAcrossRepeatedFiltering()
    {
        var source = new ObservableCollection<string>(Enumerable.Range(0, 10000)
            .Select(i => $"Device {i:D5}"));
        var values = new ObservableCollection<string>();
        var select = new Select { ItemsSource = source, IsMultiple = true, SelectedItems = values };
        select.CommitItem(source[0]);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 9990; i < 10000; i++)
        {
            select.SearchText = i.ToString("D5");
            select.VisibleItems.Should().Equal(source[i]);
            select.CommitItem(source[i]);
        }
        select.SearchText = "missing";
        select.VisibleItems.Should().BeEmpty();
        select.CommittedItems.Should().HaveCount(11);
        select.SelectedItems.Should().BeSameAs(values);
        source.Add("missing device");
        select.VisibleItems.Should().Equal("missing device");
        select.CommittedItems.Should().HaveCount(11);
        System.Diagnostics.Trace.WriteLine($"Avalonia Select repeated 10k filtering: {watch.ElapsedMilliseconds} ms");
    }

    [TestMethod]
    public void Select_ExternalCollectionsDoNotRootDiscardedControls()
    {
        var source = new ObservableCollection<string> { "A", "B" };
        var values = new ObservableCollection<string> { "A" };
        var references = Enumerable.Range(0, 25)
            .Select(_ => CreateDiscardedSelect(source, values)).ToArray();

        for (int cycle = 0; cycle < 3; cycle++)
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        }
        references.Count(reference => reference.IsAlive).Should().Be(0,
            "long-lived bound collections must not hold discarded controls");
        // Exercise dead weak listeners, then keep both collections alive until after collection.
        source.Add("C");
        values.Add("B");
        GC.KeepAlive(source);
        GC.KeepAlive(values);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static WeakReference CreateDiscardedSelect(ObservableCollection<string> source, ObservableCollection<string> values)
    {
        var select = new Select { ItemsSource = source, IsMultiple = true, SelectedItems = values };
        select.SearchText = "A";
        return new WeakReference(select);
    }
}
