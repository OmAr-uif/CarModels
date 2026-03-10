#!/bin/bash
# Teardown script - removes all AWS resources created by aws-deploy.sh
# Usage: ./deploy/teardown.sh

set -e

AWS_REGION="us-east-1"
KEY_NAME="carmodels-key"
SECURITY_GROUP_NAME="carmodels-sg"
APP_NAME="CarModels"

echo "=== Tearing down $APP_NAME AWS resources ==="

# Find and terminate the instance
INSTANCE_ID=$(aws ec2 describe-instances \
    --region "$AWS_REGION" \
    --filters "Name=tag:Name,Values=$APP_NAME" "Name=instance-state-name,Values=running,stopped" \
    --query 'Reservations[0].Instances[0].InstanceId' \
    --output text)

if [ "$INSTANCE_ID" != "None" ] && [ -n "$INSTANCE_ID" ]; then
    echo "Terminating instance: $INSTANCE_ID"
    aws ec2 terminate-instances --instance-ids "$INSTANCE_ID" --region "$AWS_REGION"
    echo "Waiting for termination..."
    aws ec2 wait instance-terminated --instance-ids "$INSTANCE_ID" --region "$AWS_REGION"
    echo "  Instance terminated."
else
    echo "  No running instance found."
fi

# Delete security group
VPC_ID=$(aws ec2 describe-vpcs --region "$AWS_REGION" --filters "Name=isDefault,Values=true" --query 'Vpcs[0].VpcId' --output text)
SG_ID=$(aws ec2 describe-security-groups \
    --region "$AWS_REGION" \
    --filters "Name=group-name,Values=$SECURITY_GROUP_NAME" "Name=vpc-id,Values=$VPC_ID" \
    --query 'SecurityGroups[0].GroupId' \
    --output text 2>/dev/null)

if [ "$SG_ID" != "None" ] && [ -n "$SG_ID" ]; then
    echo "Deleting security group: $SG_ID"
    aws ec2 delete-security-group --group-id "$SG_ID" --region "$AWS_REGION"
    echo "  Security group deleted."
else
    echo "  No security group found."
fi

# Delete key pair
if aws ec2 describe-key-pairs --key-names "$KEY_NAME" --region "$AWS_REGION" 2>/dev/null; then
    echo "Deleting key pair: $KEY_NAME"
    aws ec2 delete-key-pair --key-name "$KEY_NAME" --region "$AWS_REGION"
    rm -f "${KEY_NAME}.pem"
    echo "  Key pair deleted."
else
    echo "  No key pair found."
fi

echo ""
echo "=== Teardown complete ==="
