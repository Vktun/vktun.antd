# Desktop V2 integration checkpoint

## Input heads

- Existing integration PR #14: `d67d8a2ec9884f35c59394dbfc1359f73f4cc679`.
- Catalog / shared Core / Avalonia PR #15: `b2344215f8a5e50ed60a0f4583caa8fd07b49caf` (Windows and Linux green before merge).
- Advanced WPF Select PR #9: `9866e719669bd1271cadfc314c6b01ee7258a688` (latest shared selection algorithm; prior CI green).

The existing integration already includes the earlier PR #2–#13 changes. Do not merge overlapping feature PRs into main individually.

## Reconciliation

- Retain Desktop V2 theme profiles, density, native WPF Thickness resource mappings and three table row-height tokens.
- Use the common Core theme map for both adapters. Include table row-height entries in all-resource tests.
- Preserve WPF advanced controls and their sample snippets; merge updated form examples and direct Select validation.
- Include headless project in solution and Linux job; keep existing package verification and upload gate.
- Retain existing OverlayHost regression tests, additional theme-density tests, and new API/interaction tests.
- Identical Core Select sources from both incoming branches are included once.

## Release gate

Fresh Windows full solution, Linux Core/Avalonia/Headless and preview pack/consumer smoke checks must pass on the integrated head. Review actual desktop visuals and compatibility before publishing. No main merge or NuGet publication in this checkpoint.
