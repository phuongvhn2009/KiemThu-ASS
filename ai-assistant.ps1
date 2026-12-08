param(
    [string]$Prompt = "",
    [switch]$ShowBrowser,
    [switch]$Headless,
    [string]$GeminiApiKey = ""
)

$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

$project = "QuanLySanBai.Tests/QuanLySanBai.Tests.csproj"
$artifactsDir = Join-Path $PSScriptRoot "TestResults\artifacts"
$env:TEST_ARTIFACTS = $artifactsDir

$env:TEST_HEADLESS = if ($Headless -and -not $ShowBrowser) { "true" } else { "false" }
if (-not [string]::IsNullOrWhiteSpace($GeminiApiKey)) {
    $env:GEMINI_API_KEY = $GeminiApiKey
}

Write-Host "=== Build AI Test Assistant ($project) ===" -ForegroundColor Cyan
dotnet build $project
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

function Invoke-AiPrompt([string]$text) {
    $env:AI_ASSISTANT_PROMPT = $text
    Write-Host "`n>>> AI dang thuc thi: $text" -ForegroundColor Yellow
    dotnet test $project --no-build --filter "Name=TroLyAi_XuLyYeuCauThuan_TuDongQuetSlotVaXuatBaoCao" -l "console;verbosity=minimal"

    $reportMd = Join-Path $artifactsDir "reports\AiAssistantReport.md"
    if (Test-Path $reportMd) {
        Write-Host "`n--- KET QUA TRO LY AI ---" -ForegroundColor Green
        Get-Content $reportMd -Encoding UTF8
        Write-Host "-------------------------`n" -ForegroundColor Green
    }
}

if (-not [string]::IsNullOrWhiteSpace($Prompt)) {
    Invoke-AiPrompt $Prompt
    exit 0
}

Write-Host "Tro ly AI QuanLySanBai san sang! Vi du lenh:" -ForegroundColor Cyan
Write-Host "  - Quet tim san Cau long trong sau 22 ngay o Ho Chi Minh"
Write-Host "  - Dat giu cho san Cau long sau 22 ngay o Ho Chi Minh"
Write-Host "  - Kiem tra trang thai he thong Admin"
Write-Host "  - Kiem tra cau hinh Chu san CoSo"
Write-Host "  - Phan tich bao cao TestReport"

while ($true) {
    $inputPrompt = Read-Host "`nNhap yeu cau cho Tro ly AI (go 'exit' de thoat)"
    if ([string]::IsNullOrWhiteSpace($inputPrompt) -or $inputPrompt.Trim().ToLowerInvariant() -eq "exit") {
        break
    }
    Invoke-AiPrompt $inputPrompt
}
