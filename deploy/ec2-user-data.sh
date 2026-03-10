#!/bin/bash
# EC2 User Data script - runs on first boot to set up the instance
# This installs Docker, Docker Compose, clones the repo, and starts the app

set -e

# Log output to a file for debugging
exec > /var/log/user-data.log 2>&1

echo "=== Starting CarModels setup ==="

# Update system
yum update -y

# Install Docker
yum install -y docker git
systemctl start docker
systemctl enable docker

# Install Docker Compose
DOCKER_COMPOSE_VERSION="v2.24.0"
curl -L "https://github.com/docker/compose/releases/download/${DOCKER_COMPOSE_VERSION}/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
chmod +x /usr/local/bin/docker-compose

# Add ec2-user to docker group
usermod -aG docker ec2-user

# Clone the repository
cd /home/ec2-user
git clone https://github.com/OmAr-uif/CarModels.git
cd CarModels

# Build and start containers
docker-compose up -d --build

# Set ownership
chown -R ec2-user:ec2-user /home/ec2-user/CarModels

echo "=== CarModels setup complete ==="
echo "Frontend: http://$(curl -s http://169.254.169.254/latest/meta-data/public-ipv4)"
echo "Backend API: http://$(curl -s http://169.254.169.254/latest/meta-data/public-ipv4):5140/swagger"
