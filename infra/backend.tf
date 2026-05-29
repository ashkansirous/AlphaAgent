# Remote state in a GCS bucket. The bucket itself is created out-of-band
# by bootstrap.sh — Terraform cannot manage the bucket it stores its own
# state in. Pass the bucket name via:
#   terraform init -backend-config="bucket=<bucket>"
terraform {
  backend "gcs" {
    prefix = "alphaagent/state"
  }
}
