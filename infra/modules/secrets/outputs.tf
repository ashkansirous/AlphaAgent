output "secret_ids" {
  description = "Resolved secret IDs."
  value       = [for s in google_secret_manager_secret.this : s.secret_id]
}
