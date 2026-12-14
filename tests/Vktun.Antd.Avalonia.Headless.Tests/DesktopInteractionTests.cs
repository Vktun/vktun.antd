using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using FluentAssertions;

namespace Vktun.Antd.Avalonia.Headless.Tests;

[TestClass]
public sealed class DesktopInteractionTests
{
    private static T Part<T>(Control owner, string name) where T : Control =>
        owner.GetVisualDescendants().OfType<T>().Single(control => control.Name == name);

    private static Window CreateWindow(Control content) =>
        new() { Width = 640, Height = 420, Content = content };

    [TestMethod]
    public Task Button_RealPointerClickAndTemplate() => HeadlessTestHost.Run(() =>
    {
        var button = new Button { Content = "Run", Type = AntdButtonType.Primary,
            HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch };
        int clicks = 0;
        button.Click += (_, _) => clicks++;
        var window = CreateWindow(button);
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            button.Template.Should().NotBeNull();
            button.GetVisualDescendants().OfType<ContentPresenter>().Should().NotBeEmpty();
            var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window);
            point.Should().NotBeNull();
            window.MouseDown(point!.Value, MouseButton.Left);
            window.MouseUp(point.Value, MouseButton.Left);
            clicks.Should().Be(1);
        }
        finally { window.Close(); }
    });

    [TestMethod]
    public Task Form_InputTextAndValidationFeedbackRender() => HeadlessTestHost.Run(() =>
    {
        var input = new Input { Watermark = "Name" };
        var field = new FormItem { Required = true, Label = "Name", Content = input };
        var form = new Form { Children = { field } };
        var window = CreateWindow(form);
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            input.Template.Should().NotBeNull();
            form.Validate().Should().BeFalse();
            HeadlessTestHost.Flush(window);
            var help = Part<TextBlock>(field, "PART_Help");
            help.IsVisible.Should().BeTrue();
            help.Text.Should().Be("This field is required.");
            input.Focus().Should().BeTrue();
            window.KeyTextInput("Pump");
            input.Text.Should().Be("Pump");
            form.Validate().Should().BeTrue();
            HeadlessTestHost.Flush(window);
            help.IsVisible.Should().BeFalse();
        }
        finally { window.Close(); }
    });

    [TestMethod]
    public Task Select_AndRangePickerTemplatesExposeActions() => HeadlessTestHost.Run(() =>
    {
        var select = new Select { ItemsSource = new[] { "A", "B" }, SelectedItem = "A" };
        var range = new RangePicker { StartValue = new DateTime(2026, 1, 1), EndValue = new DateTime(2026, 1, 7) };
        var window = CreateWindow(new StackPanel { Children = { select, range } });
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            Part<Button>(select, "PART_Toggle").Content.Should().NotBeNull();
            var clear = Part<Button>(select, "PART_Clear");
            clear.IsVisible.Should().BeTrue();
            clear.RaiseEvent(new global::Avalonia.Interactivity.RoutedEventArgs(global::Avalonia.Controls.Button.ClickEvent));
            select.SelectedItem.Should().BeNull();
            Part<Button>(range, "PART_Start").Content.Should().Be("2026-01-01");
            Part<Button>(range, "PART_End").Content.Should().Be("2026-01-07");
        }
        finally { window.Close(); }
    });

    [TestMethod]
    public Task Dropdown_ActualOpenCloseReopenAndDetach() => HeadlessTestHost.Run(() =>
    {
        var dropdown = new Dropdown
        {
            Content = new Button { Content = "Actions" },
            Overlay = new DropdownMenu { Items = { new DropdownItem { Content = "Save" } } },
            Trigger = AntdDropdownTrigger.Click,
        };
        var panel = new StackPanel { Children = { dropdown } };
        var states = new List<bool>();
        dropdown.VisibleChange += (_, value) => states.Add(value);
        var window = CreateWindow(panel);
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            dropdown.Open();
            HeadlessTestHost.Flush(window);
            dropdown.IsOpen.Should().BeTrue();
            dropdown.Close();
            HeadlessTestHost.Flush(window);
            dropdown.Open();
            HeadlessTestHost.Flush(window);
            dropdown.IsOpen.Should().BeTrue();
            panel.Children.Remove(dropdown);
            HeadlessTestHost.Flush(window);
            dropdown.IsOpen.Should().BeFalse();
            states.Should().Equal(true, false, true, false);
        }
        finally { window.Close(); }
    });

    [TestMethod]
    public Task Typography_ThemeSwitchUpdatesRenderedForeground() => HeadlessTestHost.Run(() =>
    {
        var text = new TypographyText { Text = "Theme", Type = AntdTypographyType.Primary };
        var window = CreateWindow(text);
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            var rendered = Part<TextBlock>(text, "PART_Text");
            rendered.Text.Should().Be("Theme");
            var resources = Application.Current!.Resources.MergedDictionaries.OfType<AntdThemeResources>().Single();
            resources.ApplyTheme(AntdThemeMode.Dark, AntdSeedToken.Default with { PrimaryColor = AntdColor.Parse("#13C2C2") });
            HeadlessTestHost.Flush(window);
            var expected = AntdTokenFactory.Create(AntdThemeMode.Dark, resources.Seed).ColorPrimary;
            rendered.Foreground.Should().BeAssignableTo<ISolidColorBrush>().Subject.Color
                .Should().Be(Color.FromArgb(expected.A, expected.R, expected.G, expected.B));
        }
        finally { window.Close(); }
    });
    [TestMethod]
    public Task Modal_ReusesEditorAcrossRepeatedCloseAndHostDetach() => HeadlessTestHost.Run(() =>
    {
        var root = new global::Avalonia.Controls.Grid();
        var window = CreateWindow(root);
        var editor = new Input { Text = "Preserved" };
        try
        {
            window.Show();
            HeadlessTestHost.Flush(window);
            var host = OverlayHost.Attach(root);
            for (int cycle = 0; cycle < 25; cycle++)
            {
                var task = host.ShowModalAsync(new ModalRequest { Title = "Edit", Content = editor });
                HeadlessTestHost.Flush(window);
                host.Items.Should().HaveCount(1);
                host.CloseLatestModal(true);
                task.IsCompletedSuccessfully.Should().BeTrue();
                task.Result.Should().BeTrue();
                editor.Parent.Should().BeNull();
                host.Items.Should().BeEmpty();
            }

            var pending = host.ShowModalAsync(new ModalRequest { Title = "Edit", Content = editor });
            host.ClearTransient();
            pending.Result.Should().BeFalse();
            editor.Parent.Should().BeNull();

            var detached = host.ShowModalAsync(new ModalRequest { Title = "Edit", Content = editor });
            window.Content = new StackPanel();
            HeadlessTestHost.Flush(window);
            detached.IsCompletedSuccessfully.Should().BeTrue();
            detached.Result.Should().BeFalse();
            host.Items.Should().BeEmpty();
            editor.Parent.Should().BeNull();
            editor.Text.Should().Be("Preserved");
        }
        finally { window.Close(); }
    });

}
