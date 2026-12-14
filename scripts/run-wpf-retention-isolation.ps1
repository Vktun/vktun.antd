# Run each retention workload in a fresh WPF testhost process. No publish.
[CmdletBinding()]
param(
    [ValidateRange(5,500)][int]$Cycles = 100,
    [string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
if ($Cycles % 5 -ne 0) { throw 'Cycles must be a multiple of five' }
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $root 'artifacts/retention-isolated'
}
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$project = Join-Path $root 'tests/Vktun.Antd.Wpf.Tests/Vktun.Antd.Wpf.Tests.csproj'
$scenarios = @('window-only','select-filter','theme-switch','modal','toast','select-open-filter')
$envNames = @('ANTD_RETENTION_SCENARIO','ANTD_RETENTION_CYCLES','ANTD_SOAK_ARTIFACTS')
$previous = @{}
foreach ($name in $envNames) { $previous[$name] = [Environment]::GetEnvironmentVariable($name) }
try {
    & dotnet build $project -c Release
    if ($LASTEXITCODE -ne 0) { throw 'WPF retention test build failed' }
    $env:ANTD_RETENTION_CYCLES = [string]$Cycles
    $env:ANTD_SOAK_ARTIFACTS = $OutputDirectory
    foreach ($scenario in $scenarios) {
        $env:ANTD_RETENTION_SCENARIO = $scenario
        $path = Join-Path $OutputDirectory "wpf-retention-$scenario.json"
        if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -Force }
        & dotnet test $project -c Release --no-build --filter 'TestCategory=RetentionIsolation'
        if ($LASTEXITCODE -ne 0) { throw "Retention scenario failed: $scenario" }
        if (!(Test-Path -LiteralPath $path)) { throw "Missing report: $scenario" }
        $report = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        if (!$report.completed -or $report.cyclesPerScenario -ne $Cycles -or
            @($report.scenarios).Count -ne 1 -or $report.scenarios[0] -ne $scenario -or
            @($report.samples).Count -ne (1 + $Cycles / 5) -or
            $report.samples[-1].cycles -ne $Cycles) {
            throw "Incomplete or mismatched report: $scenario"
        }
        Write-Host "Verified independent report: $path"
    }
} finally {
    foreach ($name in $envNames) { [Environment]::SetEnvironmentVariable($name, $previous[$name]) }
}
