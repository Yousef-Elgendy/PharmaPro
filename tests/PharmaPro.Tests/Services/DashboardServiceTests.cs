using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Services;
using PharmaPro.Tests.Helpers;

namespace PharmaPro.Tests.Services;

public class DashboardServiceTests
{
    [Fact]
    public async Task Summary_CountsOnlyNonExpiredBatches_AndExcludesVoidedSales()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var product = new Product
        {
            Name = "Amoxicillin 500mg",
            SKU = "AMX-DASH",
            Price = 10m,
            ReorderLevel = 20,
            CategoryId = category.Id
        };
        testDb.Context.Products.Add(product);
        await testDb.Context.SaveChangesAsync();

        await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "DASH-ACTIVE", 10,
            DateTime.UtcNow.AddDays(10), costPrice: 4m);
        await testDb.AddBatchAsync(product.Id, supplier.Id, stockMgr.Id, "DASH-EXPIRED", 7,
            DateTime.UtcNow.AddDays(-1), costPrice: 4m);

        var today = DateTime.UtcNow.Date.AddHours(9);
        testDb.Context.Sales.AddRange(
            NewSale("SALE-DASH-1", 100m, SaleStatus.Completed, clerk.Id, today),
            NewSale("SALE-DASH-2", 50m, SaleStatus.Completed, clerk.Id, today.AddHours(1)),
            NewSale("SALE-DASH-VOID", 500m, SaleStatus.Voided, clerk.Id, today.AddHours(2)));
        await testDb.Context.SaveChangesAsync();

        var service = new DashboardService(testDb.Context);
        var summary = await service.GetSummaryAsync(30);

        Assert.Equal(1, summary.TotalActiveProducts);
        Assert.Equal(10, summary.TotalAvailableUnits);
        Assert.Equal(40m, summary.EstimatedStockValue);
        Assert.Equal(1, summary.LowStockCount);
        Assert.Equal(1, summary.NearExpiryCount);
        Assert.Equal(1, summary.ExpiredWithStockCount);
        Assert.Equal(2, summary.TodaySalesCount);
        Assert.Equal(150m, summary.TodayRevenue);
        Assert.Equal(2, summary.TotalCompletedSalesCount);
        Assert.Equal(150m, summary.TotalCompletedRevenue);
    }

    [Fact]
    public async Task Alerts_ReturnLowStockAndNearExpiry_WithRemainingQuantityAndDays()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var lowProduct = new Product
        {
            Name = "Low Stock Med",
            SKU = "LOW-DASH",
            Price = 20m,
            ReorderLevel = 20,
            CategoryId = category.Id
        };
        var healthyProduct = new Product
        {
            Name = "Healthy Med",
            SKU = "OK-DASH",
            Price = 20m,
            ReorderLevel = 5,
            CategoryId = category.Id
        };
        testDb.Context.Products.AddRange(lowProduct, healthyProduct);
        await testDb.Context.SaveChangesAsync();

        await testDb.AddBatchAsync(lowProduct.Id, supplier.Id, stockMgr.Id, "LOW-ACTIVE", 5,
            DateTime.UtcNow.AddDays(10), costPrice: 8m);
        await testDb.AddBatchAsync(lowProduct.Id, supplier.Id, stockMgr.Id, "LOW-EXPIRED", 100,
            DateTime.UtcNow.AddDays(-1), costPrice: 8m);
        await testDb.AddBatchAsync(healthyProduct.Id, supplier.Id, stockMgr.Id, "OK-ACTIVE", 50,
            DateTime.UtcNow.AddDays(90), costPrice: 8m);

        var service = new DashboardService(testDb.Context);
        var alerts = await service.GetAlertsAsync(30);

        var low = Assert.Single(alerts.LowStockProducts);
        Assert.Equal(lowProduct.Id, low.ProductId);
        Assert.Equal(5, low.AvailableStock);
        Assert.Equal(20, low.ReorderLevel);

        var near = Assert.Single(alerts.NearExpiryBatches);
        Assert.Equal(lowProduct.Id, near.ProductId);
        Assert.Equal("LOW-ACTIVE", near.BatchNumber);
        Assert.Equal(5, near.QuantityRemaining);
        Assert.InRange(near.DaysRemaining, 9, 10);
    }

    [Fact]
    public async Task SalesTrend_ZeroFillsMissingDays_AndExcludesVoidedSales()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, _, _, _) = await testDb.SeedBasicsAsync();

        var today = DateTime.UtcNow.Date;
        testDb.Context.Sales.AddRange(
            NewSale("SALE-TREND-1", 60m, SaleStatus.Completed, clerk.Id, today.AddDays(-2).AddHours(10)),
            NewSale("SALE-TREND-2", 40m, SaleStatus.Completed, clerk.Id, today.AddHours(10)),
            NewSale("SALE-TREND-VOID", 999m, SaleStatus.Voided, clerk.Id, today.AddHours(11)));
        await testDb.Context.SaveChangesAsync();

        var service = new DashboardService(testDb.Context);
        var trend = (await service.GetSalesTrendAsync(3)).ToList();

        Assert.Equal(3, trend.Count);
        Assert.Equal(today.AddDays(-2).ToString("yyyy-MM-dd"), trend[0].Date);
        Assert.Equal(1, trend[0].SalesCount);
        Assert.Equal(60m, trend[0].Revenue);
        Assert.Equal(today.AddDays(-1).ToString("yyyy-MM-dd"), trend[1].Date);
        Assert.Equal(0, trend[1].SalesCount);
        Assert.Equal(0m, trend[1].Revenue);
        Assert.Equal(today.ToString("yyyy-MM-dd"), trend[2].Date);
        Assert.Equal(1, trend[2].SalesCount);
        Assert.Equal(40m, trend[2].Revenue);
    }

    [Fact]
    public async Task TopProducts_RankByQuantitySold_AndExcludeVoidedSales()
    {
        using var testDb = new SqliteTestDb();
        var (_, clerk, _, category, _) = await testDb.SeedBasicsAsync();

        var productA = new Product { Name = "Product A", SKU = "TOP-A", Price = 10m, CategoryId = category.Id };
        var productB = new Product { Name = "Product B", SKU = "TOP-B", Price = 50m, CategoryId = category.Id };
        testDb.Context.Products.AddRange(productA, productB);
        await testDb.Context.SaveChangesAsync();

        var today = DateTime.UtcNow.Date.AddHours(9);
        var completed = NewSale("SALE-TOP-1", 80m, SaleStatus.Completed, clerk.Id, today);
        var voided = NewSale("SALE-TOP-VOID", 1000m, SaleStatus.Voided, clerk.Id, today.AddHours(1));
        var old = NewSale("SALE-TOP-OLD", 500m, SaleStatus.Completed, clerk.Id, today.AddDays(-40));
        testDb.Context.Sales.AddRange(completed, voided, old);
        await testDb.Context.SaveChangesAsync();

        testDb.Context.SaleItems.AddRange(
            new SaleItem { SaleId = completed.Id, ProductId = productA.Id, Quantity = 3, UnitPrice = 10m, SubTotal = 30m },
            new SaleItem { SaleId = completed.Id, ProductId = productB.Id, Quantity = 1, UnitPrice = 50m, SubTotal = 50m },
            new SaleItem { SaleId = voided.Id, ProductId = productA.Id, Quantity = 100, UnitPrice = 10m, SubTotal = 1000m },
            new SaleItem { SaleId = old.Id, ProductId = productA.Id, Quantity = 50, UnitPrice = 10m, SubTotal = 500m });
        await testDb.Context.SaveChangesAsync();

        var service = new DashboardService(testDb.Context);
        var top = (await service.GetTopProductsAsync(30, 5)).ToList();

        Assert.Equal(2, top.Count);
        Assert.Equal(productA.Id, top[0].ProductId);
        Assert.Equal(3, top[0].QuantitySold);
        Assert.Equal(30m, top[0].Revenue);
        Assert.Equal(productB.Id, top[1].ProductId);
        Assert.Equal(1, top[1].QuantitySold);
        Assert.Equal(50m, top[1].Revenue);
    }

    private static Sale NewSale(string number, decimal total, SaleStatus status, int clerkId, DateTime saleDate) => new()
    {
        SaleNumber = number,
        TotalAmount = total,
        Status = status,
        ClerkUserId = clerkId,
        SaleDate = saleDate
    };
}
