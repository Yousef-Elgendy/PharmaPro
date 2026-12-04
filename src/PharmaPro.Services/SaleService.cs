using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Sale;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

/// <summary>
/// Handles POS sales with atomic DB transactions, FEFO (First-Expired, First-Out)
/// batch allocation, expired-batch blocking, and full sale voiding with stock restoration.
/// </summary>
public class SaleService : ISaleService
{
    private readonly AppDbContext _db;

    public SaleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<SaleResponseDto> Items, int TotalCount)> GetAllAsync(SaleQueryDto query)
    {
        var q = _db.Sales.AsNoTracking().AsQueryable();

        if (query.From.HasValue)
            q = q.Where(s => s.SaleDate >= query.From.Value);

        if (query.To.HasValue)
            q = q.Where(s => s.SaleDate <= query.To.Value);

        if (query.CashierId.HasValue)
            q = q.Where(s => s.ClerkUserId == query.CashierId.Value);

        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<SaleStatus>(query.Status.Trim(), true, out var parsedStatus))
        {
            q = q.Where(s => s.Status == parsedStatus);
        }

        var total = await q.CountAsync();
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await q
            .OrderByDescending(s => s.SaleDate)
            .ThenByDescending(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new SaleResponseDto
            {
                Id             = s.Id,
                SaleNumber     = s.SaleNumber,
                TotalAmount    = s.TotalAmount,
                DiscountAmount = s.DiscountAmount,
                PaymentMethod  = s.PaymentMethod.ToString(),
                Status         = s.Status.ToString(),
                Notes          = s.Notes,
                SaleDate       = s.SaleDate,
                CashierId      = s.ClerkUserId,
                CashierName    = s.Clerk.FullName,
                VoidedAt       = s.VoidedAt,
                VoidedByUserId = s.VoidedByUserId,
                VoidedByName   = s.VoidedBy != null ? s.VoidedBy.FullName : null,
                VoidReason     = s.VoidReason,
                Items          = s.Items.Select(i => new SaleItemResponseDto
                {
                    Id          = i.Id,
                    ProductId   = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU  = i.Product.SKU,
                    Quantity    = i.Quantity,
                    UnitPrice   = i.UnitPrice,
                    SubTotal    = i.SubTotal,
                    Batches     = i.BatchAllocations.Select(b => new SaleItemBatchResponseDto
                    {
                        BatchId       = b.BatchId,
                        BatchNumber   = b.Batch.BatchNumber,
                        ExpiryDate    = b.Batch.ExpiryDate,
                        QuantityTaken = b.QuantityTaken
                    }).ToList()
                }).ToList()
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<SaleResponseDto?> GetByIdAsync(int id)
    {
        return await _db.Sales
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SaleResponseDto
            {
                Id             = s.Id,
                SaleNumber     = s.SaleNumber,
                TotalAmount    = s.TotalAmount,
                DiscountAmount = s.DiscountAmount,
                PaymentMethod  = s.PaymentMethod.ToString(),
                Status         = s.Status.ToString(),
                Notes          = s.Notes,
                SaleDate       = s.SaleDate,
                CashierId      = s.ClerkUserId,
                CashierName    = s.Clerk.FullName,
                VoidedAt       = s.VoidedAt,
                VoidedByUserId = s.VoidedByUserId,
                VoidedByName   = s.VoidedBy != null ? s.VoidedBy.FullName : null,
                VoidReason     = s.VoidReason,
                Items          = s.Items.Select(i => new SaleItemResponseDto
                {
                    Id          = i.Id,
                    ProductId   = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU  = i.Product.SKU,
                    Quantity    = i.Quantity,
                    UnitPrice   = i.UnitPrice,
                    SubTotal    = i.SubTotal,
                    Batches     = i.BatchAllocations.Select(b => new SaleItemBatchResponseDto
                    {
                        BatchId       = b.BatchId,
                        BatchNumber   = b.Batch.BatchNumber,
                        ExpiryDate    = b.Batch.ExpiryDate,
                        QuantityTaken = b.QuantityTaken
                    }).ToList()
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<SaleResponseDto> CreateAsync(CreateSaleDto dto, int cashierUserId)
    {
        if (dto.Items is null || dto.Items.Count == 0)
            throw new ArgumentException("A sale must contain at least one item.");

        if (dto.DiscountAmount < 0)
            throw new ArgumentException("DiscountAmount cannot be negative.");

        foreach (var rawItem in dto.Items)
        {
            if (rawItem.Quantity <= 0)
                throw new ArgumentException($"Quantity must be greater than 0 for product {rawItem.ProductId}.");
        }

        // Merge duplicate ProductId lines cleanly
        var mergedLines = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var now = DateTime.UtcNow;
        int createdSaleId;

        await using (var tx = await _db.Database.BeginTransactionAsync())
        {
            try
            {
                var saleNumber = $"SALE-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

                var sale = new Sale
                {
                    SaleNumber     = saleNumber,
                    ClerkUserId    = cashierUserId,
                    PaymentMethod  = dto.PaymentMethod,
                    DiscountAmount = dto.DiscountAmount,
                    Status         = SaleStatus.Completed,
                    Notes          = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
                    SaleDate       = now,
                    TotalAmount    = 0
                };

                _db.Sales.Add(sale);
                await _db.SaveChangesAsync();
                createdSaleId = sale.Id;

                decimal grossTotal = 0;

                foreach (var line in mergedLines)
                {
                    var product = await _db.Products
                        .FirstOrDefaultAsync(p => p.Id == line.ProductId && p.IsActive);

                    if (product is null)
                        throw new KeyNotFoundException($"Active product {line.ProductId} not found.");

                    if (product.Price <= 0)
                        throw new InvalidOperationException($"Product '{product.Name}' has an invalid price.");

                    // Strictly FEFO: non-expired batches only, earliest expiry first
                    var eligibleBatches = await _db.StockBatches
                        .Where(b => b.ProductId == product.Id && b.ExpiryDate > now && b.QuantityRemaining > 0)
                        .OrderBy(b => b.ExpiryDate)
                        .ThenBy(b => b.Id)
                        .ToListAsync();

                    var totalAvailable = eligibleBatches.Sum(b => b.QuantityRemaining);
                    if (totalAvailable < line.Quantity)
                        throw new InvalidOperationException(
                            $"Insufficient non-expired stock for '{product.Name}' (SKU: {product.SKU}). " +
                            $"Requested: {line.Quantity}, Available: {totalAvailable}.");

                    var subTotal = line.Quantity * product.Price;
                    grossTotal += subTotal;

                    var saleItem = new SaleItem
                    {
                        SaleId    = sale.Id,
                        ProductId = product.Id,
                        Quantity  = line.Quantity,
                        UnitPrice = product.Price,
                        SubTotal  = subTotal
                    };

                    _db.SaleItems.Add(saleItem);
                    await _db.SaveChangesAsync();

                    var remainingToFulfill = line.Quantity;

                    foreach (var batch in eligibleBatches)
                    {
                        if (remainingToFulfill <= 0) break;

                        var take = Math.Min(remainingToFulfill, batch.QuantityRemaining);
                        batch.QuantityRemaining -= take;
                        remainingToFulfill -= take;

                        _db.SaleItemBatches.Add(new SaleItemBatch
                        {
                            SaleItemId    = saleItem.Id,
                            BatchId       = batch.Id,
                            QuantityTaken = take
                        });

                        await _db.SaveChangesAsync();

                        var totalAfter = await _db.StockBatches
                            .Where(b => b.ProductId == product.Id && b.ExpiryDate > now)
                            .SumAsync(b => b.QuantityRemaining);

                        _db.StockMovements.Add(new StockMovement
                        {
                            ProductId      = product.Id,
                            BatchId        = batch.Id,
                            UserId         = cashierUserId,
                            MovementType   = MovementType.Sale,
                            QuantityChange = -take,
                            QuantityAfter  = totalAfter,
                            Reference      = saleNumber,
                            MovedAt        = now
                        });

                        await _db.SaveChangesAsync();
                    }
                }

                if (dto.DiscountAmount > grossTotal)
                    throw new ArgumentException("DiscountAmount cannot exceed the gross total.");

                sale.TotalAmount = grossTotal - dto.DiscountAmount;
                await _db.SaveChangesAsync();

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        return (await GetByIdAsync(createdSaleId))!;
    }

    public async Task<SaleResponseDto?> VoidAsync(int saleId, VoidSaleDto dto, int adminUserId)
    {
        if (string.IsNullOrWhiteSpace(dto.VoidReason))
            throw new ArgumentException("VoidReason is required.");

        var now = DateTime.UtcNow;

        await using (var tx = await _db.Database.BeginTransactionAsync())
        {
            try
            {
                var sale = await _db.Sales
                    .Include(s => s.Items)
                        .ThenInclude(i => i.BatchAllocations)
                    .FirstOrDefaultAsync(s => s.Id == saleId);

                if (sale is null) return null;

                if (sale.Status == SaleStatus.Voided)
                    throw new InvalidOperationException($"Sale '{sale.SaleNumber}' is already voided.");

                sale.Status         = SaleStatus.Voided;
                sale.VoidedAt       = now;
                sale.VoidedByUserId = adminUserId;
                sale.VoidReason     = dto.VoidReason.Trim();

                foreach (var item in sale.Items)
                {
                    foreach (var alloc in item.BatchAllocations)
                    {
                        var batch = await _db.StockBatches.FindAsync(alloc.BatchId)
                            ?? throw new InvalidOperationException($"Batch {alloc.BatchId} not found.");

                        batch.QuantityRemaining += alloc.QuantityTaken;
                        await _db.SaveChangesAsync();

                        var totalAfter = await _db.StockBatches
                            .Where(b => b.ProductId == item.ProductId && b.ExpiryDate > now)
                            .SumAsync(b => b.QuantityRemaining);

                        _db.StockMovements.Add(new StockMovement
                        {
                            ProductId      = item.ProductId,
                            BatchId        = batch.Id,
                            UserId         = adminUserId,
                            MovementType   = MovementType.VoidReturn,
                            QuantityChange = alloc.QuantityTaken,
                            QuantityAfter  = totalAfter,
                            Reference      = $"VOID: {sale.VoidReason}",
                            MovedAt        = now
                        });

                        await _db.SaveChangesAsync();
                    }
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        return await GetByIdAsync(saleId);
    }
}
