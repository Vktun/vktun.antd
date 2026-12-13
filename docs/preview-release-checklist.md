# Preview release checklist

Target: 2.0.0-preview.1 (unreleased). Integration PR #14.

## Automated gates

- [ ] Windows solution build and regression tests pass for final commit.
- [ ] Linux Core and Avalonia tests pass for final commit.
- [ ] Large-data tests verify bounded realized Table rows and flat Tree root containers, plus Select filtering and selection preservation at 10,000 items. Wall-clock timings are diagnostic only, not latency SLAs.
- [ ] Release-pack Core, WPF and Avalonia; verify package metadata, symbols, readme, icon and consistent Core dependency.
- [ ] Restore and compile an independent consumer from the local packages and public dependencies (no project references to the repository).

## Manual acceptance (not yet completed)

- [ ] Launch WPF and Avalonia samples; inspect actual rendering for all four formal profiles.
- [ ] Verify 100%, 125%, 150% and 200% DPI, multi-monitor transitions and maximized/taskbar behavior.
- [ ] Verify keyboard focus, popup dismissal, selection, tab order and accessibility.
- [ ] Exercise hierarchical expansion/lazy loading, real-device query paging and error states.
- [ ] Run prolonged allocation/GC and window open/close profiling; measure actual first paint, filter latency and scroll responsiveness on target hardware.
- [ ] Verify migration of one downstream application using the preview packages.

## Publish (requires separate approval)

Review and merge integration PR #14 after gates; retire overlapping PRs only after confirming they are included. Inspect artifact contents, select version/tag, create GitHub release, then publish Core before platform packages to NuGet.org. Do not configure automatic push or commit credentials. Verify package availability and downstream restore after publication.
