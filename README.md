# Inventory Ledger

A lightweight inventory management system built with ASP.NET Core Web API and Blazor WebAssembly.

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

### Task 1: API Backend ✅
- **Data Model**: Item and StockTransaction entities with EF Core
- **Database**: SQLite with automatic migrations
- **CRUD Operations**: Full item management (create, read, update, delete)
- **Stock Transactions**: Record and view inventory movements
- **Inventory Summary**: Aggregate queries showing total value, units, and low-stock alerts
- **Validation**: Server-side input validation with meaningful HTTP responses
- **Seed Data**: Pre-populated sample items and transactions

### Task 2: Blazor WASM Client ✅
- **Items Page**: Browse, search, create, edit, and delete inventory items
- **Transaction Page**: Record stock movements (receipts/issues) with history
- **Summary Dashboard**: View inventory metrics with low-stock filtering
- **Error Handling**: User-friendly error messages for API failures
- **Clean UI**: Bootstrap-based responsive design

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
│   └── Program.cs                # API endpoints and configuration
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

## Development Notes

- The API uses CORS to allow cross-origin requests from the Blazor app
- Database migrations are applied automatically on startup
- Sample data is seeded on first run
- Low stock items are highlighted in yellow in the UI
- All currency values are formatted according to local culture settings

## Next Steps (Task 3)

- [ ] Add automated tests (unit/integration)
- [ ] Add logging infrastructure
- [ ] Create SOLUTION.md with architecture details
- [ ] Record video walkthrough
