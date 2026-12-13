# Pack the three libraries and validate the actual package archives. No publish.
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
[xml]$props = Get-Content (Join-Path $root 'Directory.Build.props') -Raw
$version = [string]$props.Project.PropertyGroup.Version
if ($version -notmatch '^\d+\.\d+\.\d+-[0-9A-Za-z.-]+$') {
    throw "Expected a prerelease version, got '$version'."
}
$packageDir = Join-Path $root 'artifacts/preview-packages'
New-Item -ItemType Directory -Force -Path $packageDir | Out-Null
$ids = @('Vktun.Antd.Core', 'Vktun.Antd.Wpf', 'Vktun.Antd.Avalonia')

function Invoke-DotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $($args -join ' ')" }
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
foreach ($id in $ids) {
    $project = Join-Path $root "src/$id/$id.csproj"
    # Delete only artifacts for this version to prevent stale-package false positives.
    $package = Join-Path $packageDir "$id.$version.nupkg"
    $symbols = Join-Path $packageDir "$id.$version.snupkg"
    foreach ($file in @($package, $symbols)) {
        if (Test-Path $file) { Remove-Item -LiteralPath $file -Force }
    }
    Invoke-DotNet pack $project -c Release -o $packageDir
    if (!(Test-Path $package) -or !(Test-Path $symbols)) { throw "Missing package or symbols for $id" }

    $archive = [System.IO.Compression.ZipFile]::OpenRead($package)
    try {
        $names = @($archive.Entries | ForEach-Object { $_.FullName })
        foreach ($required in @('README.md','icon.png')) {
            if ($names -notcontains $required) { throw "$id missing $required" }
        }
        if (!($names | Where-Object { $_ -match "^lib/[^/]+/$([regex]::Escape($id))\.dll$" })) {
            throw "$id missing library assembly"
        }
        $nuspec = $archive.Entries | Where-Object { $_.FullName -eq "$id.nuspec" } | Select-Object -First 1
        if (!$nuspec) { throw "$id missing nuspec" }
        $reader = [System.IO.StreamReader]::new($nuspec.Open())
        try { [xml]$manifest = $reader.ReadToEnd() } finally { $reader.Dispose() }
        $metadata = $manifest.SelectSingleNode("/*[local-name()='package']/*[local-name()='metadata']")
        if ($metadata.SelectSingleNode("*[local-name()='id']").InnerText -ne $id -or
            $metadata.SelectSingleNode("*[local-name()='version']").InnerText -ne $version) {
            throw "$id metadata mismatch"
        }
        if ($id -ne 'Vktun.Antd.Core') {
            $dependency = $metadata.SelectSingleNode(".//*[local-name()='dependency' and @id='Vktun.Antd.Core']")
            if (!$dependency -or $dependency.GetAttribute('version') -notmatch ('^\[?' + [regex]::Escape($version) + '(?:$|[,\]])')) {
                throw "$id must depend on Core $version"
            }
        }
    } finally { $archive.Dispose() }
    $symbolArchive = [System.IO.Compression.ZipFile]::OpenRead($symbols)
    try {
        if (!($symbolArchive.Entries | Where-Object { $_.FullName -like "*/$id.pdb" })) {
            throw "$id missing portable symbols"
        }
    } finally { $symbolArchive.Dispose() }
    Write-Host "Verified $id $version"
}

# Use an isolated global-packages folder so the consumer cannot accidentally
# compile against previously cached packages of the same preview version.
$smoke = Join-Path ([System.IO.Path]::GetTempPath()) ("antd-package-smoke-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $smoke | Out-Null
try {
    $wpfDir = Join-Path $smoke 'WpfConsumer'
    $avaloniaDir = Join-Path $smoke 'AvaloniaConsumer'
    New-Item -ItemType Directory -Path $wpfDir, $avaloniaDir | Out-Null
    $wpfProject = Join-Path $wpfDir 'WpfConsumer.csproj'
    $avaloniaProject = Join-Path $avaloniaDir 'AvaloniaConsumer.csproj'
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Vktun.Antd.Wpf" Version="[$version]" />
  </ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $wpfProject -Encoding utf8
    @'
public static class WpfConsumer
{
    public static Vktun.Antd.AntdThemeOptions Theme => Vktun.Antd.AntdDesktopThemes.Enterprise;
    public static Vktun.Antd.Wpf.ProTable CreateTable() => new();
    public static Vktun.Antd.Wpf.TreeSelect CreateTreeSelect() => new();
    public static Vktun.Antd.Wpf.PropertyGrid CreatePropertyGrid() => new();
    public static Vktun.Antd.Wpf.Select CreateSelect() => new();
}
'@ | Set-Content -LiteralPath (Join-Path $wpfDir 'PackageSmoke.cs') -Encoding utf8
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Vktun.Antd.Avalonia" Version="[$version]" />
  </ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $avaloniaProject -Encoding utf8
    @'
public static class AvaloniaConsumer
{
    public static Vktun.Antd.AntdThemeOptions Theme => Vktun.Antd.AntdDesktopThemes.IndustrialDark;
    public static Vktun.Antd.Avalonia.AntdThemeResources CreateTheme() => new();
}
'@ | Set-Content -LiteralPath (Join-Path $avaloniaDir 'PackageSmoke.cs') -Encoding utf8
    $config = Join-Path $smoke 'NuGet.Config'
    $escapedSource = [System.Security.SecurityElement]::Escape($packageDir)
    @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="preview" value="$escapedSource" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="preview"><package pattern="Vktun.Antd.*" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
"@ | Set-Content -LiteralPath $config -Encoding utf8
    $cache = Join-Path $smoke 'packages'
    foreach ($projectFile in @($wpfProject, $avaloniaProject)) {
        Invoke-DotNet restore $projectFile --configfile $config --packages $cache
        Invoke-DotNet build $projectFile -c Release --no-restore
    }
} finally {
    # Avalonia build services/MSBuild can keep DLLs open on Windows.
    & dotnet build-server shutdown | Out-Host
    try { Remove-Item -LiteralPath $smoke -Recurse -Force -ErrorAction Stop }
    catch { Write-Warning "Could not remove temporary consumer directory: $smoke ($($_.Exception.Message))" }
}
Write-Host "Preview packages and isolated consumer build verified: $packageDir"
