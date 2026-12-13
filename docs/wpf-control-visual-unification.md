# WPF 高频控件视觉统一

## 范围

统一 Button、Input/ComboBox、Menu/Submenu、Tabs 的主题间距。WPF 资源投影生成 Thickness，复用 Core PaddingSm/Md/Lg，不修改旧版 Seed 或公共 API。原有业务绑定和原生模板部件保留。

- Button: 保留标准主题默认水平内边距；紧凑模式自动缩小；虚线轮廓圆角与实际 Border 同步。
- Input: 实现已有 AllowClear 属性，非空、启用、可编辑时显示清除按钮；保留 Text 绑定，按原绑定的更新策略更新来源。
- ComboBox: 内容区使用 Padding 而非固定 Margin；选项最小高度与主题同步。
- Menu/Submenu: 统一密度，选中项增加侧边标识与加粗正文；深色菜单使用主题正文色而不是无条件白字；展开操作保留绑定。
- Tabs: 调整标签间距、最小高度、悬浮和选中底色；保留原有激活指示条及内容区，内容内边距跟随 Token。

独立于其他 PR；正式主题配置合并后将共享同一组 Core 尺寸。暂未增加 Tabs 关闭交互、标签溢出、菜单折叠模式或 Avalonia 对应模板。本轮仅源码及自动化测试，实际视觉效果仍需 Windows 截图验收。
