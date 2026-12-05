using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.StockIn;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

/// <summary>
/// Handles receiving stock deliveries from suppliers inside a database transaction.
/// Creates StockInTransaction → StockBatch → StockInItem → StockMovement atomically.
/// </summary>
public class StockInService : IStockInService
{
    private readonly AppDbContext _db;

    public StockInService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<StockInResponseDto> Items, int TotalCount)> GetAllAsync(StockInQueryDto query)
    {
        var q = _db.StockInTransactions.AsNoTracking().AsQueryable();

        if (query.SupplierId.HasValue)
            q = q.Where(t => t.SupplierId == query.SupplierId.Value);

        if (query.From.HasValue)
            q = q.Where(t => t.TransactionDate >= query.From.Value);

        if (query.To.HasValue)
            q = q.Where(t => t.TransactionDate <= query.To.Value);

        var total = await q.CountAsync();
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await q
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new StockInResponseDto
            {
                Id               = t.Id,
                ReferenceNumber  = t.ReferenceNumber,
                Notes            = t.Notes,
                TransactionDate  = t.TransactionDate,
                SupplierId       = t.SupplierId,
                SupplierName     = t.Supplier.Name,
                RecordedByUserId = t.RecordedByUserId,
                RecordedByName   = t.RecordedBy.FullName,
                Items            = t.Items.Select(i => new StockInItemResponseDto
                {
                    Id          = i.Id,
                    ProductId   = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU  = i.Product.SKU,
                    BatchId     = i.BatchId,
                    BatchNumber = i.Batch.BatchNumber,
                    ExpiryDate  = i.Batch.ExpiryDate,
                    Quantity    = i.Quantity,
                    UnitCost    = i.CostPrice,
                    LineTotal   = i.Quantity * i.CostPrice
                }).ToList()
            })
            .ToListAsync();

        // Compute TotalCost in memory to avoid SQLite decimal Sum translation limitations
        foreach (var item in items)
            item.TotalCost = item.Items.Sum(i => i.LineTotal);

        return (items, total);
    }

    public async Task<StockInResponseDto?> GetByIdAsync(int id)
    {
        var item = await _db.StockInTransactions
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new StockInResponseDto
            {
                Id               = t.Id,
                ReferenceNumber  = t.ReferenceNumber,
                Notes            = t.Notes,
                TransactionDate  = t.TransactionDate,
                SupplierId       = t.SupplierId,
                SupplierName     = t.Supplier.Name,
                RecordedByUserId = t.RecordedByUserId,
                RecordedByName   = t.RecordedBy.FullName,
                Items            = t.Items.Select(i => new StockInItemResponseDto
                {
                    Id          = i.Id,
                    ProductId   = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU  = i.Product.SKU,
                    BatchId     = i.BatchId,
                    BatchNumber = i.Batch.BatchNumber,
                    ExpiryDate  = i.Batch.ExpiryDate,
                    Quantity    = i.Quantity,
                    UnitCost    = i.CostPrice,
                    LineTotal   = i.Quantity * i.CostPrice
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (item is not null)
            item.TotalCost = item.Items.Sum(i => i.LineTotal);

        return item;
    }

    public async Task<StockInResponseDto> CreateAsync(CreateStockInDto dto, int userId)
    {
        if (dto.Items is null || dto.Items.Count == 0)
            throw new ArgumentException("At least one batch line item is required.");

        var now = DateTime.UtcNow;
        int createdHeaderId;

        await using (var tx = await _db.Database.BeginTransactionAsync())
        {
            try
            {
                var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == dto.SupplierId && s.IsActive);
                if (supplier is null)
                    throw new KeyNotFoundException($"Active supplier {dto.SupplierId} not found.");

                var header = new StockInTransaction
                {
                    SupplierId       = dto.SupplierId,
                    RecordedByUserId = userId,
                    ReferenceNumber  = string.IsNullOrWhiteSpace(dto.ReferenceNumber) ? null : dto.ReferenceNumber.Trim(),
                    Notes            = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
                    TransactionDate  = now
                };

                _db.StockInTransactions.Add(header);
                await _db.SaveChangesAsync();
                createdHeaderId = header.Id;

                foreach (var line in dto.Items)
                {
                    if (string.IsNullOrWhiteSpace(line.BatchNumber))
                        throw new ArgumentException("BatchNumber is required for every line item.");

                    if (line.ExpiryDate <= now)
                        throw new ArgumentException(
                            $"Batch '{line.BatchNumber}' is already expired (ExpiryDate must be in the future).");

                    if (line.Quantity <= 0)
                        throw new ArgumentException($"Quantity must be greater than 0 for batch '{line.BatchNumber}'.");

                    if (line.UnitCost <= 0)
                        throw new ArgumentException($"UnitCost must be greater than 0 for batch '{line.BatchNumber}'.");

                    var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == line.ProductId && p.IsActive);
                    if (product is null)
                        throw new KeyNotFoundException($"Active product {line.ProductId} not found.");

                    var batch = new StockBatch
                    {
                        BatchNumber       = line.BatchNumber.Trim(),
                        ProductId         = line.ProductId,
                        SupplierId        = dto.SupplierId,
                        StockInId         = header.Id,
                        QuantityReceived  = line.Quantity,
                        QuantityRemaining = line.Quantity,
                        CostPrice         = line.UnitCost,
                        ExpiryDate        = line.ExpiryDate,
                        ReceivedAt        = now
                    };

                    _db.StockBatches.Add(batch);
                    await _db.SaveChangesAsync();

                    _db.StockInItems.Add(new StockInItem
                    {
                        StockInId = header.Id,
                        ProductId = line.ProductId,
                        BatchId   = batch.Id,
                        Quantity  = line.Quantity,
                        CostPrice = line.UnitCost
                    });

                    var totalAfter = await _db.StockBatches
                        .Where(b => b.ProductId == line.ProductId && b.ExpiryDate > now)
                        .SumAsync(b => b.QuantityRemaining);

                    var refText = string.IsNullOrWhiteSpace(header.ReferenceNumber)
                        ? $"STOCKIN-{header.Id:D5}"
                        : $"STOCKIN-{header.Id:D5} ({header.ReferenceNumber})";

                    _db.StockMovements.Add(new StockMovement
                    {
                        ProductId      = line.ProductId,
                        BatchId        = batch.Id,
                        UserId         = userId,
                        MovementType   = MovementType.StockIn,
                        QuantityChange = line.Quantity,
                        QuantityAfter  = totalAfter,
                        Reference      = refText,
                        MovedAt        = now
                    });

                    await _db.SaveChangesAsync();
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        return (await GetByIdAsync(createdHeaderId))!;
    }
}
