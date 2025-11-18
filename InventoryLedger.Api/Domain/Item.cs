namespace InventoryLedger.Api.Domain;

public class Item
{
    public int Id { get; set; }
    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public int LowStockThreshold { get; set; }
    public List<StockTransaction> Transactions { get; set; } = new();
}