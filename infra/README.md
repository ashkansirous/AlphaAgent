# AlphaAgent infrastructure (Terraform, GCP)

GCP Terraform for AlphaAgent. Per `plan.md`, this is applied in **Slice 9** (the autonomous-run cutover); slices 1–8 run locally on Docker Compose, so this is intentionally stubbed-but-real.

## Layout

```
infra/
  versions.tf, providers.tf, backend.tf
  variables.tf, outputs.tf, main.tf
  bootstrap.sh                # one-time: create the GCS state bucket
  modules/
    container-host/           # Cloud Run service for the backend
    static-site/              # GCS bucket for the React bundle
    secrets/                  # Secret Manager secret containers
    ci-iam/                   # Workload Identity Federation for GitHub Actions
```

Additional modules from `plan.md` (`network`, `cloud-sql` with pgvector, `cloud-run-worker`, `pubsub`, `cloud-scheduler`, `monitoring`) land in their respective slices, not Slice 0.

## First-time setup

```bash
export PROJECT_ID=your-gcp-project
bash bootstrap.sh
terraform init -backend-config="bucket=${PROJECT_ID}-alphaagent-tfstate"
```

Then either set vars on the command line:

```bash
terraform plan  -var="project_id=$PROJECT_ID"
terraform apply -var="project_id=$PROJECT_ID"
```

…or write `terraform.tfvars` (gitignored):

```hcl
project_id   = "your-gcp-project"
region       = "europe-west1"
github_owner = "ashkansirous"
github_repo  = "AlphaAgent"
```

## Container image source

The Cloud Run service pulls from **GHCR** at `ghcr.io/<owner>/<repo>-backend`. The image is built and pushed by GitHub Actions (`scaffold-github-actions` adds this in Slice 9). A public image needs no extra pull config; for a private image, store a GHCR PAT in Secret Manager and wire it as the service's pull credential.

## CI deploy

GitHub Actions authenticates via Workload Identity Federation — no long-lived JSON keys. After `terraform apply`, capture the outputs:

```bash
terraform output wif_provider
terraform output ci_service_account_email
```

…and pass them to `google-github-actions/auth` in the deploy workflow.
