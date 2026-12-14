# Validate a prepared preview handoff, its negative paths, and portable NuGet restore.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$HandoffDirectory,
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][ValidatePattern('^[0-9a-f]{40}$')][string]$SourceCommit
)
$ErrorActionPreference = 'Stop'
$handoff = (Resolve-Path -LiteralPath $HandoffDirectory).ProviderPath
$prepare = Join-Path $PSScriptRoot 'prepare-preview-pilot.ps1'
$verify = Join-Path $handoff 'verify-package-manifest.ps1'
$feed = Join-Path $handoff 'feed'
& $verify -PackageDirectory $feed -Version $Version -SourceCommit $SourceCommit
$metadata = Get-Content -LiteralPath (Join-Path $handoff 'pilot.json') -Raw | ConvertFrom-Json
if ($metadata.version -cne $Version -or $metadata.sourceCommit -cne $SourceCommit -or
    $metadata.mode -cne 'local-preview-only') {
    throw 'Pilot metadata mismatch'
}
$expected = @('feed','NuGet.Config','verify-package-manifest.ps1','pilot.json','PILOT-README.md')
$actual = @(Get-ChildItem -LiteralPath $handoff -Force | ForEach-Object Name)
if ((($actual | Sort-Object) -join '|') -cne (($expected | Sort-Object) -join '|')) {
    throw 'Unexpected handoff layout'
}
$expectedFeed = @('verification.json')
foreach ($id in @('Vktun.Antd.Core','Vktun.Antd.Wpf','Vktun.Antd.Avalonia')) {
    foreach ($extension in @('nupkg','snupkg')) { $expectedFeed += "$id.$Version.$extension" }
}
$actualFeed = @(Get-ChildItem -LiteralPath $feed -Force | ForEach-Object Name)
if ((($actualFeed | Sort-Object) -join '|') -cne (($expectedFeed | Sort-Object) -join '|')) {
    throw 'Unexpected feed layout'
}

function Assert-Rejected {
    param([string]$Name, [scriptblock]$Operation, [string]$MessagePattern)
    $rejected = $false
    try { & $Operation }
    catch {
        if ($_.Exception.Message -notmatch $MessagePattern) { throw }
        $rejected = $true
        Write-Host "Expected rejection: $Name"
    }
    if (!$rejected) { throw "Unexpected success: $Name" }
}

$temp = Join-Path ([IO.Path]::GetTempPath()) ('antd pilot checks ' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temp | Out-Null
try {
    $wrongSha = if ($SourceCommit -ceq ('0' * 40)) { '1' * 40 } else { '0' * 40 }
    $badShaDest = Join-Path $temp 'wrong sha'
    Assert-Rejected 'wrong source SHA' {
        & $prepare -PackageDirectory $feed -Version $Version -SourceCommit $wrongSha -OutputDirectory $badShaDest
    } 'Manifest version or source commit mismatch'
    if (Test-Path -LiteralPath $badShaDest) { throw 'Wrong-SHA operation left a destination' }

    $existing = Join-Path $temp 'existing'
    New-Item -ItemType Directory -Path $existing | Out-Null
    $marker = Join-Path $existing 'keep.txt'
    Set-Content -LiteralPath $marker -Value 'preserve'
    Assert-Rejected 'existing destination' {
        & $prepare -PackageDirectory $feed -Version $Version -SourceCommit $SourceCommit -OutputDirectory $existing
    } 'destination already exists'
    if ((Get-Content -LiteralPath $marker -Raw).Trim() -cne 'preserve') {
        throw 'Existing destination was modified'
    }

    $badFeed = Join-Path $temp 'tampered feed'
    Copy-Item -LiteralPath $feed -Destination $badFeed -Recurse
    $tampered = Join-Path $badFeed "Vktun.Antd.Core.$Version.nupkg"
    $stream = [IO.File]::Open($tampered, [IO.FileMode]::Append)
    try { $stream.WriteByte(0) } finally { $stream.Dispose() }
    $badDest = Join-Path $temp 'tampered result'
    Assert-Rejected 'tampered package' {
        & $prepare -PackageDirectory $badFeed -Version $Version -SourceCommit $SourceCommit -OutputDirectory $badDest
    } 'Package size or SHA-256 mismatch'
    if (Test-Path -LiteralPath $badDest) { throw 'Tampered operation left a destination' }

    # Test the distributed configuration in a relocated directory. Do not use
    # the global package cache or the repository build outputs.
    $relocated = Join-Path $temp 'relocated handoff'
    Copy-Item -LiteralPath $handoff -Destination $relocated -Recurse
    $relocatedFeed = Join-Path $relocated 'feed'
    & (Join-Path $relocated 'verify-package-manifest.ps1') -PackageDirectory $relocatedFeed -Version $Version -SourceCommit $SourceCommit
    $projectDir = Join-Path $temp 'external consumer'
    New-Item -ItemType Directory -Path $projectDir | Out-Null
    $project = Join-Path $projectDir 'PortableConsumer.csproj'
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net8.0</TargetFramework></PropertyGroup>
  <ItemGroup><PackageReference Include="Vktun.Antd.Core" Version="[$Version]" /></ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $project -Encoding utf8
    @'
public static class PortableConsumer
{
    public static Vktun.Antd.AntdThemeOptions Profile => Vktun.Antd.AntdDesktopThemes.Enterprise;
}
'@ | Set-Content -LiteralPath (Join-Path $projectDir 'PortableConsumer.cs') -Encoding utf8
    $cache = Join-Path $temp 'isolated packages'
    & dotnet restore $project --configfile (Join-Path $relocated 'NuGet.Config') --packages $cache
    if ($LASTEXITCODE -ne 0) { throw 'Relocated handoff restore failed' }
    & dotnet build $project -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Relocated handoff build failed' }
    $cachedPackage = Join-Path $cache "vktun.antd.core/$Version/vktun.antd.core.$Version.nupkg"
    $originalHash = (Get-FileHash -LiteralPath (Join-Path $feed "Vktun.Antd.Core.$Version.nupkg") -Algorithm SHA256).Hash
    $cachedHash = (Get-FileHash -LiteralPath $cachedPackage -Algorithm SHA256).Hash
    if ($originalHash -cne $cachedHash) { throw 'Restored Core package does not match the handoff' }
    Write-Host 'Verified relocated feed restore and independent Core consumer build.'
} finally {
    try { Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction Stop }
    catch { Write-Warning "Could not remove disposable pilot checks: $temp" }
}
