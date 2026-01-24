#!/bin/bash

# This script deploys the application to the Digital Ocean server
# Usage: ./deploy.sh

SERVER_IP="188.166.159.74"
SERVER_USER="root"
SERVER_PASSWORD="1af764e67fabd7b0ce54e99b9d"
APP_DIR="/var/www/fodwa"

echo "============================================"
echo "FODWA API Deployment Script"
echo "============================================"
echo ""

# Create temporary directory for deployment
DEPLOY_DIR="/tmp/fodwa-deploy"
echo "Preparing deployment files..."

# Compress the publish folder
cd ../publish
tar -czf ../deploy/fodwa-api.tar.gz *
cd ../deploy

echo "Deployment package created: fodwa-api.tar.gz"
echo ""
echo "============================================"
echo "Next Steps:"
echo "============================================"
echo "1. Copy files to server:"
echo "   scp -r ../deploy root@188.166.159.74:/root/"
echo ""
echo "2. SSH into the server:"
echo "   ssh root@188.166.159.74"
echo ""
echo "3. Run the setup script (first time only):"
echo "   cd /root/deploy"
echo "   chmod +x setup-server.sh"
echo "   ./setup-server.sh"
echo ""
echo "4. Deploy the application:"
echo "   mkdir -p /var/www/fodwa"
echo "   tar -xzf /root/deploy/fodwa-api.tar.gz -C /var/www/fodwa"
echo ""
echo "5. Setup the systemd service:"
echo "   cp /root/deploy/fodwa-api.service /etc/systemd/system/"
echo "   systemctl daemon-reload"
echo "   systemctl enable fodwa-api"
echo "   systemctl start fodwa-api"
echo ""
echo "6. Setup Nginx:"
echo "   cp /root/deploy/nginx-fodwa /etc/nginx/sites-available/fodwa"
echo "   ln -s /etc/nginx/sites-available/fodwa /etc/nginx/sites-enabled/"
echo "   rm /etc/nginx/sites-enabled/default"
echo "   nginx -t"
echo "   systemctl restart nginx"
echo ""
echo "7. Check application status:"
echo "   systemctl status fodwa-api"
echo "   journalctl -u fodwa-api -f"
echo ""
echo "============================================"
