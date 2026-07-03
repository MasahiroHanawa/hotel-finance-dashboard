# Architecture

## Frontend

Framework:

* React
* TypeScript
* Vite

Structure:

frontend/src/

* components/
* pages/
* hooks/
* services/
* types/

---

## Backend

Framework:

* ASP.NET Core Web API

Structure:

backend/

* Controllers/
* Services/
* Models/
* DTOs/
* Data/

---

## Infrastructure

Docker Compose shall provide:

* frontend
* backend
* postgres

The backend communicates with PostgreSQL.

The frontend communicates with the backend through REST APIs.

---

## Design Principles

* Keep business logic inside services.
* Controllers should remain thin.
* DTOs should isolate API contracts from database entities.
* Prefer composition over inheritance.
