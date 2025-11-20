using InventoryLedger.Api.Data;
using InventoryLedger.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Adding EF Core + SQLite Context
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=inventory.db"));

// CORS for local dev and testing
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        logger.LogInformation("Applying database migrations...");
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();

        logger.LogInformation("Seeding database if empty...");
        Seed(db);

        logger.LogInformation("Database migration/seed completed.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw;
    }
}

// -------- Items ----------
app.MapGet("/api/items", async (AppDbContext db, string? q) =>
{
    var query = db.Items.Include(i => i.Transactions).AsQueryable();
    if (!string.IsNullOrWhiteSpace(q))
        query = query.Where(i => i.Sku.Contains(q) || i.Name.Contains(q));

    var items = await query
        .OrderBy(i => i.Sku)
        .Select(i => new ItemDto(
            i.Id, 
            i.Sku, 
            i.Name, 
            i.UnitPrice, 
            i.LowStockThreshold,
            i.Transactions.Sum(t => (int?)t.QuantityChange) ?? 0
        ))
        .ToListAsync();

    return Results.Ok(items);
});

app.MapGet("/api/items/{id:int}", async (AppDbContext db, int id) =>
{
    var item = await db.Items.Include(i => i.Transactions)
        .Where(i => i.Id == id)
        .Select(i => new ItemDto(
            i.Id, 
            i.Sku, 
            i.Name, 
            i.UnitPrice, 
            i.LowStockThreshold,
            i.Transactions.Sum(t => (int?)t.QuantityChange) ?? 0
        ))
        .FirstOrDefaultAsync();

    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPost("/api/items", async (AppDbContext db, ItemCreate dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Sku) || string.IsNullOrWhiteSpace(dto.Name) || dto.UnitPrice < 0)
        return Results.BadRequest("Invalid item properties.");

    var exists = await db.Items.AnyAsync(i => i.Sku == dto.Sku);
    if (exists) return Results.Conflict($"SKU '{dto.Sku}' already exists.");

    var item = new Item
    {
        Sku = dto.Sku.Trim(),
        Name = dto.Name.Trim(),
        UnitPrice = dto.UnitPrice,
        LowStockThreshold = dto.LowStockThreshold
    };
    db.Items.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/api/items/{item.Id}", new { item.Id });
});

app.MapPut("/api/items/{id:int}", async (AppDbContext db, int id, ItemUpdate dto) =>
{
    var item = await db.Items.FindAsync(id);
    if (item is null) return Results.NotFound();

    if (string.IsNullOrWhiteSpace(dto.Sku) || string.IsNullOrWhiteSpace(dto.Name) || dto.UnitPrice < 0)
        return Results.BadRequest("Invalid item properties.");

    var skuTaken = await db.Items.AnyAsync(i => i.Sku == dto.Sku && i.Id != id);
    if (skuTaken) return Results.Conflict($"SKU '{dto.Sku}' already exists.");

    item.Sku = dto.Sku.Trim();
    item.Name = dto.Name.Trim();
    item.UnitPrice = dto.UnitPrice;
    item.LowStockThreshold = dto.LowStockThreshold;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/items/{id:int}", async (AppDbContext db, int id) =>
{
    var item = await db.Items.FindAsync(id);
    if (item is null) return Results.NotFound();
    db.Items.Remove(item);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// -------- Transactions ----------
app.MapPost("/api/items/{id:int}/transactions", async (AppDbContext db, int id, TransactionCreate dto) =>
{
    if (dto.QuantityChange == 0) return Results.BadRequest("QuantityChange cannot be 0.");
    var itemExists = await db.Items.AnyAsync(i => i.Id == id);
    if (!itemExists) return Results.NotFound();

    var tx = new StockTransaction
    {
        ItemId = id,
        QuantityChange = dto.QuantityChange,
        Timestamp = dto.Timestamp ?? DateTimeOffset.UtcNow,
        Reference = dto.Reference ?? ""
    };
    db.StockTransactions.Add(tx);
    await db.SaveChangesAsync();
    return Results.Created($"/api/items/{id}/transactions/{tx.Id}", new { tx.Id });
});

app.MapGet("/api/items/{id:int}/transactions", async (AppDbContext db, int id) =>
{
    var itemExists = await db.Items.AnyAsync(i => i.Id == id);
    if (!itemExists) return Results.NotFound();

    var txs = await db.StockTransactions
        .Where(t => t.ItemId == id)
        .ToListAsync();

    var sorted = txs
        .OrderByDescending(t => t.Timestamp)
        .Select(t => new TransactionDto(t.Id, t.QuantityChange, t.Timestamp, t.Reference))
        .ToList();

    return Results.Ok(sorted);
});

// -------- Inventory summary----------
app.MapGet("/api/inventory/summary", async (AppDbContext db, bool lowOnly) =>
{
    var rows = await db.Items
        .Select(i => new
        {
            i.Id, i.Sku, i.Name, i.UnitPrice, i.LowStockThreshold,
            OnHand = i.Transactions.Sum(t => (int?)t.QuantityChange) ?? 0
        })
        .ToListAsync();

    var mapped = rows.Select(r => new InventoryRowDto(
        r.Id, r.Sku, r.Name, r.OnHand, r.UnitPrice, r.UnitPrice * r.OnHand, r.OnHand <= r.LowStockThreshold
    )).ToList();

    if (lowOnly) mapped = mapped.Where(m => m.IsLowStock).ToList();

    var totalUnits = mapped.Sum(m => m.OnHand);
    var totalValue = mapped.Sum(m => m.InventoryValue);
    var lowCount = mapped.Count(m => m.IsLowStock);

    return Results.Ok(new InventorySummaryDto(mapped, totalUnits, totalValue, lowCount));
});

app.MapGet("/health", () => "ok");

app.Run();

// -------- Seed ----------
static void Seed(AppDbContext db)
{
    if (db.Items.Any()) return;

    var items = new[]
    {
        new Item { Sku = "SKU-100", Name = "Widget A", UnitPrice = 12.50m, LowStockThreshold = 10 },
        new Item { Sku = "SKU-200", Name = "Widget B", UnitPrice = 7.99m,  LowStockThreshold = 5  },
        new Item { Sku = "SKU-300", Name = "Widget C", UnitPrice = 3.25m,  LowStockThreshold = 15 },
    };
    db.Items.AddRange(items);
    db.SaveChanges();

    db.StockTransactions.AddRange(
        new StockTransaction { ItemId = items[0].Id, QuantityChange = 50, Timestamp = DateTimeOffset.UtcNow.AddDays(-5), Reference = "Initial" },
        new StockTransaction { ItemId = items[0].Id, QuantityChange = -5, Timestamp = DateTimeOffset.UtcNow.AddDays(-1), Reference = "Issue" },
        new StockTransaction { ItemId = items[1].Id, QuantityChange = 20, Timestamp = DateTimeOffset.UtcNow.AddDays(-3), Reference = "Initial" },
        new StockTransaction { ItemId = items[2].Id, QuantityChange = 10, Timestamp = DateTimeOffset.UtcNow.AddDays(-2), Reference = "Initial" }
    );
    db.SaveChanges();
}

// -------- DTOs----------
record ItemDto(int Id, string Sku, string Name, decimal UnitPrice, int LowStockThreshold, int OnHand);
record ItemCreate(string Sku, string Name, decimal UnitPrice, int LowStockThreshold);
record ItemUpdate(string Sku, string Name, decimal UnitPrice, int LowStockThreshold);
record TransactionCreate(int QuantityChange, DateTimeOffset? Timestamp, string? Reference);
record TransactionDto(int Id, int QuantityChange, DateTimeOffset Timestamp, string Reference);
record InventoryRowDto(int ItemId, string Sku, string Name, int OnHand, decimal UnitPrice, decimal InventoryValue, bool IsLowStock);
record InventorySummaryDto(List<InventoryRowDto> Items, int TotalUnits, decimal TotalValue, int LowStockCount);
