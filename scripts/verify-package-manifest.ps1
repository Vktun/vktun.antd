# Verify the persisted preview manifest against the exact expected package files.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$PackageDirectory,
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][string]$SourceCommit
)
$ErrorActionPreference = 'Stop'
$path = Join-Path $PackageDirectory 'verification.json'
if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw 'Missing verification.json' }
$verification = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
if ($verification.version -cne $Version -or $verification.sourceCommit -cne $SourceCommit) {
    throw 'Manifest version or source commit mismatch'
}
$expected = @(
    foreach ($id in @('Vktun.Antd.Core','Vktun.Antd.Wpf','Vktun.Antd.Avalonia')) {
        foreach ($extension in @('nupkg','snupkg')) { "$id.$Version.$extension" }
    }
)
$entries = @($verification.files)
if ($entries.Count -ne $expected.Count) { throw 'Manifest must describe exactly six packages' }
foreach ($name in $expected) {
    $matchesForName = @($entries | Where-Object { $_.name -ceq $name })
    if ($matchesForName.Count -ne 1) { throw "Manifest missing or duplicate entry: $name" }
    $entry = $matchesForName[0]
    $file = Get-Item -LiteralPath (Join-Path $PackageDirectory $name)
    $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($file.Length -ne $entry.bytes -or $hash -cne $entry.sha256) {
        throw "Package size or SHA-256 mismatch: $name"
    }
}
Write-Host "Verified SHA-256 manifest for $($expected.Count) packages at $SourceCommit"
