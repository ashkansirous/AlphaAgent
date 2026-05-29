# AlphaAgent frontend

TypeScript + React (Vite). `App.tsx` is a thin shell; feature logic lives in `src/pages/` and `src/hooks/`, with `src/api/client.ts` owning the fetch wrapper.

The sample `HealthPage` calls the backend `/health` endpoint through the Vite dev proxy (`/api/*` → `http://localhost:5249`, the backend's local http profile).

## Commands

```bash
npm run dev       # start the dev server at http://localhost:5173
npm run build     # type-check + production build into dist/
npm run lint      # ESLint (must pass)
npm run lint:fix  # ESLint with autofix
```

## Local end-to-end

Run the backend (`dotnet run --project ../backend/src/AlphaAgent.Api`) and `npm run dev`, then open http://localhost:5173 — the page shows the backend health status. Or run the whole stack with `docker compose up` from the repo root.
