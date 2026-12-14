# Desktop V2 local preview pilot runbook

This handoff is for internal evaluation, **not** a public NuGet release or production deployment. It contains exactly the three preview packages, three symbol packages, their SHA-256 manifest, a package-source configuration and the manifest verification script. Keep the entire folder together.

## 1. Verify the handoff

Download the artifact from a successful, reviewed CI run. Record the PR head and the CI checkout SHA from that run independently of the downloaded manifest. The checkout SHA may be the PR merge commit, not the branch head. Do not accept an unexpected version or SHA just because the manifest says so.

From the extracted handoff folder on Windows (PowerShell 7):

```powershell
$pilot = (Get-Location).Path
$version = '2.0.0-preview.1'
$expectedSha = '<reviewed 40-character CI checkout SHA>'
& "$pilot/verify-package-manifest.ps1" -PackageDirectory "$pilot/feed" -Version $version -SourceCommit $expectedSha
```

Compare pilot.json with the reviewed CI run as well. Hash checks detect mismatches, not malicious replacement of both the package and its manifest; obtain the artifact from the reviewed GitHub run.

## 2. Establish a reversible downstream baseline

- Use a disposable clone or worktree of a real downstream application, not production. Record the original Git revision, package versions, lock files, target SDK/runtime and a successful baseline build.
- Identify direct and transitive Vktun.Antd references, including Directory.Packages.props if central package management is used. Change only the required references to exact `[2.0.0-preview.1]` versions. Keep Core and platform packages consistent. Do not change business code until the original application has been compiled against the preview.
- Keep this handoff's NuGet.Config next to its feed folder. The supplied configuration is intentionally public-dependencies-only. For applications with private feeds, create a separate pilot-specific configuration retaining authorized private sources/mappings and route Vktun.Antd.* exclusively to this local feed. Never copy credentials into this handoff.
- Never reuse the ordinary global package cache for successive builds of the same preview version. Use a fresh isolated cache per artifact/checkout.

Example, after editing package versions in the disposable downstream workspace:

```powershell
$project = 'C:/work/pilot/MyApp.sln'
$cache = Join-Path ([IO.Path]::GetTempPath()) ('antd-pilot-cache-' + [guid]::NewGuid().ToString('N'))
$oldPackages = $env:NUGET_PACKAGES
try {
    $env:NUGET_PACKAGES = $cache
    dotnet restore $project --configfile "$pilot/NuGet.Config" --packages $cache --force-evaluate
    if ($LASTEXITCODE -ne 0) { throw 'Pilot restore failed' }
    dotnet build $project -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Pilot build failed' }
    dotnet test $project -c Release --no-build --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Pilot tests failed' }
} finally { $env:NUGET_PACKAGES = $oldPackages }
```

Adapt the solution path, private feeds, lock-file policy and test invocation to the application. Review project.assets.json / packages.lock.json for resolved versions and inspect build/binding logs. The commands do not run a manual GUI acceptance session.

## 3. Record actual acceptance evidence

Record downstream repo/revision, CI artifact/run, framework/SDK, OS, GPU, monitor setup, tester and date. Mark each case Pass / Fail / Not run, attach evidence and file defects. Do not mark an unexecuted case as passed.

| Case | Result | Evidence / issue |
| --- | --- | --- |
| Original build and existing tests | Not run | |
| Required forms, submit behavior, explicit null and model values | Not run | |
| Legacy Row/Col layout and sparse breakpoint overrides | Not run | |
| Two-way Select bindings, disabled values, remote search, 10k options | Not run | |
| Tree/Table scrolling, paging, cancellation, error handling | Not run | |
| Modal re-entry, toast expiry, window shutdown | Not run | |
| Four themes, custom resources and contrast | Not run | |
| 100/125/150/200% native DPI, multi-monitor transitions, popups/taskbar | Not run | |
| Keyboard navigation, focus, screen-reader / accessibility | Not run | |
| Representative long-running native workload and memory/handle trend | Not run | |

For performance, capture a repeatable baseline and preview on the same machine with the same data and operation count. Record first paint, filter latency, scrolling, working set, private memory, post-GC heap, handles and threads. A forced-GC headless CI test is not a substitute for native desktop measurements.

## 4. Rollback rehearsal and release decision

If a blocker occurs, stop the pilot. Switch back to the recorded original revision in the disposable workspace (or revert only the pilot dependency edits and lock files). Restore with the original authorized package sources and a clean cache; rebuild and rerun baseline tests. Confirm no preview assemblies remain in deployment output. Do not alter production data, delete the ordinary NuGet cache, reset a developer's unrelated changes, or publish/unlist packages as part of this rollback. Preserve logs, screenshots, exact failing versions and the issue reference.

Require the application owner to approve the pilot and rollback rehearsal. Separately review final-head CI, real native DPI/accessibility and long-duration acceptance before approval to merge or publish. No command here performs a merge, tag, release, or package push.
