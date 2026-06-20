# static-site

GCS bucket hosting the AlphaAgent frontend static bundle. A CDN / global load balancer in front of the bucket is added in the slice that needs a stable public URL.

## Inputs

| name | description |
|---|---|
| `project_id` | GCP project ID |
| `bucket_name` | Globally-unique bucket name |
| `location` | GCS location (default `EU`) |
| `force_destroy` | Allow Terraform to delete the bucket even if non-empty (default false) |

## Outputs

| name | description |
|---|---|
| `bucket_name` | Resolved bucket name |
| `url` | Direct GCS URL for index.html (placeholder until a CDN URL exists) |
