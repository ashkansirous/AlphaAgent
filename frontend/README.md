# AlphaAgent frontend

TypeScript + React (Vite). `App.tsx` is a thin shell; feature logic lives in `src/features/`, `src/pages/`, and `src/hooks/`, with `src/api/` owning the typed fetch layer (`credentials: 'include'` so the session cookie is sent).

Slice 1 delivers: Google sign-in (server-side OIDC via the backend), a portfolio builder (name, strategy, starting cash), and a Nivo treemap whose tiles are sized by each holding's market value. The Vite dev proxy forwards `/api/*` unchanged to `http://localhost:5249` (the backend's local http profile) so the SPA stays same-origin with the API.

## Commands

```bash
npm run dev       # start the dev server at http://localhost:5173
npm run build     # type-check + production build into dist/
npm run lint      # ESLint (must pass)
npm run lint:fix  # ESLint with autofix
```

## Local end-to-end

Run the backend (`dotnet run --project ../backend/src/AlphaAgent.Api`) and `npm run dev`, then open http://localhost:5173. Signing in requires a Google OAuth client configured on the backend (`Authentication:Google:ClientId`/`ClientSecret`); without it the login button is shown but the flow can't complete. Or run the whole stack with `docker compose up` from the repo root.
