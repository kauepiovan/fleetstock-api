# FleetStock API

> **Status:** Work in Progress (Sprint 1 — Core API & Tests)

**FleetStock API** is a RESTful API built with **.NET 10** and **PostgreSQL** for managing fleet parts inventory and operational stock movements (filters, tires, brake pads, belts, lubricants, etc.).

It is designed to solve common inventory control issues such as inconsistent stock balances, negative stock on concurrent withdrawals, and lack of traceability for stock entries and exits.

---

## Tech Stack

- **Runtime & Framework:** .NET 10 LTS (ASP.NET Core Web API with Controllers)
- **Architecture:** Layered API (`Controllers` → `Services` → `Repositories`)
- **Database:** PostgreSQL 17 (`postgres:17-alpine` via Docker Compose)
- **ORM:** Entity Framework Core + Npgsql
- **Validation:** FluentValidation
- **Error Handling:** RFC 9457 (`ProblemDetails`)
- **API Documentation:** Native OpenAPI + Scalar (`/scalar/v1`)
- **Testing:** xUnit

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://docs.docker.com/get-docker/) & Docker Compose

---

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com/<your-username>/fleetstock-api.git
   cd fleetstock-api
   ```

2. **Start PostgreSQL with Docker Compose:**
   ```bash
   docker compose up -d
   ```
   Verify that the database container is healthy:
   ```bash
   docker compose ps
   ```

3. **Run the API:**
   ```bash
   dotnet run --project src/FleetStock.Api
   ```

---

## API Documentation & Healthcheck

Once the API is running locally (e.g., `http://localhost:5164`):

- **Interactive API Docs (Scalar):** `http://localhost:<port>/scalar/v1`
- **Healthcheck Endpoint:** `GET http://localhost:<port>/health` (returns `200 OK`)

---

## Running Tests

Run the unit test suite from the repository root:

```bash
dotnet test
```

---

## Project Structure

```text
fleetstock-api/
├── src/
│   └── FleetStock.Api/         # ASP.NET Core Web API
│       ├── Controllers/        # HTTP endpoints and request routing
│       ├── DTOs/               # Request/response contracts (records)
│       ├── Validators/         # FluentValidation rules
│       ├── Services/           # Business use-case orchestration
│       ├── Repositories/       # EF Core data access & query encapsulation
│       ├── Domain/             # Entities, enums, and domain rules/exceptions
│       └── Infrastructure/     # AppDbContext, EF configurations, migrations, error handling
├── tests/
│   └── FleetStock.UnitTests/   # xUnit domain and validation tests
├── compose.yaml                # PostgreSQL 17 local database setup
├── FleetStock.slnx             # .NET solution file
├── SPEC.md                     # Sprint 1 technical specification
├── BACKLOG.md                  # Sprint 1 & 2 task backlog
└── README.md
```

---

## Roadmap

### Sprint 1 — Core API & Tests
- [x] .NET 10 solution setup, Docker PostgreSQL 17, OpenAPI + Scalar, and `/health`
- [X] EF Core data modeling (`Product` and `StockMovement`) and initial migration
- [ ] Products CRUD with DTOs, Repository pattern, pagination, soft delete, and FluentValidation
- [ ] Global exception handling with `ProblemDetails` (RFC 9457)
- [ ] Stock movements (`In` / `Out`) with ACID transactions and negative stock protection
- [ ] Movement history and low-stock alert endpoints
- [ ] xUnit tests for domain rules and validators
- [ ] Idempotent `DatabaseSeeder` for development

### Sprint 2 — Security, Reporting & Final Delivery
- [ ] User registration, login, and JWT authentication (`Admin` / `Operador`)
- [ ] RBAC authorization and movement user tracking (`UserId`)
- [ ] Consolidated operational stock report endpoint
- [ ] Final architecture notes and API test collection