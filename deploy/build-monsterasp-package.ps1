$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$frontendDir = Join-Path $repoRoot "frontend"
$apiProject = Join-Path $repoRoot "backend\src\Invox.API\Invox.API.csproj"
$legacyPublishDir = Join-Path $PSScriptRoot "monster-publish"
$backendPublishDir = Join-Path $PSScriptRoot "backend-publish"
$frontendPublishDir = Join-Path $PSScriptRoot "frontend-publish"
$distBrowserDir = Join-Path $frontendDir "dist\frontend\browser"

Write-Host "[1/5] Building Angular production bundle (with web.config)..." -ForegroundColor Cyan
Push-Location $frontendDir
try {
    npm run build
    if ($LASTEXITCODE -ne 0) { throw "Angular production build failed." }
}
finally {
    Pop-Location
}

Write-Host "[2/5] Cleaning previous publish directories..." -ForegroundColor Cyan
foreach ($dir in @($legacyPublishDir, $backendPublishDir, $frontendPublishDir)) {
    if (Test-Path $dir) {
        Remove-Item -Path $dir -Recurse -Force
    }
}

Write-Host "[3/5] Preparing standalone Frontend publish package..." -ForegroundColor Cyan
New-Item -ItemType Directory -Path $frontendPublishDir -Force | Out-Null
Copy-Item -Path (Join-Path $distBrowserDir "*") -Destination $frontendPublishDir -Recurse -Force
if (-not (Test-Path (Join-Path $frontendPublishDir "web.config"))) {
    throw "Frontend web.config was not found in '$frontendPublishDir'."
}

Write-Host "[4/5] Publishing standalone ASP.NET Core Backend Release build..." -ForegroundColor Cyan
dotnet publish $apiProject -c Release -o $backendPublishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

Write-Host "[5/5] Cleaning non-production files from Backend publish package..." -ForegroundColor Cyan
$devSettings = Join-Path $backendPublishDir "appsettings.Development.json"
if (Test-Path $devSettings) {
    Remove-Item $devSettings -Force
}

# Remove debug symbol files (.pdb) and unnecessary template files
Get-ChildItem -Path $backendPublishDir -Filter "*.pdb" -File | Remove-Item -Force
$templateInPublish = Join-Path $backendPublishDir "appsettings.Production.template.json"
if (Test-Path $templateInPublish) {
    Remove-Item $templateInPublish -Force
}

# Remove any local dev/test uploaded files while preserving empty upload directories
$publishUploadsDir = Join-Path $backendPublishDir "wwwroot\uploads"
if (Test-Path $publishUploadsDir) {
    Remove-Item -Path $publishUploadsDir -Recurse -Force
}
foreach ($sub in @("portfolio", "clients", "avatars")) {
    New-Item -ItemType Directory -Path (Join-Path $publishUploadsDir $sub) -Force | Out-Null
}

$logsDir = Join-Path $backendPublishDir "logs"
New-Item -ItemType Directory -Path $logsDir -Force | Out-Null

if (-not (Test-Path (Join-Path $backendPublishDir "web.config"))) {
    throw "Backend web.config was not found in '$backendPublishDir'."
}

Write-Host "Split deployment packages ready:" -ForegroundColor Green
Write-Host "  Backend  (http://invoxapi.runasp.net/)        -> $backendPublishDir" -ForegroundColor Green
Write-Host "  Frontend (http://invox-solutions.runasp.net/) -> $frontendPublishDir" -ForegroundColor Green
