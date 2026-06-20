# container-host

Cloud Run v2 service for the AlphaAgent backend container.

## Image source

Images are built by GitHub Actions and pushed to GHCR at `ghcr.io/<owner>/<repo>-backend`. Public images need no extra auth. For a private image, store a GHCR PAT in Secret Manager and reference it as the service's image pull credential.

## Inputs

| name | description |
|---|---|
| `project_id` | GCP project ID |
| `region` | Cloud Run region |
| `service_name` | Cloud Run service name |
| `image` | Container image reference |
| `container_port` | Port the container listens on (default 8080) |
| `cpu` / `memory` | Per-instance limits (default 1 / 512Mi) |
| `min_instances` / `max_instances` | Scaling bounds (default 0 / 3) |
| `allow_unauthenticated` | Public invoker (default true; tighten before user-data features) |

## Outputs

| name | description |
|---|---|
| `url` | Public URL of the Cloud Run service |
| `service_name` | Resolved service name |
