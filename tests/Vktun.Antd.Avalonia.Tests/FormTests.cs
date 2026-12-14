using FluentAssertions;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class FormTests
{
    [TestMethod]
    public void Rules_ValidateRequiredLengthAndPattern()
    {
        var required = new RequiredRule();
        required.Validate(null).Should().BeFalse();
        required.Validate("  ").Should().BeFalse();
        required.Validate(Array.Empty<string>()).Should().BeFalse();
        required.Validate(false).Should().BeTrue();
        var length = new LengthRule { Min = 2, Max = 4 };
        length.Validate("a").Should().BeFalse();
        length.Validate("abc").Should().BeTrue();
        length.Validate("abcde").Should().BeFalse();
        var pattern = new PatternRule { Pattern = "^[A-Z]+$" };
        pattern.Validate("ABC").Should().BeTrue();
        pattern.Validate("abc").Should().BeFalse();
        pattern.Pattern = "[";
        pattern.Validate("abc").Should().BeFalse();
    }

    [TestMethod]
    public void FormItem_RulesAreIsolatedAndFeedbackResets()
    {
        var a = new FormItem { Help = "Hint" };
        var b = new FormItem();
        a.Rules!.Add(new LengthRule { Min = 3, Message = "Too short" });
        b.Rules.Should().BeEmpty();
        a.Validate("a").Should().BeFalse();
        a.ValidateStatus.Should().Be(AntdFormValidateStatus.Error);
        a.DisplayHelp.Should().Be("Too short");
        a.ResetValidation();
        a.ValidateStatus.Should().Be(AntdFormValidateStatus.Default);
        a.DisplayHelp.Should().Be("Hint");
        a.Validate("abc").Should().BeTrue();
    }

    [TestMethod]
    public void Form_ValidatesAllFieldsAndOnlySubmitsOnSuccess()
    {
        var text = new Input { Text = "" };
        var first = new FormItem { Required = true, Content = text };
        var second = new FormItem { Required = true, Content = new RadioGroup() };
        var form = new Form { Children = { first, second } };
        int success = 0, failure = 0;
        form.FormSubmit += (_, _) => success++;
        form.FormSubmitFailed += (_, _) => failure++;
        form.SubmitForm();
        first.ValidateStatus.Should().Be(AntdFormValidateStatus.Error);
        second.ValidateStatus.Should().Be(AntdFormValidateStatus.Error);
        failure.Should().Be(1);
        success.Should().Be(0);
        text.Text = "Name";
        ((RadioGroup)second.Content!).Value = "a";
        form.SubmitForm();
        success.Should().Be(1);
        form.ResetValidation();
        text.Text.Should().Be("Name");
        first.ValidateStatus.Should().Be(AntdFormValidateStatus.Default);
    }

    [TestMethod]
    public void Form_ModelAndExplicitValueHaveDefinedPrecedence()
    {
        var item = new FormItem { FieldName = "name", Required = true, Content = new Input { Text = "editor" } };
        var form = new Form
        {
            Model = new Dictionary<string, object?> { ["name"] = "" },
            Children = { item },
        };
        form.Validate().Should().BeFalse();
        form.Model["name"] = "model";
        form.Validate().Should().BeTrue();
        item.Value = "";
        form.Validate().Should().BeFalse();
        item.Value = "explicit";
        form.Validate().Should().BeTrue();
    }

    [TestMethod]
    public void Form_DoesNotValidateNestedFormFields()
    {
        var inner = new Form { Children = { new FormItem { Required = true } } };
        var outer = new Form { Children = { inner } };
        outer.Validate().Should().BeTrue();
        inner.Validate().Should().BeFalse();
    }
}
