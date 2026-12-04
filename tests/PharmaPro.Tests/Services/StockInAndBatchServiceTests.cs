using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Batch;
using PharmaPro.Core.DTOs.StockIn;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Services;
using PharmaPro.Tests.Helpers;

namespace PharmaPro.Tests.Services;

public class StockInAndBatchServiceTests
{
    [Fact]
    public async Task CreateStockIn_WithExpiredBatchLine_ThrowsAndRollsBackEntireTransaction()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var product = new Product
        {
            Name = "Brufen 400mg", SKU = "BRF-400", Price = 18m, CategoryId = category.Id
        };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var stockInService = new StockInService(testDb.Context);

        // First line is valid, second line is expired -> entire transaction must roll back
        await Assert.ThrowsAsync<ArgumentException>(() =>
            stockInService.CreateAsync(new CreateStockInDto
            {
                SupplierId      = supplier.Id,
                ReferenceNumber = "PO-ROLLBACK",
                Items =
                {
                    new CreateStockInItemDto
                    {
                        ProductId   = product.Id,
                        BatchNumber = "GOOD-BATCH",
                        ExpiryDate  = DateTime.UtcNow.AddMonths(12),
                        Quantity    = 20,
                        UnitCost    = 10m
                    },
                    new CreateStockInItemDto
                    {
                        ProductId   = product.Id,
                        BatchNumber = "EXPIRED-BATCH",
                        ExpiryDate  = DateTime.UtcNow.AddDays(-1),
                        Quantity    = 10,
                        UnitCost    = 10m
                    }
                }
            }, stockMgr.Id));

        Assert.Equal(0, await testDb.Context.StockInTransactions.CountAsync());
        Assert.Equal(0, await testDb.Context.StockBatches.CountAsync());
        Assert.Equal(0, await testDb.Context.StockMovements.CountAsync());
    }

    [Fact]
    public async Task AdjustBatch_EmptyReason_ThrowsArgumentException()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();
        var product = new Product { Name = "Med", SKU = "MED-1", Price = 10m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var batch = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-1", 20, DateTime.UtcNow.AddMonths(6));
        var batchService = new BatchService(testDb.Context, SqliteTestDb.CreateTestConfiguration());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            batchService.AdjustAsync(batch.Id, new AdjustBatchDto { QuantityDelta = -5, Reason = "   " }, stockMgr.Id));
    }

    [Fact]
    public async Task AdjustBatch_BelowZero_ThrowsInvalidOperationException_AndLeavesBatchUnchanged()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();
        var product = new Product { Name = "Med", SKU = "MED-2", Price = 10m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var batch = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-2", 10, DateTime.UtcNow.AddMonths(6));
        var batchService = new BatchService(testDb.Context, SqliteTestDb.CreateTestConfiguration());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            batchService.AdjustAsync(batch.Id, new AdjustBatchDto { QuantityDelta = -15, Reason = "Damaged" }, stockMgr.Id));

        var reloaded = await testDb.Context.StockBatches.AsNoTracking().FirstAsync(b => b.Id == batch.Id);
        Assert.Equal(10, reloaded.QuantityRemaining);
    }

    [Fact]
    public async Task AdjustBatch_ValidDelta_UpdatesQuantity_AndLogsSignedMovement()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();
        var product = new Product { Name = "Med", SKU = "MED-3", Price = 10m, CategoryId = category.Id };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        var batch = await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "B-3", 25, DateTime.UtcNow.AddMonths(6));
        var batchService = new BatchService(testDb.Context, SqliteTestDb.CreateTestConfiguration());

        var result = await batchService.AdjustAsync(
            batch.Id,
            new AdjustBatchDto { QuantityDelta = -7, Reason = "Broken vials" },
            stockMgr.Id);

        Assert.NotNull(result);
        Assert.Equal(18, result!.QuantityRemaining);

        var movement = await testDb.Context.StockMovements.FirstAsync(m => m.BatchId == batch.Id);
        Assert.Equal(MovementType.Adjustment, movement.MovementType);
        Assert.Equal(-7, movement.QuantityChange);
        Assert.Equal(18, movement.QuantityAfter);
        Assert.Equal("ADJ: Broken vials", movement.Reference);
    }
}
