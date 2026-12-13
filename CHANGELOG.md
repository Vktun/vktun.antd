# Changelog

## 2.0.0-preview.1 (unreleased)

Desktop integration preview. No NuGet.org publication has been performed.

### Added

- Shared Enterprise, Industrial Dark, Modern Fluent and Minimal profiles; independent color mode, surface style and density.
- WPF ProTable, Tree, TreeSelect, advanced Select, PropertyGrid and opt-in AntdWindow.
- Table loading/empty states, sorting indicators, column resize template parts and density tokens.
- WPF Sample component search, docked property inspector and original XAML preview.

### Changed

- Theme updates validate before replacing resources; original default theme remains available.
- WPF control spacing, focus contrast, scrollbar hit targets and table surfaces follow theme resources.
- Avalonia overlay host lifetime follows its root panel; transient state is cleaned on detach.
- CI covers stacked pull requests and builds/verifies preview packages after tests.

### Migration notes

- Existing theme-mode API remains supported. Explicit density overrides legacy Compact mode.
- ProTable paging, remote search, export and device configuration persistence are application-owned.
- PropertyGrid writes the selected object on commit; use a separate editing DTO for production settings.
- WPF Select multi-selection publishes an IList-compatible object array; do not bind to a concrete typed collection that cannot accept that array.
- New advanced controls are WPF-first; Avalonia is not feature-equivalent.
- AntdWindow is opt-in; native Window remains unchanged.
- Actual UI rendering, DPI and long-running performance acceptance remain separate from automated tests.
