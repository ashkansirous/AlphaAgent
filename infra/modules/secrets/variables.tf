variable "project_id" {
  type = string
}

variable "region" {
  description = "Replication region for user-managed replication."
  type        = string
}

variable "secret_ids" {
  description = "Secret IDs to provision. Values are added out-of-band."
  type        = list(string)
}
