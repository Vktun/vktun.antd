# Changelog

## 2.0.0-preview.1 (unreleased)

Desktop integration preview. No NuGet.org publication has been performed.

### Added

- Shared Enterprise, Industrial Dark, Modern Fluent and Minimal profiles; independent color mode, surface style and density.
- WPF ProTable, Tree, TreeSelect, advanced Select, PropertyGrid and opt-in AntdWindow.
- Table loading/empty states, sorting indicators, column resize template parts and density tokens.
- WPF Sample component search, docked property inspector and original XAML preview.
- Avalonia CheckboxGroup, RadioGroup, Form/FormItem, Select, RangePicker, Popover, Row/Col and Typography family.
- Shared Core validation, grid, selection and resource projection; headless Avalonia UI regression tests.

### Changed

- Theme updates validate before replacing resources; original default theme remains available.
- WPF control spacing, focus contrast, scrollbar hit targets and table surfaces follow theme resources.
- Avalonia overlay host lifetime follows its root panel; transient state is cleaned on detach.
- CI covers stacked pull requests and builds/verifies preview packages after tests; independent C# and markup consumers, package hashes and baseline API comparison are release gates.

- WPF and Avalonia overlay modals release the caller-owned content on completion, allowing an editor instance to be reused. Added repeated-modal and 10,000-option Avalonia regression coverage.

- Solid Button foregrounds are derived from the actual semantic background instead of forcing white; the original brand colors and BrushWhite resource remain unchanged.

- Avalonia Select releases closed option visuals and detached flyout resources, and WPF toast timers are cleared on owner close; filtering parses display paths once per query.

- Avalonia Select uses a virtualizing ListBox for open options, with independent keyboard highlight and committed selection.

- WPF Select reuses stable collection views and defers option-list binding until open; snapshot APIs remain unchanged.
- Restore the WPF 1.0 Legacy grid's independent span/offset fallback order; Responsive behavior is unchanged.
- Sample executables declare PerMonitorV2; CI includes offscreen DPI renders, repeated lifecycle diagnostics and independent packaged runtime pilots. Native desktop acceptance remains separate.

- WPF Input supports an optional Placeholder hint without altering Text; fixes a demonstrated desktop.boilerplate XAML compile blocker.

- Correct WPF Spin storyboard namescope and animation lifetime when bound busy state changes, a hidden spinner is unloaded, or a custom indicator is selected.

### Migration notes

- Existing theme-mode API remains supported. Explicit density overrides legacy Compact mode.
- ProTable paging, remote search, export and device configuration persistence are application-owned.
- PropertyGrid writes the selected object on commit; use a separate editing DTO for production settings.
- WPF Select multi-selection publishes an IList-compatible object array; do not bind to a concrete typed collection that cannot accept that array.
- ProTable, TreeSelect, PropertyGrid and several advanced controls remain WPF-first. Avalonia Select retains mutable-list updates rather than WPF's snapshot replacement.
- WPF Row defaults to Legacy; use LayoutMode=Responsive for shared grid behavior. Avalonia defaults to Responsive.
- Required is enforced, explicit FormItem.Value takes precedence over Model and editor values, and invalid regex patterns fail validation instead of throwing.
- IconButton remains obsolete but is retained for compatibility in this preview.
- See [Desktop V2 migration notes](docs/desktop-v2-migration.md) for behavioral changes and downstream acceptance steps.
- AntdWindow is opt-in; native Window remains unchanged.
- Actual UI rendering, DPI and long-running performance acceptance remain separate from automated tests.
