# ci-iam

Workload Identity Federation for GitHub Actions — no long-lived JSON keys.

The `attribute_condition` is **repo-scoped**: only OIDC tokens from `<owner>/<repo>` can impersonate the deployer service account. Tighten further (branch, environment) for production.

## Inputs

| name | description |
|---|---|
| `project_id` | GCP project ID |
| `github_owner` | GitHub user or org |
| `github_repo` | GitHub repo name |
| `pool_id` / `provider_id` | WIF pool + provider IDs (defaults `github-actions` / `github`) |
| `deployer_account_id` | Service account ID (default `gha-deployer`) |

## Outputs

| name | description |
|---|---|
| `wif_provider` | Pass as `workload_identity_provider` in `google-github-actions/auth` |
| `service_account_email` | Pass as `service_account` in `google-github-actions/auth` |

## Granted roles

`roles/run.admin`, `roles/storage.admin`, `roles/secretmanager.secretAccessor`, `roles/iam.serviceAccountUser`. Trim to the minimum each slice actually needs.
