output "bucket_name" {
  value = google_storage_bucket.this.name
}

output "url" {
  description = "Direct GCS URL for the index page. A CDN-fronted URL replaces this when added."
  value       = "https://storage.googleapis.com/${google_storage_bucket.this.name}/index.html"
}
