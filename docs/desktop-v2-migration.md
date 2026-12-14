# Desktop V2 preview — migration guide

Target: 2.0.0-preview.1. This is an unreleased integration preview. Binary/API validation is based on packages built from the pinned 1.0.0 source baseline; it does not replace runtime, binding or layout acceptance of downstream applications.

## Compatibility boundaries

| Area | Legacy usage | Preview behavior / migration |
| --- | --- | --- |
| Theme | Apply(mode, seed) | Retained. Explicit Seed.Density overrides the legacy Compact mode; independent color/density options are additive. |
| WPF Row / Col | Default layout and responsive offsets | Default LayoutMode=Legacy preserves historical breakpoint/gutter behavior, including falling through toward larger eligible bands below XL when a span or offset is unspecified. Set Responsive explicitly for new pages; it inherits smaller breakpoints and its zero-offset handling differs. |
| WPF Form | Model lookup using FormItem.Name, FormSubmit | Retained. Required now performs validation; Value (including explicit null) overrides Model and the direct editor. FieldName is additive. Review forms that previously submitted empty fields. |
| PatternRule | Invalid expression may throw | Both platforms return false for malformed patterns or timeout (250 ms). |
| WPF Select | Previously ComboBox; advanced Select is new | Advanced Select publishes an object[] snapshot in multiple mode. Use IList-compatible binding targets; external selected values can survive filtering but user CommitItem requires a current enabled option. |
| Avalonia Select | New advanced picker | Prefers mutation of writable bound IList; use ObservableCollection<T> for change notifications. Options use a bounded virtualizing ListBox; local filtering still enumerates the source. |
| Dropdown / Popconfirm | Imperative Open while detached is a no-op | Preserved. Bound IsOpen=true can defer until attached, and Popconfirm native dismissal emits Cancel; programmatic Close is not Cancel. |
| Modal services | Caller provides content | Content is detached after completion and can be reused; Avalonia host detach completes pending modals with false, WPF owner close/cancellation returns null. |
| IconButton | Deprecated but present | Retained; migrate new code to Button.Icon. |
| UI rendering | Existing platform themes | Native-derived Avalonia controls receive Fluent templates; verify custom theme overrides, focus and sizing. |

## Downstream pilot

1. Archive the application's working source revision and dependency lock files. Use an isolated local package feed; install all three packages at the same preview version as applicable.
2. Compile original XAML/AXAML and C# without changing public API calls first. Record missing members, binding warnings and named-argument failures.
3. Exercise login/settings forms, required and optional values, legacy Row layouts, remote selection, popups, modal re-entry, theme switching and cancellation.
4. Verify 100/125/150/200 percent DPI, keyboard accessibility and realistic device/record counts. Record actual UI screenshots and diagnostics on target hardware.
5. If issues occur, restore the previous package versions and lock files; do not update production until the pilot is accepted.

The package verification script also builds and runs a synthetic device-configuration pilot in two independent temporary test projects, exercising packaged markup, two-way binding, required fields, disabled options, themes and modal release. Review the TRX artifact from CI. This does not replace the five-step real downstream migration above.

For an internal trial, use the CI artifact `vktun-antd-preview-pilot-handoff` or prepare a local verified directory with `scripts/prepare-preview-pilot.ps1`. Follow the [pilot runbook](preview-pilot-runbook.md), including independent source SHA verification, isolated package cache, acceptance evidence and rollback rehearsal. The generated public-dependency configuration must be adapted separately for private feeds.

## API gate scope

Run scripts/verify-preview-packages.ps1 followed by scripts/verify-api-compat.ps1 from Windows with .NET SDK and the pinned baseline Git object available. The checks compare package metadata, consumer markup compilation, public API signatures and parameter names. They do not prove the behavior of every subclass override, dynamic resource lookup, external UI automation or runtime assembly loading in existing binaries. No API incompatibility is accepted automatically.
