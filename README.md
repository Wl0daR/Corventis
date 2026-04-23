# NexusWMS

[![CI](https://github.com/YOUR_USERNAME/NexusWMS/actions/workflows/ci.yml/badge.svg)](https://github.com/YOUR_USERNAME/NexusWMS/actions/workflows/ci.yml)
[![CD](https://github.com/YOUR_USERNAME/NexusWMS/actions/workflows/cd.yml/badge.svg)](https://github.com/YOUR_USERNAME/NexusWMS/actions/workflows/cd.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED)

A modern **Warehouse Management System** built with Clean Architecture, CQRS, and Domain-Driven Design on .NET 10.

> Screenshots placeholder — add actual screenshots to `docs/screenshots/`

| Dashboard | Stock view | Scan & Receive |
|-----------|------------|----------------|
| ![dashboard](docs/screenshots/dashboard.png) | ![stock](docs/screenshots/stock.png) | ![scan](docs/screenshots/scan.png) |

---

## Architecture

```mermaid
graph TB
    subgraph Clients
        WPF[WPF Client<br/>CommunityToolkit.Mvvm]
        BLAZOR[Blazor WASM<br/>MudBlazor]
    end

    subgraph API Layer
        API[NexusWMS.API<br/>ASP.NET Core 10<br/>Controllers · JWT · Rate limiting]
    end

    subgraph Application Layer
        APP[NexusWMS.Application<br/>MediatR CQRS<br/>Commands · Queries · Validators]
    end

    subgraph Domain Layer
        DOM[NexusWMS.Domain<br/>Entities · Value Objects<br/>Domain Exceptions · Repo interfaces]
    end

    subgraph Infrastructure Layer
        INFRA[NexusWMS.Infrastructure<br/>EF Core 10 · PostgreSQL<br/>Repositories · UnitOfWork]
    end

    subgraph Shared
        APICLIENT[NexusWMS.ApiClient<br/>Shared DTOs · Auth service<br/>Platform-agnostic HTTP client]
    end

    WPF     --> APICLIENT
    BLAZOR  --> APICLIENT
    APICLIENT --> API
    API     --> APP
    APP     --> DOM
    INFRA   --> DOM
    API     --> INFRA

    style DOM fill:#f9f,stroke:#333
    style APP fill:#bbf,stroke:#333
    style API fill:#bfb,stroke:#333
    style INFRA fill:#fbb,stroke:#333
```

### Request flow

```mermaid
sequenceDiagram
    participant C as Client
    participant API as API Controller
    participant M as MediatR
    participant H as Command/Query Handler
    participant R as Repository
    participant DB as PostgreSQL

    C->>API: HTTP request + JWT
    API->>M: Send(Command/Query)
    M->>H: Handle()
    H->>R: repository call
    R->>DB: SQL via EF Core
    DB-->>R: result set
    R-->>H: domain entities
    H-->>M: DTO / Guid
    M-->>API: result
    API-->>C: ApiResponse<T> (JSON)
```

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend API | ASP.NET Core 10, MediatR, FluentValidation, Serilog |
| ORM | Entity Framework Core 10 + Npgsql |
| Database | PostgreSQL 16 |
| Auth | JWT Bearer (BCrypt passwords) |
| Blazor frontend | Blazor WASM + MudBlazor 9 |
| WPF client | .NET 10 WPF + CommunityToolkit.Mvvm + MaterialDesignThemes |
| Shared client lib | NexusWMS.ApiClient (net10.0 classlib) |
| API versioning | Asp.Versioning + URL segment |
| Documentation | Built-in .NET 10 OpenAPI + Scalar UI |
| Containerisation | Docker multi-stage + docker-compose |
| CI/CD | GitHub Actions |
| Testing | xUnit + FluentAssertions + Moq + Testcontainers |

---

## Quick Start

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) ≥ 4.x
- (optional, for local dev) [.NET 10 SDK](https://dotnet.microsoft.com/download)

### 1. Clone & configure

```bash
git clone https://github.com/YOUR_USERNAME/NexusWMS.git
cd NexusWMS

# Copy and edit environment variables
cp .env.example .env
# Edit .env — at minimum set POSTGRES_PASSWORD and Jwt__Secret
```

### 2. Start all services

```bash
# Production-like stack
docker compose up -d

# Development stack (hot reload + exposed ports + pgAdmin)
docker compose --profile dev up -d
```

| Service | URL |
|---------|-----|
| Blazor frontend | <http://localhost:5173> |
| API | <http://localhost:8080> |
| Scalar API docs | <http://localhost:8080/scalar/v1> |
| OpenAPI JSON | <http://localhost:8080/openapi/v1.json> |
| pgAdmin | <http://localhost:5050> |

### 3. Default credentials

| User | Password |
|------|----------|
| `admin@nexuswms.local` | `Admin123!` |

---

## Running Tests

```bash
# All unit tests (no Docker needed)
dotnet test tests/NexusWMS.Domain.Tests
dotnet test tests/NexusWMS.Application.Tests

# Integration tests (requires Docker for Testcontainers)
dotnet test tests/NexusWMS.Infrastructure.Tests
dotnet test tests/NexusWMS.API.IntegrationTests

# Full suite with coverage (≥80% on Domain + Application)
dotnet test NexusWMS.slnx --settings coverlet.runsettings
```

Coverage report is written to `coverage/` as Cobertura XML.

---

## API Endpoints

Full interactive documentation is available at `/scalar/v1` when the API is running.

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| POST | `/api/v1/auth/login` | — | Obtain JWT token |
| POST | `/api/v1/auth/register` | — | Register new user |
| GET | `/api/v1/warehouses` | — | List warehouses (paged) |
| POST | `/api/v1/warehouses` | ✓ | Create warehouse |
| GET | `/api/v1/warehouses/{id}` | — | Get warehouse by id |
| PUT | `/api/v1/warehouses/{id}` | ✓ | Update warehouse |
| DELETE | `/api/v1/warehouses/{id}` | ✓ | Deactivate warehouse |
| GET | `/api/v1/products` | — | Search products |
| POST | `/api/v1/products` | ✓ | Create product |
| GET | `/api/v1/products/{id}` | — | Get product by id |
| PUT | `/api/v1/products/{id}` | ✓ | Update product |
| GET | `/api/v1/receiving-orders` | ✓ | List pending receiving orders |
| POST | `/api/v1/receiving-orders` | ✓ | Create receiving order |
| POST | `/api/v1/receiving-orders/{id}/receive` | ✓ | Record item receipt |
| POST | `/api/v1/receiving-orders/{id}/complete` | ✓ | Complete order |
| GET | `/api/v1/picking-orders` | ✓ | List open picking orders |
| POST | `/api/v1/picking-orders` | ✓ | Create picking order |
| POST | `/api/v1/picking-orders/{id}/pick` | ✓ | Record item pick |
| POST | `/api/v1/picking-orders/{id}/complete` | ✓ | Complete order |
| GET | `/api/v1/stock/warehouse/{id}` | ✓ | Stock by warehouse |
| GET | `/api/v1/stock/product/{id}` | ✓ | Stock by product |
| GET | `/api/v1/stock/warehouse/{id}/low` | ✓ | Low-stock alert report |
| GET | `/health` | — | Health probe |

---

## Architecture Decisions

### Clean Architecture + CQRS

The project is divided into four concentric layers:

- **Domain** — pure business logic, zero framework dependencies. All business rules live as methods on aggregates (`StockItem.Reserve()`, `PickingOrder.Complete()`, …). Domain exceptions carry the vocabulary of the business.
- **Application** — MediatR handlers, one per use-case. Commands mutate state; Queries return read-model DTOs. FluentValidation validators are wired as pipeline behaviours — validation runs before any handler executes.
- **Infrastructure** — EF Core repositories, UnitOfWork, migrations. The domain layer depends only on interfaces (`IWarehouseRepository`, `IUnitOfWork`); infrastructure provides the implementations.
- **API** — thin controllers that translate HTTP to MediatR commands/queries. No business logic here.

**Why CQRS?** Separating reads from writes allows each side to be optimised independently. Queries can use `.AsNoTracking()` projections and bypass the full aggregate graph; commands work with full aggregates and enforce invariants.

**Why DDD aggregates?** Stock management has non-trivial invariants (you cannot pick more than reserved, you cannot reserve more than available). Encoding these rules inside `StockItem` and order aggregates — rather than in services — makes them impossible to bypass and straightforward to unit-test without a database.

### Shared `NexusWMS.ApiClient` library

Both the Blazor WASM frontend and the WPF desktop client need to communicate with the API. A shared `net10.0` classlib (`NexusWMS.ApiClient`) contains all DTOs, the `IAuthService` / `IApiClient` interfaces, and the HTTP implementation. Each client provides a platform-specific `ITokenStore` (localStorage for Blazor, DPAPI for WPF).

---

## Project Structure

```
NexusWMS/
├── src/
│   ├── NexusWMS.Domain/            # Entities, value objects, domain exceptions
│   ├── NexusWMS.Application/       # MediatR handlers, DTOs, validators
│   ├── NexusWMS.Infrastructure/    # EF Core, repositories, migrations
│   ├── NexusWMS.API/               # ASP.NET Core web API
│   ├── NexusWMS.ApiClient/         # Shared HTTP client library
│   ├── NexusWMS.BlazorClient/      # Blazor WASM SPA (MudBlazor)
│   └── NexusWMS.WpfClient/         # WPF desktop app (MaterialDesign)
├── tests/
│   ├── NexusWMS.Domain.Tests/      # Unit tests — domain entities & value objects
│   ├── NexusWMS.Application.Tests/ # Unit tests — handlers (Moq)
│   ├── NexusWMS.Infrastructure.Tests/ # Integration — repositories (Testcontainers)
│   └── NexusWMS.API.IntegrationTests/ # E2E — controllers (WebApplicationFactory)
├── .github/
│   ├── workflows/ci.yml            # Build · Test · Docker smoke
│   └── workflows/cd.yml            # Tag → ghcr.io push
├── docker-compose.yml
├── docker-compose.override.yml     # Dev overrides
├── coverlet.runsettings
└── NexusWMS.slnx
```

---

## License

MIT © 2026 NexusWMS Contributors
