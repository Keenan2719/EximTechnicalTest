# Solution Overview: Inventory Ledger

This document explains the design, key implementation choices, and trade-offs for the Inventory Ledger take-home assignment.

## Project Status

✅ **All requirements completed** - The project is fully functional with all backend API endpoints, Blazor WASM frontend, automated tests, and documentation complete.

## Architecture

### Backend: ASP.NET Core Minimal API (InventoryLedger.Api)
- Uses EF Core for persistence with SQLite (easily switchable to SQL Server)
- `AppDbContext` models two core entities: `Item` and `StockTransaction`
- Minimal API endpoints implemented in `Program.cs` for clarity and rapid development
- Automatic migrations applied on startup with seed data
- Structured logging throughout the application
- CORS configured for local cross-origin development
- Swagger/OpenAPI documentation available at `/swagger`

### Frontend: Blazor WebAssembly (InventoryLedger.Client)
- Standalone WASM application with clean separation from API
- Five main pages: Home, Items (browse/search), Item Form (create/edit), Transactions, and Summary
- `InventoryApiService` encapsulates all HTTP communication with the backend
- Bootstrap 5 for responsive, professional UI
- Real-time stock calculations and visual low-stock indicators
- Comprehensive error handling with user-friendly messages

### Tests: xUnit Project (InventoryLedger.Api.Tests)
- Uses EF Core InMemory provider for fast, isolated tests
- Validates core business logic: on-hand computation, inventory value calculations, low-stock detection
- Tests EF model metadata to ensure SKU uniqueness constraints
- Validates cascade delete behavior and referential integrity
- Tests pass successfully with comprehensive coverage of critical paths

## Key Design Decisions & Trade-offs

### 1. Minimal APIs vs Controllers
**Decision:** Minimal APIs for the entire backend

**Rationale:**
- Reduces boilerplate and ceremony, making the codebase easy to review
- Co-locates API surface with configuration, improving readability for this scope
- Faster development iteration for a take-home assignment

**Trade-off:** Less separation of concerns than controller-based architecture, but appropriate for this project size. For larger applications, I would consider controllers with service layers.

### 2. EF Core + SQLite
**Decision:** SQLite with Entity Framework Core

**Rationale:**
- Zero-configuration local development - no database server setup required
- Portable database file committed to repo for immediate testing
- Easy migration path to SQL Server by changing the connection string and provider

**Trade-off:** SQLite has limitations (e.g., DateTimeOffset ordering), which required client-side evaluation workarounds. Fixed by converting queries to use `.ToListAsync()` before LINQ ordering operations.

### 3. Blazor WASM Standalone Client
**Decision:** Standalone Blazor WebAssembly (not hosted)

**Rationale:**
- Mirrors real-world SPA + API architecture
- Clean separation allows independent deployment of frontend and backend
- API can be consumed by other clients (mobile apps, integrations, etc.)

**Trade-off:** Requires CORS configuration and running two processes locally. Mitigated with clear documentation and proper CORS setup.

### 4. In-Memory Testing Strategy
**Decision:** EF Core InMemory provider for unit tests

**Rationale:**
- Fast test execution with no external dependencies
- Perfect for validating business logic and model configurations
- Easy to set up and tear down test contexts

**Trade-off:** Doesn't replicate all SQL behaviors. For deeper integration testing, I would add SQLite in-memory or TestServer-based tests in a production scenario.

### 5. DTOs and Data Shaping
**Decision:** Use DTOs (Data Transfer Objects) for API responses

**Rationale:**
- Computed fields (OnHand, InventoryValue) calculated server-side
- Prevents over-fetching and exposure of internal domain structure
- Records used for concise, immutable data contracts

**Implementation:** `ItemDto` and inline record types in Program.cs for transaction and summary responses.

### 6. Error Handling & Validation
**Decision:** Server-side validation with meaningful HTTP status codes

**Rationale:**
- Input validation at API boundary (required fields, positive prices, SKU uniqueness)
- Proper HTTP status codes (400 BadRequest, 404 NotFound, 409 Conflict, 500 InternalServerError)
- Client displays user-friendly error messages

**Examples:**
- Duplicate SKU returns 409 Conflict
- Missing required fields return 400 BadRequest with details
- Invalid IDs return 404 NotFound

## Implementation Details

### Task 1: Data Model and Web API ✅ Complete

**Core Entities:**
- `Item`: Id, SKU (unique indexed), Name, UnitPrice, LowStockThreshold
- `StockTransaction`: Id, ItemId (FK), Quantity (signed int), Timestamp, Reference
- Relationship: One Item to Many StockTransactions with cascade delete

**Endpoints Implemented:**
- `GET /api/items?q={search}` - List all items with optional search by SKU/name
- `GET /api/items/{id}` - Get single item with current on-hand quantity
- `POST /api/items` - Create new item (validates SKU uniqueness)
- `PUT /api/items/{id}` - Update item
- `DELETE /api/items/{id}` - Delete item and cascade transactions
- `POST /api/items/{id}/transactions` - Record stock transaction
- `GET /api/items/{id}/transactions` - Get transaction history (newest first)
- `GET /api/inventory/summary?lowOnly={bool}` - Inventory summary with aggregates
- `GET /health` - Health check endpoint

**Database Features:**
- Automatic migrations applied on startup
- Seed data: 3 items with sample transactions
- SQLite with proper indexing and constraints

### Task 2: Blazor WebAssembly Client ✅ Complete

**Pages Implemented:**
1. **Home (/)** - Welcome page with navigation
2. **Items (/items)** - Browse, search, edit, delete items with current stock display
3. **Item Form (/item-form, /item-form/{id})** - Create and edit items with validation
4. **Transactions (/transactions/{id})** - Record stock movements and view history
5. **Summary (/summary)** - Dashboard with total value, units, and low-stock filtering

**Features:**
- Real-time stock calculations from transaction history
- Visual indicators for low-stock items (yellow highlighting)
- Comprehensive error handling with toast notifications
- Responsive Bootstrap 5 UI
- Clean service layer abstraction (`InventoryApiService`)

### Task 3: Reporting and Quality ✅ Complete

**Aggregate Queries:**
- Total inventory value across all items
- Total units on hand
- Low-stock item count and filtering
- Per-item on-hand quantity calculation from transaction sum
- Per-item inventory value (OnHand × UnitPrice)

**Automated Tests:**
- ✅ On-hand quantity computation from transactions
- ✅ Inventory value calculations
- ✅ Low-stock threshold detection
- ✅ SKU uniqueness constraint validation
- ✅ Cascade delete behavior
- All tests pass with comprehensive assertions

**Operational Features:**
- Structured logging for database operations
- Configuration via appsettings.json
- Environment-specific settings (Development/Production)
- Swagger documentation for API exploration
- Health check endpoint for monitoring

## Technical Challenges Solved

### 1. SQLite DateTimeOffset Limitations
**Problem:** SQLite doesn't support DateTimeOffset ordering in LINQ queries

**Solution:** Convert to list first, then order client-side:
```csharp
var transactions = await db.StockTransactions
    .Where(s => s.ItemId == id)
    .ToListAsync();
return Results.Ok(transactions.OrderByDescending(s => s.Timestamp));
```

### 2. Database Migration Pending Changes
**Problem:** Model changes weren't reflected in migrations

**Solution:** Created new migration to sync schema with domain model updates, ensuring clean startup without warnings.

### 3. CORS Configuration
**Problem:** Blazor WASM couldn't call API from different origin

**Solution:** Added permissive CORS policy for local development with proper AllowAnyOrigin/Header/Method configuration.

## How to Run Locally

### 1. Start the API Backend
```bash
cd InventoryLedger.Api
dotnet run
```
API runs on `http://localhost:5108` (default)

### 2. Start the Blazor Frontend
Open a **second terminal**:
```bash
cd InventoryLedger.Client
dotnet run
```
Client runs on `http://localhost:5142` (default)

**Note:** If ports differ, update `BaseAddress` in `InventoryLedger.Client/Program.cs`

### 3. Run Tests
```bash
cd InventoryLedger.Api.Tests
dotnet test -v normal
```

## Future Enhancements (If Extended)

While all requirements are met, potential production enhancements include:

- **Validation:** FluentValidation for complex validation rules
- **Authentication:** JWT-based authentication and authorization
- **Integration Tests:** TestServer-based tests with real SQLite
- **API Versioning:** Support for v1, v2, etc. with backward compatibility
- **Advanced Logging:** Structured logging with Serilog to Seq/ELK
- **Monitoring:** Application Insights or Prometheus metrics
- **CI/CD:** GitHub Actions for automated testing and deployment
- **Audit Trail:** Track who made changes and when
- **Pagination:** For large item/transaction lists
- **Bulk Operations:** Import/export CSV, bulk transaction recording

## Conclusion

This project demonstrates a complete full-stack .NET solution with:
- Clean architecture and separation of concerns
- Proper use of EF Core with relational modeling
- RESTful API design with validation and error handling
- Modern Blazor WebAssembly SPA
- Automated testing of business logic
- Production-ready patterns (logging, configuration, health checks)

All assignment requirements have been successfully implemented and the application is fully functional for operations staff to track inventory with real-time stock calculations, low-stock alerts, and comprehensive transaction history.
