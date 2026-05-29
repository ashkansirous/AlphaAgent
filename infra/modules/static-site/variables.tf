variable "project_id" {
  type = string
}

variable "bucket_name" {
  description = "Globally-unique bucket name."
  type        = string
}

variable "location" {
  description = "GCS location (region, dual-region, or multi-region)."
  type        = string
  default     = "EU"
}

variable "force_destroy" {
  description = "Allow Terraform to delete the bucket even if non-empty."
  type        = bool
  default     = false
}
