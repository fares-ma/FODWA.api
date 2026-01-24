# PowerShell script to publish the FODWA.api application
Write-Host "Publishing FODWA.api..." -ForegroundColor Green

# Navigate to the project directory
$projectPath = "$PSScriptRoot\..\FODWA.api\FODWA.api.csproj"
$publishPath = "$PSScriptRoot\..\publish"

# Clean publish folder
if (Test-Path $publishPath) {
    Write-Host "Cleaning publish folder..." -ForegroundColor Yellow
    Remove-Item -Path $publishPath\* -Recurse -Force
}

# Publish the application
Write-Host "Publishing application..." -ForegroundColor Yellow
dotnet publish $projectPath -c Release -o $publishPath --self-contained false

if ($LASTEXITCODE -eq 0) {
    Write-Host "Application published successfully to $publishPath" -ForegroundColor Green
} else {
    Write-Host "Publication failed with exit code $LASTEXITCODE" -ForegroundColor Red
    exit $LASTEXITCODE
}
