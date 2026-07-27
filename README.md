# VisaConsult — Visa Eligibility Consultation Platform

A visa eligibility consultation app: guests or registered members answer a configurable quiz, get scored
by a configurable rules-based scoring service, and see a results page with charts. Admins configure
scoring factors, flagged countries, quiz questions/scores, the site nav menu, and manage users and results.

## Architecture

- **`frontend/`** — React + TypeScript + Vite, Tailwind CSS, lucide-react icons, Recharts.
- **`backend/`** — .NET 8 Web API (`VisaConsultation.Domain` / `.Application` / `.Infrastructure` / `.Api`),
  EF Core + Npgsql, JWT auth, Swagger.
- **`scoring-service/`** — Python FastAPI. A stateless, configurable weighted-rules scoring engine (not a
  trained model — there's no real eligibility dataset). All factor weights and thresholds are resolved
  from Postgres by the backend and passed in; this service just sums, clamps to [0, 100], and classifies
  the outcome. It's isolated behind its own API so the scoring logic can be swapped for a real ML model
  later without changing the contract.
- **Postgres** — single source of truth for all configuration and data.

Guests can complete the consultation and see their score, but nothing is persisted — only registered
members' consultations are saved (visible in their history and to admins).

## Running locally with Docker

```bash
cp .env.example .env
docker compose up --build
```

- Frontend: http://localhost:5173
- Backend Swagger: http://localhost:5000/swagger
- Scoring service docs: http://localhost:8000/docs

The backend runs EF Core migrations and seeds default data (admin user, countries, scoring factors,
questions, thresholds, menu items) automatically on startup.

**Default seeded admin login:** `admin@visaconsult.local` / `Admin@12345` (change `SEED_ADMIN_*` in
`.env` before any real deployment).

## Running locally without Docker

Requires .NET 8 SDK, Node 20+, Python 3.12+, and a Postgres instance.

```bash
# Postgres: create a database matching backend/src/VisaConsultation.Api/appsettings.json's
# ConnectionStrings:Default (or override it via env vars / appsettings.Development.json)

# Scoring service
cd scoring-service
python3 -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
SCORING_SHARED_SECRET=CHANGE_ME_DEV_SHARED_SECRET uvicorn app.main:app --port 8000

# Backend (in another terminal)
cd backend
dotnet run --project src/VisaConsultation.Api

# Frontend (in another terminal)
cd frontend
npm install
npm run dev
```

## Tests

```bash
cd backend
dotnet test
```

## Configuration model

Everything the platform needs to run is data, not code — editable from the admin panel:

- **Countries & risk categories** — flags a country as war-affected / economically unstable / sanctioned.
- **Scoring factors** — non-question penalties (e.g. `FLAGGED_COUNTRY: -10`).
- **Consultation questions & options** — each answer option carries a configurable score; active
  questions' best-case options are designed to sum to 100 (the admin Questions screen surfaces a
  balance check).
- **Eligibility thresholds** — the score bands that map to Eligible / Conditional / Not Eligible.
- **Menu items** — drives the site nav, with per-role visibility (Guest / Member / Admin).
