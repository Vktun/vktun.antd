# Desktop visual foundation audit

## Scope

Static source audit of WPF and shared Core tokens. No rendered screenshots, DPI monitor matrix or performance measurements yet. The existing default light/dark palette and Window style remain supported. The new opt-in AntdWindow uses WindowChrome instead of simulating non-client behavior from scratch.

## Changes

- Focus outline: opaque token, adjusted to at least 3:1 contrast against both stock container/layout surfaces for supported modes. This is not a claim of full accessibility conformance; custom overrides and control-specific focus surfaces require separate checks.
- Scrollbar: 12 DIP full hit target with 8 DIP visible thumb; explicit Track orientation. Token colors for default/hover/drag.
- AntdWindow: native caption region, minimize/maximize/restore/close commands, optional title-bar content, active/inactive text, content AdornerDecorator.
- Existing keyed Antd.WindowStyle still uses the native Window template. No automatic migration of applications.
- Sample: window launch demo, XAML snippet.

## Remaining design-system work

- Audit link, warning, error and tag foreground contrast against actual component surfaces (including hover and disabled states); preserve semantic brand color separately from readable text colors.
- Move hard-coded metrics in component-specific templates to tokens where behavior and visual compatibility permit.
- Validate 100/125/150/200% DPI, multi-monitor maximization, taskbar edges, native system menu, keyboard accessibility, high contrast, and Windows 11 snap layouts (custom caption buttons may not expose native snap flyout).
- Verify runtime screenshots in Light/Dark/Compact; do not treat CI alone as visual acceptance.
- Define Enterprise, Industrial Dark, Modern Fluent and Minimal profiles only after the independent density system lands. No new theme palettes claimed by this change.

## DPI validation follow-up

The sample applications declare PerMonitorV2 explicitly in their Windows executable manifests. Consuming applications must configure their own manifest; the libraries do not change process DPI awareness. The CI visual matrix tests output DPI at 96, 120, 144 and 192 with the same DIP layout, and WPF checks maximize/restore state. Native per-monitor scaling, popup placement and taskbar edges remain manual acceptance tasks.
