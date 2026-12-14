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
        $tfm = if ($id -eq 'Vktun.Antd.Wpf') { 'net8.0-windows7.0' } else { 'net8.0' }
        if ($names -notcontains "lib/$tfm/$id.dll") {
            throw "$id missing library assembly for $tfm"
        }
        if ($names | Where-Object { $_ -match '^lib/[^/]+/.*\.dll
        $nuspec = $archive.Entries | Where-Object { $_.FullName -eq "$id.nuspec" } | Select-Object -First 1
        if (!$nuspec) { throw "$id missing nuspec" }
        $reader = [System.IO.StreamReader]::new($nuspec.Open())
        try { [xml]$manifest = $reader.ReadToEnd() } finally { $reader.Dispose() }
        $metadata = $manifest.SelectSingleNode("/*[local-name()='package']/*[local-name()='metadata']")
        if ($metadata.SelectSingleNode("*[local-name()='id']").InnerText -ne $id -or
            $metadata.SelectSingleNode("*[local-name()='version']").InnerText -ne $version) {
            throw "$id metadata mismatch"
        }
        $dependencies = @($metadata.SelectNodes(".//*[local-name()='dependency']") | ForEach-Object { $_.GetAttribute('id') })
        $expectedDependencies = switch ($id) {
            'Vktun.Antd.Core' { @() }
            'Vktun.Antd.Wpf' { @('Vktun.Antd.Core') }
            'Vktun.Antd.Avalonia' { @('Vktun.Antd.Core', 'Avalonia') }
        }
        if ((@($dependencies | Sort-Object) -join ',') -ne (@($expectedDependencies | Sort-Object) -join ',')) {
            throw "$id unexpected dependencies: $($dependencies -join ', ')"
        }
        if ($id -eq 'Vktun.Antd.Avalonia') {
            $avalonia = $metadata.SelectSingleNode(".//*[local-name()='dependency' and @id='Avalonia']")
            if ($avalonia.GetAttribute('version') -notmatch '^\[?11\.3\.2(?:$|[,\]])') {
                throw "$id must depend on Avalonia 11.3.2"
            }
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
    public static Vktun.Antd.Wpf.FormItem CreateField() => new() { FieldName = "name", Required = true };
    public static Vktun.Antd.Wpf.Row CreateRow() => new() { LayoutMode = Vktun.Antd.AntdGridLayoutMode.Responsive };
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
    public static Vktun.Antd.Avalonia.Select CreateSelect() => new() { IsMultiple = true };
    public static Vktun.Antd.Avalonia.RangePicker CreateRange() => new();
    public static Vktun.Antd.Avalonia.Popover CreatePopover() => new();
    public static Vktun.Antd.Avalonia.TypographyTitle CreateTitle() => new() { Level = 2 };
    public static Vktun.Antd.Avalonia.Row CreateRow() => new();
}
'@ | Set-Content -LiteralPath (Join-Path $avaloniaDir 'PackageSmoke.cs') -Encoding utf8
    # Compile real framework markup against packaged assemblies (no project references).
    @'
<UserControl x:Class="WpfPackageView" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:antd="clr-namespace:Vktun.Antd.Wpf;assembly=Vktun.Antd.Wpf">
    <antd:Form Layout="Vertical">
        <antd:FormItem FieldName="device" Required="True">
            <antd:Select DisplayMemberPath="Name" DisabledMemberPath="Disabled" />
        </antd:FormItem>
        <antd:Row LayoutMode="Responsive" Gutter="8">
            <antd:Col Span="12"><antd:TypographyTitle Text="Device" Level="2" /></antd:Col>
        </antd:Row>
    </antd:Form>
</UserControl>
'@ | Set-Content -LiteralPath (Join-Path $wpfDir 'PackageView.xaml') -Encoding utf8
    @'
public partial class WpfPackageView : System.Windows.Controls.UserControl
{
    public WpfPackageView() => InitializeComponent();
}
'@ | Set-Content -LiteralPath (Join-Path $wpfDir 'PackageView.xaml.cs') -Encoding utf8
    @'
<UserControl x:Class="AvaloniaPackageView" xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:antd="using:Vktun.Antd.Avalonia">
    <antd:Form Layout="Vertical">
        <antd:FormItem FieldName="device" Required="True">
            <antd:Select DisplayMemberPath="Name" DisabledMemberPath="Disabled" />
        </antd:FormItem>
        <antd:Row LayoutMode="Responsive" Gutter="8">
            <antd:Col Span="12"><antd:TypographyTitle Text="Device" Level="2" /></antd:Col>
            <antd:Col Span="12"><antd:RangePicker /></antd:Col>
        </antd:Row>
        <antd:Popover Title="Details" PopoverContent="Ready" Trigger="Click">
            <antd:Button Content="Open" />
        </antd:Popover>
    </antd:Form>
</UserControl>
'@ | Set-Content -LiteralPath (Join-Path $avaloniaDir 'PackageView.axaml') -Encoding utf8
    @'
public partial class AvaloniaPackageView : Avalonia.Controls.UserControl
{
    public AvaloniaPackageView() => Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
}
'@ | Set-Content -LiteralPath (Join-Path $avaloniaDir 'PackageView.axaml.cs') -Encoding utf8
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
$manifest = [ordered]@{
    version = $version
    sourceCommit = (& git -C $root rev-parse HEAD).Trim()
    verifiedUtc = [DateTime]::UtcNow.ToString('o')
    files = @(foreach ($id in $ids) {
        foreach ($extension in @('nupkg', 'snupkg')) {
            $name = "$id.$version.$extension"
            $file = Get-Item (Join-Path $packageDir $name)
            [ordered]@{ name = $name; bytes = $file.Length; sha256 = (Get-FileHash $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
        }
    })
}
$manifest | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $packageDir 'verification.json') -Encoding utf8
Write-Host "Preview packages and isolated consumer build verified: $packageDir"
 -and $_ -ne "lib/$tfm/$id.dll" }) {
            throw "$id contains an unexpected library assembly"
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
