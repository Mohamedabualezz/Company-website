$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$frontendDir = Join-Path $repoRoot "frontend"
$apiProject = Join-Path $repoRoot "backend\src\Invox.API\Invox.API.csproj"
$backendPublishDir = Join-Path $PSScriptRoot "backend-publish"
$frontendPublishDir = Join-Path $PSScriptRoot "frontend-publish"
$templateFile = Join-Path $PSScriptRoot "appsettings.Production.template.json"
$distBrowserDir = Join-Path $frontendDir "dist\frontend\browser"

Write-Host "[1/6] Building Angular production bundle (with web.config)..." -ForegroundColor Cyan
Push-Location $frontendDir
try {
    npm run build
    if ($LASTEXITCODE -ne 0) { throw "Angular production build failed." }
}
finally {
    Pop-Location
}

Write-Host "[2/6] Cleaning previous publish directories..." -ForegroundColor Cyan
foreach ($dir in @($backendPublishDir, $frontendPublishDir)) {
    if (Test-Path $dir) {
        Remove-Item -Path $dir -Recurse -Force
    }
}

Write-Host "[3/6] Preparing standalone Frontend publish package..." -ForegroundColor Cyan
New-Item -ItemType Directory -Path $frontendPublishDir -Force | Out-Null
Copy-Item -Path (Join-Path $distBrowserDir "*") -Destination $frontendPublishDir -Recurse -Force
if (-not (Test-Path (Join-Path $frontendPublishDir "web.config"))) {
    throw "Frontend web.config was not found in '$frontendPublishDir'."
}

Write-Host "[4/6] Publishing standalone ASP.NET Core Backend Release build..." -ForegroundColor Cyan
dotnet publish $apiProject -c Release -o $backendPublishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

Write-Host "[5/6] Sanitizing Backend publish package..." -ForegroundColor Cyan
$devSettings = Join-Path $backendPublishDir "appsettings.Development.json"
if (Test-Path $devSettings) {
    Remove-Item $devSettings -Force
}

$publishPortfolioDir = Join-Path $backendPublishDir "wwwroot\uploads\portfolio"
New-Item -ItemType Directory -Path $publishPortfolioDir -Force | Out-Null
Get-ChildItem -Path $publishPortfolioDir -Filter "proj_*.png" -ErrorAction SilentlyContinue | Remove-Item -Force

$logsDir = Join-Path $backendPublishDir "logs"
New-Item -ItemType Directory -Path $logsDir -Force | Out-Null

Write-Host "[6/6] Copying Backend production config template..." -ForegroundColor Cyan
Copy-Item -Path $templateFile -Destination (Join-Path $backendPublishDir "appsettings.Production.template.json") -Force
if (-not (Test-Path (Join-Path $backendPublishDir "web.config"))) {
    throw "Backend web.config was not found in '$backendPublishDir'."
}

Write-Host "Split deployment packages ready:" -ForegroundColor Green
Write-Host "  Backend  (http://invoxapi.runasp.net/)        -> $backendPublishDir" -ForegroundColor Green
Write-Host "  Frontend (http://invox-solutions.runasp.net/) -> $frontendPublishDir" -ForegroundColor Green
