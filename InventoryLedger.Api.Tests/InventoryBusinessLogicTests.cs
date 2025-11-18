using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using InventoryLedger.Api.Data;
using InventoryLedger.Api.Domain;
using Xunit;

namespace InventoryLedger.Api.Tests
{
    public class InventoryBusinessLogicTests
    {
        private AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void OnHandQuantity_ShouldBeZero_WhenNoTransactions()
        {
            using var context = CreateInMemoryContext();
            var item = new Item
            {
                Sku = "TEST-001",
                Name = "Test Item",
                UnitPrice = 10.00m,
                LowStockThreshold = 5
            };
            context.Items.Add(item);
            context.SaveChanges();

            var onHand = context.StockTransactions
                .Where(t => t.ItemId == item.Id)
                .Sum(t => (int?)t.QuantityChange) ?? 0;

            Assert.Equal(0, onHand);
        }

        [Fact]
        public void OnHandQuantity_ShouldReflectSumOfAllTransactions()
        {
            using var context = CreateInMemoryContext();
            var item = new Item
            {
                Sku = "TEST-002",
                Name = "Test Item 2",
                UnitPrice = 15.00m,
                LowStockThreshold = 10
            };
            context.Items.Add(item);
            context.SaveChanges();

            context.StockTransactions.AddRange(
                new StockTransaction { ItemId = item.Id, QuantityChange = 50, Timestamp = DateTimeOffset.UtcNow, Reference = "Initial Receipt" },
                new StockTransaction { ItemId = item.Id, QuantityChange = 20, Timestamp = DateTimeOffset.UtcNow, Reference = "Additional Receipt" },
                new StockTransaction { ItemId = item.Id, QuantityChange = -15, Timestamp = DateTimeOffset.UtcNow, Reference = "Issue" },
                new StockTransaction { ItemId = item.Id, QuantityChange = -5, Timestamp = DateTimeOffset.UtcNow, Reference = "Adjustment" }
            );
            context.SaveChanges();

            var onHand = context.StockTransactions
                .Where(t => t.ItemId == item.Id)
                .Sum(t => (int?)t.QuantityChange) ?? 0;

            Assert.Equal(50, onHand); // 50 + 20 - 15 - 5 = 50
        }

        [Fact]
        public void OnHandQuantity_CanBeNegative_WhenIssuesExceedReceipts()
        {
            using var context = CreateInMemoryContext();
            var item = new Item
            {
                Sku = "TEST-003",
                Name = "Test Item 3",
                UnitPrice = 20.00m,
                LowStockThreshold = 5
            };
            context.Items.Add(item);
            context.SaveChanges();

            context.StockTransactions.AddRange(
                new StockTransaction { ItemId = item.Id, QuantityChange = 10, Timestamp = DateTimeOffset.UtcNow, Reference = "Receipt" },
                new StockTransaction { ItemId = item.Id, QuantityChange = -25, Timestamp = DateTimeOffset.UtcNow, Reference = "Large Issue" }
            );
            context.SaveChanges();

            var onHand = context.StockTransactions
                .Where(t => t.ItemId == item.Id)
                .Sum(t => (int?)t.QuantityChange) ?? 0;

            Assert.Equal(-15, onHand);
        }

        [Fact]
        public void InventoryValue_ShouldBeCalculatedCorrectly()
        {
            using var context = CreateInMemoryContext();
            var item = new Item
            {
                Sku = "TEST-004",
                Name = "Test Item 4",
                UnitPrice = 12.50m,
                LowStockThreshold = 10
            };
            context.Items.Add(item);
            context.SaveChanges();

            context.StockTransactions.Add(
                new StockTransaction { ItemId = item.Id, QuantityChange = 100, Timestamp = DateTimeOffset.UtcNow, Reference = "Receipt" }
            );
            context.SaveChanges();

            var onHand = context.StockTransactions
                .Where(t => t.ItemId == item.Id)
                .Sum(t => (int?)t.QuantityChange) ?? 0;
            var inventoryValue = onHand * item.UnitPrice;

            Assert.Equal(100, onHand);
            Assert.Equal(1250.00m, inventoryValue);
        }

        [Fact]
        public void LowStock_ShouldBeDetected_WhenOnHandEqualsOrBelowThreshold()
        {
            using var context = CreateInMemoryContext();
            var item = new Item
            {
                Sku = "TEST-005",
                Name = "Test Item 5",
                UnitPrice = 5.00m,
                LowStockThreshold = 15
            };
            context.Items.Add(item);
            context.SaveChanges();

            context.StockTransactions.Add(
                new StockTransaction { ItemId = item.Id, QuantityChange = 15, Timestamp = DateTimeOffset.UtcNow, Reference = "Receipt" }
            );
            context.SaveChanges();

            var onHand = context.StockTransactions
                .Where(t => t.ItemId == item.Id)
                .Sum(t => (int?)t.QuantityChange) ?? 0;
            var isLowStock = onHand <= item.LowStockThreshold;

            Assert.True(isLowStock);
            Assert.Equal(15, onHand);
        }

        [Fact]
        public void SkuUniqueness_ShouldBeConfiguredInModel()
        {
            using var context = CreateInMemoryContext();

            var itemEntity = context.Model.FindEntityType(typeof(Item));
            var skuIndex = itemEntity.GetIndexes().FirstOrDefault(ix => ix.Properties.Any(p => p.Name == nameof(Item.Sku)));

            Assert.NotNull(skuIndex);
            Assert.True(skuIndex.IsUnique, "Expected SKU index to be configured as unique in the model.");
        }

        [Fact]
        public void CascadeDelete_ShouldDeleteTransactions_WhenItemDeleted()
        {
            using var context = CreateInMemoryContext();
            var item = new Item
            {
                Sku = "DELETE-TEST",
                Name = "Delete Test Item",
                UnitPrice = 10m,
                LowStockThreshold = 5
            };
            context.Items.Add(item);
            context.SaveChanges();

            context.StockTransactions.AddRange(
                new StockTransaction { ItemId = item.Id, QuantityChange = 50, Timestamp = DateTimeOffset.UtcNow, Reference = "Receipt 1" },
                new StockTransaction { ItemId = item.Id, QuantityChange = 30, Timestamp = DateTimeOffset.UtcNow, Reference = "Receipt 2" }
            );
            context.SaveChanges();

            var itemId = item.Id;
            var initialTransactionCount = context.StockTransactions.Count(t => t.ItemId == itemId);

            context.Items.Remove(item);
            context.SaveChanges();

            Assert.Equal(2, initialTransactionCount);
            Assert.Equal(0, context.StockTransactions.Count(t => t.ItemId == itemId));
        }
    }
}
