using Avalonia.Controls;
using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class PopoverTests
{
    [TestMethod]
    public void Popover_DetachedOpenRequestDoesNotRaiseActualVisibility()
    {
        var popover = new Popover { Title = "Heading", PopoverContent = "Body" };
        int events = 0;
        popover.VisibleChange += (_, _) => events++;
        popover.Open();
        popover.IsOpen.Should().BeTrue();
        events.Should().Be(0);
        popover.Close();
        popover.IsOpen.Should().BeFalse();
        events.Should().Be(0);
    }

    [TestMethod]
    public void Popover_TriggerChangeAndDisableCancelOpenRequest()
    {
        var popover = new Popover();
        popover.Open();
        popover.Trigger = AntdPopoverTrigger.Click;
        popover.IsOpen.Should().BeFalse();
        popover.Open();
        popover.IsEnabled = false;
        popover.IsOpen.Should().BeFalse();
        popover.Open();
        popover.IsOpen.Should().BeFalse();
    }

    [TestMethod]
    public void Popover_PropertiesRoundTripAndInvalidDimensionsAreRejected()
    {
        var content = new TextBlock { Text = "Rich content" };
        var popover = new Popover
        {
            Trigger = AntdPopoverTrigger.Focus,
            PopoverContent = content,
            Placement = PlacementMode.Right,
            OverlayMinWidth = 180,
            OverlayMaxWidth = 360,
            MouseEnterDelay = 120,
        };
        popover.PopoverContent.Should().BeSameAs(content);
        popover.Trigger.Should().Be(AntdPopoverTrigger.Focus);
        popover.Placement.Should().Be(PlacementMode.Right);
        popover.OverlayMaxWidth.Should().Be(360);
        popover.MouseEnterDelay.Should().Be(120);
        Action invalid = () => popover.OverlayMaxWidth = -1;
        invalid.Should().Throw<ArgumentException>();
    }
}
