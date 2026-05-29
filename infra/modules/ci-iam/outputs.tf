output "wif_provider" {
  description = "Resource name to pass as workload_identity_provider in google-github-actions/auth."
  value       = google_iam_workload_identity_pool_provider.github.name
}

output "service_account_email" {
  description = "Service account email to pass as service_account in google-github-actions/auth."
  value       = google_service_account.deployer.email
}
