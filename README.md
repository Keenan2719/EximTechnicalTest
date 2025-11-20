# Inventory Ledger

A lightweight inventory management system built with ASP.NET Core Web API and Blazor WebAssembly.

## Video Demo

A complete walkthrough video demonstrating the project's features, architecture, and design decisions is available.

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A modern web browser (Chrome, Firefox, Edge, etc.)

## Running the Application Locally

### 1. Start the API Backend

Open a terminal and navigate to the API project directory:

```bash
cd InventoryLedger.Api
dotnet run
```

The API will start on `http://localhost:5108` by default. You should see output indicating the server is running.

### 2. Start the Blazor WASM Frontend

Open a **second terminal** and navigate to the Client project directory:

```bash
cd InventoryLedger.Client
dotnet run
```

The Blazor WASM app will start on `http://localhost:5142` (or similar). Open this URL in your browser.

**Note:** The client is configured to call the API at `http://localhost:5108`. If your API runs on a different port, update the `BaseAddress` in `InventoryLedger.Client/Program.cs`.

## Features

### Data Model and Web API
- **Data Model**: Item and StockTransaction entities with EF Core and relational modeling
- **Database**: SQLite with automatic migrations and seed data
- **CRUD Operations**: Full item management (create, read, update, delete)
- **Stock Transactions**: Record and view inventory movements with transaction history
- **Inventory Summary**: Aggregate queries showing total value, units, and low-stock alerts
- **Validation**: Server-side input validation with meaningful HTTP responses
- **CORS Support**: Configured for cross-origin requests from the Blazor app

### Blazor WebAssembly Client
- **Items Management**: Browse, search (by SKU/name), create, edit, and delete inventory items
- **Stock Transactions**: Record stock movements (receipts/issues) with full transaction history
- **Inventory Summary Dashboard**: View total inventory value, units, and low-stock items with filtering
- **Error Handling**: User-friendly error messages for API failures
- **Responsive UI**: Bootstrap 5-based clean and usable design

### Testing and Quality
- **Automated Tests**: Business logic and API behavior tests included
- **Aggregate Queries**: Total inventory value, low-stock count, and per-item calculations
- **Logging**: Structured logging for database operations and errors
- **Configuration**: Environment-based settings with appsettings.json

## API Endpoints

### Items
- `GET /api/items` - List all items (optional query param: `?q=search`)
- `GET /api/items/{id}` - Get a specific item
- `POST /api/items` - Create a new item
- `PUT /api/items/{id}` - Update an item
- `DELETE /api/items/{id}` - Delete an item

### Transactions
- `GET /api/items/{id}/transactions` - Get transaction history for an item
- `POST /api/items/{id}/transactions` - Record a new transaction

### Inventory Summary
- `GET /api/inventory/summary?lowOnly={bool}` - Get inventory summary with aggregates

### Health Check
- `GET /health` - API health check endpoint

## Project Structure

```
InventoryLedger.sln
├── InventoryLedger.Api/          # ASP.NET Core Web API
│   ├── Data/                     # EF Core DbContext
│   ├── Domain/                   # Entity models (Item, StockTransaction)
│   ├── Migrations/               # EF Core migrations
│   └── Program.cs                # Minimal API endpoints and configuration
├── InventoryLedger.Api.Tests/    # Unit tests
│   └── InventoryBusinessLogicTests.cs
└── InventoryLedger.Client/       # Blazor WebAssembly
    ├── Models/                   # DTOs for API communication
    ├── Services/                 # API service layer
    ├── Pages/                    # Blazor pages/components
    └── Program.cs                # Client configuration
```

## Technology Stack

- **Backend**: ASP.NET Core 9.0 (Minimal APIs)
- **Database**: Entity Framework Core with SQLite
- **Frontend**: Blazor WebAssembly
- **Styling**: Bootstrap 5
- **Testing**: xUnit with FluentAssertions

## Implementation Highlights

### Backend Design
- **Minimal APIs**: Clean, focused endpoint definitions for rapid development
- **DTOs**: Separation between domain models and API contracts for maintainability
- **SQLite Compatibility**: Client-side evaluation for DateTimeOffset ordering to work around SQLite limitations
- **Automatic Migrations**: Database schema updates applied on startup for developer convenience

### Frontend Architecture
- **Service Layer**: `InventoryApiService` abstracts all HTTP communication
- **Component Separation**: Distinct pages for items, transactions, and summary views
- **Real-time Calculations**: Current on-hand quantities computed from transaction history
- **Visual Indicators**: Low-stock items highlighted for quick identification

### Data Integrity
- **Transactional Consistency**: Stock levels calculated from transaction ledger (source of truth)
- **Validation**: SKU uniqueness, required fields, and positive unit prices enforced
- **Referential Integrity**: Foreign key relationships maintained between Items and Transactions

## Development Notes

- Database migrations are applied automatically on startup
- Sample data (3 items with transactions) is seeded on first run
- Low stock items are highlighted in yellow when on-hand quantity is at or below the threshold
- All currency values are formatted according to local culture settings
- The API includes Swagger/OpenAPI documentation available at `/swagger`
