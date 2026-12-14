# Desktop v2 Preview integration

Integration branch: integration/desktop-v2-preview. This branch consolidates feature PRs #2–#13 and #15 and retains their ancestry; #1 is already in main. Do not merge duplicate PRs independently once the integration is accepted.

## Integration decisions

- Retain #12's theme factory and merge #11's focus-contrast logic against the actual selected palette.
- Preserve #1 resource safety and #2 table-height projections; add #13 typed spacing resources.
- Register Tree, Select, PropertyGrid and ProTable dictionaries exactly once.
- Retain #6's table/ProTable tests and #12's independent density tests.
- Combine #8/#9 data-entry examples and #3/#10/#12 theme and catalog functionality.
- Consolidate README documentation.

## Additional changes

Table header/cell padding and ProTable panel spacing use shared density tokens. The column-settings toggle follows theme colors. Sample has an on-demand right-side inspector with a splitter and original XAML preview. It does not rewrite source files or generate XAML from changed attributes.

## Acceptance

Required: Windows full solution build/tests and Linux Core/Avalonia tests for the final commit. Manual visual acceptance remains separate: four profiles, 100/125/150/200% DPI, narrow windows, keyboard operation, popup positioning, and real-data virtualization benchmarks. Complex new controls are WPF-first; no claim of Avalonia parity. The branch carries the unreleased package version 2.0.0-preview.1. No publication or main merge has occurred.
