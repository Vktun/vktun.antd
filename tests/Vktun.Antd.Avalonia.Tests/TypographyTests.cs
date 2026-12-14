using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class TypographyTests
{
    [TestMethod]
    public void TypographyTitle_ClampsHeadingLevelAndRetainsText()
    {
        var title = new TypographyTitle { Level = 0, Text = "Heading" };
        title.Level.Should().Be(1);
        title.Level = 6;
        title.Level.Should().Be(5);
        title.Text.Should().Be("Heading");
    }

    [TestMethod]
    public void TypographyText_ExposesIndependentDecorationsAndSemanticType()
    {
        var text = new TypographyText
        {
            Text = "Complete text", Type = AntdTypographyType.Warning,
            Mark = true, Strong = true, Code = true, Delete = true, Underline = true,
        };
        text.Type.Should().Be(AntdTypographyType.Warning);
        text.Mark.Should().BeTrue();
        text.Strong.Should().BeTrue();
        text.Code.Should().BeTrue();
        text.Delete.Should().BeTrue();
        text.Underline.Should().BeTrue();
        text.Text.Should().Be("Complete text");
    }

    [TestMethod]
    public void TypographyParagraph_EllipsisDoesNotChangeSourceText()
    {
        const string source = "A long paragraph with its original source text.";
        var paragraph = new TypographyParagraph { Text = source, Ellipsis = true, EllipsisRows = 0 };
        paragraph.EllipsisRows.Should().Be(1);
        paragraph.EllipsisRows = 3;
        paragraph.EllipsisRows.Should().Be(3);
        paragraph.Text.Should().Be(source);
        paragraph.Ellipsis = false;
        paragraph.Text.Should().Be(source);
    }

    [TestMethod]
    public async Task Typography_CopyWithoutDesktopClipboardReturnsFalse()
    {
        var text = new TypographyText { Text = "Full text", IsCopyable = true };
        (await text.CopyAsync()).Should().BeFalse();
        text.Text.Should().Be("Full text");
        text.IsCopyable = false;
        (await text.CopyAsync()).Should().BeFalse();
    }
}
