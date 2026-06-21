# Plan: AlphaAgent — Event-Driven Multi-Agent Paper-Trading System

## Context

AlphaAgent is a portfolio piece bridging enterprise architecture and Series A/B FinTech. It is an event-driven, multi-agent paper-trading + news-analysis service: users log in with Google, build a stock portfolio, pick a strategy + starting cash; adding/removing a stock syncs a shared global watchlist via events; a cost-optimized news funnel filters company + macro news; a deterministic balance-sheet gate decides whether the AI may evaluate a catalyst; passing catalysts drive agentic market-reaction reasoning and **Trading212 demo** paper trades; a RAG chat explains daily moves; a telemetry dashboard shows PnL, token cost, latency, and per-trade reasoning. The repo is greenfield (only `requirements.txt` + a GitHub remote). This plan covers the whole system, sequenced as vertical slices so each step is independently shippable, and makes the cost-architecture and deterministic-vs-probabilistic story explicit (both are PRD scoring criteria).

## Decisions

1. **Backend:** C# / **.NET 10**, ASP.NET Core. Agents via **Microsoft Agent Framework** (`IChatClient` / `Microsoft.Extensions.AI`). All AI lives in `/backend` — **no** `/ai-services`.
2. **Frontend:** TypeScript + React (Vite). **Nivo** `@nivo/treemap` for position tiles sized by holding value; **Recharts** for time-range PnL/asset charts (1h/1d/1w/1m/1y/3y/5y).
3. **Cloud:** **GCP** + Terraform in `/infra` — Cloud Run (API + Worker), Cloud SQL (Postgres + **pgvector**), Pub/Sub, Cloud Scheduler, Secret Manager, Cloud Monitoring/Trace.
4. **Dev/deploy strategy:** **local-first** — slices 1–8 run on Docker Compose (Postgres + pgvector) + Pub/Sub emulator + `InMemoryMockBroker`; Vertex is called directly from local (no emulator; needs a GCP project + Vertex key from slice 5). All GCP provisioning + first deploy is consolidated into slice 9.
5. **Data:** single Postgres + pgvector; **EF Core** (`Npgsql` + `Pgvector.EntityFrameworkCore`).
6. **Events:** Pub/Sub topics consumed by a **.NET Worker Service**; emulator locally. Topics: `share-added`, `share-removed`, `news-poll-tick` (Scheduler), `news-ingested`, `catalyst-detected`, `trade-executed`.
7. **Real-time:** **SignalR** push (prices, predictions, PnL, trades). **Auth:** ASP.NET Core + **Google OIDC**, backend issues session to the SPA.
8. **Model funnel (3 tiers, cost-optimized):** (1) deterministic keyword gate (free, C#); (2) **Vertex embedding similarity classifier** (`gemini-embedding`/`text-embedding-005` via `IEmbeddingGenerator`, cosine vs pgvector — input-only, near-free, replaces most generative triage); (3) generative — **Gemini 2.5 Flash-Lite** (borderline) + **Gemini 2.5 Pro** (catalyst reasoning, RAG, chat) via `Google.GenAI` `IChatClient`, context caching on static blocks.
9. **News sources** behind `INewsSource`, polled via Scheduler (webhooks are paid): **SEC EDGAR** (8-K/10-Q), **Finnhub** free tier (company news), **GDELT** (macro/geopolitical). Plain `HttpClient`.
10. **Brokerage:** Trading212 **demo only**, behind `IBrokerClient` with a demo adapter + `InMemoryMockBroker` fallback (also satisfies mocked-payload tests).
11. **Fundamentals gate:** pure C# math (FMP free tier; debt-to-equity, current ratio, etc.) that blocks AI evaluation on failure; heavily unit-tested.
12. **Strategies:** 3 deterministic parameter sets (Conservative / Balanced / Aggressive) + optional 4th (Diversified/Passive); user picks one + starting cash.
13. **Telemetry:** OpenTelemetry → Cloud Monitoring/Trace (token cost, latency, reasoning log, hallucination flags); in-app dashboard = PRD final deliverable.
14. **CI/CD:** GitHub Actions per component, OIDC to GCP (no long-lived secrets).
15. **Backend solution** (`/backend/AlphaAgent.sln`): six projects — `Api` (host, controllers, SignalR hubs, OIDC, DI), `Worker` (Pub/Sub subscribers + pipeline handlers), `Domain` (pure C#: entities, strategy params, fundamentals math, tier-1 keyword gate), `Infrastructure` (EF Core, repos, Pub/Sub clients, news `HttpClient`s, broker adapters, Gemini chat/embedding factories, OTel), `Agents` (Microsoft Agent Framework defs/workflows/prompts), `Contracts` (DTOs + message contracts) — plus test projects `Domain.Tests`, `Infrastructure.Tests`, `Agents.Tests`, `Api.Tests`. Every method does one thing, 3–30 lines.
16. **Domain model (EF Core; pgvector noted):** `User`, `Portfolio`, `Holding`, `StrategyConfig`, `GlobalWatchlistEntry`(Ticker PK, TrackerCount, IsActive), `Company`, `KeywordSet`(jsonb terms + macro-merged + `vector(768)`), `MacroTopicVector`(vector), `NewsItem`(Source, SourceUid dedupe, Title/Body, FunnelStage, vector), `Catalyst`, `TradeDecision`(FundamentalsPassed, Allowed, SignalScore, ReasoningLog jsonb), `Trade`, `TelemetryRecord`(tokens, EstCostUsd, LatencyMs, HallucinationFlag, TraceId), `PriceTick`. HNSW indexes on the three embedding columns.
17. **Scaffolding skills order:** `scaffold-monorepo` → `scaffold-csharp-api` → `scaffold-react-app` → `scaffold-iac` (GCP) → `scaffold-github-actions`. Do **not** run `scaffold-genai-service` (Python/Anthropic — wrong stack).

## Changes

> Slices 1–8 are built and verified locally (Docker Compose Postgres + pgvector, Pub/Sub emulator, mock broker; Vertex called directly). Each slice is end-to-end and independently shippable. Slice 0 is the named infrastructure exception (pure scaffolding, no user-visible surface yet).
>
> **GitHub:** projected to issues #1–31 (10 stories + 21 sub-issue tasks) on the [AlphaAgent project board](https://github.com/users/ashkansirous/projects/1).

- [x] **Slice 0 — Scaffold skeleton (infra exception).** _(#1 · tasks #11–14)_ Run the scaffolding skills in order; expand `/backend` into the six-project solution (Decision 15); root README/CLAUDE.md/AGENTS.md/.gitignore + root `docker-compose.yml` (Postgres+pgvector, Pub/Sub emulator). *Verify:* `dotnet build`; `docker compose up` boots; `/health` responds; frontend dev server hits `/health`.
- [ ] **Slice 1 — Auth + Portfolio + Treemap (mock prices).** _(#2 · tasks #15–16)_
  - [x] BE: `User/Portfolio/Holding/StrategyConfig` entities + EF migration; Google OIDC + session cookie; Portfolio/Holding CRUD; seeded/mock price provider. _(PR #35)_
  - [x] FE: Google login; portfolio builder (pick tickers, strategy, starting cash); Nivo treemap sized by holding value.
  - [x] *Verify:* `WebApplicationFactory` auth test (7 integration tests) + 21 Domain tests green; FE ESLint + build green. Live Google login needs OAuth creds (deferred).
- [ ] **Slice 2 — Global watchlist sync via events.** _(#3 · task #17)_
  - [ ] BE: publish `share-added`/`share-removed` on CRUD; Worker + `WatchlistSyncHandler`; `GlobalWatchlistEntry` + `Company`; newly-active → `KeywordDerivationAgent` stub.
  - [ ] *Verify:* two users track MSFT → TrackerCount=2; both remove → inactive (Pub/Sub emulator integration test).
- [ ] **Slice 3 — Live prices + SignalR + Recharts.** _(#4 · tasks #18–19)_
  - [ ] BE: Trading212 demo prices (or seeded ticks) → `PriceTick`; `PriceHub`; PnL endpoint with range params.
  - [ ] FE: SignalR client updates treemap live; Recharts range-selector PnL/asset chart (1h…5y).
  - [ ] *Verify:* tick pushes to UI; range buttons re-query.
- [ ] **Slice 4 — Deterministic fundamentals gate.** _(#5 · task #20)_
  - [ ] BE: `FmpClient` + `Domain/Fundamentals` ratios + gate; per-ticker pass/block endpoint; tile badge.
  - [ ] *Verify (PRD):* mocked bad debt-to-equity payload → gate blocks (`Domain.Tests`).
- [ ] **Slice 5 — News ingestion + tier-1/2 funnel + keyword derivation.** _(#6 · tasks #21–22)_
  - [ ] BE: `INewsSource` pollers (EDGAR/Finnhub/GDELT); Scheduler → `news-poll-tick`; `NewsItem` + pgvector migration; tier-1 `KeywordGate`; `KeywordDerivationAgent` + tier-2 `EmbeddingClassifier` (Vertex embeddings).
  - [ ] FE: per-ticker news feed with funnel-stage labels.
  - [ ] *Verify:* noise dropped at tier-1; relevant headline scores high at tier-2; dedupe by SourceUid.
- [ ] **Slice 6 — Agentic catalyst eval + paper trades.** _(#7 · tasks #23–24)_
  - [ ] BE: tier-3 `BorderlineClassifierAgent` (Flash-Lite) + `CatalystReasoningAgent` (Pro) via Agent Framework with context caching; `catalyst-detected` → `TradeDecisionHandler` → `OverreactionEvaluator` + `PositionSizer` per strategy → `IBrokerClient` (mock local / Trading212 demo cloud) → `trade-executed` → SignalR.
  - [ ] FE: trade toasts + per-trade reasoning panel.
  - [ ] *Verify:* catalyst + passing fundamentals → sized paper order; bad-fundamentals path never reaches the agent.
- [ ] **Slice 7 — RAG chat ("why did X move on day Y").** _(#8 · tasks #25–26)_
  - [ ] BE: `RagSynthesisAgent`/`ChatAgent` (Pro) retrieving `NewsItem.Embedding` by cosine, scoped to ticker+date; grounded-answer enforcement.
  - [ ] FE: chat interface.
  - [ ] *Verify (PRD):* inject historical known-drop news, query that date → correct catalyst, no hallucinated outside facts (`Agents.Tests`).
- [ ] **Slice 8 — Telemetry + dashboard.** _(#9 · tasks #27–28)_
  - [ ] BE: OpenTelemetry across every model call → `TelemetryRecord` + Cloud Monitoring/Trace; token-cost/latency/hallucination capture.
  - [ ] FE: dashboard page — two-week PnL, total token cost, decision latency, per-trade reasoning log.
  - [ ] *Verify:* dashboard renders metrics + reasoning.
- [ ] **Slice 9 — GCP provisioning + CI/CD + 2-week autonomous run.** _(#10 · tasks #29–31)_
  - [ ] `terraform apply` all modules (`network`, `cloud-sql`, `cloud-run-api`, `cloud-run-worker`, `pubsub`, `cloud-scheduler`, `secret-manager`, `static-site`, `monitoring`, `ci-oidc`).
  - [ ] `scaffold-github-actions` OIDC pipelines; deploy API + Worker + static site; swap mock broker → Trading212 demo.
  - [ ] Set 5–10 tickers; run autonomously 2 weeks.
  - [ ] *Verify (PRD):* dashboard shows two-week PnL/cost/latency/reasoning.

## Out of Scope

- Real-money trading — Trading212 demo/practice environment only in phase 1.
- Non-Google authentication providers.
- Options, derivatives, or non-equity instruments.
- True push webhooks from news/data providers (free tiers → scheduled polling).
- Literal per-second LLM evaluation (replaced by the event-driven, filtered pipeline).
- Mobile / native apps.

## Verification

- **Bad fundamentals block the AI** → `AlphaAgent.Domain.Tests` feeds a mocked terrible debt-to-equity payload to the gate; assert `Allowed=false`; Slice 6 integration asserts the catalyst agent is never invoked. Run: `dotnet test backend/tests/AlphaAgent.Domain.Tests`.
- **RAG no-hallucination** → `AlphaAgent.Agents.Tests` (Testcontainers Postgres + pgvector) seeds a known historical drop, queries that date, asserts the answer cites the seeded `NewsItem` and contains no outside facts.
- **Local end-to-end** → `docker compose up`; log in, build a portfolio, observe treemap + live ticks; drive a seeded catalyst through the funnel to a mock paper trade; confirm telemetry rows appear on the dashboard.
- **2-week autonomous run** → Slice 9 live GCP deploy + Trading212 demo, Cloud Scheduler-driven; telemetry dashboard output (PnL, token cost, latency, reasoning log) is the PRD's final deliverable.
