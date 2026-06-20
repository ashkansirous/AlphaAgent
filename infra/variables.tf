variable "project_id" {
  description = "GCP project ID for AlphaAgent."
  type        = string
}

variable "region" {
  description = "Primary GCP region."
  type        = string
  default     = "europe-west1"
}

variable "github_owner" {
  description = "GitHub repo owner (user or org). Used for WIF attribute_condition and the GHCR image path."
  type        = string
  default     = "ashkansirous"
}

variable "github_repo" {
  description = "GitHub repo name. Used for WIF attribute_condition and the GHCR image path."
  type        = string
  default     = "AlphaAgent"
}

variable "backend_image" {
  description = "Container image reference for the backend Cloud Run service. Defaults to the GHCR path the backend workflow pushes to."
  type        = string
  default     = "ghcr.io/ashkansirous/AlphaAgent-backend:latest"
}
