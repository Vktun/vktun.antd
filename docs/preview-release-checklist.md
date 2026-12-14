# Preview release checklist

Target: 2.0.0-preview.1 (unreleased). Integration PR #14.

## Automated gates

- [ ] Windows solution build and regression tests pass for final commit.
- [ ] Linux Core, Avalonia and Headless UI tests pass for final commit.
- [ ] Large-data tests verify bounded realized Table rows and flat Tree root containers, plus Select filtering and selection preservation at 10,000 items. Wall-clock timings are diagnostic only, not latency SLAs.
- [ ] Release-pack Core, WPF and Avalonia; verify package metadata, symbols, readme, icon and consistent Core dependency.
- [ ] Restore and compile independent C# and XAML/AXAML consumers from local packages and public dependencies (no project references).
- [ ] Verify target frameworks, dependency allowlists and SHA-256 manifest.
- [ ] Compare public API against packages built from the pinned 1.0 source baseline; review each incompatibility (no automatic suppression).

## Validated candidate checkpoint (2026-12-14)

PR head `545761454172eece826143eb41a5e2a8fb143890`, CI checkout/manifest source `ddc5ae29138f12b33b66aec4a250a666d589ec36`, [run 49244605474](https://github.com/Vktun/vktun.antd/actions/runs/49244605474). All three jobs succeeded.

| Gate | Observed result |
| --- | --- |
| Windows solution | 292/292 tests, 0 warnings/errors |
| Linux | 197/197 tests |
| Legacy grid parity | 53,248 resolver cases within one Core test, plus WPF layout test |
| Independent runtime pilot | WPF 1/1, Avalonia 1/1 |
| API compatibility | All three packages passed |
| Package integrity | Downloaded archive independently checked: all six sizes and SHA-256 hashes match verification.json |
| Visual evidence | Windows and Linux artifacts uploaded; native display acceptance remains open |
| Retention | Extended soak and isolation tests passed; residual WPF memory growth is still diagnostic |

Artifacts (retention is limited): [packages](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16731206375), [runtime pilots](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16731670415), [API](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16730707315), [Windows visual](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16731236855), [Linux visual](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16731725030), [Windows soak](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16729959183), [Linux soak](https://github.com/Vktun/vktun.antd/actions/runs/49244605474/artifacts/16730489521).

The independent consumers compiled with four MSTest analyzer warnings (one WPF and three Avalonia); the next revision explicitly disables parallelization for UI fixtures, uses collection-specific assertions and requires exactly one executed and passed test per consumer. No production behavior changes. The runner also warned about Node.js 20-based Actions; that infrastructure upgrade is separate from the candidate. Fresh CI is required after these changes. Feature scope is frozen for this preview; accept only demonstrated regressions, test/release fixes and documentation corrections.

The checkpoint is an **automated preview candidate**, not a published release or production approval. Before merging/publishing, review final-head evidence, exercise a real downstream application, validate native DPI/multi-monitor/keyboard/accessibility and longer-running desktop behavior, and obtain explicit approval. Keep overlapping feature PRs unmerged independently.

## Warning-free candidate and build infrastructure follow-up

PR head `14b659856158b9c74cfb969714497a2b6e7c8961`, checkout/manifest SHA `cb2a894f4d563e53c4808182ef5153b13ef88c54`, [run 49254958903](https://github.com/Vktun/vktun.antd/actions/runs/49254958903). All jobs passed: Windows 292/292, Linux 197/197, both runtime pilots 1/1, all three ApiCompat checks, and six package manifest hashes. The solution and both consumer builds report zero warnings and zero errors; the stricter TRX execution checks passed. [Packages](https://github.com/Vktun/vktun.antd/actions/runs/49254958903/artifacts/16734874365), [runtime reports](https://github.com/Vktun/vktun.antd/actions/runs/49254958903/artifacts/16734004682), [API reports](https://github.com/Vktun/vktun.antd/actions/runs/49254958903/artifacts/16735920889).

All three jobs used hosted Actions Runner 2.338.2 and emitted Node.js 20 deprecation warnings for checkout v4, setup-dotnet v4 and upload-artifact v4. The build workflow now uses [checkout v5](https://github.com/actions/checkout/tree/v5), [setup-dotnet v5](https://github.com/actions/setup-dotnet/tree/v5) and [upload-artifact v6](https://github.com/actions/upload-artifact/releases/tag/v6.0.0), each targeting Node.js 24 and requiring runner 2.327.1 or later. Upload-artifact v5 is not sufficient because its declared runtime is still Node.js 20. The selected versions address the runtime warning without introducing unrelated latest-major changes. All artifact names, paths, retention, triggers, job dependencies and .NET 9 SDK settings remain unchanged. The separate Gitee workflow is untouched. Recheck all three jobs and artifact availability on the new head; no package publishing or main merge is authorized by this checkpoint.

## Prior integration evidence (not a substitute for the final-commit gates)

Commit `52605843f68fdd21e55f33f3c4eafbd5b9cb41ba`, [run 49223750042](https://github.com/Vktun/vktun.antd/actions/runs/49223750042): Windows 273/273, Linux 188/188; three packages and symbols verified, two isolated C# consumers compiled. [Preview artifact](https://github.com/Vktun/vktun.antd/actions/runs/49223750042/artifacts/16722486538) expires 2026-12-28. Five test-only build warnings were identified; the next commit addresses those warnings and strengthens the package gates. The new markup, hash and API-baseline checks require their own successful run.

Commit `9b960bf867f23e70540d61341d6a2ff59401d325`, [run 49225006263](https://github.com/Vktun/vktun.antd/actions/runs/49225006263): Windows and Linux regression jobs passed; all three packages passed target framework and dependency validation, and WPF markup consumer compiled. Avalonia markup consumer failed CS1001 because its generated name source had no namespace. The subsequent commit fixes the smoke project class namespace; the API comparison was skipped by the failing package gate and remains unverified.

Commit `90d9ba230d4e03dcdb4efddab9b1119ff6ae8a03`, [run 49225452160](https://github.com/Vktun/vktun.antd/actions/runs/49225452160): Windows 276/276 with zero build warnings/errors; Linux 190/190. All three package framework/dependency checks and both isolated C#/markup consumers passed. The final manifest generation failed because a previously XML-constrained PowerShell variable was reused for the JSON ordered dictionary. The next commit separates these variables, rejects stale manifests and verifies the persisted manifest against the six expected package files and checkout SHA before API comparison. API validation was skipped and remains pending.

Commit `d2f86b6f229c352a993aa7b78be79780184673ca`, [run 49230377975](https://github.com/Vktun/vktun.antd/actions/runs/49230377975): all automated gates passed (Windows 276/276, Linux 190/190, zero Windows warnings/errors, both independent markup consumers, six SHA-256 checks, three ApiCompat checks without breaking changes). PR checkout merge SHA recorded by the manifest: `3ac0582f33c1326758c60d4aa9531be0c83eb5bc`. [Packages](https://github.com/Vktun/vktun.antd/actions/runs/49230377975/artifacts/16723754989) and [API reports](https://github.com/Vktun/vktun.antd/actions/runs/49230377975/artifacts/16724188199) expire 2026-12-28. New commits still require final-commit CI.

## Visual evidence

The new theme render tests use actual WPF RenderTargetBitmap and Avalonia Skia RenderTargetBitmap to generate a 640x360 PNG per formal profile. CI uploads Windows and Linux visual artifacts. Tests assert nonempty output, distinct profile image hashes and basic template/layout availability. This is visual evidence collection, not a pixel-diff baseline or complete visual acceptance. Review the files manually before release; native DPI/multi-monitor and accessibility tests remain outstanding.

Run 49231534989 generated four WPF PNGs and passed all 87 WPF tests. The Avalonia visual case failed in both OS jobs because the process reused HeadlessGlyphRunStub with Skia. The visual test now lives in an independent Skia-only test project; the fast input project no longer references Skia. Both frameworks also verify opaque canvas corners and use local capture coordinates. The new captures require a successful run and human review.

Solid Button foreground resources now select white when it meets 4.5:1 contrast, otherwise black against the resolved background. The ten derived foreground keys cover primary and semantic button states. Existing brand colors and BrushWhite are unchanged. Core tests check the four profiles and a high-luminance custom seed. This is a scoped contrast check, not accessibility certification; native template hover/focus, disabled states, other components, and transparent custom backgrounds require visual review.

Run [49234893986](https://github.com/Vktun/vktun.antd/actions/runs/49234893986) produced all 12 profile PNGs across Windows and Linux. Skia process isolation, opaque canvas checks and Core contrast tests passed. One older WPF template assertion expected fixed white error text and failed after the intentional contrast change; it now checks BrushOnError instead. Windows screenshots showed that the WPF Select clear action was outside its border and Avalonia form fields were more tightly spaced. The next changes unify the WPF Select surface, use token-driven Avalonia Form spacing, reduce nested Select padding and explicitly align the sample buttons to stretch. These changes require fresh CI and visual inspection. The screenshot evidence does not establish full visual parity.

## DPI evidence and sample startup

Both Windows sample executables explicitly request PerMonitorV2 DPI awareness with older Windows fallback via their application manifests; the control libraries do not change host process DPI awareness. The render matrix captures four profiles at 96/120/144/192 DPI (100/125/150/200 percent) with a fixed 640x360 DIP canvas, 16 PNGs per renderer/OS. Tests check logical control bounds, output pixel dimensions and opaque corners. WPF also tests maximize/restore caption commands. These are offscreen raster-density and native window-state checks, not actual monitor transitions or proof of text/popup/accessibility correctness at all scales. Manually verify on a real multi-monitor Windows desktop before release.

Commit `9060030301b6a553d4d3949b4cee984eb25841a6`, [run 49236923295](https://github.com/Vktun/vktun.antd/actions/runs/49236923295): Windows, Linux, DPI evidence and package/API jobs all passed. This remains an offscreen output-DPI matrix, not actual multi-monitor acceptance.

## Performance and lifetime regression

- Avalonia Select keeps filtered snapshots current while closed without retaining or rebuilding option visuals. Reopen reconstructs current options; detach releases the flyout, named handlers and content references. Row selection membership uses a hash set; Core filtering parses the property path once per query.
- WPF toast lifetime is tracked explicitly; owner close (including before first Show), expiry and unload stop timers, remove callbacks and remove visuals. Invalid durations are rejected before adding visuals.
- Added deterministic counts for closed/reopened Select with 10,000 options and 100 long-duration toasts on an unshown window. These checks cover resource lifetime and avoid a fragile wall-clock or GC threshold. Open Avalonia Select still realizes all matching rows; virtualization and measured long-running heap profiles remain future work.

## Select viewport virtualization

Avalonia Select now uses a native ListBox with an explicit VirtualizingStackPanel and bounded internal scroll viewport. The option source contains lightweight entries rather than controls; native containers are recycled and item content is rebuilt when the item changes. A highlighted list item is not a committed choice: pointer release or Enter/Space commits, and Escape closes. Search Down moves into the list. Disabled options are rejected by both the list containers and the existing commit validation. Committed selection and mutable IList binding behavior are preserved. Added a 10,000-open-option regression checking the first and last realized viewport, fewer than 500 realized containers, navigation without commitment, Enter commitment and retained selection after filtering. This is a container-count gate, not an allocation/latency SLA; custom templates and full accessibility require separate review.

## Lifetime follow-up

Run [49238030281](https://github.com/Vktun/vktun.antd/actions/runs/49238030281) passed both test jobs and all three API comparisons, but Windows denied deletion of the temporary Git worktree during cleanup. The script now retries cleanup, warns when files remain locked, and prevents cleanup native exit codes from overwriting the original comparison result (actual comparison failures still throw). Run [49238571965](https://github.com/Vktun/vktun.antd/actions/runs/49238571965) exposed a null item passed to the virtualized data template during recycling on both platforms. The template now tolerates null and bounds-checks container preparation. Added a weak-reference GC regression for 25 discarded Select controls while the observable option and selection collections remain alive; this is a targeted object-retention test, not a long-duration heap benchmark. All changes require fresh CI.

Run [49239185961](https://github.com/Vktun/vktun.antd/actions/runs/49239185961) passed Windows and Linux regression jobs, including the 10,000-option virtualization and discarded-control GC tests. Package/API job was not yet complete when the soak work was prepared.

## Repeated-operation soak diagnostics

The new test category `Soak` runs 20 window lifecycles, 100 theme applications, 200 modal completions and 200 filters over a 10,000-option data set per platform in standard CI. Extended mode (`ANTD_SOAK_EXTENDED=1`) runs 100/500/1000/1000 respectively. Avalonia also opens and scrolls the virtualized option list in each window. Every five windows, JSON diagnostics capture before/after forced-GC memory, heap/fragmentation, total process allocations, working set, generation counts, elapsed time and weak window references still alive. Functional resource-release checks are gates; process-wide measurements and weak-window survival are diagnostic only. Compare measurements on the same environment and commit; native GPU/OS allocations and prolonged production workloads need separate profiling.

On Windows, run the extended tests from the repository root:
```powershell
$env:ANTD_SOAK_EXTENDED = '1'
$env:ANTD_SOAK_ARTIFACTS = Join-Path $PWD 'artifacts/soak-extended'
dotnet test tests/Vktun.Antd.Wpf.Tests/Vktun.Antd.Wpf.Tests.csproj --filter TestCategory=Soak
dotnet test tests/Vktun.Antd.Avalonia.Headless.Tests/Vktun.Antd.Avalonia.Headless.Tests.csproj --filter TestCategory=Soak
```
On Linux, run the Avalonia project with the same environment variables. CI uploads JSON reports even if later tests fail. Full-duration native desktop acceptance remains open.

### First measured soak result and extended integration gate

Run [49239692724](https://github.com/Vktun/vktun.antd/actions/runs/49239692724), PR head `f9933f6bf112ac5ece6a7717c77c5e22dbeb9319`: Linux completed 20 windows, 100 theme applications, 200 modal completions and 200 filters. [Original JSON artifact](https://github.com/Vktun/vktun.antd/actions/runs/49239692724/artifacts/16727879144).

| Completed windows | Managed bytes after forced GC | Working set bytes | Weak windows alive |
| ---: | ---: | ---: | ---: |
| 0 | 2,255,704 | 151,003,136 | 0 |
| 5 | 2,859,200 | 156,233,728 | 0 |
| 10 | 2,857,704 | 158,601,216 | 0 |
| 15 | 2,859,624 | 161,595,392 | 0 |
| 20 | 2,859,448 | 162,713,600 | 0 |

The managed heap plateaus after initial warm-up; working set increases by approximately 11.17 MiB over the run. No surviving weak window reference was observed at the checkpoints. This is a short headless sample with forced collections, not proof that native resources cannot leak. Windows did not build because the shared diagnostics file lacked an explicit System.IO import; the package job was skipped, not failed by API compatibility.

The next revision fixes the shared import and enables extended mode only for pull requests whose head is `integration/desktop-v2-preview`: 100 windows, 500 theme applications, 1,000 modal completions and 1,000 filters per test platform. Other branches retain the 20-window default. Schema version 2 additionally reports process private bytes, thread count, Windows handle count (null on Linux), and PR head SHA. These metrics are diagnostic, not fixed pass/fail thresholds. Compare the same runner/runtime and observe steady-state trends; prolonged native desktop acceptance remains open.

### Extended soak evidence and WPF retention isolation

Run [49240381476](https://github.com/Vktun/vktun.antd/actions/runs/49240381476) completed the Windows and Linux test jobs, including all three 100-window soak cases. Each case completed 500 theme applications, 1,000 modal cycles and 1,000 filters. All 21 sampling points per case reported zero surviving window weak references. [Linux JSON](https://github.com/Vktun/vktun.antd/actions/runs/49240381476/artifacts/16728228552), [Windows JSONs](https://github.com/Vktun/vktun.antd/actions/runs/49240381476/artifacts/16728169212).

| Platform | GC-after bytes at 0 | GC-after bytes at 100 | Private bytes at 0 / 100 | Threads at 0 / 100 | Handles at 0 / 100 |
| --- | ---: | ---: | --- | --- | --- |
| Avalonia Linux | 2691872 | 2889560 | 308768768 / 320118784 | 18 / 18 | n/a |
| Avalonia Windows | 2905008 | 3099576 | 52084736 / 48197632 | 18 / 19 | 339 / 344 |
| WPF Windows | 9125456 | 21424400 | 62316544 / 79138816 | 28 / 29 | 557 / 578 |

Avalonia shows a small post-warmup managed-memory change. WPF shows sustained growth of 12,298,944 bytes in the mixed workload, including approximately 12 KiB per modal cycle if attributed entirely to modals (attribution is **not established**). Zero surviving window references does not rule out retained child controls, tasks or framework caches. Do not certify WPF memory acceptance yet.

A new RetentionIsolation test splits window-only, Select filtering, theme switching, modal and toast workloads into independent sequential batches (25 windows per workload on the integration PR, 10 otherwise). It tracks weak references to windows, roots, option controls, old token dictionaries, modal editors/tasks, hosts and toasts. The JSON artifact is uploaded with the Windows soak report. Compare each workload's post-warmup slope and per-kind survivors before changing production code. The shared process and caches make absolute cross-workload comparisons inappropriate. Actual root attribution requires follow-up and, if needed, heap snapshots on a native Windows host.

### Independent retention diagnosis

The sequential isolation test still shares its process and WPF dispatcher across the five scenarios. To remove cross-scenario cache effects, run `./scripts/run-wpf-retention-isolation.ps1 -Cycles 100` on Windows. Each scenario starts a fresh dotnet testhost, writes its own JSON, and validates the scenario, completion status and expected sample count. The script builds Release once and runs only RetentionIsolation tests; normal CI remains unchanged. Schema 2 adds runtime, process ID, architecture, allocation, fragmentation and generation counts. The optional single-scenario environment variable supports focused heap profiling. All reported bytes and weak-reference survivors remain diagnostic; an actual retained-object root needs heap inspection. The first sequential Windows isolation run was still in progress when this entry was prepared, so no production-code root-cause fix is claimed.

### WPF retention hotspot: Select filtering

Run [49241218318](https://github.com/Vktun/vktun.antd/actions/runs/49241218318) completed both platform test jobs and the five-scenario WPF isolation report. [Windows diagnostic archive](https://github.com/Vktun/vktun.antd/actions/runs/49241218318/artifacts/16729891013).

| Workload | GC-after bytes, 0 | GC-after bytes, 25 | Delta bytes |
| --- | ---: | ---: | ---: |
| Window only | 26,281,472 | 26,201,160 | -80,312 |
| Select filtering | 26,207,488 | 29,283,112 | +3,075,624 |
| Theme switching | 29,138,432 | 29,156,912 | +18,480 |
| Modal | 29,140,744 | 29,224,768 | +84,024 |
| Toast | 29,208,688 | 29,198,968 | -9,720 |

All tracked weak references were collected, including 125 previous token dictionaries, 250 completed modal tasks and 25 Select instances. Growth is concentrated in Select filtering (approximately 120 KiB per window after warmup), not the other scenarios. This identifies a workload, not a GC root. The WPF default template previously bound a different enumerable snapshot on every filter/selection update, potentially creating new WPF collection views. The new default template binds two stable per-control ListCollectionViews backed by resettable observable lists. Existing VisibleItems and CommittedItems snapshots and their dependency properties are preserved. New additive view properties are intended for templates. Regression tests check view identity, actual item updates, historical snapshot independence and selection preservation. Rerun the same soak and independent scenario measurements before concluding the retained memory is fixed.

### Collection-view optimization verification

[Run 49242011113](https://github.com/Vktun/vktun.antd/actions/runs/49242011113) completed Windows and Linux regression jobs including 100-window soak and 25-window Select isolation; [raw Windows reports](https://github.com/Vktun/vktun.antd/actions/runs/49242011113/artifacts/16730195781). Package/API job was pending at the time of this review.

| Workload | Before delta (bytes) | After delta (bytes) | Reduction |
| --- | ---: | ---: | ---: |
| 25-window closed Select filter | 3,075,624 | 294,536 | 90.4% |
| 100-window mixed WPF soak | 12,373,112 | 1,348,944 | 89.1% |

The baseline is run 49241218318; both runs have zero surviving tracked windows. Compare each run's start-to-end change rather than absolute process memory. Runtime and test ordering may differ. The remaining approximately 11.5 KiB per window in Select isolation is not attributed to a confirmed GC root.

The next default-template revision attaches VisibleItemsView only while IsDropDownOpen is true, eliminating unnecessary option-view binding and refresh for Select instances that have never opened. The public view remains stable once explicitly requested, and committed snapshots remain live. Tests assert closed list ItemsSource is null, first open uses the current query, and reopening uses the same view. The retention suite adds a separate select-open-filter scenario and tracks both option and committed views; all six workloads can also run in separate processes via the isolation script. A new CI run is required to verify correctness and residual growth. No full memory-leak certification is claimed.

### Delayed Select view binding verification

Run [49242706327](https://github.com/Vktun/vktun.antd/actions/runs/49242706327) passed both platform test jobs. [Windows diagnostic archive](https://github.com/Vktun/vktun.antd/actions/runs/49242706327/artifacts/16729313402). The closed-select 25-cycle delta fell from 3,075,624 bytes (original) to 294,536 bytes (stable views) and then 167,616 bytes (deferred binding). The 100-window mixed delta fell from 12,373,112 to 880,496 bytes (92.9% reduction). Open-select filtering added 135,720 bytes over 25 windows. All tracked option and committed views were collected. Small residual growth remains; these short forced-GC tests are not leak certification.

## Independent package runtime pilot

The existing temporary C#/XAML/AXAML consumers now also execute MSTest runtime fixtures using only the packed libraries and public dependencies. A synthetic device settings form validates required fields, rejects disabled options, filters and commits selection, checks two-way binding in both directions, switches theme and exercises modal content release. WPF uses an STA window and Avalonia uses an isolated headless application. Exact preview versions and local-feed mapping are retained; the pilot is part of the package gate and produces TRX evidence. These fixtures are representative downstream scenarios, **not** a migration of an actual production business repository.

### Independent package runtime pilot evidence

Run [49243698455](https://github.com/Vktun/vktun.antd/actions/runs/49243698455), head `3c33095bfcc7916ce99f4d1f782c618d93c56901`, passed all jobs including both independent NuGet consumer runtime pilots and all three API comparisons. [Runtime TRX reports](https://github.com/Vktun/vktun.antd/actions/runs/49243698455/artifacts/16730518588). [Validated preview packages](https://github.com/Vktun/vktun.antd/actions/runs/49243698455/artifacts/16730103396). This is representative synthetic business acceptance, not an actual downstream production migration.

### Runtime behavior compatibility: legacy Grid

Source comparison against pinned WPF 1.0 found that Legacy breakpoint resolution used an exact band below XL rather than the original fallback sequence. The correction restores independent span and offset fall-through (XS toward LG when eligible, XXL toward XL), without changing Responsive semantics. Added a 53,248-case Core comparison with the historical branch order and a WPF layout test for sparse overrides. This is an example of behavior not covered by API signature comparison. New tests and package runtime pilots must pass final CI.

## Compatibility review

Use [Desktop V2 migration notes](desktop-v2-migration.md) for behavioral changes that signature-level validation cannot detect. The baseline is source commit f98dc015ca6a2796913209238437b71b6de7a7f1 (1.0.0), not a comparison against every historical published package. Parameter-name validation is enabled to protect source callers using named arguments; additive APIs are allowed. No suppressions are automatically generated.

## Additional regression gates

- [ ] Reuse the same modal editor through 25 open/close cycles on both frameworks; verify parent release, preserved editor state and completed tasks.
- [ ] Avalonia Select: repeated filtering of 10,000 options, preserving the bound typed collection and committed selection. Timing is diagnostic, not a latency guarantee. This is not an Avalonia visual virtualization test.

## Manual acceptance (not yet completed)

- [ ] Launch WPF and Avalonia samples; inspect actual rendering for all four formal profiles.
- [ ] Verify 100%, 125%, 150% and 200% DPI, multi-monitor transitions and maximized/taskbar behavior.
- [ ] Verify keyboard focus, popup dismissal, selection, tab order and accessibility.
- [ ] Exercise hierarchical expansion/lazy loading, real-device query paging and error states.
- [ ] Run prolonged allocation/GC and window open/close profiling; measure actual first paint, filter latency and scroll responsiveness on target hardware.
- [ ] Verify migration of one downstream application using the preview packages.

## Local preview handoff

A separate post-API-verification CI step prepares a local-only pilot handoff using the reviewed checkout SHA and version. The script verifies all six package files before and after copying, rejects existing destinations, writes a portable local feed configuration and includes the verification script and [pilot runbook](preview-pilot-runbook.md). No downstream project, user-level NuGet configuration, ordinary cache or production source is mutated. The synthetic pilot is already automated; the real application acceptance table and rollback rehearsal must be completed by the downstream owner. The new handoff step requires fresh CI evidence.

### Handoff portability gate

Run [49271497120](https://github.com/Vktun/vktun.antd/actions/runs/49271497120) passed all jobs after the Node.js 24 build-action upgrades. The first handoff run [49272153085](https://github.com/Vktun/vktun.antd/actions/runs/49272153085) passed both platform jobs; its package job was still running when this follow-up was prepared. Before uploading the handoff, the new test script checks exact directory contents and metadata, rejects mismatched SHA, tampered package and existing destination without touching the original, relocates the feed to a path containing spaces, and restores/builds an external Core consumer using a fresh isolated cache. It compares the restored nupkg hash to the distributed file. The existing independent WPF/Avalonia runtime pilots still cover packaged UI. New gate execution is pending; actual downstream application and native desktop acceptance remain open.

### Actual downstream compatibility gate

[Run 49272807602](https://github.com/Vktun/vktun.antd/actions/runs/49272807602) passed the full solution, package/API/runtime pilots and portable handoff rejection/restore gate. [Validated handoff](https://github.com/Vktun/vktun.antd/actions/runs/49272807602/artifacts/16743551834).

The real WPF/Prism downstream repository [desktop.boilerplate PR #4](https://github.com/Vktun/desktop.boilerplate/pull/4) already has an opt-in migration. Its [prior migration run 49207120325](https://github.com/Vktun/desktop.boilerplate/actions/runs/49207120325) failed MC3072 because HeaderView.Antd.xaml uses Input.Placeholder. The current upstream source lacked that property too. The upstream correction adds the optional empty-text hint with no Text mutation or pointer interception, a WPF template regression, and a packaged XAML/runtime test. This is a demonstrated downstream blocker, not general feature expansion.

A separate downstream-pilot job runs only on the same-repository integration PR, with read-only permissions. It checks out the reviewed downstream snapshot `14169655c025fb7de62e0a83d7120927b83ed839`, downloads this run's verified handoff, verifies its exact source SHA, checks view contracts, builds the legacy host, and invokes the existing strict opt-in build/publish-to-local-directory and offline `--antd-preview-smoke` test (128 layout cases expected by the downstream script). Inspection of App.OnStartup confirms the diagnostic mode branches before configuration/database/device startup. The source is pinned, no downstream branch is changed, no database/device service is intentionally exercised, and no package is published. The cross-repository gate has not yet run. It may expose further missing APIs, framework/runtime errors or binding/layout failures; actual production permission/device operations and native display acceptance still require downstream owners.

### Spin namescope regression from a real business query

The previous candidate `667fa00` passed the original 128-case offline downstream layout gate. A deeper actual HistoryQueryViewModel/DataContext/QueryCommand pilot at [desktop.boilerplate run 49287081691](https://github.com/Vktun/desktop.boilerplate/actions/runs/49287081691) exposed a real WPF Spin exception: `SpinLoadedBegin` could not be found in the ControlTemplate namescope when a previously unresolved IsSpinning binding became false. The child Viewbox Loaded trigger and the template stop trigger were in different namescopes; there were also two competing animation clocks. This is a release-blocking control defect, not a downstream plot or database problem.

The fix keeps a single controllable storyboard inside the template MultiTrigger, active only when the default indicator is visible and spinning. RemoveStoryboard releases the clock when stopped, hidden, detached or replaced by a custom indicator. The default arc is collapsed for a custom indicator. The existing public Spin API remains unchanged. Two WPF tests reproduce bound busy/visibility transitions, custom indicator, hide and detach/reattach. The independent packaged WPF consumer now toggles a bound Spin as well.

The cross-repository gate now pins downstream snapshot `44fc7ad55b4c6b7b2ae7fea4745123d94c4aa17e`, with the real history query test, 8 chart cases, patched dependency/runtime checks, and retained evidence. It uses the new upstream run's verified packages, not the old upstream pin in the downstream workflow. No downstream production services are invoked. Both the updated upstream tests and the pinned real query smoke must pass before refreezing a candidate. Native acceptance remains separate.

## Publish (requires separate approval)

Review and merge integration PR #14 after gates; retire overlapping PRs only after confirming they are included. Inspect artifact contents, select version/tag, create GitHub release, then publish Core before platform packages to NuGet.org. Do not configure automatic push or commit credentials. Verify package availability and downstream restore after publication.
