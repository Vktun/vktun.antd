# Prepare a portable, verified, local-only package pilot handoff. No publish.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$PackageDirectory,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+-[0-9A-Za-z.-]+$')][string]$Version,
    [Parameter(Mandatory)][ValidatePattern('^[0-9a-f]{40}$')][string]$SourceCommit,
    [Parameter(Mandatory)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$source = (Resolve-Path -LiteralPath $PackageDirectory).ProviderPath
$destination = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $destination) {
    throw "Handoff destination already exists; use a new directory: $destination"
}
$parent = [IO.Path]::GetDirectoryName($destination)
if ([string]::IsNullOrWhiteSpace($parent) -or !(Test-Path -LiteralPath $parent -PathType Container)) {
    throw 'The handoff destination parent directory must already exist'
}
$verify = Join-Path $PSScriptRoot 'verify-package-manifest.ps1'
& $verify -PackageDirectory $source -Version $Version -SourceCommit $SourceCommit
$staging = Join-Path $parent ('.antd-pilot-' + [guid]::NewGuid().ToString('N'))
try {
    $feed = Join-Path $staging 'feed'
    New-Item -ItemType Directory -Path $feed -Force | Out-Null
    foreach ($id in @('Vktun.Antd.Core','Vktun.Antd.Wpf','Vktun.Antd.Avalonia')) {
        foreach ($ext in @('nupkg','snupkg')) {
            $name = "$id.$Version.$ext"
            Copy-Item -LiteralPath (Join-Path $source $name) -Destination $feed
        }
    }
    Copy-Item -LiteralPath (Join-Path $source 'verification.json') -Destination $feed
    & $verify -PackageDirectory $feed -Version $Version -SourceCommit $SourceCommit
    Copy-Item -LiteralPath $verify -Destination $staging
    Copy-Item -LiteralPath (Join-Path $root 'docs/preview-pilot-runbook.md') -Destination (Join-Path $staging 'PILOT-README.md')
    @'
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="antd-preview" value="./feed" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="antd-preview"><package pattern="Vktun.Antd.*" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
'@ | Set-Content -LiteralPath (Join-Path $staging 'NuGet.Config') -Encoding utf8
    [ordered]@{
        version = $Version
        sourceCommit = $SourceCommit
        runId = $env:GITHUB_RUN_ID
        pullRequestHead = $env:ANTD_PR_HEAD
        mode = 'local-preview-only'
    } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $staging 'pilot.json') -Encoding utf8
    # Publish the local directory only after verification; Directory.Move
    # refuses an existing destination, including a concurrent creation.
    [IO.Directory]::Move($staging, $destination)
    Write-Host "Verified local preview handoff: $destination"
} finally {
    if (Test-Path -LiteralPath $staging) {
        Remove-Item -LiteralPath $staging -Recurse -Force
    }
}
