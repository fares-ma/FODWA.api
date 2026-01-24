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