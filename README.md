# Vktun.Antd

`Vktun.Antd` 是一套基于 Ant Design 设计语言的 .NET 桌面 UI 组件库。仓库按平台拆分实现，共享主题 token、颜色算法、资源键和语义枚举，避免把 WPF 与 Avalonia 的运行时、XAML 和资源系统混在同一个包里。

当前包含：

- `Vktun.Antd.Core`：平台无关的主题 token、颜色模型、资源键、枚举和算法。
- `Vktun.Antd.Wpf`：WPF 控件、主题资源、附加属性、浮层服务和样式。
- `Vktun.Antd.Avalonia`：Avalonia 11.3.2 控件、主题资源、样式和浮层服务。
- `Vktun.Antd.Wpf.Sample`：WPF 组件示例。
- `Vktun.Antd.Avalonia.Sample`：Avalonia 组件示例、主题预设和 WPF Catalog 对照展示。

## 项目结构

```text
src/
  Vktun.Antd.Core/
  Vktun.Antd.Wpf/
  Vktun.Antd.Avalonia/
samples/
  Vktun.Antd.Wpf.Sample/
  Vktun.Antd.Avalonia.Sample/
tests/
  Vktun.Antd.Core.Tests/
  Vktun.Antd.Wpf.Tests/
  Vktun.Antd.Avalonia.Tests/
```

## NuGet 包边界

- `Vktun.Antd.Core`
- `Vktun.Antd.Wpf`
- `Vktun.Antd.Avalonia`

应用只需要引用对应平台包。WPF 项目引用 `Vktun.Antd.Wpf`，Avalonia 项目引用 `Vktun.Antd.Avalonia`。两个 UI 包都会复用 `Vktun.Antd.Core` 中的共享 token 和枚举。

## Avalonia 使用方法

### 1. 安装或引用项目

NuGet 发布后可直接安装：

```powershell
dotnet add package Vktun.Antd.Avalonia
```

在本仓库内开发或调试时，可以使用项目引用：

```xml
<ProjectReference Include="..\..\src\Vktun.Antd.Avalonia\Vktun.Antd.Avalonia.csproj" />
```

Avalonia 应用通常还需要 Fluent 主题包：

```powershell
dotnet add package Avalonia.Themes.Fluent --version 11.3.2
```

### 2. 在 `App.axaml` 中加载主题和样式

在 Avalonia 应用的 `App.axaml` 中引入命名空间、基础主题、组件样式和 Ant Design token 资源（`antd:AntdTheme` 是组件样式的入口，也可以用 `<StyleInclude Source="avares://Vktun.Antd.Avalonia/Themes/Generic.axaml" />` 等效引入）：

```xml
<Application x:Class="YourApp.App"
             xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:antd="clr-namespace:Vktun.Antd.Avalonia;assembly=Vktun.Antd.Avalonia">
  <Application.Styles>
    <FluentTheme />
    <antd:AntdTheme />
  </Application.Styles>

  <Application.Resources>
    <antd:AntdThemeResources Theme="Light" />
  </Application.Resources>
</Application>
```

`AntdThemeResources` 会把 `Vktun.Antd.Core` 中生成的 token 投影为 Avalonia `ResourceDictionary`，组件样式通过 `{DynamicResource ...}` 读取这些资源。

### 3. 在 AXAML 中使用控件

页面或窗口中添加命名空间：

```xml
xmlns:antd="clr-namespace:Vktun.Antd.Avalonia;assembly=Vktun.Antd.Avalonia"
```

常用控件示例：

```xml
<StackPanel Spacing="12">
  <antd:Button Content="Primary" Type="Primary" />
  <antd:Button Content="Dashed" Type="Dashed" />

  <antd:Input Watermark="Email" Prefix="@" Suffix=".com" Status="Success" />
  <antd:PasswordInput Watermark="Password" />
  <antd:InputNumber Minimum="0" Maximum="10" Value="6" Precision="0" />

  <antd:Checkbox Content="Checkbox" IsChecked="True" />
  <antd:Radio Content="Radio" IsChecked="True" />
  <antd:Switch IsChecked="True" />
  <antd:Slider Minimum="0" Maximum="100" Value="64" />

  <antd:Tag Content="Success" Color="Success" />
  <antd:Alert Type="Info"
              Message="Info alert"
              Description="Avalonia alert surface" />

  <antd:Card Title="Card">
    <TextBlock Text="Card content" />
  </antd:Card>
</StackPanel>
```

### 4. 运行时切换主题

使用 `AntdThemeManager` 切换 Light/Dark 或自定义 seed token。`Apply` 会同时把 `Application.RequestedThemeVariant` 同步为对应的明暗，让 FluentTheme 样式的原生控件（滚动条、下拉弹层、文本光标等）跟随同一套明暗切换（Compact 按浅色映射）：

```csharp
AntdThemeManager.Current.Apply(Application.Current!, AntdThemeMode.Dark);

AntdThemeManager.Current.Apply(Application.Current!, AntdThemeMode.Light, new AntdSeedToken
{
    PrimaryColor = AntdColor.Parse("#13C2C2"),
    SuccessColor = AntdColor.Parse("#52C41A"),
    WarningColor = AntdColor.Parse("#FAAD14"),
    ErrorColor = AntdColor.Parse("#FF4D4F"),
    BorderRadius = 12,
});
```

如果需要像 sample 一样做主题预设，可以在调用 `Apply` 后覆盖具体资源：

```csharp
Application.Current!.Resources[AntdResourceKeys.BrushBgLayout] =
    new SolidColorBrush(Color.Parse("#F6FBFF"));
Application.Current.Resources[AntdResourceKeys.BrushBgContainer] =
    new SolidColorBrush(Color.Parse("#FFFFFF"));
Application.Current.Resources[AntdResourceKeys.BrushBorderSecondary] =
    new SolidColorBrush(Color.Parse("#D0D9E4"));
```

### 5. 浮层服务用法

Avalonia 浮层使用 `OverlayHost` 挂载到宿主控件，不依赖 WPF `Window` 机制。

```csharp
var root = new Grid();

var messageService = new MessageService();
messageService.Show(root, "保存成功", MessageKind.Success);

var notificationService = new NotificationService();
notificationService.Show(root, new NotificationRequest
{
    Title = "上传完成",
    Description = "文件已处理完成",
});

var modalService = new ModalService();
bool confirmed = await modalService.ShowAsync(root, new ModalRequest
{
    Title = "确认操作",
    Content = "是否继续？",
});
```

### 6. Avalonia 示例程序

运行 Avalonia 示例：

```powershell
dotnet run --project samples/Vktun.Antd.Avalonia.Sample/Vktun.Antd.Avalonia.Sample.csproj
```

示例程序包含：

- 左侧组件分类导航。
- 默认、暗黑、类 MUI、类 shadcn、卡通、插画、Bootstrap、玻璃、极客等主题预设。
- WPF sample 中出现过的控件逐项展示。
- 对尚未提供同名 Avalonia 控件的 WPF-only 项，先使用 Avalonia 原生控件或组合控件做“原生适配”展示。

## WPF 使用方法

### 1. 安装或引用项目

```powershell
dotnet add package Vktun.Antd.Wpf
```

在本仓库内开发或调试时，可以使用项目引用：

```xml
<ProjectReference Include="..\..\src\Vktun.Antd.Wpf\Vktun.Antd.Wpf.csproj" />
```

### 2. 在应用资源中合并主题

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <antd:AntdThemeResources Theme="Light" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

### 3. 使用 WPF 控件和附加属性

```xml
<Button Content="Primary" antd:ButtonAssist.Type="Primary" />
<TextBox antd:InputAssist.Prefix="@"
         antd:StatusAssist.Status="Success" />
<antd:Switch IsChecked="True" />
<antd:Tag antd:StatusAssist.Status="Warning">Warning</antd:Tag>
```

### 4. 运行时切换主题

```csharp
AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Dark);

AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Light, new AntdSeedToken
{
    PrimaryColor = AntdColor.Parse("#13C2C2"),
});
```

### WPF Tree / TreeSelect

Tree 使用原生 WPF TreeView，支持 HierarchicalDataTemplate、ItemContainerStyle、SelectedNode 双向绑定和 ExpandCommand。调用 TrySelectNode 可选中已生成的节点容器；不会自动展开或加载未生成的节点。默认配置虚拟化及容器回收，需提供有限高度，复杂模板的性能仍需实测。懒加载由业务命令完成，未加载的父节点可先提供占位子节点以显示展开箭头；命令应自行防重复请求及处理异常。

```xml
<antd:Tree ItemsSource="{Binding Organizations}" SelectedNode="{Binding SelectedNode}"
           ExpandCommand="{Binding LoadChildrenCommand}" Height="320">
    <antd:Tree.ItemTemplate>
        <HierarchicalDataTemplate ItemsSource="{Binding Children}">
            <TextBlock Text="{Binding Name}" />
        </HierarchicalDataTemplate>
    </antd:Tree.ItemTemplate>
</antd:Tree>
```

TreeSelect 提供单选、清空、占位文本、选择模板、可选搜索输入和展开命令。SearchText 由 ViewModel 接收并更新 ItemsSource；控件不自行递归搜索数据。鼠标点击已选节点或在树内按 Enter 提交选择，Esc 关闭，F4 切换。外部 SelectedItem 可直接设置显示值，但未生成节点不会被自动展开定位。建议 ItemsSource 使用数据对象而不是 UIElement。

```xml
<antd:TreeSelect ItemsSource="{Binding FilteredOrganizations}" SelectedItem="{Binding Organization}"
                 ShowSearch="True" SearchText="{Binding Query, Mode=TwoWay}">
    <antd:TreeSelect.ItemTemplate>
        <HierarchicalDataTemplate ItemsSource="{Binding Children}">
            <TextBlock Text="{Binding Name}" />
        </HierarchicalDataTemplate>
    </antd:TreeSelect.ItemTemplate>
    <antd:TreeSelect.SelectionTemplate>
        <DataTemplate><TextBlock Text="{Binding Name}" /></DataTemplate>
    </antd:TreeSelect.SelectionTemplate>
</antd:TreeSelect>
```

多选、父子勾选联动、自动展开定位、内置层级搜索和 Avalonia 版本尚未实现。

## 组件覆盖概览

Avalonia 包当前实际提供的控件类（以 `Vktun.Antd.Avalonia` 命名空间为准）：

- 通用：`Button`、`IconButton`（已废弃）、`Typography`、`FloatButton`、`Tag`（13 个预设色走 Core token）。
- 布局：`Divider`、`Grid`、`Space`、`Flex`、`Layout`、`Splitter`。
- 导航：`Breadcrumb`、`Dropdown`（Flyout 弹出）+ `DropdownMenu`/`DropdownItem`、`Menu`（内联手风琴）+ `MenuItem`/`Submenu`、`Pagination`、`Steps` + `Step`、`Tabs` + `TabPane`。
- 数据录入：`Checkbox`、`Input`、`PasswordInput`、`InputNumber`、`ComboBox`、`DatePicker`、`Form`、`Radio`、`Slider`。
- 数据展示：`Avatar`、`Badge`、`Card`、`Collapse` + `CollapsePanel`（手风琴）、`Descriptions`、`Empty`、`List`、`Tooltip`、`Table`、`Timeline` + `TimelineItem`、`Calendar`、`Segmented`、`Statistic`。
- 反馈：`Alert`、`Drawer`（开合 + 四向放置）、`Message`、`Modal`、`Notification`、`Popconfirm`（确认气泡）、`Progress`、`Result`、`Skeleton`、`Spin`、`Watermark`（平铺水印）。

Avalonia 版的行为说明：`Dropdown`/`Popconfirm` 基于 Avalonia `Flyout`（自动获得定位与点击外部关闭）；
`Menu` 为内联手风琴模式（WPF 版的弹出式子菜单未移植）；`FloatButton` 通过 `OverlayHost` 浮动层钉边；
主题切换会同步 `Application.RequestedThemeVariant`，让 FluentTheme 原生控件跟随明暗。
尚未移植的 WPF 项：`Row`/`Col`、`Select`、`RangePicker`、`Popover`、`TypographyTitle/Text/Paragraph` 等。
另外 Avalonia `Menu` 的配色属性为 `MenuTheme`（避免与 `TemplatedControl.Theme` 冲突）。

## 构建和测试

```powershell
dotnet build Vktun.Antd.slnx --no-restore
dotnet test Vktun.Antd.slnx --no-restore
```

只验证 Avalonia：

```powershell
dotnet test tests/Vktun.Antd.Avalonia.Tests/Vktun.Antd.Avalonia.Tests.csproj --no-restore
```

## 开发约定

- 平台无关的 token、颜色算法、资源键和枚举放在 `Vktun.Antd.Core`。
- WPF 与 Avalonia 保持独立 UI 实现，不互相引用平台专有类型。
- 主题相关样式优先使用动态资源，不在控件模板中硬编码业务颜色。
- 新控件或行为变更需要同步 sample 和测试。
