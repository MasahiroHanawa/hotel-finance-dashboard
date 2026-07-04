# Hotel Finance Dashboard

A small full-stack prototype inspired by hotel financial planning software: React + TypeScript frontend, ASP.NET Core backend, PostgreSQL, and OpenAI-powered financial insights. See `docs/` for the functional/architecture spec.

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine + Compose v2) — this is the only requirement for the Quick Start below.
- An OpenAI API key is optional. Without one, the AI insights feature automatically falls back to a rule-based summary instead of failing.

## Quick Start

```bash
git clone <this-repo>
cd hotel-finance-dashboard
cp .env.example .env
# optionally edit .env and set OPENAI_API_KEY=sk-... for real AI-generated insights

docker compose up --build
```

Then open **http://localhost:3000** in your browser. Three sample hotels are seeded automatically — pick one, view/add/edit financial records, and click "Insights" on any record to generate an AI summary.

| Service | URL |
|---|---|
| Frontend | http://localhost:3000 |
| Backend API | http://localhost:5050 (Swagger/OpenAPI at `/openapi/v1.json` in Development) |
| PostgreSQL | internal to the compose network only, not exposed to the host |

The backend applies EF Core migrations and seeds sample hotels automatically on startup — no manual database setup needed.

To stop: `docker compose down` (add `-v` to also drop the database volume and reseed from scratch next run).

## Local development (without Docker)

Backend:

```bash
cd backend
dotnet user-secrets set "OpenAI:ApiKey" "sk-..." --project HotelFinanceDashboard.Api  # optional
dotnet run --project HotelFinanceDashboard.Api
```

Requires a local PostgreSQL matching `appsettings.json`'s `ConnectionStrings:DefaultConnection`.

Frontend:

```bash
cd frontend
cp .env.example .env
npm install
npm run dev
```

## Tests

```bash
cd backend
dotnet test
```
