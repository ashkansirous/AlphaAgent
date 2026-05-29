# AlphaAgent backend

C# / .NET 10 (ASP.NET Core). A **Clean-Architecture-flavored** six-project solution.

## Projects

- `src/AlphaAgent.Domain` — entities, value objects, enums, domain events, repository interfaces. **No framework dependencies.**
- `src/AlphaAgent.Contracts` — DTOs and Pub/Sub message contracts shared by `Api` and `Worker`.
- `src/AlphaAgent.Infrastructure` — EF Core, repositories, Pub/Sub clients, news/broker clients, Gemini chat/embedding factories, OpenTelemetry.
- `src/AlphaAgent.Agents` — Microsoft Agent Framework agents, workflows, and prompt assets.
- `src/AlphaAgent.Api` — HTTP endpoints, SignalR hubs, Google OIDC, DI wiring.
- `src/AlphaAgent.Worker` — Pub/Sub subscribers and pipeline handlers.

Dependency direction: `Api` / `Worker` → `Agents` → `Infrastructure` → `Contracts` → `Domain`.

## Commands

```bash
dotnet build                              # build the solution
dotnet test                               # run all tests
dotnet run --project src/AlphaAgent.Api   # serve the API (GET /health)
docker build -t alphaagent-backend .      # build the API container image
docker compose up backend                 # run via the root compose file
```
