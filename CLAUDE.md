# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

### Backend

```bash
# Build entire solution
dotnet build InventoryApp.sln

# Run all tests
dotnet test InventoryApp.sln

# Run a single test project
dotnet test tests/InventoryApp.Domain.Tests/
dotnet test tests/InventoryApp.Application.Tests/
dotnet test tests/InventoryApp.Infrastructure.Tests/

# Run a specific test by name (partial match)
dotnet test tests/InventoryApp.Domain.Tests/ --filter "DisplayName~UserTests"

# Run the API (starts on http://localhost:5283)
dotnet run --project backend/InventoryApp.API

# Swagger UI (Development only)
# http://localhost:5283/swagger
```

### Frontend (`frontend/`)

```bash
npm install        # first time or after adding packages
npm run dev        # dev server at http://localhost:5173
npm run build      # production build
npm run lint       # ESLint
```

## Architecture

### Dependency Rule

```
API → Infrastructure → Application → Domain
```

No layer may reference a layer above it. The `Domain` project has zero external NuGet dependencies.

### Layers

**`InventoryApp.Domain`** — Pure business logic, no infrastructure.
- `Common/Result.cs` — `Result` and `Result<T>` are used everywhere instead of exceptions for expected failures. Always check `IsSuccess`/`IsFailure` before accessing `.Value` or `.Error`.
- `Entities/` — `User` and `InventoryItem` are created via static `Create(...)` factory (validates and returns `Result<T>`) or `Reconstitute(...)` (trusted DB data, skips validation). Entities have private setters; mutation goes through methods.
- `Repositories/` and `Services/` — interfaces only. Implementations live in Infrastructure.

**`InventoryApp.Application`** — Use case handlers, no infrastructure dependencies.
- Each use case lives in `UseCases/{Feature}/{UseCaseName}/` and contains a Command/Query record + a Handler class.
- Handlers are injected directly (no MediatR). Registered via `AddApplicationServices()` in `DependencyInjection.cs`.
- The `UserId` for inventory operations always comes from the handler's command, which the API layer populates from the JWT claim — never from the request body.

**`InventoryApp.Infrastructure`** — All I/O concerns.
- SQLite via raw ADO.NET (`SqliteCommand` + `SqliteDataReader`). No EF, no Dapper.
- Each repository method opens a fresh connection per call via `ISqliteConnectionFactory`, executes, and disposes.
- `DatabaseInitializer.Initialize()` runs at startup and creates tables if they don't exist. The DB file is `inventory.db` next to the API binary.
- Dates are stored as ISO-8601 `TEXT`; GUIDs as `TEXT`; price as `REAL`.
- `BCryptPasswordHasher` uses work factor 12.
- Registered via `AddInfrastructure(configuration)` in `DependencyInjection.cs`.

**`InventoryApp.API`** — HTTP surface only.
- Controllers map HTTP request models (`Models/`) to Application Commands/Queries. Request models are never passed directly to handlers.
- `UserId` is extracted from the JWT claim in `InventoryItemsController.CurrentUserId` property.
- `GlobalExceptionMiddleware` catches unhandled exceptions and returns a generic 500.
- CORS allows only origins listed in `appsettings.json → AllowedOrigins`.

### Testing Strategy

- **Domain.Tests** — Pure unit tests, no mocks. Tests entity validation and `Result<T>` behavior.
- **Application.Tests** — Unit tests using Moq to mock repository and service interfaces. Tests handler logic in isolation.
- **Infrastructure.Tests** — Integration tests against a real SQLite in-memory database. Every test class extends `SqliteTestBase`, which creates a uniquely-named in-memory DB (using `Cache=Shared` with a GUID name) so tests are fully isolated. `DatabaseInitializer` runs in the constructor.

### Frontend

- Auth state is held in `AuthContext` (React Context). Token and user are stored in `localStorage`.
- `api/client.ts` is the central axios instance. It attaches `Authorization: Bearer <token>` to every request and redirects to `/login` on any 401.
- `ProtectedRoute` wraps all authenticated routes; unauthenticated users are redirected to `/login`.
- `src/components/ui/` contains handwritten shadcn/ui-style components (Button, Input, Label, Card, Badge, AlertDialog) backed by Radix UI primitives and Tailwind CSS.
- API base URL is set in `.env.local` (`VITE_API_BASE_URL`). Defaults to `http://localhost:5283/api`.

### Key Conventions

- Email is always normalized to lowercase (in `User.Create` and repository queries).
- All inventory endpoints enforce ownership: `GetByIdAsync(id, userId)` returns `null` if the item exists but belongs to a different user, producing a 404 — not a 403.
