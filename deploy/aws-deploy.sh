#!/bin/bash
# Automated AWS deployment script for CarModels
# Prerequisites: AWS CLI configured with credentials
# Usage: ./deploy/aws-deploy.sh

set -e

AWS_REGION="us-east-1"
KEY_NAME="carmodels-key"
SECURITY_GROUP_NAME="carmodels-sg"
INSTANCE_TYPE="t3.micro"
APP_NAME="CarModels"

echo "=== Deploying $APP_NAME to AWS EC2 (Free Tier) ==="
echo "Region: $AWS_REGION"
echo ""

# Step 1: Create key pair (if not exists)
echo "[1/5] Setting up SSH key pair..."
if aws ec2 describe-key-pairs --key-names "$KEY_NAME" --region "$AWS_REGION" 2>/dev/null; then
    echo "  Key pair '$KEY_NAME' already exists."
else
    aws ec2 create-key-pair \
        --key-name "$KEY_NAME" \
        --region "$AWS_REGION" \
        --query 'KeyMaterial' \
        --output text > "${KEY_NAME}.pem"
    chmod 400 "${KEY_NAME}.pem"
    echo "  Created key pair and saved to ${KEY_NAME}.pem"
    echo "  IMPORTANT: Keep this file safe - you need it to SSH into your instance!"
fi

# Step 2: Create security group (if not exists)
echo "[2/5] Setting up security group..."
VPC_ID=$(aws ec2 describe-vpcs --region "$AWS_REGION" --filters "Name=isDefault,Values=true" --query 'Vpcs[0].VpcId' --output text)

SG_ID=$(aws ec2 describe-security-groups \
    --region "$AWS_REGION" \
    --filters "Name=group-name,Values=$SECURITY_GROUP_NAME" "Name=vpc-id,Values=$VPC_ID" \
    --query 'SecurityGroups[0].GroupId' \
    --output text 2>/dev/null)

if [ "$SG_ID" = "None" ] || [ -z "$SG_ID" ]; then
    SG_ID=$(aws ec2 create-security-group \
        --group-name "$SECURITY_GROUP_NAME" \
        --description "Security group for CarModels app" \
        --vpc-id "$VPC_ID" \
        --region "$AWS_REGION" \
        --query 'GroupId' \
        --output text)

    # Allow SSH (port 22)
    aws ec2 authorize-security-group-ingress \
        --group-id "$SG_ID" \
        --protocol tcp --port 22 --cidr 0.0.0.0/0 \
        --region "$AWS_REGION"

    # Allow HTTP (port 80) - Frontend
    aws ec2 authorize-security-group-ingress \
        --group-id "$SG_ID" \
        --protocol tcp --port 80 --cidr 0.0.0.0/0 \
        --region "$AWS_REGION"

    # Allow Backend API (port 5140)
    aws ec2 authorize-security-group-ingress \
        --group-id "$SG_ID" \
        --protocol tcp --port 5140 --cidr 0.0.0.0/0 \
        --region "$AWS_REGION"

    echo "  Created security group: $SG_ID (ports 22, 80, 5140)"
else
    echo "  Security group already exists: $SG_ID"
fi

# Step 3: Get latest Amazon Linux 2023 AMI
echo "[3/5] Finding latest Amazon Linux 2023 AMI..."
AMI_ID=$(aws ec2 describe-images \
    --region "$AWS_REGION" \
    --owners amazon \
    --filters "Name=name,Values=al2023-ami-2023*-x86_64" "Name=state,Values=available" \
    --query 'sort_by(Images, &CreationDate)[-1].ImageId' \
    --output text)
echo "  AMI: $AMI_ID"

# Step 4: Launch EC2 instance
echo "[4/5] Launching EC2 instance ($INSTANCE_TYPE - Free Tier)..."
USER_DATA=$(base64 -w 0 deploy/ec2-user-data.sh 2>/dev/null || base64 -i deploy/ec2-user-data.sh)

INSTANCE_ID=$(aws ec2 run-instances \
    --region "$AWS_REGION" \
    --image-id "$AMI_ID" \
    --instance-type "$INSTANCE_TYPE" \
    --key-name "$KEY_NAME" \
    --security-group-ids "$SG_ID" \
    --user-data file://deploy/ec2-user-data.sh \
    --tag-specifications "ResourceType=instance,Tags=[{Key=Name,Value=$APP_NAME}]" \
    --query 'Instances[0].InstanceId' \
    --output text)
echo "  Instance ID: $INSTANCE_ID"

# Step 5: Wait for instance and get public IP
echo "[5/5] Waiting for instance to start..."
aws ec2 wait instance-running --instance-ids "$INSTANCE_ID" --region "$AWS_REGION"

PUBLIC_IP=$(aws ec2 describe-instances \
    --instance-ids "$INSTANCE_ID" \
    --region "$AWS_REGION" \
    --query 'Reservations[0].Instances[0].PublicIpAddress' \
    --output text)

echo ""
echo "========================================="
echo "  Deployment initiated successfully!"
echo "========================================="
echo ""
echo "  Instance ID:  $INSTANCE_ID"
echo "  Public IP:    $PUBLIC_IP"
echo ""
echo "  The app is being built on the instance (takes ~3-5 minutes)."
echo "  Once ready:"
echo "    Frontend:  http://$PUBLIC_IP"
echo "    Swagger:   http://$PUBLIC_IP:5140/swagger"
echo ""
echo "  SSH into instance:"
echo "    ssh -i ${KEY_NAME}.pem ec2-user@$PUBLIC_IP"
echo ""
echo "  Check setup progress:"
echo "    ssh -i ${KEY_NAME}.pem ec2-user@$PUBLIC_IP 'tail -f /var/log/user-data.log'"
echo ""
echo "  To stop (avoid charges):"
echo "    aws ec2 stop-instances --instance-ids $INSTANCE_ID --region $AWS_REGION"
echo ""
echo "  To terminate (delete completely):"
echo "    aws ec2 terminate-instances --instance-ids $INSTANCE_ID --region $AWS_REGION"
echo "========================================="
