namespace InventoryLedger.Api.Domain;

public class StockTransaction
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public Item Item { get; set; } = default!;
    public int QuantityChange { get; set; }             // + or –
    public DateTimeOffset Timestamp { get; set; }
    public string Reference { get; set; } = "";
}