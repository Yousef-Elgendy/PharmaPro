using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PharmaPro.Core.DTOs.Batch;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

public class BatchService : IBatchService
{
    private readonly AppDbContext _db;
    private readonly int _nearExpiryDays;

    public BatchService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        var raw = config["AppSettings:NearExpiryDays"];
        _nearExpiryDays = int.TryParse(raw, out var days) && days > 0 ? days : 30;
    }

    public async Task<(IEnumerable<BatchResponseDto> Items, int TotalCount)> GetBatchesAsync(BatchQueryDto query)
    {
        var now = DateTime.UtcNow;
        var nearThreshold = now.AddDays(_nearExpiryDays);

        var q = _db.StockBatches.AsNoTracking().AsQueryable();

        if (query.ProductId.HasValue)
            q = q.Where(b => b.ProductId == query.ProductId.Value);

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            switch (query.Status.Trim().ToLower())
            {
                case "depleted":
                    q = q.Where(b => b.QuantityRemaining == 0);
                    break;
                case "expired":
                    q = q.Where(b => b.QuantityRemaining > 0 && b.ExpiryDate <= now);
                    break;
                case "near_expiry":
                    q = q.Where(b => b.QuantityRemaining > 0 && b.ExpiryDate > now && b.ExpiryDate <= nearThreshold);
                    break;
                case "active":
                    q = q.Where(b => b.QuantityRemaining > 0 && b.ExpiryDate > nearThreshold);
                    break;
            }
        }

        var total = await q.CountAsync();
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        // FEFO order: earliest expiry first
        var rows = await q
            .OrderBy(b => b.ExpiryDate)
            .ThenBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new
            {
                Batch        = b,
                ProductName  = b.Product.Name,
                ProductSKU   = b.Product.SKU,
                SupplierName = b.Supplier.Name
            })
            .ToListAsync();

        var items = rows.Select(r => MapToDto(r.Batch, r.ProductName, r.ProductSKU, r.SupplierName, now, nearThreshold));
        return (items, total);
    }

    public async Task<BatchResponseDto?> GetByIdAsync(int id)
    {
        var now = DateTime.UtcNow;
        var nearThreshold = now.AddDays(_nearExpiryDays);

        var row = await _db.StockBatches
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new
            {
                Batch        = b,
                ProductName  = b.Product.Name,
                ProductSKU   = b.Product.SKU,
                SupplierName = b.Supplier.Name
            })
            .FirstOrDefaultAsync();

        return row is null
            ? null
            : MapToDto(row.Batch, row.ProductName, row.ProductSKU, row.SupplierName, now, nearThreshold);
    }

    public async Task<BatchResponseDto?> AdjustAsync(int batchId, AdjustBatchDto dto, int userId)
    {
        if (dto.QuantityDelta == 0)
            throw new ArgumentException("QuantityDelta cannot be zero.");

        if (string.IsNullOrWhiteSpace(dto.Reason))
            throw new ArgumentException("Reason is required for a stock adjustment.");

        await using var tx = await _db.Database.BeginTransactionAsync();

        try
        {
            var batch = await _db.StockBatches.FindAsync(batchId);
            if (batch is null) return null;

            var newQty = batch.QuantityRemaining + dto.QuantityDelta;
            if (newQty < 0)
                throw new InvalidOperationException(
                    $"Adjustment would drop batch '{batch.BatchNumber}' quantity below zero " +
                    $"(current: {batch.QuantityRemaining}, delta: {dto.QuantityDelta}).");

            batch.QuantityRemaining = newQty;
            await _db.SaveChangesAsync();

            var now = DateTime.UtcNow;
            var totalAfter = await _db.StockBatches
                .Where(b => b.ProductId == batch.ProductId && b.ExpiryDate > now)
                .SumAsync(b => b.QuantityRemaining);

            _db.StockMovements.Add(new StockMovement
            {
                ProductId      = batch.ProductId,
                BatchId        = batch.Id,
                UserId         = userId,
                MovementType   = MovementType.Adjustment,
                QuantityChange = dto.QuantityDelta,
                QuantityAfter  = totalAfter,
                Reference      = $"ADJ: {dto.Reason.Trim()}",
                MovedAt        = now
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        return await GetByIdAsync(batchId);
    }

    public async Task<(IEnumerable<StockMovementResponseDto> Items, int TotalCount)> GetMovementsAsync(StockMovementQueryDto query)
    {
        var q = _db.StockMovements.AsNoTracking().AsQueryable();

        if (query.ProductId.HasValue)
            q = q.Where(m => m.ProductId == query.ProductId.Value);

        if (query.BatchId.HasValue)
            q = q.Where(m => m.BatchId == query.BatchId.Value);

        if (query.UserId.HasValue)
            q = q.Where(m => m.UserId == query.UserId.Value);

        if (query.From.HasValue)
            q = q.Where(m => m.MovedAt >= query.From.Value);

        if (query.To.HasValue)
            q = q.Where(m => m.MovedAt <= query.To.Value);

        if (!string.IsNullOrWhiteSpace(query.MovementType))
        {
            var raw = query.MovementType.Trim();
            if (raw.Equals("Void", StringComparison.OrdinalIgnoreCase))
                raw = nameof(MovementType.VoidReturn);

            if (Enum.TryParse<MovementType>(raw, true, out var parsedType))
                q = q.Where(m => m.MovementType == parsedType);
        }

        var total = await q.CountAsync();
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await q
            .OrderByDescending(m => m.MovedAt)
            .ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new StockMovementResponseDto
            {
                Id             = m.Id,
                ProductId      = m.ProductId,
                ProductName    = m.Product.Name,
                ProductSKU     = m.Product.SKU,
                BatchId        = m.BatchId,
                BatchNumber    = m.Batch.BatchNumber,
                MovementType   = m.MovementType.ToString(),
                QuantityChange = m.QuantityChange,
                QuantityAfter  = m.QuantityAfter,
                Reference      = m.Reference,
                UserId         = m.UserId,
                UserName       = m.User.FullName,
                MovedAt        = m.MovedAt
            })
            .ToListAsync();

        return (items, total);
    }

    private static BatchResponseDto MapToDto(
        StockBatch b, string productName, string productSku, string supplierName,
        DateTime now, DateTime nearThreshold)
    {
        var status = b.QuantityRemaining == 0
            ? "depleted"
            : b.ExpiryDate <= now
                ? "expired"
                : b.ExpiryDate <= nearThreshold
                    ? "near_expiry"
                    : "active";

        return new BatchResponseDto
        {
            Id                = b.Id,
            BatchNumber       = b.BatchNumber,
            ProductId         = b.ProductId,
            ProductName       = productName,
            ProductSKU        = productSku,
            SupplierId        = b.SupplierId,
            SupplierName      = supplierName,
            QuantityReceived  = b.QuantityReceived,
            QuantityRemaining = b.QuantityRemaining,
            CostPrice         = b.CostPrice,
            ExpiryDate        = b.ExpiryDate,
            ReceivedAt        = b.ReceivedAt,
            Status            = status,
            DaysUntilExpiry   = (int)Math.Ceiling((b.ExpiryDate - now).TotalDays)
        };
    }
}
