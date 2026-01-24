# FODWA.API - Digital Ocean Deployment Guide

## Overview
This guide will help you deploy the FODWA.API application to your Digital Ocean droplet at IP: 188.166.159.74

## Prerequisites
- Windows PowerShell
- PuTTY tools (will be installed automatically if not present)
- .NET 10.0 SDK installed locally for publishing

## Quick Deployment

### Step 1: Publish the Application
Run the following command from the `deploy` folder:
```powershell
.\publish-app.ps1
```

This will:
- Clean the publish folder
- Build and publish the application in Release mode
- Output files to the `publish` folder

### Step 2: Deploy to Digital Ocean
Run the deployment script:
```powershell
.\deploy-to-digitalocean.ps1
```

This script will automatically:
1. Install PuTTY tools if needed (requires restart after installation)
2. Set up the server environment:
   - Install .NET 10.0 Runtime
   - Install Nginx as reverse proxy
   - Install Docker and SQL Server container
   - Configure firewall (ports 22, 80, 443)
3. Upload application files to `/var/www/fodwa-api`
4. Create and configure systemd service for auto-restart
5. Configure Nginx to proxy requests to the application
6. Start the application

### Step 3: Configure Database Connection
After deployment, you'll need to update the database connection string on the server:

1. SSH into your server:
```powershell
plink -pw 1af764e67fabd7b0ce54e99b9d root@188.166.159.74
```

2. Edit the appsettings file:
```bash
nano /var/www/fodwa-api/appsettings.Production.json
```

3. Update the `ConnectionStrings:DefaultConnection` with your actual database credentials

4. Restart the application:
```bash
systemctl restart fodwa-api
```

## Application Management Commands

### Check Application Status
```bash
systemctl status fodwa-api
```

### View Application Logs
```bash
journalctl -u fodwa-api -f
```

### Restart Application
```bash
systemctl restart fodwa-api
```

### Stop Application
```bash
systemctl stop fodwa-api
```

### Check Nginx Status
```bash
systemctl status nginx
```

### View Nginx Logs
```bash
tail -f /var/log/nginx/access.log
tail -f /var/log/nginx/error.log
```

## Application Access
- Application URL: http://188.166.159.74
- API Swagger (if enabled): http://188.166.159.74/swagger

## Database Setup

### Option 1: Use Docker SQL Server (Already Set Up)
The deployment script automatically sets up SQL Server in Docker with:
- SA Password: `YourStrong!Passw0rd`
- Port: 1433

Connect using:
```
Server=localhost;Database=FODWA;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;
```

### Option 2: Use External Database
Update the connection string in `/var/www/fodwa-api/appsettings.Production.json` to point to your external database.

## SSL/HTTPS Setup (Optional but Recommended)

To enable HTTPS with Let's Encrypt:

1. Install Certbot:
```bash
apt-get install -y certbot python3-certbot-nginx
```

2. Get SSL certificate (replace with your domain):
```bash
certbot --nginx -d yourdomain.com
```

3. Certbot will automatically configure Nginx for HTTPS

## Troubleshooting

### Application won't start
1. Check logs: `journalctl -u fodwa-api -n 50`
2. Verify .NET is installed: `dotnet --list-runtimes`
3. Check file permissions: `ls -la /var/www/fodwa-api`

### Cannot connect to database
1. Check SQL Server container: `docker ps`
2. Check connection string in appsettings.Production.json
3. Ensure SQL Server is accepting connections on port 1433

### 502 Bad Gateway Error
1. Check if application is running: `systemctl status fodwa-api`
2. Check Nginx configuration: `nginx -t`
3. View Nginx error logs: `tail -f /var/log/nginx/error.log`

### Port Issues
1. Check if port 5000 is in use: `netstat -tlnp | grep 5000`
2. Check firewall: `ufw status`

## File Structure on Server
```
/var/www/fodwa-api/          # Application files
/etc/systemd/system/fodwa-api.service  # Service configuration
/etc/nginx/sites-available/fodwa-api   # Nginx configuration
/var/log/nginx/              # Nginx logs
```

## Updating the Application

To deploy updates:
1. Run `.\publish-app.ps1` locally to build new version
2. Run `.\deploy-to-digitalocean.ps1` to deploy
3. Or manually copy files and restart:
```bash
# Upload new files
pscp -r -pw PASSWORD publish\* root@188.166.159.74:/var/www/fodwa-api/

# Restart service
plink -pw PASSWORD root@188.166.159.74 "systemctl restart fodwa-api"
```

## Security Recommendations

1. **Change default passwords**: Update SQL Server SA password and appsettings secret keys
2. **Use SSH keys**: Replace password authentication with SSH key authentication
3. **Enable HTTPS**: Set up SSL certificate with Let's Encrypt
4. **Update regularly**: Keep system and packages updated
5. **Configure CORS**: Restrict CORS to your actual client domains in production
6. **Backup database**: Set up regular database backups

## Support

For issues or questions about the deployment, check:
- Application logs: `journalctl -u fodwa-api`
- Nginx logs: `/var/log/nginx/`
- Docker logs: `docker logs sqlserver`
