# AlphaAgent

Event-driven, multi-agent paper-trading + news-analysis service. It monitors a user-defined watchlist of tech equities for corporate filings and news, gates trades behind a deterministic balance-sheet engine, evaluates catalysts with LLM agents, and executes paper trades via the **Trading212 demo** environment. A RAG chat explains daily stock movements, and a telemetry dashboard tracks PnL, token cost, latency, and per-trade reasoning.

See [`scope.md`](./scope.md) and [`plan.md`](./plan.md) for the full design and the vertical-slice build sequence. Work is tracked as GitHub issues #1–31 on the [AlphaAgent project board](https://github.com/users/ashkansirous/projects/1).

## Layout

```
backend/            .NET 10 API + Worker (Microsoft Agent Framework; all AI lives here)
frontend/           TypeScript + React (Vite)
infra/              Terraform (GCP)
.github/workflows/  CI/CD (GitHub Actions, OIDC to GCP)
```

## Tech stack

- **Backend:** C# / .NET 10, ASP.NET Core, Microsoft Agent Framework
- **Frontend:** TypeScript + React (Vite), Nivo treemap, Recharts
- **Data:** PostgreSQL + pgvector (EF Core)
- **Events / realtime:** GCP Pub/Sub (.NET Worker Service) + SignalR
- **LLM funnel:** keyword gate → Vertex AI embedding classifier → Gemini 2.5 Flash-Lite / 2.5 Pro
- **Cloud:** GCP (Cloud Run, Cloud SQL, Pub/Sub, Cloud Scheduler, Secret Manager, Cloud Monitoring/Trace)

## Getting started

Components are scaffolded incrementally:

- `scaffold-csharp-api` → `/backend`
- `scaffold-react-app` → `/frontend`
- `scaffold-iac` → `/infra`
- `scaffold-github-actions` → `/.github/workflows`

## Local development

```bash
docker compose up
```

This boots PostgreSQL (with pgvector) and the GCP Pub/Sub emulator. Component services (backend, worker, frontend) are added to `docker-compose.yml` as they are scaffolded.
