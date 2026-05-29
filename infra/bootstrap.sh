#!/usr/bin/env bash
# One-time bootstrap: create the GCS bucket that holds the Terraform state.
# Terraform cannot manage the bucket it stores its own state in, so we
# create it here with gcloud before the first `terraform init`.
set -euo pipefail

: "${PROJECT_ID:?Set PROJECT_ID before running}"
LOCATION="${LOCATION:-europe-west1}"
BUCKET="${BUCKET:-${PROJECT_ID}-alphaagent-tfstate}"

echo "Project:  $PROJECT_ID"
echo "Bucket:   gs://$BUCKET"
echo "Location: $LOCATION"

gcloud storage buckets create "gs://$BUCKET" \
  --project="$PROJECT_ID" \
  --location="$LOCATION" \
  --uniform-bucket-level-access

gcloud storage buckets update "gs://$BUCKET" \
  --project="$PROJECT_ID" \
  --versioning

cat <<EOF

Done. Initialize Terraform with:

  terraform init -backend-config="bucket=$BUCKET"

EOF
