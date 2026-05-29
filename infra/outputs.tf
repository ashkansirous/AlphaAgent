output "cloud_run_url" {
  description = "Public URL of the AlphaAgent API on Cloud Run."
  value       = module.container_host.url
}

output "static_site_bucket" {
  description = "GCS bucket hosting the frontend static bundle."
  value       = module.static_site.bucket_name
}

output "wif_provider" {
  description = "Resource name to pass as workload_identity_provider in google-github-actions/auth."
  value       = module.ci_iam.wif_provider
}

output "ci_service_account_email" {
  description = "Service account email to pass as service_account in google-github-actions/auth."
  value       = module.ci_iam.service_account_email
}
