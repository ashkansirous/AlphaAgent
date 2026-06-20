# Secret containers only. Versions (the actual values) are written
# out-of-band so they never enter tfstate:
#   gcloud secrets versions add finnhub-api-key --data-file=<(printf '%s' "$FINNHUB_TOKEN")
resource "google_secret_manager_secret" "this" {
  for_each = toset(var.secret_ids)

  project   = var.project_id
  secret_id = each.value

  replication {
    user_managed {
      replicas {
        location = var.region
      }
    }
  }
}
