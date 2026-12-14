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

分组控件支持直接子项和 `Options` 数据源，`Value` 默认双向绑定。多选建议绑定可写的 `ObservableCollection<T>`；单选以 `Tag ?? Content` 为键，组内使用唯一且非空的键，不跨组共享原生 `GroupName`。

```xml
<antd:CheckboxGroup Value="{Binding SelectedRegions}">
  <antd:Checkbox Content="北京" Tag="beijing" />
  <antd:Checkbox Content="上海" Tag="shanghai" />
</antd:CheckboxGroup>
<antd:RadioGroup Options="{Binding Periods}"
                 Value="{Binding SelectedPeriod}"
                 IsButtonStyle="True" ButtonStyle="Solid" />
```

表单使用 `FormItem.FieldName` 指定模型字段（保留 Avalonia 自身的 Name 命名语义）。校验取值优先级为显式 `Value`、`Model` 中的命名字段、直接子编辑器的值；组件不会隐式写入模型，请使用 MVVM 绑定。支持 Required、LengthRule、PatternRule 和自定义同步 FormRule。

```xml
<antd:Form Layout="Vertical">
  <antd:FormItem Label="应用名称" Required="True" Help="至少 3 个字符">
    <antd:FormItem.Rules>
      <antd:LengthRule Min="3" Message="名称至少 3 个字符" />
    </antd:FormItem.Rules>
    <antd:Input Text="{Binding AppName, Mode=TwoWay}" />
  </antd:FormItem>
</antd:Form>
```

调用 `Validate()` 校验所有字段，`SubmitForm()` 根据结果触发 `FormSubmit` 或 `FormSubmitFailed`；`ResetValidation()` 仅重置反馈，不清空或还原业务数据。异步规则和数据快照恢复暂未提供。

Select 提供独立的单选/多选、搜索、清除和禁用选项。用 `DisplayMemberPath` 指定显示属性，`DisabledMemberPath` 指定布尔禁用属性；关闭 `FilterLocally` 后由 ViewModel 根据 `SearchText` 更新 ItemsSource，已提交的选择不会被搜索结果替换。多选建议使用可写的 `ObservableCollection<T>` 或 `IList`；不可写集合会替换为新的 IList。当前选项使用对象相等性匹配，暂不提供 SelectedValuePath；选项弹层使用原生虚拟化列表，过滤仍枚举本地数据。

```xml
<antd:Select ItemsSource="{Binding Regions}"
             DisplayMemberPath="Name"
             DisabledMemberPath="Disabled"
             IsMultiple="True"
             SelectedItems="{Binding SelectedRegions}"
             SearchText="{Binding RegionQuery}"
             AllowClear="True" />
```

RangePicker 使用与 WPF 对齐的 `DateTime?` 类型 StartValue / EndValue（按日期比较），支持 MinDate / MaxDate、Format、快捷范围及清除。用户提交完整范围时拒绝逆序和越界值；外部绑定传入的无效或不完整区间保留原值并标记 IsRangeValid=false。FormItem 会拒绝不完整或无效区间；必填项同时拒绝空区间。当前采用两个日期端点入口和原生 Calendar 弹层，不提供时分秒或双月联动视图。

```xml
<antd:RangePicker StartValue="{Binding StartDate}"
                  EndValue="{Binding EndDate}"
                  MinDate="{Binding EarliestDate}"
                  MaxDate="{Binding LatestDate}"
                  Format="yyyy-MM-dd" ShowPresets="True" />
```

Popover 支持 Click / Hover / Focus、自定义标题与内容、Placement、双向 IsOpen 和 VisibleChange。使用原生 Flyout 提供定位和外部点击关闭；Hover 通过延时处理触发区和浮层之间的鼠标移动，Focus 使用不主动抢焦点的弹层。当前不提供 WPF ShowArrow、箭头定位或自定义触发器组合。

```xml
<antd:Popover Title="部署信息" Trigger="Click" Placement="Bottom"
              IsOpen="{Binding IsDetailsOpen}">
  <antd:Popover.PopoverContent>
    <TextBlock Text="{Binding DeploymentDescription}" TextWrapping="Wrap" />
  </antd:Popover.PopoverContent>
  <antd:Button Content="查看详情" />
</antd:Popover>
```

Row / Col 提供 24 列容器级响应式布局。Gutter 是水平间距，RowGutter 是换行间距，Wrap 默认开启。响应式断点按 Row 实际可用宽度计算（Xs=0、Sm=576、Md=768、Lg=992、Xl=1200、Xxl=1600，单位 DIP），从较小断点向较大断点继承。Span 为 1–24，响应式 Span=0 表示继承；响应式 Offset=-1 表示继承，0 表示明确取消偏移。WPF 与 Avalonia 共用 Core 的栅格计算。Avalonia 默认 LayoutMode=Responsive，WPF 默认 LayoutMode=Legacy（保留原断点和每行间距规则）；WPF 新页面可设置 LayoutMode=Responsive，获得跨行一致轨道与移动优先继承。WPF 响应式 Offset 的显式 0 重置偏移，未设置则继承；Avalonia 使用 -1 表示继承。Wrap=false 允许超出 24 列预算而溢出；使用有限宽度容器获得响应式效果。

```xml
<antd:Row Gutter="16" RowGutter="12" Align="Stretch">
  <antd:Col Span="8" XsSpan="24" SmSpan="12" MdSpan="8">
    <antd:Card Title="Overview" />
  </antd:Col>
  <antd:Col Span="8" XsSpan="24" SmSpan="12" MdSpan="8">
    <antd:Card Title="Metrics" />
  </antd:Col>
  <antd:Col Span="8" XsSpan="24" SmSpan="12" MdSpan="8">
    <antd:Card Title="Events" />
  </antd:Col>
</antd:Row>
```

Typography 保留现有轻量 TextBlock 派生控件，同时新增与 WPF 命名一致的 TypographyTitle、TypographyText、TypographyParagraph。标题五级字号采用 WPF 的 38/30/24/20/16 DIP，正文使用主题字体资源。支持 Type、Mark、Strong、Code、Underline、Delete、Ellipsis、EllipsisRows 与 IsCopyable；复制始终使用完整 Text。省略依赖有限布局宽度，Clipboard 需要已附加到桌面 TopLevel；未提供内联富文本编辑或展开/收起。

```xml
<antd:TypographyTitle Level="2" Text="应用配置" />
<antd:TypographyText Type="Success" Strong="True" Text="部署成功" />
<antd:TypographyText Code="True" IsCopyable="True" Text="dotnet build" />
<antd:TypographyParagraph Ellipsis="True" EllipsisRows="2"
                          IsCopyable="True" Text="{Binding Description}" />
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
- 对尚未提供同名 Avalonia 控件的 WPF-only 项，优先组合现有 Vktun.Antd 控件，缺少基础组件时再使用 Avalonia 原生控件做“原生适配”展示。组合预览不代表完整的同名 API 或行为已移植。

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
<antd:Button Content="Primary" Type="Primary" />
<antd:Input Prefix="@" Status="Success" />
<antd:Switch IsChecked="True" />
<antd:Tag Color="Warning">Warning</antd:Tag>
```

WPF FormItem 支持独立 Rules 集合、Required、FieldName 与 Value。旧 Name 字段仍可用于 Model 查找；显式 Value（含 null）优先于 Model，其次读取直接子编辑器。SubmitForm() 仅在全部字段有效时触发 FormSubmit，失败触发 FormSubmitFailed；ResetValidation() 仅清除校验反馈。Required 现在真正参与校验，不再只是标签星号。

```xml
<antd:Form Layout="Vertical">
  <antd:FormItem FieldName="name" Label="应用名称"
                 Required="True" Help="请输入应用名称">
    <antd:Input Text="{Binding AppName, UpdateSourceTrigger=PropertyChanged}" />
  </antd:FormItem>
</antd:Form>
```

### 4. 运行时切换主题

```csharp
AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Dark);

AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Light, new AntdSeedToken
{
    PrimaryColor = AntdColor.Parse("#13C2C2"),
});
```

### 5. 独立颜色模式与布局密度（WPF / Avalonia）

```csharp
AntdThemeManager.Current.Apply(Application.Current, new AntdThemeOptions
{
    ColorMode = AntdColorMode.Dark,
    Density = AntdDensity.Compact,
    Seed = AntdSeedToken.Default,
});
```

颜色模式 Light / Dark 与布局密度 Comfortable / Compact / Touch 可独立组合。Compact 将基础控件及表格行高减少 4 DIP、主要间距减少 2 DIP；Touch 将高度增加 8 DIP、主要间距增加 4 DIP。旧版 Apply(mode, seed) 保留原行为；Seed.Density 为 null 时沿用旧模式，显式设置时覆盖旧密度而不重复缩放。默认主题不变。只有消费相关动态资源的控件会响应密度；固定尺寸的控件仍需逐步迁移。

WPF Sample 顶部、主题抽屉和主题实验室已提供独立选择控件，导出的 C# 代码使用新配置对象。系统自动明暗跟随尚未实现。

### 6. WPF 表格密度

`TableSize` 支持 Small、Middle、Large。默认行高分别为 39、48、71 DIP，Compact 主题减少 4 DIP。通过 Seed 可统一定制表格行高：

```csharp
AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Light, new AntdSeedToken
{
    TableRowHeightSmall = 30,
    TableRowHeightMiddle = 40,
    TableRowHeightLarge = 56,
});
```

```xml
<antd:Table ItemsSource="{Binding Items}" TableSize="Small" Bordered="True" Height="360" />
```

表格默认启用行、列虚拟化和容器回收。为保留虚拟化，请提供有限的可用高度，避免把表格放入无限高度的外层 ScrollViewer。显式设置 RowHeight 仍优先于主题行高。Avalonia 目前仅暴露同名行高资源，Table 控件尚未提供与 WPF DataGrid 等价的功能。

### 7. 正式桌面主题配置（WPF / Avalonia）

```csharp
AntdThemeManager.Current.Apply(Application.Current, AntdDesktopThemes.Enterprise);

// 修改工业暗色主题的品牌色，不改变中性色板、密度和尺寸。
var industrial = AntdDesktopThemes.IndustrialDark;
AntdThemeManager.Current.Apply(Application.Current, industrial with
{
    Seed = industrial.Seed with { PrimaryColor = AntdColor.Parse("#2DD4BF") }
});
```

| Profile | 色彩模式 | 密度 | 基础字号 | 中型控件 / 表格行高 | 圆角 |
|---|---|---|---:|---:|---:|
| Enterprise | Light | Comfortable | 14 | 34 / 40 | 6 |
| IndustrialDark | Dark | Compact | 13 | 36 / 40 | 4 |
| ModernFluent | Light | Comfortable | 14 | 40 / 44 | 8 |
| Minimal | Light | Compact | 13 | 32 / 36 | 3 |

单位 DIP。SurfaceStyle 是独立的中性色板族（Default、Fluent、Minimal），均支持明暗模式；Density 只缩放一次。Profile 使用共享 Core 解析，两端 Sample 优先展示正式主题，旧演示主题继续可选。正式主题不依赖 Sample 的场景覆盖。固定尺寸模板、原生系统控件及视觉对比仍需逐项验证，不声称完整主题覆盖或无障碍合规。

### WPF 表格状态与排序

```xml
<antd:Table ItemsSource="{Binding Items}"
            Loading="{Binding IsBusy}"
            LoadingText="正在查询设备数据…"
            ShowEmptyState="True"
            EmptyText="暂无符合条件的设备"
            Height="360" />
```

加载优先于空状态；加载遮罩拦截指针操作（不改变键盘焦点），空状态不拦截表头。状态展示依赖 WPF AdornerLayer，自定义窗口模板应保留 AdornerDecorator。排序、列宽拖动和固定列使用原生 DataGrid 行为。

### WPF ProTable（组合式业务表格）

ProTable 接收一个现有 Table 作为 Content，并提供 QueryContent、ToolbarContent、Header、SearchCommand、ResetCommand、RefreshCommand、ExportCommand、Total、CurrentPage、PageSize、ShowPagination、ShowColumnSettings。分页是外部数据模式：业务 ViewModel 根据双向绑定的页码及页大小更新 Table.ItemsSource 和 Total；控件不会自行请求接口、切分数据或导出文件。查询及重置命令应在业务层决定是否回到第一页。列设置直接修改 DataGridColumn.Visibility（不持久化）。基础 Table 的原生排序只影响当前已加载数据；服务端全量排序应由业务处理 Table.Sorting。

```xml
<antd:ProTable Header="设备列表" Height="480"
               Total="{Binding Total}" CurrentPage="{Binding Page, Mode=TwoWay}"
               PageSize="{Binding PageSize, Mode=TwoWay}"
               SearchCommand="{Binding SearchCommand}" RefreshCommand="{Binding RefreshCommand}">
    <antd:ProTable.QueryContent>
        <antd:Input Text="{Binding Keyword, UpdateSourceTrigger=PropertyChanged}" Width="220" />
    </antd:ProTable.QueryContent>
    <antd:Table ItemsSource="{Binding Devices}" Loading="{Binding IsBusy}" />
</antd:ProTable>
```

提供有限可用高度以保留 DataGrid 虚拟化；完整列定义、选择状态、固定列等使用内层 Table。当前仅 WPF 实现，Avalonia 不包含此控件。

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

### WPF PropertyGrid

PropertyGrid 使用 TypeDescriptor 自动发现 SelectedObject 的可浏览属性，支持 Category、DisplayName、Description、Browsable、ReadOnly 及 DataAnnotations 校验。标记 PasswordPropertyText(true) 的属性不展示。搜索匹配名称、类别及说明。文本编辑在失焦时使用 CLR 类型转换器转换，保留 decimal、long 等类型精度；Boolean 与非 Flags 枚举使用独立编辑器。无法从字符串转换的复杂类型只读展示，不递归展开。

```xml
<antd:PropertyGrid SelectedObject="{Binding DeviceSettings}"
                   ShowSearch="True" IsReadOnly="False" Height="440" />
```

```csharp
[Category("通讯配置"), DisplayName("端口"), Range(1, 65535)]
public int Port { get; set; } = 502;
```

属性级 DataAnnotations 在写入前验证，转换、校验和 getter/setter 异常显示在行内；HasErrors 包含被搜索隐藏的错误。文本失焦即写入对象，Boolean 和枚举立即提交，不提供事务、设备下发、自动保存或撤销。生产设备应绑定独立编辑 DTO，业务层确认后再校验和应用配置。外部修改后显式调用 Refresh()，会丢弃尚未通过校验的文本；本版本不自动订阅外部属性变化。通过 EditorTemplateSelector 可替换编辑器模板；自定义编辑器应使用 PropertyGridEntry.Value 或 TextValue，并遵循 IsReadOnly。仅支持 WPF。

### WPF Sample 组件工作台

组件目录左侧支持按组件名称、分类和说明搜索，选择结果后定位到对应演示卡片；首次搜索才构建索引，复用原有页面缓存。选中搜索结果或点击演示卡片的“在右侧调试属性”，打开可收起、可调整宽度的右侧栏。PropertyGrid 修改第一个可发现的 Antd Control 的字号、不透明度和启用状态，保留现有绑定表达式；不直接反射编辑任意控件属性，不修改 XAML 源文件。右侧展示原始 XAML，支持复制（不是依据调试值动态生成代码）。切换分类时关闭旧属性栏，避免误编辑隐藏页面。

### WPF 高级 Select

```xml
<antd:Select ItemsSource="{Binding Devices}" DisplayMemberPath="Name"
             IsMultiple="True" SelectedItems="{Binding SelectedDevices, Mode=TwoWay}"
             ShowSearch="True" Placeholder="选择设备" />
```

单选绑定 SelectedItem，多选绑定 SelectedItems（IList；用户提交时发布 object[] 快照）。选择独立于当前搜索结果，依赖对象 Equals 判断同一值；远程查询返回的 DTO 建议使用稳定的值相等语义。默认本地过滤 DisplayMemberPath（支持点分隔路径）或 ToString；匹配为当前文化不区分大小写的包含搜索。搜索会枚举本地数据，超大或远程数据建议关闭 FilterLocally 并绑定 SearchText、ItemsSource、Loading，由 ViewModel 处理防抖、取消、异常和过期响应。有限高度的虚拟化选项列表保留原生 ListBox 导航；鼠标点击或 Enter 提交，Esc 关闭，F4 切换。ItemTemplate 自定义选项显示。未实现可创建标签、自定义选中值模板、逐标签关闭。Avalonia 已提供独立 Select，并接入虚拟化选项列表；完整键盘与辅助技术体验仍需验收。

### 2.0 Preview 集成与本地打包

当前集成分支使用预发布版本 `2.0.0-preview.1`。此版本号不代表已经发布到 NuGet.org。Windows 环境可执行：

```powershell
pwsh ./scripts/verify-preview-packages.ps1
```

脚本以 Release 配置打包 Core、WPF、Avalonia 三个库，检查包元数据、依赖、程序集、README、图标与符号包，并使用独立 NuGet 缓存及本地产物编译 WPF、Avalonia 两个消费者项目，实际运行设备配置表单、双向绑定、主题切换和 Modal 生命周期测试。CI 在 Windows 和 Linux 测试通过后执行同一脚本，上传预览包供审查；不自动发布。业务试用可下载 CI 的 `vktun-antd-preview-pilot-handoff`，按 [试用与回滚指南](docs/preview-pilot-runbook.md) 校验版本和 SHA、隔离包缓存并记录实际验收结果。详细变更与迁移事项见 [CHANGELOG.md](CHANGELOG.md)，发布验收清单见 [docs/preview-release-checklist.md](docs/preview-release-checklist.md)。

## 组件覆盖概览

Avalonia 包当前实际提供的控件类（以 `Vktun.Antd.Avalonia` 命名空间为准）：

- 通用：`Button`、`IconButton`（已废弃）、`Typography` / `TypographyTitle` / `TypographyText` / `TypographyParagraph`、`FloatButton`、`Tag`（13 个预设色走 Core token）。
- 布局：`Divider`、`Grid`、`Row` / `Col`、`Space`、`Flex`、`Layout`、`Splitter`。
- 导航：`Breadcrumb`、`Dropdown`（Flyout 弹出）+ `DropdownMenu`/`DropdownItem`、`Menu`（内联手风琴）+ `MenuItem`/`Submenu`、`Pagination`、`Steps` + `Step`、`Tabs` + `TabPane`。
- 数据录入：`Checkbox` / `CheckboxGroup`、`Input`、`PasswordInput`、`InputNumber`、`ComboBox`、`Select`、`DatePicker`、`RangePicker`、`Form` / `FormItem`、`Radio` / `RadioGroup`、`Slider`。
- 数据展示：`Avatar`、`Badge`、`Card`、`Collapse` + `CollapsePanel`（手风琴）、`Descriptions`、`Empty`、`List`、`Tooltip`、`Popover`、`Table`、`Timeline` + `TimelineItem`、`Calendar`、`Segmented`、`Statistic`。
- 反馈：`Alert`、`Drawer`（开合 + 四向放置）、`Message`、`Modal`、`Notification`、`Popconfirm`（确认气泡）、`Progress`、`Result`、`Skeleton`、`Spin`、`Watermark`（平铺水印）。

Avalonia 版的行为说明：`Dropdown`/`Popconfirm` 基于 Avalonia `Flyout`（自动获得定位与点击外部关闭）；
`Menu` 为内联手风琴模式（WPF 版的弹出式子菜单未移植）；`FloatButton` 通过 `OverlayHost` 浮动层钉边；
主题切换会同步 `Application.RequestedThemeVariant`，让 FluentTheme 原生控件跟随明暗。
仍有部分 WPF 独立子组件及交互尚未移植，以 Catalog 的实际兼容性标记为准。
另外 Avalonia `Menu` 的配色属性为 `MenuTheme`（避免与 `TemplatedControl.Theme` 冲突）。

## 构建和测试

```powershell
dotnet build Vktun.Antd.slnx --no-restore
dotnet test Vktun.Antd.slnx --no-restore
```

只验证 Avalonia：

```powershell
dotnet test tests/Vktun.Antd.Avalonia.Tests/Vktun.Antd.Avalonia.Tests.csproj
dotnet test tests/Vktun.Antd.Avalonia.Headless.Tests/Vktun.Antd.Avalonia.Headless.Tests.csproj --no-restore
```

## 开发约定

- 平台无关的 token、颜色算法、资源键和枚举放在 `Vktun.Antd.Core`。
- WPF 与 Avalonia 保持独立 UI 实现，不互相引用平台专有类型。
- 主题相关样式优先使用动态资源，不在控件模板中硬编码业务颜色。
- 新控件或行为变更需要同步 sample 和测试。
