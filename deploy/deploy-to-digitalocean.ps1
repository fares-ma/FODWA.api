# PowerShell script to deploy FODWA.api to Digital Ocean
param(
    [string]$ServerIP = "188.166.159.74",
    [string]$ServerUser = "root",
    [string]$ServerPassword = "Fodwa-200",
    [string]$AppName = "fodwa-api"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FODWA.API Deployment to Digital Ocean" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if plink (PuTTY) is available
Write-Host "Checking for PuTTY tools..." -ForegroundColor Yellow

# Try to find plink and pscp
$plinkCmd = Get-Command plink -ErrorAction SilentlyContinue
$pscpCmd = Get-Command pscp -ErrorAction SilentlyContinue

if ($plinkCmd -and $pscpCmd) {
    $plinkPath = $plinkCmd.Source
    $pscpPath = $pscpCmd.Source
    Write-Host "PuTTY tools found!" -ForegroundColor Green
} else {
    Write-Host "PuTTY tools not found. Installing via winget..." -ForegroundColor Yellow
    winget install -e --id PuTTY.PuTTY
    # Refresh PATH
    $env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
    
    $plinkCmd = Get-Command plink -ErrorAction SilentlyContinue
    $pscpCmd = Get-Command pscp -ErrorAction SilentlyContinue
    
    if ($plinkCmd -and $pscpCmd) {
        $plinkPath = $plinkCmd.Source
        $pscpPath = $pscpCmd.Source
        Write-Host "PuTTY tools installed successfully!" -ForegroundColor Green
    } else {
        Write-Host "Failed to install PuTTY. Please install manually from https://www.putty.org/" -ForegroundColor Red
        exit 1
    }
}

$publishPath = "$PSScriptRoot\..\publish"

# Check if publish folder exists
if (-not (Test-Path $publishPath)) {
    Write-Host "Publish folder not found. Running publish script..." -ForegroundColor Yellow
    & "$PSScriptRoot\publish-app.ps1"
}

# Copy production appsettings
Write-Host "Copying production settings..." -ForegroundColor Yellow
Copy-Item "$PSScriptRoot\appsettings.Production.json" -Destination "$publishPath\appsettings.Production.json" -Force

# Create a temporary script for server setup
$serverSetupScript = @'
#!/bin/bash
set -e

echo "=========================================="
echo "Setting up server environment..."
echo "=========================================="

# Update system
echo "Updating system packages..."
apt-get update
apt-get upgrade -y

# Install .NET 10.0 Runtime (if not already installed)
echo "Checking for .NET 10.0 Runtime..."
if ! command -v dotnet &> /dev/null; then
    echo "Installing .NET 10.0 Runtime..."
    wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
    chmod +x dotnet-install.sh
    ./dotnet-install.sh --channel 10.0 --runtime aspnetcore
    
    # Add to PATH
    echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
    echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.bashrc
    source ~/.bashrc
else
    echo ".NET is already installed"
fi

# Install Nginx
echo "Installing Nginx..."
apt-get install -y nginx

# Install SQL Server (optional - using Docker)
echo "Installing Docker for SQL Server..."
apt-get install -y apt-transport-https ca-certificates curl software-properties-common
curl -fsSL https://download.docker.com/linux/ubuntu/gpg | apt-key add -
add-apt-repository "deb [arch=amd64] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable"
apt-get update
apt-get install -y docker-ce

# Start SQL Server container
echo "Starting SQL Server container..."
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong!Passw0rd" \
   -p 1433:1433 --name sqlserver --restart=always \
   -d mcr.microsoft.com/mssql/server:2022-latest || echo "SQL Server container might already be running"

# Create application directory
echo "Creating application directory..."
mkdir -p /var/www/fodwa-api
chown -R www-data:www-data /var/www/fodwa-api

# Enable firewall
echo "Configuring firewall..."
ufw allow 22
ufw allow 80
ufw allow 443
ufw --force enable

echo "Server setup complete!"
'@

$serverSetupScript | Out-File -FilePath "$PSScriptRoot\server-setup.sh" -Encoding UTF8 -NoNewline

Write-Host "Uploading server setup script..." -ForegroundColor Yellow
echo y | & $pscpPath -pw $ServerPassword "$PSScriptRoot\server-setup.sh" "${ServerUser}@${ServerIP}:/tmp/server-setup.sh"

Write-Host "Running server setup..." -ForegroundColor Yellow
echo y | & $plinkPath -pw $ServerPassword "${ServerUser}@${ServerIP}" "chmod +x /tmp/server-setup.sh && /tmp/server-setup.sh"

# Ensure application directory exists with proper permissions
Write-Host "Ensuring application directory exists..." -ForegroundColor Yellow
& $plinkPath -pw $ServerPassword "${ServerUser}@${ServerIP}" "mkdir -p /var/www/fodwa-api && chown -R www-data:www-data /var/www/fodwa-api"

Write-Host "Uploading application files..." -ForegroundColor Yellow
& $pscpPath -r -pw $ServerPassword "$publishPath\*" "${ServerUser}@${ServerIP}:/var/www/fodwa-api/"

# Create systemd service file
$serviceFile = @"
[Unit]
Description=FODWA API Application
After=network.target

[Service]
WorkingDirectory=/var/www/fodwa-api
ExecStart=/usr/bin/dotnet /var/www/fodwa-api/FODWA.api.dll
Restart=on-failure
RestartSec=30
KillSignal=SIGINT
SyslogIdentifier=fodwa-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://0.0.0.0:5000

[Install]
WantedBy=multi-user.target
"@

$serviceFile | Out-File -FilePath "$PSScriptRoot\fodwa-api.service" -Encoding UTF8 -NoNewline

Write-Host "Creating systemd service..." -ForegroundColor Yellow
echo y | & $pscpPath -pw $ServerPassword "$PSScriptRoot\fodwa-api.service" "${ServerUser}@${ServerIP}:/etc/systemd/system/fodwa-api.service"

# Create Nginx configuration
$nginxConfig = @"
server {
    listen 80;
    server_name 188.166.159.74;
    
    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade `$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host `$host;
        proxy_cache_bypass `$http_upgrade;
        proxy_set_header X-Forwarded-For `$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto `$scheme;
        client_max_body_size 10M;
    }
}
"@

$nginxConfig | Out-File -FilePath "$PSScriptRoot\fodwa-api-nginx.conf" -Encoding UTF8 -NoNewline

Write-Host "Configuring Nginx..." -ForegroundColor Yellow
echo y | & $pscpPath -pw $ServerPassword "$PSScriptRoot\fodwa-api-nginx.conf" "${ServerUser}@${ServerIP}:/etc/nginx/sites-available/fodwa-api"

$finalSetup = @'
#!/bin/bash
set -e

echo "Finalizing deployment..."

# Set proper permissions
chown -R www-data:www-data /var/www/fodwa-api
chmod -R 755 /var/www/fodwa-api

# Enable Nginx site
ln -sf /etc/nginx/sites-available/fodwa-api /etc/nginx/sites-enabled/
rm -f /etc/nginx/sites-enabled/default

# Test Nginx configuration
nginx -t

# Reload systemd and start services
systemctl daemon-reload
systemctl enable fodwa-api
systemctl restart fodwa-api
systemctl restart nginx

echo "=========================================="
echo "Deployment complete!"
echo "=========================================="
echo "Application should be accessible at: http://188.166.159.74"
echo ""
echo "Useful commands:"
echo "  - Check app status: systemctl status fodwa-api"
echo "  - View app logs: journalctl -u fodwa-api -f"
echo "  - Restart app: systemctl restart fodwa-api"
echo "  - Check Nginx: systemctl status nginx"
'@

$finalSetup | Out-File -FilePath "$PSScriptRoot\final-setup.sh" -Encoding UTF8 -NoNewline

echo y | & $pscpPath -pw $ServerPassword "$PSScriptRoot\final-setup.sh" "${ServerUser}@${ServerIP}:/tmp/final-setup.sh"

Write-Host "Running final setup..." -ForegroundColor Yellow
echo y | & $plinkPath -pw $ServerPassword "${ServerUser}@${ServerIP}" "chmod +x /tmp/final-setup.sh && /tmp/final-setup.sh"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Deployment completed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Your application is now running at: http://188.166.159.74" -ForegroundColor Cyan
Write-Host ""
Write-Host "To check the status, run:" -ForegroundColor Yellow
echo y | & $plinkPath -pw $ServerPassword "${ServerUser}@${ServerIP}" "systemctl status fodwa-api"
