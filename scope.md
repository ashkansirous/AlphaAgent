# Scope

## Goals

- Let users log in with Google (SSO) and manage a portfolio of tech equities — pick tickers, choose a trading strategy, and set a starting cash amount.
- Autonomously analyze real-time news for tracked stocks and place Trading212 **demo (paper)** trades sized by the user's chosen strategy and the predicted market reaction.
- Keep LLM cost low via cheap multi-tier filtering, and constrain the AI from trading poor-quality assets via a deterministic balance-sheet gate.
- Provide a RAG chat that explains why a given stock moved on a given day, grounded only in ingested data.
- Surface a telemetry dashboard: two-week PnL, total token cost, decision latency, and a per-trade log of the AI's reasoning.
- Serve as a portfolio piece proving cost-conscious cloud architecture, deterministic-vs-probabilistic logic, MLOps evaluation, and clean brokerage API integration.

## Approach

- **Stack:** .NET 10 + ASP.NET Core with Microsoft Agent Framework (all AI in `/backend`), React + TypeScript (Vite) frontend, GCP + Terraform, PostgreSQL + pgvector, GCP Pub/Sub for events, SignalR for realtime push.
- **Cost-optimized 3-tier news funnel:** deterministic keyword gate (free, C#) → Vertex embedding similarity classifier (input-only, near-free) → generative reasoning (Gemini 2.5 Flash-Lite for borderline, Gemini 2.5 Pro for catalysts/RAG/chat).
- **Integrations behind interfaces:** news via SEC EDGAR + Finnhub + GDELT behind `INewsSource` (scheduled polling, since free tiers lack webhooks); execution via Trading212 demo behind `IBrokerClient` with an in-memory mock fallback; deterministic fundamentals gate in pure C# using FMP data.
- **Vertical slices (unit of work):** first slice = Google login → portfolio CRUD → Nivo treemap on seeded prices, proven end-to-end. Subsequent slices each ship end-to-end in dependency order: global watchlist sync via events → live prices + SignalR + Recharts → fundamentals gate → news ingestion + funnel + keyword derivation → agentic catalyst eval + paper trades → RAG chat → telemetry dashboard → GCP provisioning + CI/CD + 2-week autonomous run.
- **Local-first development:** slices 1–8 run on Docker Compose (Postgres + pgvector) + Pub/Sub emulator + mock broker, calling Vertex directly; all GCP provisioning and first deploy is consolidated into the final slice.

## Out of Scope

- Real-money trading — Trading212 demo/practice environment only in phase 1.
- Non-Google authentication providers.
- Options, derivatives, or non-equity instruments.
- True push webhooks from news/data providers (free tiers → scheduled polling instead).
- Literal per-second LLM evaluation (replaced by an event-driven, filtered pipeline).
- Mobile / native apps.

## Notes

- A detailed implementation plan has already been drafted (the harness plan file); this scope is the lightweight precursor to a repo-root `plan.md`.
- Credentials needed before the slices that use them: a GCP project with Vertex AI enabled, a Google OAuth client (OIDC), and free-tier API keys for Finnhub, Financial Modeling Prep, and Trading212 demo.
- Trading212's public API may be limited/invite-gated; the `InMemoryMockBroker` (simulating fills against price ticks) is the fallback so the pipeline is never blocked on it.
- Model provider chosen as all-Vertex (over Anthropic) for GCP-native auth, lowest triage cost, and zero cross-cloud egress; the `IChatClient` abstraction keeps providers swappable.
