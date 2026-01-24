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