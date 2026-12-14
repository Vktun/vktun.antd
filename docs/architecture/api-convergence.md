# WPF / Avalonia API convergence — phase 2 baseline

Scope: PR #15 branch at 6f4977f (Typography feature), compared with WPF on that branch. The WPF Select PR #9 is separate and not on this baseline. Presence of a class or a successful CI build is not proof of full interaction parity.

## Known differences and migration policy

| Family | Current difference | Priority / decision |
| --- | --- | --- |
| Row / Col | Both expose spans and offsets; WPF uses different breakpoint fallback, offset sentinel and per-line gap calculation. Avalonia supports RowGutter and inherited mobile-first overrides. | Implemented shared AntdGridLayout in Core. WPF defaults to Legacy; opt in to Responsive. Avalonia defaults to Responsive. Offset defaults and UI adapters remain platform-specific. |
| Form / FormItem | WPF ItemsControl, Name-based dictionary lookup, routed submit; Avalonia StackPanel, FieldName, explicit Value/editor fallback and failure event. WPF Rules default metadata shares a mutable list. | Implemented per-instance WPF rules, Required validation, explicit Value/FieldName with Name fallback, submit-failed event, logical nested-field traversal and feedback reset. Keep platform container bases and Name semantics; rendered focus behavior still needs UI tests. |
| FormRule | Required and length semantics duplicated; WPF pattern exceptions differ from Avalonia. | P0: shared AntdValidation in Core. Regex errors/timeouts now fail validation instead of propagating from WPF. |
| Checkbox / CheckboxGroup | WPF exposes Indeterminate and CheckboxOption; Avalonia uses Status and native three-state, plus collection notifications and generated containers. | P1: align behavior and aliases; test generated containers and disabled items. |
| Radio / RadioGroup | AntdRadioButtonStyle defined separately in platform namespaces; group events differ. | P1: avoid deleting/moving existing public enums in a compatible release. Introduce shared policy without breaking XAML or binary clients. |
| DatePicker / RangePicker | WPF uses DateTime? Value and one popup; Avalonia DatePicker inherits native DateTimeOffset? SelectedDate; RangePicker has DateTime? endpoints and native calendar flyouts. | P1: document date semantics and bridge deliberately. Do not silently change property types. |
| Select | Avalonia independent picker on PR #15; WPF advanced picker on separate PR #9. Object equality, disabled-member mapping, mutable collection behavior, keyboard and virtualized lists differ. | Shared AntdSelectLogic is introduced on both PR #15 and #9 with identical Core files. WPF retains replacement snapshots; Avalonia retains mutable-list updates. Integration and UI parity still pending. |
| Popover / Tooltip / Dropdown | WPF Popover inherits Tooltip; Avalonia uses ContentControl + Flyout. Trigger modes common; arrow, overlay styles and events differ. | P1: keep native popup lifecycle per platform; share only platform-neutral state or configuration if useful. |
| Typography | WPF three controls; Avalonia shared TypographyBase plus legacy TextBlock Typography. Heading scale aligned, copy/ellipsis contracts differ. | P0: template rendering and clipboard tests; retain legacy class. |
| Remaining Catalog adaptations | LayoutHeader/Sider/Content/Footer and other child components remain partially adapted. | P2: actual coverage audit, not count-based parity. |

## Verification gates

1. Core unit tests for framework-neutral algorithms, including edge cases.
2. Platform property and binding tests for public contracts.
3. Headless Avalonia template/interaction tests and WPF STA tests for rendered behavior.
4. Manual desktop check of keyboard navigation, popup placement, focus, clipboard and light/dark switching.
5. Compare against integration/desktop-v2-preview and other open PRs before merge. Do not merge feature branches solely because their individual CI passes.
6. NuGet API/packaging compatibility check before release.

## First change

AntdValidation centralizes Required, Length and Pattern without moving or deleting platform-specific FormRule classes. The WPF PatternRule now treats malformed patterns and regex timeout as failed validation. Required continues to accept false and zero; length/pattern are optional rules, not implicit required checks. Existing platform-specific property validation and FormItem layout behavior remain unchanged.

## Grid convergence

The shared engine resolves breakpoints and plans wrap, widths, offsets and horizontal gutters. Legacy preserves WPF legacy breakpoint fall-through fallback (including XXL-to-XL) and per-line tracks. Responsive uses inherited breakpoints and common tracks. Both expose LayoutMode and RowGutter; WPF retains its existing offset defaults and distinguishes unset from explicitly assigned zero in Responsive mode. Layout measure/arrange, vertical alignment and native visibility behavior stay in each platform adapter. Existing WPF layouts are not automatically migrated.

## WPF form convergence

WPF FormItem retains List<FormRule>, Name and its existing public dependency properties. Rules no longer use a mutable metadata default. FieldName and Value are additive; explicit Value (including null), model lookup, and known editor values are resolved in that order. The required flag now enforces presence, which may reject previously accepted invalid submissions. WPF FormSubmit remains routed; FormSubmitFailed is additive. ResetValidation preserves editor data, and Help is displayed when no error is present. Logical nested fields are included; nested forms own their own validation. Generated data-template fields, automatic model writes and async rules are not included in this phase.

## Select convergence

Core AntdSelectLogic owns dotted member paths, current-culture local filtering, ordered distinct snapshots, canonical source-option resolution, boolean disabled checks and toggle/remove behavior. Both adapters reject unavailable/disabled options on CommitItem; external SelectedItem/SelectedItems remain independently bindable for remote search. WPF retains snapshot replacement and its existing clear behavior while loading; Avalonia retains writable collection updates and its loading/disabled guards. WPF PR #9 receives identical Core files independently to keep it buildable before integration. The same paths should merge identically, but the open integration branch still requires explicit reconciliation. UI keyboard, virtualization and FormItem integration on the WPF advanced Select branch are separate tasks.

## Theme resource convergence

The source audit on PR #15 found 63 fixed Core keys present in both platform mappings, plus 26 generated tag preset keys (13 color pairs). Avalonia library AXAML direct Antd DynamicResource references matched the fixed or generated keys. AntdThemeResourceMap now owns the complete projection, and each adapter converts resource categories to native Color, Brush, CornerRadius or shadow objects. Public keys and existing numeric/color values remain unchanged. Core tests compare all declared keys and preset keys, and platform tests check every projected key across Light, Dark, Compact and two seeds. This is resource-level parity, not proof of visual equivalence; literal layout metrics, sample-specific styles, dynamic template behavior and the separate Desktop V2 token work require further review.

## Overlay lifecycle — anchored controls and WPF modal

Dropdown and Popconfirm now share an internal Avalonia AnchoredFlyoutSession for actual open/close transitions and release. A bound open request can wait for attachment; an imperative detached Open remains a no-op. Dropdown subscribes to the active menu on every real open and removes the subscription on close or replacement. Popconfirm separates explicit confirm/cancel, programmatic close and native dismissal (dismissal emits Cancel, as documented). WPF modal cancellation posts to the dispatcher instead of synchronously invoking it, and pre-cancelled requests complete without adding an overlay. PR #4 independently addresses the Avalonia root OverlayHost ownership and transient cleanup; do not duplicate those edits. Popover already owns timer and flyout cleanup separately; migrating it, tooltip behavior, WPF toast disposal and real popup/focus tests are remaining work. No full cross-platform overlay parity is claimed.

## Headless UI test foundation

A separate MSTest project uses Avalonia.Headless 11.3.2 and its HeadlessUnitTestSession dispatcher. Each test loads FluentTheme, AntdTheme and AntdThemeResources in an isolated application, closes its window, and disposes the session. CI runs the project on Linux and through the full solution on Windows. Initial cases cover actual button pointer events, input text and form feedback, Select/RangePicker template parts, dropdown real show/hide/reattach lifecycle, and rendered typography resource updates. Native-derived controls now request the corresponding Fluent control theme without changing their Antd style keys; Dropdown/Popconfirm have explicit trigger content templates. Headless drawing is not a pixel screenshot renderer; native desktop popup placement, accessibility, IME, screenshot comparisons and comprehensive keyboard navigation are follow-up checks.

## Desktop V2 integration (PR #14)

The previous integration of PRs #2–#13 is retained. The merge includes the latest PR #15 and the newer WPF Select PR #9 with both source heads as parents. Shared resource projection additionally includes the three table row height tokens (92 total common resource entries including tags); WPF-only Thickness resources remain in its native adapter. The WPF Form adapter now reads the advanced Select directly. Linux Headless tests run before the existing preview packaging gate. The integration requires fresh Windows, Linux and package verification; source PRs remain open and main is not modified.

### Legacy grid compatibility correction

The original WPF 1.0 selection order evaluates XS, SM, MD and LG eligible bands independently for span and offset, then falls back to the base values. At XXL it independently falls back to XL. Legacy resolution now reproduces this order; Responsive remains mobile-first. An exhaustive test compares all 64 span and 64 offset presence masks across 13 widths (53,248 cases), plus a WPF layout regression for sparse overrides.
