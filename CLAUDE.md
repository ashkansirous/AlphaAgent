# AlphaAgent — project guidance

AlphaAgent is a polyglot monorepo. See `plan.md` and `scope.md` at the root for the full design and the vertical-slice build sequence (issues #1–31 on the project board).

## Layout

- `/backend` — C# / .NET 10 (ASP.NET Core). Six-project solution: `Api`, `Worker`, `Domain`, `Infrastructure`, `Agents`, `Contracts` (+ test projects). **All AI/agent code lives here** via Microsoft Agent Framework — there is no `/ai-services`.
- `/frontend` — TypeScript + React (Vite).
- `/infra` — Terraform (GCP).
- `/.github/workflows` — CI/CD (GitHub Actions, OIDC to GCP).

Each component has its own README.

## Conventions

- Use the latest stable .NET 10, TypeScript, and React. Confirm majors and library usage via **context7** before writing code that touches any library, framework, SDK, or CLI.
- **Backend layering:** `Domain` has zero framework dependencies; dependency direction is `Api`/`Worker` → `Domain`, and `Infrastructure` → `Domain`. No magic strings (use `nameof`, constants, or enums). Every method does one thing, 3–30 lines. The backend returns structured data, never user-facing copy.
- **Frontend:** must pass ESLint; `App.tsx` is a thin shell; business logic lives in hooks, not JSX.
- **Local dev:** `docker compose up` boots Postgres+pgvector and the Pub/Sub emulator.
- **Secrets:** GCP Secret Manager in the cloud, local env vars in dev — never commit credentials.

## LLM funnel (cost-tiered)

Drop irrelevant data before spending tokens: (1) deterministic keyword gate (free C#) → (2) Vertex AI embedding similarity classifier (input-only, near-free) → (3) generative reasoning with Gemini 2.5 Flash-Lite (borderline) and 2.5 Pro (catalysts, RAG, chat). All providers are wired through Microsoft Agent Framework's `IChatClient` / `IEmbeddingGenerator`, so they stay swappable.
