# FODWA API Deployment Guide

This guide will help you deploy the FODWA API application to your Digital Ocean droplet.

## Server Information
- **IP Address**: 188.166.159.74
- **Username**: root
- **Password**: 1af764e67fabd7b0ce54e99b9d

## Prerequisites
- Windows with PowerShell or Linux/Mac with Bash
- SSH client installed
- SCP for file transfer

## Quick Start

### Option 1: Using PowerShell (Windows)
```powershell
cd deploy
.\deploy.ps1
```

### Option 2: Manual Deployment

#### Step 1: Publish the Application (Already Done)
The application has been published to the `publish` folder.

#### Step 2: Copy Files to Server
```bash
# From the FODWA.api directory
scp -r deploy root@188.166.159.74:/root/
```

#### Step 3: Connect to Server
```bash
ssh root@188.166.159.74
# Password: 1af764e67fabd7b0ce54e99b9d
```

#### Step 4: Initial Server Setup (First Time Only)
```bash
cd /root/deploy
chmod +x setup-server.sh
./setup-server.sh
```

This script will:
- Update the system
- Install .NET 10 Runtime
- Install SQL Server 2022 Express
- Install Nginx
- Configure the firewall
- Create application directories

**Note**: The SQL Server setup will use the password: `YourStrong@Passw0rd`

#### Step 5: Deploy the Application
```bash
# Create application directory
mkdir -p /var/www/fodwa

# Extract the application files
tar -xzf /root/deploy/fodwa-api.tar.gz -C /var/www/fodwa

# Set permissions
chown -R root:root /var/www/fodwa
chmod -R 755 /var/www/fodwa
```

#### Step 6: Configure Systemd Service
```bash
# Copy the service file
cp /root/deploy/fodwa-api.service /etc/systemd/system/

# Reload systemd
systemctl daemon-reload

# Enable the service to start on boot
systemctl enable fodwa-api

# Start the service
systemctl start fodwa-api

# Check status
systemctl status fodwa-api
```

#### Step 7: Configure Nginx
```bash
# Copy Nginx configuration
cp /root/deploy/nginx-fodwa /etc/nginx/sites-available/fodwa

# Create symbolic link
ln -s /etc/nginx/sites-available/fodwa /etc/nginx/sites-enabled/

# Remove default site
rm -f /etc/nginx/sites-enabled/default

# Test Nginx configuration
nginx -t

# Restart Nginx
systemctl restart nginx
```

#### Step 8: Configure SQL Server Database
```bash
# Create the database
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "CREATE DATABASE FODWA;"
```

The application will automatically run migrations and seed the database on startup.

## Verification

### Check Application Status
```bash
# View service status
systemctl status fodwa-api

# View logs
journalctl -u fodwa-api -f

# Check if the application is listening
netstat -tlnp | grep 5000
```

### Test the API
```bash
# From the server
curl http://localhost:5000

# From your local machine
curl http://188.166.159.74
```

You should see the application response or be redirected to Swagger UI.

## Updating the Application

After the initial setup, to deploy updates:

```bash
# 1. Build and publish locally (from Windows)
cd D:\Download\FODWA.api
dotnet publish FODWA.api/FODWA.api.csproj -c Release -o ./publish

# 2. Create tarball
cd publish
tar -czf ../deploy/fodwa-api.tar.gz *

# 3. Copy to server
scp deploy/fodwa-api.tar.gz root@188.166.159.74:/root/

# 4. On the server
ssh root@188.166.159.74
systemctl stop fodwa-api
tar -xzf /root/fodwa-api.tar.gz -C /var/www/fodwa
systemctl start fodwa-api
```

## Important Configuration

### Database Connection
The production database connection is configured in `appsettings.Production.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=FODWA;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
}
```

### Application URLs
The application is configured to listen on port 5000, and Nginx forwards requests from port 80 to the application.

### File Uploads
Uploaded files are stored in `/var/www/fodwa/wwwroot/uploads/` and served by Nginx.

## Troubleshooting

### Application won't start
```bash
# Check logs
journalctl -u fodwa-api -n 50

# Check .NET installation
/root/.dotnet/dotnet --version

# Check if port is already in use
netstat -tlnp | grep 5000
```

### Database connection issues
```bash
# Check SQL Server status
systemctl status mssql-server

# Test connection
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "SELECT @@VERSION"
```

### Nginx issues
```bash
# Check Nginx status
systemctl status nginx

# Test configuration
nginx -t

# Check error logs
tail -f /var/log/nginx/error.log
```

### Firewall issues
```bash
# Check firewall status
ufw status

# Allow ports if needed
ufw allow 80
ufw allow 443
```

## Security Recommendations

1. **Change Default Passwords**: Update the SQL Server password in both the server and `appsettings.Production.json`

2. **Setup HTTPS**: Install Let's Encrypt certificate
   ```bash
   apt install certbot python3-certbot-nginx
   certbot --nginx -d yourdomain.com
   ```

3. **Configure CORS**: Update the CORS policy in Program.cs to allow only specific origins

4. **Secure JWT Secret**: Change the JWT secret key in `appsettings.Production.json`

5. **Regular Updates**: Keep the system and .NET runtime updated
   ```bash
   apt update && apt upgrade
   ```

## Support

For issues or questions, check the application logs:
```bash
journalctl -u fodwa-api -f
```

Or check the Nginx logs:
```bash
tail -f /var/log/nginx/error.log
tail -f /var/log/nginx/access.log
```
