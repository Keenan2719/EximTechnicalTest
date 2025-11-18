# Solution Overview: Inventory Ledger

This document explains the design, key implementation choices, and trade-offs for the Inventory Ledger take-home assignment.

## Architecture

- Backend: ASP.NET Core minimal API (InventoryLedger.Api)
  - Uses EF Core for persistence (SQLite by default; provider can be switched to SQL Server)
  - `AppDbContext` models two entities: `Item` and `StockTransaction`
  - Minimal API endpoints implemented in `Program.cs` for clarity and speed
  - Seed data applied at startup; automatic migrations applied on startup
  - Basic logging added around migration/seed operations
  - CORS configured to allow the Blazor WASM client to call the API during local development

- Frontend: Blazor WebAssembly (InventoryLedger.Client)
  - Simple single-page app with pages for Items, Item Form (create/edit), Transactions, and Inventory Summary
  - `InventoryApiService` encapsulates HttpClient calls to the backend
  - Uses Bootstrap for quick, responsive layout

- Tests: xUnit project (InventoryLedger.Api.Tests)
  - Uses EF Core InMemory provider to validate domain logic (on-hand computation, inventory value, low-stock detection)
  - Tests also inspect EF model metadata to ensure the SKU index is configured as unique
  - Tests validate cascade delete behavior and other business rules

## Key Design Decisions & Trade-offs

1. Minimal APIs vs Controllers
   - Chose Minimal APIs to keep the project compact and easy to review for a take-home assignment.
   - Minimal APIs reduce ceremony and put API surface near wiring/seed code, speeding development.
   - Trade-off: less separation of concerns than controllers, but OK for this scope.

2. EF Core + SQLite
   - SQLite chosen for zero-configuration local development and portability.
   - EF Core provider can be switched if SQL Server is required.
   - Automatic migrations are applied on startup for convenience; in production you'd prefer explicit migrations and migration pipelines.

3. Blazor WASM client (standalone)
   - Standalone WASM avoids coupling the API and client into a hosted project and mirrors a real-world SPA + API split.
   - Trade-off: needs CORS and separate hosts for local development; added CORS config to simplify this.

4. Tests using InMemory provider
   - In-memory DB makes tests fast and self-contained; it doesn't fully replicate SQL behavior, but it's suitable for business logic and model metadata checks.
   - For deeper integration tests, consider running SQLite in-memory or a lightweight Docker-based SQL Server for parity.

5. DTOs and server shaping
   - Lightweight DTOs returned by endpoints reduce over-fetching and expose computed fields like `OnHand` and `InventoryValue`.
   - Records are used in `Program.cs` for concision.

6. Error handling & validation
   - Basic server-side validation is implemented with early returns (BadRequest, Conflict, NotFound).
   - UI surfaces API errors with friendly messages.

## What is implemented (mapping to task list)

- Task 1 (Backend): Complete
  - Domain entities, relationships, EF Core config, migrations, seeding, endpoints for items/transactions/summary, CORS

- Task 2 (Frontend): Complete
  - Blazor WASM SPA with pages for items, item form, transactions, summary; service layer (HttpClient)

- Task 3 (Reporting & quality): Partially complete
  - Aggregate inventory summary endpoint implemented
  - Automated tests added (unit/integration style with InMemory)
  - Basic logging in API startup
  - README.md and this SOLUTION.md added
  - Remaining: record a short demo video and add additional production-grade logging/observability if desired

## How to run locally

1. Run the API

```bash
cd InventoryLedger.Api
dotnet run
```

By default the API listens on `http://localhost:5108` (check console output).

2. Run the Blazor client (in separate terminal)

```bash
cd InventoryLedger.Client
dotnet run
```

Open the URL shown in the client console (typically http://localhost:5142).

**Important:** The client is configured to connect to the API at `http://localhost:5108`. If your API runs on a different port, update the `BaseAddress` in `InventoryLedger.Client/Program.cs`.

3. Run tests

```bash
cd InventoryLedger.Api.Tests
dotnet test -v normal
```

## Next improvements (optional)

- Add integration tests using TestServer or a real SQLite/SQL Server instance
- Add more robust validation (FluentValidation)
- Add API versioning and better error models
- Add logging with structured context and centralized sink (Seq/ELK)
- Add role-based access control and authentication

## Contact / Notes

If you want, I can: add integration tests, create a hosted Blazor solution, add CI (GitHub Actions) to run tests and build artifacts, and produce the requested 5–10 minute demo video.
