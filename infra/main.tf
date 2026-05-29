locals {
  service_name = "alphaagent"
}

module "ci_iam" {
  source       = "./modules/ci-iam"
  project_id   = var.project_id
  github_owner = var.github_owner
  github_repo  = var.github_repo
}

module "secrets" {
  source     = "./modules/secrets"
  project_id = var.project_id
  region     = var.region

  secret_ids = [
    "google-oidc-client",
    "finnhub-api-key",
    "fmp-api-key",
    "trading212-demo-api-key",
    "vertex-credentials",
  ]
}

module "container_host" {
  source       = "./modules/container-host"
  project_id   = var.project_id
  region       = var.region
  service_name = "${local.service_name}-api"
  image        = var.backend_image
}

module "static_site" {
  source      = "./modules/static-site"
  project_id  = var.project_id
  bucket_name = "${var.project_id}-${local.service_name}-frontend"
  location    = var.region
}
