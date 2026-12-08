param(
    [string]$Filter = "",
    [switch]$OnlyFail,
    [switch]$OnlyPass,
    [switch]$Headless,
    [switch]$NoOpen
)

$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

$env:TEST_HEADLESS = if ($Headless) { "true" } else { "false" }

if ([string]::IsNullOrWhiteSpace($Filter)) {
    if ($OnlyFail) {
        $Filter = "Category=DemoFail"
    }
    elseif ($OnlyPass) {
        $Filter = "Category!=DemoFail"
    }
}

$project = "QuanLySanBai.Tests/QuanLySanBai.Tests.csproj"
$artifactsDir = Join-Path $PSScriptRoot "TestResults\artifacts"
$env:TEST_ARTIFACTS = $artifactsDir

Write-Host "=== 1. Build $project ===" -ForegroundColor Cyan
dotnet build $project
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "=== 2. Run tests ===" -ForegroundColor Cyan
$testArgs = @(
    "test", $project,
    "--no-build",
    "--logger", "trx;LogFileName=ketqua.trx",
    "--results-directory", "TestResults",
    "-l", "console;verbosity=normal"
)
if (-not [string]::IsNullOrWhiteSpace($Filter)) {
    $testArgs += @("--filter", $Filter)
}

dotnet @testArgs
$testExit = $LASTEXITCODE

$reportPath = Join-Path $artifactsDir "reports\TestReport.html"
if (Test-Path $reportPath) {
    Write-Host "Bao cao HTML: $reportPath" -ForegroundColor Green
    if (-not $NoOpen) {
        Start-Process $reportPath
    }
}

exit $testExit
