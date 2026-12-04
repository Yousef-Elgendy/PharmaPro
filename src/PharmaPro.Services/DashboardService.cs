using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Dashboard;
using PharmaPro.Core.Enums;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

/// <summary>
/// Read-only analytics for the operations dashboard.
///
/// Business rules enforced here:
///   1. Available stock only ever includes non-expired batches with remaining quantity.
///   2. Revenue, sale counts, and top-product rankings only include Completed sales;
///      Voided sales are always excluded.
/// </summary>
public class DashboardService : IDashboardService
{
    private const int MaxWindowDays = 365;
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(int expiryDays)
    {
        var days = Math.Clamp(expiryDays, 1, MaxWindowDays);
        var now = DateTime.UtcNow;
        var todayStart = now.Date;
        var tomorrowStart = todayStart.AddDays(1);
        var nearThreshold = now.AddDays(days);

        var totalActiveProducts = await _db.Products.CountAsync(p => p.IsActive);

        // Rule 1: only non-expired, non-empty batches count as available inventory.
        var activeBatches = await _db.StockBatches
            .AsNoTracking()
            .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
            .Select(b => new { b.QuantityRemaining, b.CostPrice, b.ExpiryDate })
            .ToListAsync();

        var totalAvailableUnits = activeBatches.Sum(b => b.QuantityRemaining);
        var estimatedStockValue = activeBatches.Sum(b => b.QuantityRemaining * b.CostPrice);
        var nearExpiryCount = activeBatches.Count(b => b.ExpiryDate <= nearThreshold);

        var expiredWithStockCount = await _db.StockBatches
            .CountAsync(b => b.ExpiryDate <= now && b.QuantityRemaining > 0);

        var lowStockCount = await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => new
            {
                p.ReorderLevel,
                Available = p.StockBatches
                    .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                    .Sum(b => (int?)b.QuantityRemaining) ?? 0
            })
            .CountAsync(x => x.Available <= x.ReorderLevel);

        // Rule 2: only Completed sales contribute to counts or revenue.
        var completedSales = await _db.Sales
            .AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed)
            .Select(s => new { s.SaleDate, s.TotalAmount })
            .ToListAsync();

        var todaySales = completedSales
            .Where(s => s.SaleDate >= todayStart && s.SaleDate < tomorrowStart)
            .ToList();

        return new DashboardSummaryDto
        {
            TotalActiveProducts      = totalActiveProducts,
            TotalAvailableUnits      = totalAvailableUnits,
            EstimatedStockValue      = estimatedStockValue,
            LowStockCount            = lowStockCount,
            NearExpiryCount          = nearExpiryCount,
            ExpiredWithStockCount    = expiredWithStockCount,
            TodaySalesCount          = todaySales.Count,
            TodayRevenue             = todaySales.Sum(s => s.TotalAmount),
            TotalCompletedSalesCount = completedSales.Count,
            TotalCompletedRevenue    = completedSales.Sum(s => s.TotalAmount)
        };
    }

    public async Task<DashboardAlertsDto> GetAlertsAsync(int expiryDays)
    {
        var days = Math.Clamp(expiryDays, 1, MaxWindowDays);
        var now = DateTime.UtcNow;
        var nearThreshold = now.AddDays(days);

        var lowStockProducts = await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => new LowStockAlertItemDto
            {
                ProductId      = p.Id,
                ProductName    = p.Name,
                SKU            = p.SKU,
                ReorderLevel   = p.ReorderLevel,
                AvailableStock = p.StockBatches
                    .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                    .Sum(b => (int?)b.QuantityRemaining) ?? 0
            })
            .Where(x => x.AvailableStock <= x.ReorderLevel)
            .OrderBy(x => x.AvailableStock)
            .ThenBy(x => x.ProductName)
            .ToListAsync();

        var nearBatchesRaw = await _db.StockBatches
            .AsNoTracking()
            .Where(b => b.QuantityRemaining > 0 && b.ExpiryDate > now && b.ExpiryDate <= nearThreshold)
            .OrderBy(b => b.ExpiryDate)
            .ThenBy(b => b.Id)
            .Select(b => new
            {
                b.Id,
                b.BatchNumber,
                b.ProductId,
                ProductName = b.Product.Name,
                b.ExpiryDate,
                b.QuantityRemaining
            })
            .ToListAsync();

        var nearExpiryBatches = nearBatchesRaw.Select(b => new NearExpiryAlertItemDto
        {
            BatchId           = b.Id,
            BatchNumber       = b.BatchNumber,
            ProductId         = b.ProductId,
            ProductName       = b.ProductName,
            ExpiryDate        = b.ExpiryDate,
            DaysRemaining     = Math.Max(0, (int)Math.Ceiling((b.ExpiryDate - now).TotalDays)),
            QuantityRemaining = b.QuantityRemaining
        }).ToList();

        return new DashboardAlertsDto
        {
            LowStockProducts  = lowStockProducts,
            NearExpiryBatches = nearExpiryBatches
        };
    }

    public async Task<IEnumerable<SalesTrendPointDto>> GetSalesTrendAsync(int days)
    {
        var window = Math.Clamp(days, 1, MaxWindowDays);
        var today = DateTime.UtcNow.Date;
        var startDate = today.AddDays(-(window - 1));
        var endExclusive = today.AddDays(1);

        var sales = await _db.Sales
            .AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed
                        && s.SaleDate >= startDate
                        && s.SaleDate < endExclusive)
            .Select(s => new { s.SaleDate, s.TotalAmount })
            .ToListAsync();

        var grouped = sales
            .GroupBy(s => s.SaleDate.Date)
            .ToDictionary(g => g.Key, g => new { Count = g.Count(), Revenue = g.Sum(x => x.TotalAmount) });

        var points = new List<SalesTrendPointDto>(window);
        for (var i = 0; i < window; i++)
        {
            var day = startDate.AddDays(i);
            grouped.TryGetValue(day, out var data);
            points.Add(new SalesTrendPointDto
            {
                Date       = day.ToString("yyyy-MM-dd"),
                SalesCount = data?.Count ?? 0,
                Revenue    = data?.Revenue ?? 0m
            });
        }

        return points;
    }

    public async Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int days, int limit)
    {
        var window = Math.Clamp(days, 1, MaxWindowDays);
        var max = Math.Clamp(limit, 1, 50);
        var today = DateTime.UtcNow.Date;
        var startDate = today.AddDays(-(window - 1));
        var endExclusive = today.AddDays(1);

        var lines = await _db.SaleItems
            .AsNoTracking()
            .Where(i => i.Sale.Status == SaleStatus.Completed
                        && i.Sale.SaleDate >= startDate
                        && i.Sale.SaleDate < endExclusive)
            .Select(i => new
            {
                i.ProductId,
                ProductName = i.Product.Name,
                ProductSKU  = i.Product.SKU,
                i.Quantity,
                i.SubTotal
            })
            .ToListAsync();

        return lines
            .GroupBy(x => new { x.ProductId, x.ProductName, x.ProductSKU })
            .Select(g => new TopProductDto
            {
                ProductId    = g.Key.ProductId,
                ProductName  = g.Key.ProductName,
                SKU          = g.Key.ProductSKU,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue      = g.Sum(x => x.SubTotal)
            })
            .OrderByDescending(x => x.QuantitySold)
            .ThenByDescending(x => x.Revenue)
            .ThenBy(x => x.ProductName)
            .Take(max)
            .ToList();
    }
}
