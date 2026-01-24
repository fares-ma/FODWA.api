# FODWA API Deployment Script for Windows
# This script automates the deployment process to Digital Ocean

$SERVER_IP = "188.166.159.74"
$SERVER_USER = "root"
$SERVER_PASSWORD = "1af764e67fabd7b0ce54e99b9d"

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "FODWA API Deployment to Digital Ocean" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

# Check if pscp and plink are available (PuTTY tools)
$pscpAvailable = Get-Command pscp -ErrorAction SilentlyContinue
$plinkAvailable = Get-Command plink -ErrorAction SilentlyContinue

if (-not $pscpAvailable -or -not $plinkAvailable) {
    Write-Host "⚠️  PuTTY tools (pscp/plink) not found." -ForegroundColor Yellow
    Write-Host "You can install them or use the manual steps below." -ForegroundColor Yellow
    Write-Host ""
}

# Create deployment package
Write-Host "📦 Creating deployment package..." -ForegroundColor Green
$publishDir = Join-Path $PSScriptRoot "..\publish"
$deployDir = Join-Path $PSScriptRoot "."
$tarFile = Join-Path $deployDir "fodwa-api.tar.gz"

# Use tar (available in Windows 10+)
Push-Location $publishDir
tar -czf $tarFile *
Pop-Location

Write-Host "✅ Deployment package created: fodwa-api.tar.gz" -ForegroundColor Green
Write-Host ""

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "Deployment Steps" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "1️⃣  Copy deployment files to server:" -ForegroundColor Yellow
Write-Host "   scp -r deploy root@188.166.159.74:/root/" -ForegroundColor White
Write-Host ""

Write-Host "2️⃣  Connect to server:" -ForegroundColor Yellow
Write-Host "   ssh root@188.166.159.74" -ForegroundColor White
Write-Host "   Password: 1af764e67fabd7b0ce54e99b9d" -ForegroundColor Gray
Write-Host ""

Write-Host "3️⃣  First time setup (run once):" -ForegroundColor Yellow
Write-Host "   cd /root/deploy" -ForegroundColor White
Write-Host "   chmod +x setup-server.sh" -ForegroundColor White
Write-Host "   ./setup-server.sh" -ForegroundColor White
Write-Host ""

Write-Host "4️⃣  Deploy application:" -ForegroundColor Yellow
Write-Host "   mkdir -p /var/www/fodwa" -ForegroundColor White
Write-Host "   tar -xzf /root/deploy/fodwa-api.tar.gz -C /var/www/fodwa" -ForegroundColor White
Write-Host ""

Write-Host "5️⃣  Setup systemd service:" -ForegroundColor Yellow
Write-Host "   cp /root/deploy/fodwa-api.service /etc/systemd/system/" -ForegroundColor White
Write-Host "   systemctl daemon-reload" -ForegroundColor White
Write-Host "   systemctl enable fodwa-api" -ForegroundColor White
Write-Host "   systemctl start fodwa-api" -ForegroundColor White
Write-Host ""

Write-Host "6️⃣  Setup Nginx reverse proxy:" -ForegroundColor Yellow
Write-Host "   cp /root/deploy/nginx-fodwa /etc/nginx/sites-available/fodwa" -ForegroundColor White
Write-Host "   ln -s /etc/nginx/sites-available/fodwa /etc/nginx/sites-enabled/" -ForegroundColor White
Write-Host "   rm -f /etc/nginx/sites-enabled/default" -ForegroundColor White
Write-Host "   nginx -t" -ForegroundColor White
Write-Host "   systemctl restart nginx" -ForegroundColor White
Write-Host ""

Write-Host "7️⃣  Verify deployment:" -ForegroundColor Yellow
Write-Host "   systemctl status fodwa-api" -ForegroundColor White
Write-Host "   journalctl -u fodwa-api -f" -ForegroundColor White
Write-Host "   curl http://188.166.159.74" -ForegroundColor White
Write-Host ""

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "Quick Update (after initial setup):" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "   scp deploy/fodwa-api.tar.gz root@188.166.159.74:/root/" -ForegroundColor White
Write-Host "   ssh root@188.166.159.74" -ForegroundColor White
Write-Host "   systemctl stop fodwa-api" -ForegroundColor White
Write-Host "   tar -xzf /root/fodwa-api.tar.gz -C /var/www/fodwa" -ForegroundColor White
Write-Host "   systemctl start fodwa-api" -ForegroundColor White
Write-Host ""

Write-Host "🌐 Your API will be available at: http://188.166.159.74" -ForegroundColor Green
Write-Host ""

# Offer to open SSH connection
Write-Host "Would you like to connect to the server now? (Y/N): " -ForegroundColor Yellow -NoNewline
$response = Read-Host
if ($response -eq 'Y' -or $response -eq 'y') {
    Write-Host "Connecting to server..." -ForegroundColor Green
    ssh root@188.166.159.74
}
