# secrets

Per-project Secret Manager containers. This module creates the **secrets** — values are added out of band so they never enter tfstate:

```bash
gcloud secrets versions add finnhub-api-key \
  --data-file=<(printf '%s' "$FINNHUB_TOKEN")
```

## Inputs

| name | description |
|---|---|
| `project_id` | GCP project ID |
| `region` | User-managed replication region |
| `secret_ids` | Secret IDs to create |

## Outputs

| name | description |
|---|---|
| `secret_ids` | Resolved secret IDs |
