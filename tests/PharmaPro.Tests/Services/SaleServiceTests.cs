using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Sale;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Services;
using PharmaPro.Tests.Helpers;

namespace PharmaPro.Tests.Services;

public class SaleServiceTests
{
    [Fact]
    public async Task CreateSale_FefoOrdering_AllocatesEarliestExpiryFirst_AcrossMultipleBatches()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var product = new Product { Name = "Amoxicillin", SKU = "AMX-1", Price = 40m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        // Add batches OUT OF expiry order to prove FEFO sorts by ExpiryDate ASC
        var latestBatch   = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-LATE",  50, DateTime.UtcNow.AddMonths(18));
        var earliestBatch = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-EARLY", 15, DateTime.UtcNow.AddMonths(2));
        var midBatch      = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-MID",   20, DateTime.UtcNow.AddMonths(6));

        var saleService = new SaleService(testDb.Context);

        // Request 30 units -> must consume all 15 from B-EARLY, then 15 from B-MID, leaving B-LATE untouched
        var receipt = await saleService.CreateAsync(new CreateSaleDto
        {
            PaymentMethod = PaymentMethod.Card,
            Items         = { new CreateSaleItemDto { ProductId = product.Id, Quantity = 30 } }
        }, clerk.Id);

        Assert.Equal(1200m, receipt.TotalAmount);
        Assert.Single(receipt.Items);

        var allocations = receipt.Items[0].Batches;
        Assert.Equal(2, allocations.Count);
        Assert.Equal("B-EARLY", allocations[0].BatchNumber);
        Assert.Equal(15, allocations[0].QuantityTaken);
        Assert.Equal("B-MID", allocations[1].BatchNumber);
        Assert.Equal(15, allocations[1].QuantityTaken);

        // Verify remaining quantities in DB
        Assert.Equal(0, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == earliestBatch.Id)).QuantityRemaining);
        Assert.Equal(5, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == midBatch.Id)).QuantityRemaining);
        Assert.Equal(50, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == latestBatch.Id)).QuantityRemaining);
    }

    [Fact]
    public async Task CreateSale_ExpiredBatchOnly_ThrowsAndNeverSellsExpiredStock()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var product = new Product { Name = "Expired Med", SKU = "EXP-1", Price = 25m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var expiredBatch = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-EXP", 100, DateTime.UtcNow.AddDays(-1));
        var saleService = new SaleService(testDb.Context);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            saleService.CreateAsync(new CreateSaleDto
            {
                Items = { new CreateSaleItemDto { ProductId = product.Id, Quantity = 1 } }
            }, clerk.Id));

        Assert.Contains("Insufficient non-expired stock", ex.Message);
        Assert.Equal(0, await testDb.Context.Sales.CountAsync());
        Assert.Equal(100, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == expiredBatch.Id)).QuantityRemaining);
    }

    [Fact]
    public async Task CreateSale_InsufficientNonExpiredStock_RollsBackEntireSale()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var p1 = new Product { Name = "Med 1", SKU = "M-1", Price = 10m, CategoryId = category.Id };
        var p2 = new Product { Name = "Med 2", SKU = "M-2", Price = 20m, CategoryId = category.Id };
        testDb.Context.Products.AddRange(p1, p2);
        await testDb.Context.SaveChangesAsync();

        var b1 = await testDb.AddBatchAsync(p1.Id, supplier.Id, stockMgr.Id, "B1", 50, DateTime.UtcNow.AddMonths(6));
        await testDb.AddBatchAsync(p2.Id, supplier.Id, stockMgr.Id, "B2-VALID", 5, DateTime.UtcNow.AddMonths(6));
        await testDb.AddBatchAsync(p2.Id, supplier.Id, stockMgr.Id, "B2-EXP", 20, DateTime.UtcNow.AddDays(-5));

        var saleService = new SaleService(testDb.Context);

        // Line 1 (p1 qty 10) is valid, Line 2 (p2 qty 6) exceeds non-expired stock (5) -> must roll back p1 too!
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            saleService.CreateAsync(new CreateSaleDto
            {
                Items =
                {
                    new CreateSaleItemDto { ProductId = p1.Id, Quantity = 10 },
                    new CreateSaleItemDto { ProductId = p2.Id, Quantity = 6 }
                }
            }, clerk.Id));

        Assert.Equal(0, await testDb.Context.Sales.CountAsync());
        Assert.Equal(50, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == b1.Id)).QuantityRemaining);
    }

    [Fact]
    public async Task CreateSale_EmptyItems_ThrowsArgumentException()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, _, _, _) = await testDb.SeedBasicsAsync();
        var saleService = new SaleService(testDb.Context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            saleService.CreateAsync(new CreateSaleDto { Items = new() }, clerk.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task CreateSale_NonPositiveQuantity_ThrowsArgumentException(int badQty)
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, _, category, _) = await testDb.SeedBasicsAsync();
        var product = new Product { Name = "Med", SKU = "M-QTY", Price = 10m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var saleService = new SaleService(testDb.Context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            saleService.CreateAsync(new CreateSaleDto
            {
                Items = { new CreateSaleItemDto { ProductId = product.Id, Quantity = badQty } }
            }, clerk.Id));
    }

    [Fact]
    public async Task CreateSale_InactiveProduct_ThrowsKeyNotFoundException()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var product = new Product { Name = "Retired Med", SKU = "RET-1", Price = 10m, IsActive = false, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();
        await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-RET", 10, DateTime.UtcNow.AddMonths(6));

        var saleService = new SaleService(testDb.Context);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            saleService.CreateAsync(new CreateSaleDto
            {
                Items = { new CreateSaleItemDto { ProductId = product.Id, Quantity = 1 } }
            }, clerk.Id));
    }

    [Fact]
    public async Task VoidSale_RestoresOriginalBatches_LogsVoidReturnMovements_AndBlocksDoubleVoid()
    {
        using var testDb = new SqliteTestDb();
        var (admin, clerk, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var product = new Product { Name = "Panadol", SKU = "PAN-V", Price = 20m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var b1 = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-1", 10, DateTime.UtcNow.AddMonths(3));
        var b2 = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-2", 20, DateTime.UtcNow.AddMonths(9));

        var saleService = new SaleService(testDb.Context);
        var sale = await saleService.CreateAsync(new CreateSaleDto
        {
            Items = { new CreateSaleItemDto { ProductId = product.Id, Quantity = 14 } }
        }, clerk.Id);

        // Confirm deducted: B-1 -> 0, B-2 -> 16
        Assert.Equal(0, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == b1.Id)).QuantityRemaining);
        Assert.Equal(16, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == b2.Id)).QuantityRemaining);

        // Void by Admin
        var voided = await saleService.VoidAsync(sale.Id, new VoidSaleDto { VoidReason = "Wrong item" }, admin.Id);
        Assert.NotNull(voided);
        Assert.Equal("Voided", voided!.Status);
        Assert.Equal("Wrong item", voided.VoidReason);
        Assert.Equal(admin.Id, voided.VoidedByUserId);
        Assert.NotNull(voided.VoidedAt);

        // Exact batch restoration: B-1 -> 10, B-2 -> 20
        Assert.Equal(10, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == b1.Id)).QuantityRemaining);
        Assert.Equal(20, (await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == b2.Id)).QuantityRemaining);

        // Verify VoidReturn movements
        var voidMovements = await testDb.Context.StockMovements
            .Where(m => m.MovementType == MovementType.VoidReturn)
            .OrderBy(m => m.BatchId)
            .ToListAsync();
        Assert.Equal(2, voidMovements.Count);
        Assert.Equal(10, voidMovements[0].QuantityChange);
        Assert.Equal(4, voidMovements[1].QuantityChange);
        Assert.All(voidMovements, m => Assert.Equal("VOID: Wrong item", m.Reference));

        // Double void must throw InvalidOperationException
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            saleService.VoidAsync(sale.Id, new VoidSaleDto { VoidReason = "Second attempt" }, admin.Id));
    }
}
