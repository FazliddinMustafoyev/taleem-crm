$ErrorActionPreference = "Stop"

$destinationFolder = "$env:USERPROFILE\Desktop\TaleemApp"
$apiProject = "src\Taleem.Api\Taleem.Api.csproj"
$clientFolder = "src\Taleem.Client"

Write-Host "=========================================="
Write-Host "🚀 Building Taleem Standalone Application"
Write-Host "=========================================="

# 1. Clean old builds
if (Test-Path $destinationFolder) {
    Write-Host "Cleaning old TaleemApp folder on Desktop..."
    Remove-Item -Path "$destinationFolder" -Recurse -Force
}

# 2. Build Backend (API)
Write-Host "Packaging Backend (.NET API)..."
dotnet publish $apiProject -c Release -r win-x64 --self-contained -o $destinationFolder

# 3. Build Frontend (Angular)
Write-Host "Building Frontend (Angular)..."
Set-Location $clientFolder
npm install
npm run build
Set-Location "..\..\"

# 4. Copy Frontend to Backend's wwwroot
Write-Host "Copying Frontend into Backend wwwroot..."
$wwwrootPath = "$destinationFolder\wwwroot"
if (-Not (Test-Path $wwwrootPath)) {
    New-Item -ItemType Directory -Path $wwwrootPath | Out-Null
}

$angularOutput = "$clientFolder\dist\taleem.client\browser"
if (-Not (Test-Path $angularOutput)) {
    # Fallback for older Angular versions
    $angularOutput = "$clientFolder\dist\taleem.client"
}

Copy-Item -Path "$angularOutput\*" -Destination $wwwrootPath -Recurse -Force

Write-Host "=========================================="
Write-Host "✅ DONE! Your app is ready at: $destinationFolder"
Write-Host "=========================================="
Write-Host "To run it on the test computer:"
Write-Host "1. Copy TaleemApp to the test computer"
Write-Host "2. Double-click 'Taleem.Api.exe'"
Write-Host "3. Open a browser and go to http://localhost:5000"
Write-Host "=========================================="
