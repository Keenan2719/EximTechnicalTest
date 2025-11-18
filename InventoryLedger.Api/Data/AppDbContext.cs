using InventoryLedger.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryLedger.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
{
    public DbSet<Item> Items => Set<Item>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Item>()
            .HasIndex(i => i.Sku)
            .IsUnique();

        b.Entity<Item>()
            .Property(i => i.UnitPrice)
            .HasColumnType("decimal(18,2)");

        b.Entity<StockTransaction>()
            .HasOne(t => t.Item)
            .WithMany(i => i.Transactions)
            .HasForeignKey(t => t.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}