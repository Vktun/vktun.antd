using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FluentAssertions;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class FormTests
{
    [TestMethod]
    public void FormItem_RulesAreIndependentAndRequiredIsEnforced()
    {
        WpfTestHost.Run(() =>
        {
            var first = new FormItem { Required = true, Help = "Hint" };
            var second = new FormItem();
            first.Rules.Add(new RequiredRule { Message = "Required name" });
            second.Rules.Should().BeEmpty();
            first.Rules.Should().NotBeSameAs(second.Rules);
            first.Validate(" ").Should().BeFalse();
            first.ErrorMessage.Should().Be("Required name");
            first.DisplayHelp.Should().Be("Required name");
            first.ResetValidation();
            first.DisplayHelp.Should().Be("Hint");
            first.ValidateStatus.Should().Be(AntdFormValidateStatus.Default);
            first.Validate("Ready").Should().BeTrue();
            second.Validate(null).Should().BeTrue();
        });
    }

    [TestMethod]
    public void Form_ExplicitValueModelAndEditorHaveDefinedPrecedence()
    {
        WpfTestHost.Run(() =>
        {
            var editor = new Input { Text = "editor" };
            var field = new FormItem { FieldName = "name", Name = "legacy", Required = true, Content = editor };
            var form = new Form
            {
                Model = new Dictionary<string, object?> { ["name"] = "", ["legacy"] = "legacy value" },
                Items = { field },
            };
            form.Validate().Should().BeFalse();
            form.Model["name"] = "model";
            form.Validate().Should().BeTrue();
            field.Value = null;
            form.Validate().Should().BeFalse();
            field.Value = "explicit";
            form.Validate().Should().BeTrue();
            field.ClearValue(FormItem.ValueProperty);
            field.FieldName = "";
            form.Model["legacy"] = "";
            form.Validate().Should().BeFalse();
            form.Model.Clear();
            form.Validate().Should().BeTrue();
            editor.Text = "";
            form.Validate().Should().BeFalse();
        });
    }

    [TestMethod]
    public void Form_ValidatesAllFieldsAndRaisesOnlyTheCorrectSubmitEvent()
    {
        WpfTestHost.Run(() =>
        {
            var editor = new Input { Text = "" };
            var field = new FormItem { Required = true, Content = editor };
            var second = new FormItem { Required = true, Content = new RadioGroup() };
            var form = new Form { Items = { field, second } };
            int success = 0, failure = 0;
            form.FormSubmit += (_, _) => success++;
            form.FormSubmitFailed += (_, _) => failure++;
            form.SubmitForm();
            field.ValidateStatus.Should().Be(AntdFormValidateStatus.Error);
            second.ValidateStatus.Should().Be(AntdFormValidateStatus.Error);
            success.Should().Be(0);
            failure.Should().Be(1);
            editor.Text = "name";
            ((RadioGroup)second.Content).Value = "a";
            form.SubmitForm();
            success.Should().Be(1);
            failure.Should().Be(1);
            form.ResetValidation();
            editor.Text.Should().Be("name");
            field.ValidateStatus.Should().Be(AntdFormValidateStatus.Default);
        });
    }

    [TestMethod]
    public void Form_NestedFieldsAreValidatedButNestedFormsAreIndependent()
    {
        WpfTestHost.Run(() =>
        {
            var nestedField = new FormItem { Required = true };
            var inner = new Form { Items = { new FormItem { Required = true } } };
            var outer = new Form
            {
                Items = { new StackPanel { Children = { nestedField, inner } } },
            };
            outer.Validate().Should().BeFalse();
            nestedField.Value = "valid";
            outer.Validate().Should().BeTrue();
            inner.Validate().Should().BeFalse();
        });
    }

    [TestMethod]
    public void FormItem_ValidationAndResetPreserveBindings()
    {
        WpfTestHost.Run(() =>
        {
            var field = new FormItem { Required = true };
            BindingOperations.SetBinding(field, FormItem.ValueProperty, new Binding(nameof(Input.Text))
            {
                Source = new Input { Text = "" }, Mode = BindingMode.OneWay,
            });
            BindingOperations.SetBinding(field, FormItem.ErrorMessageProperty, new Binding(nameof(TextBlock.Text))
            {
                Source = new TextBlock { Text = "initial" }, Mode = BindingMode.OneWay,
            });
            field.Validate().Should().BeFalse();
            field.ResetValidation();
            BindingOperations.IsDataBound(field, FormItem.ValueProperty).Should().BeTrue();
            BindingOperations.IsDataBound(field, FormItem.ErrorMessageProperty).Should().BeTrue();
        });
    }
    [TestMethod]
    public void Form_SelectRequiredFieldUsesCommittedSelection()
    {
        WpfTestHost.Run(() =>
        {
            var select = new Select { ItemsSource = new[] { "A", "B" }, IsMultiple = true };
            var field = new FormItem { Required = true, Content = select };
            var form = new Form { Items = { field } };
            form.Validate().Should().BeFalse();
            select.CommitItem("A");
            form.Validate().Should().BeTrue();
            select.ClearSelection();
            form.Validate().Should().BeFalse();
        });
    }
}
