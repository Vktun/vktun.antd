using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Vktun.Antd;
using WpfButton = System.Windows.Controls.Button;

namespace Vktun.Antd.Wpf.Sample.Pages;

public partial class OtherPage : UserControl
{
    private static readonly MessageService MessageService = new();

    private static readonly (string Label, string ResourceKey)[] SemanticPaletteItems =
    [
        ("Primary 主色", AntdResourceKeys.BrushPrimary),
        ("PrimaryHover 悬浮", AntdResourceKeys.BrushPrimaryHover),
        ("PrimaryBg 浅底", AntdResourceKeys.BrushPrimaryBg),
        ("PrimaryBorder 边框", AntdResourceKeys.BrushPrimaryBorder),
        ("Success 成功", AntdResourceKeys.BrushSuccess),
        ("Warning 警告", AntdResourceKeys.BrushWarning),
        ("Error 错误", AntdResourceKeys.BrushError),
        ("BgLayout 布局底", AntdResourceKeys.BrushBgLayout),
        ("BgContainer 容器底", AntdResourceKeys.BrushBgContainer),
        ("BgElevated 浮层底", AntdResourceKeys.BrushBgElevated),
        ("Text 主文字", AntdResourceKeys.BrushText),
        ("Border 边框线", AntdResourceKeys.BrushBorder),
    ];

    private static readonly AntdThemeMode[] Modes =
    [
        AntdThemeMode.Light,
        AntdThemeMode.Dark,
    ];

    private readonly List<(WpfButton Button, string Hex)> _swatchButtons = [];
    private MainWindow? _ownerWindow;
    private bool _isSyncing;

    public OtherPage()
    {
        _isSyncing = true;
        InitializeComponent();
        InitializeControls();
        _isSyncing = false;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void InitializeControls()
    {
        LabModeSegmented.ItemsSource = new[] { "浅色", "深色" };
        LabDensitySegmented.ItemsSource = new[] { "标准", "紧凑", "触屏" };

        var swatchStyle = (Style)Resources["LabSwatchButtonStyle"];
        foreach (var (name, hex) in MainWindow.BrandColorSwatches)
        {
            var btn = new WpfButton
            {
                Style = swatchStyle,
                Background = CreateBrush(hex),
                ToolTip = $"{name} ({hex})",
            };
            var capturedHex = hex;
            btn.Click += (_, _) => _ownerWindow?.ApplyCustomPrimaryColor(capturedHex);
            LabColorSwatchPanel.Children.Add(btn);
            _swatchButtons.Add((btn, hex));
        }

        RebuildTokenPalette();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_ownerWindow is not null)
        {
            _ownerWindow.ThemeStateChanged -= OnOwnerThemeStateChanged;
        }

        _ownerWindow = Window.GetWindow(this) as MainWindow;
        if (_ownerWindow is not null)
        {
            _ownerWindow.ThemeStateChanged += OnOwnerThemeStateChanged;
        }

        SyncFromOwner();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_ownerWindow is not null)
        {
            _ownerWindow.ThemeStateChanged -= OnOwnerThemeStateChanged;
        }
    }

    private void OnOwnerThemeStateChanged(object? sender, EventArgs e)
    {
        SyncFromOwner();
    }

    private void SyncFromOwner()
    {
        _isSyncing = true;
        try
        {
            var mode = _ownerWindow?.CurrentMode ?? AntdThemeMode.Light;
            var seed = _ownerWindow?.CurrentSeed ?? AntdSeedToken.Default;

            LabModeSegmented.SelectedIndex = mode == AntdThemeMode.Dark ? 1 : 0;
            LabDensitySegmented.SelectedIndex = (int)AntdThemeOptions.GetDensity(mode, seed);

            var hex = seed.PrimaryColor.ToHex();
            LabHexInput.Text = hex;
            LabColorPreview.Background = CreateBrush(hex);

            foreach (var (button, swatchHex) in _swatchButtons)
            {
                var isMatch = string.Equals(swatchHex, hex, StringComparison.OrdinalIgnoreCase);
                button.Tag = isMatch ? "Selected" : null;
                button.Content = isMatch
                    ? new TextBlock { Text = "✓", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Brushes.White }
                    : null;
            }

            LabRadiusSlider.Value = Math.Clamp(seed.BorderRadius, LabRadiusSlider.Minimum, LabRadiusSlider.Maximum);
            LabRadiusText.Text = $"{seed.BorderRadius:0} px";

            LabFontSizeSlider.Value = Math.Clamp(seed.FontSizeBase, LabFontSizeSlider.Minimum, LabFontSizeSlider.Maximum);
            LabFontSizeText.Text = $"{seed.FontSizeBase:0} px";

            LabHeightSlider.Value = Math.Clamp(seed.ControlHeightMiddle, LabHeightSlider.Minimum, LabHeightSlider.Maximum);
            LabHeightText.Text = $"{seed.ControlHeightMiddle:0} px";

            if (_ownerWindow is not null)
            {
                ConfigProviderDemo.CSharpCode = _ownerWindow.GenerateThemeCode();
            }

            RebuildTokenPalette();
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private void RebuildTokenPalette()
    {
        TokenPaletteGrid.Children.Clear();
        var resources = Application.Current?.Resources;

        foreach (var (label, key) in SemanticPaletteItems)
        {
            var brush = resources?[key] as SolidColorBrush;
            var hexText = brush is not null
                ? $"#{brush.Color.R:X2}{brush.Color.G:X2}{brush.Color.B:X2}"
                : "--";

            var swatch = new Border
            {
                Width = 36,
                Height = 36,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 10, 0),
            };
            swatch.SetResourceReference(Border.BackgroundProperty, key);
            swatch.SetResourceReference(Border.BorderBrushProperty, AntdResourceKeys.BrushBorderSecondary);

            var titleBlock = new TextBlock
            {
                Text = label,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis,
            };
            titleBlock.SetResourceReference(TextBlock.ForegroundProperty, AntdResourceKeys.BrushText);

            var hexBlock = new TextBlock
            {
                Text = hexText,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.5,
                Margin = new Thickness(0, 2, 0, 0),
            };
            hexBlock.SetResourceReference(TextBlock.ForegroundProperty, AntdResourceKeys.BrushTextTertiary);

            var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            info.Children.Add(titleBlock);
            info.Children.Add(hexBlock);

            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(swatch);
            Grid.SetColumn(info, 1);
            row.Children.Add(info);

            var card = new Border
            {
                Margin = new Thickness(0, 0, 10, 10),
                Padding = new Thickness(10, 8, 10, 8),
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                ToolTip = $"点击复制 {key}",
                Child = row,
            };
            card.SetResourceReference(Border.BackgroundProperty, AntdResourceKeys.BrushBgLayout);
            card.SetResourceReference(Border.BorderBrushProperty, AntdResourceKeys.BrushBorderSecondary);

            var capturedKey = key;
            card.MouseLeftButtonUp += (_, _) => CopyResourceKey(capturedKey);
            TokenPaletteGrid.Children.Add(card);
        }
    }

    private void CopyResourceKey(string resourceKey)
    {
        try
        {
            Clipboard.SetText(resourceKey);
            if (Window.GetWindow(this) is { } owner)
            {
                MessageService.Show(owner, $"已复制资源键：{resourceKey}", MessageKind.Success);
            }
        }
        catch (Exception)
        {
            // Ignore clipboard contention.
        }
    }

    private void LabModeSegmented_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing || _ownerWindow is null || LabModeSegmented.SelectedIndex < 0 || LabModeSegmented.SelectedIndex >= Modes.Length)
        {
            return;
        }

        var targetMode = Modes[LabModeSegmented.SelectedIndex];
        _ownerWindow.ApplyColorMode(targetMode);
    }

    private void LabDensitySegmented_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isSyncing && _ownerWindow is not null && LabDensitySegmented.SelectedIndex is >= 0 and <= 2)
            _ownerWindow.ApplyDensity((AntdDensity)LabDensitySegmented.SelectedIndex);
    }

    private void LabHexInput_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing || _ownerWindow is null)
        {
            return;
        }

        var text = LabHexInput.Text?.Trim() ?? string.Empty;
        if (!text.StartsWith('#'))
        {
            text = "#" + text;
        }

        if (text.Length == 7 && MainWindow.TryParseHexColor(text, out var color))
        {
            _ownerWindow.ApplyLiveCustomization(_ownerWindow.CurrentMode, _ownerWindow.CurrentSeed with { PrimaryColor = color }, _ownerWindow.KeepSceneOverrides);
        }
    }

    private void LabSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isSyncing || _ownerWindow is null || LabRadiusSlider is null || LabFontSizeSlider is null || LabHeightSlider is null)
        {
            return;
        }

        var radius = Math.Round(LabRadiusSlider.Value);
        var fontSize = Math.Round(LabFontSizeSlider.Value);
        var heightMid = Math.Round(LabHeightSlider.Value);
        var updatedSeed = _ownerWindow.CurrentSeed with
        {
            BorderRadius = radius,
            FontSizeBase = fontSize,
            ControlHeightSmall = Math.Max(1d, heightMid - 8d),
            ControlHeightMiddle = heightMid,
            ControlHeightLarge = heightMid + 8d,
        };

        _ownerWindow.ApplyLiveCustomization(_ownerWindow.CurrentMode, updatedSeed, _ownerWindow.KeepSceneOverrides);
    }

    private void ResetButton_OnClick(object sender, RoutedEventArgs e)
    {
        _ownerWindow?.ResetCurrentPreset();
        if (_ownerWindow is not null)
        {
            MessageService.Show(_ownerWindow, $"已重置为「{_ownerWindow.ActivePreset.Name}」", MessageKind.Info);
        }
    }

    private void CopyCodeButton_OnClick(object sender, RoutedEventArgs e)
    {
        _ownerWindow?.CopyGeneratedThemeCode();
    }

    private static SolidColorBrush CreateBrush(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)!);
        brush.Freeze();
        return brush;
    }
}
