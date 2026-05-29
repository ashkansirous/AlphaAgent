variable "project_id" {
  type = string
}

variable "github_owner" {
  type = string
}

variable "github_repo" {
  type = string
}

variable "pool_id" {
  type    = string
  default = "github-actions"
}

variable "provider_id" {
  type    = string
  default = "github"
}

variable "deployer_account_id" {
  type    = string
  default = "gha-deployer"
}
