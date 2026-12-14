# Compare the preview package API to a reproducible source baseline. No publish.
[CmdletBinding()]
param(
    [string]$BaselineRef = 'f98dc015ca6a2796913209238437b71b6de7a7f1'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$preview = Join-Path $root 'artifacts/preview-packages'
$reports = Join-Path $root 'artifacts/api-compat'
New-Item -ItemType Directory -Force -Path $reports | Out-Null
[xml]$props = Get-Content (Join-Path $root 'Directory.Build.props') -Raw
$version = [string]$props.Project.PropertyGroup.Version
$sourceCommit = (& git -C $root rev-parse HEAD).Trim()
if ($LASTEXITCODE -ne 0) { throw 'Cannot resolve source commit' }
& (Join-Path $PSScriptRoot 'verify-package-manifest.ps1') -PackageDirectory $preview -Version $version -SourceCommit $sourceCommit
$temp = Join-Path ([IO.Path]::GetTempPath()) ("antd-api-" + [guid]::NewGuid().ToString('N'))
$baseline = Join-Path $temp 'baseline'
$baselinePackages = Join-Path $temp 'packages'
$tools = Join-Path $temp 'tools'
$ids = @('Vktun.Antd.Core', 'Vktun.Antd.Wpf', 'Vktun.Antd.Avalonia')
function Invoke-Checked {
    param([string]$File, [string[]]$Arguments)
    & $File @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$File failed: $($Arguments -join ' ')" }
}
New-Item -ItemType Directory -Force -Path $temp, $baselinePackages | Out-Null
try {
    Invoke-Checked git @('-C', $root, 'worktree', 'add', '--detach', $baseline, $BaselineRef)
    [xml]$baseProps = Get-Content (Join-Path $baseline 'Directory.Build.props') -Raw
    $baseVersion = [string]$baseProps.Project.PropertyGroup.Version
    Invoke-Checked dotnet @('tool','install','Microsoft.DotNet.ApiCompat.Tool','--version','9.0.308','--tool-path',$tools)
    $api = Join-Path $tools 'apicompat.exe'
    $failed = @()
    foreach ($id in $ids) {
        $project = Join-Path $baseline "src/$id/$id.csproj"
        Invoke-Checked dotnet @('pack',$project,'-c','Release','-o',$baselinePackages)
        $old = Join-Path $baselinePackages "$id.$baseVersion.nupkg"
        $new = Join-Path $preview "$id.$version.nupkg"
        if (!(Test-Path $old) -or !(Test-Path $new)) { throw "Missing baseline or preview package for $id" }
        $report = Join-Path $reports "$id.txt"
        "Baseline: $BaselineRef ($baseVersion); preview: $version" | Set-Content $report
        & $api package $new --baseline-package $old --enable-rule-cannot-change-parameter-name 2>&1 | Tee-Object -FilePath $report -Append
        if ($LASTEXITCODE -ne 0) { $failed += $id }
    }
    if ($failed.Count -gt 0) { throw "API compatibility review required: $($failed -join ', ')" }
    Write-Host 'API compatibility checks passed for all three packages.'
} finally {
    # Cleanup must not overwrite a successful comparison or mask its original error.
    # Windows build services can retain files briefly after shutdown.
    $previousNativePreference = $PSNativeCommandUseErrorActionPreference
    $PSNativeCommandUseErrorActionPreference = $false
    try {
        & dotnet build-server shutdown | Out-Host
        if (Test-Path -LiteralPath $baseline) {
            $removed = $false
            for ($attempt = 1; $attempt -le 3; $attempt++) {
                & git -C $root worktree remove --force $baseline 2>&1 | Out-Host
                if ($LASTEXITCODE -eq 0) { $removed = $true; break }
                Start-Sleep -Milliseconds (250 * $attempt)
            }
            if (!$removed) { Write-Warning "Baseline worktree cleanup incomplete: $baseline" }
        }
        try { Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction Stop }
        catch { Write-Warning "Temporary API directory retained: $temp ($($_.Exception.Message))" }
    } catch { Write-Warning "API cleanup failed: $($_.Exception.Message)" }
    finally {
        $PSNativeCommandUseErrorActionPreference = $previousNativePreference
        # A native cleanup exit code must not become the script's result.
        $global:LASTEXITCODE = 0
    }
}
