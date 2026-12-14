# WPF TextArea (preview)

TextArea derives from native WPF TextBox. The template uses a stretching PART_ContentHost with scrollbar settings; it does not use a fixed-height, centered single-line input host. AcceptsReturn defaults to true, TextWrapping to Wrap, and the vertical scrollbar to Auto. Text, MaxLength, IsReadOnly, validation, selection and undo follow the native TextBox contract. Placeholder is display-only, Status supports semantic colors.

```xml
<antd:TextArea Text="{Binding ConnectionConfig, UpdateSourceTrigger=PropertyChanged, Mode=TwoWay}"
               Placeholder="{Binding ConnectionConfigPlaceholder}"
               Height="110" VerticalScrollBarVisibility="Auto"/>
```

This control does not parse or validate JSON or change newline/encoding policy. Existing application validation remains responsible for business semantics. Runtime IME, keyboard, scrolling and high-DPI checks remain acceptance items. WPF-only in this phase.
