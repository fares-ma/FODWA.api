#!/bin/bash

# Update the system
echo "Updating system packages..."
apt update && apt upgrade -y

# Install .NET 10 SDK and Runtime
echo "Installing .NET 10 Runtime..."
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 10.0 --runtime aspnetcore
./dotnet-install.sh --channel 10.0 --runtime dotnet

# Add .NET to PATH
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$PATH:$DOTNET_ROOT:$DOTNET_ROOT/tools
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
echo 'export PATH=$PATH:$DOTNET_ROOT:$DOTNET_ROOT/tools' >> ~/.bashrc

# Install SQL Server
echo "Installing SQL Server..."
wget -qO- https://packages.microsoft.com/keys/microsoft.asc | apt-key add -
add-apt-repository "$(wget -qO- https://packages.microsoft.com/config/ubuntu/22.04/mssql-server-2022.list)"
apt-get update
apt-get install -y mssql-server

# Configure SQL Server
echo "Configuring SQL Server..."
MSSQL_SA_PASSWORD='YourStrong@Passw0rd' \
MSSQL_PID='express' \
/opt/mssql/bin/mssql-conf setup accept-eula

# Install Nginx
echo "Installing Nginx..."
apt install -y nginx

# Configure firewall
echo "Configuring firewall..."
ufw allow 22
ufw allow 80
ufw allow 443
ufw allow 5000
ufw --force enable

# Create application directory
echo "Creating application directory..."
mkdir -p /var/www/fodwa
chown -R $USER:$USER /var/www/fodwa

echo "Server setup complete!"
