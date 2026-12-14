using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class AnchoredOverlayTests
{
    [TestMethod]
    public void Dropdown_BoundOpenRequestCanBeClearedBeforeAttachment()
    {
        var dropdown = new Dropdown { Overlay = new DropdownMenu() };
        var changes = new List<bool>();
        dropdown.VisibleChange += (_, value) => changes.Add(value);
        dropdown.IsOpen = true;
        dropdown.IsOpen.Should().BeTrue();
        dropdown.Close();
        dropdown.IsOpen.Should().BeFalse();
        changes.Should().BeEmpty();
        dropdown.Open();
        dropdown.IsOpen.Should().BeFalse();
    }

    [TestMethod]
    public void Dropdown_RemovingOverlayOrDisablingCancelsPendingOpen()
    {
        var dropdown = new Dropdown { Overlay = new DropdownMenu() };
        dropdown.IsOpen = true;
        dropdown.Overlay = null;
        dropdown.IsOpen.Should().BeFalse();
        dropdown.Overlay = new DropdownMenu();
        dropdown.IsOpen = true;
        dropdown.IsEnabled = false;
        dropdown.IsOpen.Should().BeFalse();
    }

    [TestMethod]
    public void Popconfirm_ExplicitDecisionsAndBoundCloseRemainDistinct()
    {
        var control = new Popconfirm { Title = "Confirm" };
        int confirm = 0, cancel = 0, visibility = 0;
        control.Confirm += (_, _) => confirm++;
        control.Cancel += (_, _) => cancel++;
        control.VisibleChange += (_, _) => visibility++;
        control.IsOpen = true;
        control.Close();
        control.IsOpen.Should().BeFalse();
        cancel.Should().Be(0);
        control.IsOpen = true;
        control.IsOpen = false;
        cancel.Should().Be(0);
        control.RaiseConfirm();
        control.RaiseCancel();
        confirm.Should().Be(1);
        cancel.Should().Be(1);
        visibility.Should().Be(0);
        control.IsOpen = true;
        control.IsEnabled = false;
        control.IsOpen.Should().BeFalse();
    }
}
