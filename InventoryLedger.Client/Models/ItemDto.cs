namespace InventoryLedger.Client.Models;

public class ItemDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int LowStockThreshold { get; set; }
    public int OnHand { get; set; }
}

public class ItemCreateDto
{
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int LowStockThreshold { get; set; }
}

public class ItemUpdateDto
{
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int LowStockThreshold { get; set; }
}

public class TransactionDto
{
    public int Id { get; set; }
    public int QuantityChange { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string Reference { get; set; } = "";
}

public class TransactionCreateDto
{
    public int QuantityChange { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public string? Reference { get; set; }
}

public class InventoryRowDto
{
    public int ItemId { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public int OnHand { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal InventoryValue { get; set; }
    public bool IsLowStock { get; set; }
}

public class InventorySummaryDto
{
    public List<InventoryRowDto> Items { get; set; } = new();
    public int TotalUnits { get; set; }
    public decimal TotalValue { get; set; }
    public int LowStockCount { get; set; }
}

