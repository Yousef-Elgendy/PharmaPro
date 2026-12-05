using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Product;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

/// <summary>
/// Catalog service for Products.
/// Enforces:
///   - Unique SKU (case-insensitive)
///   - Unique Barcode (when provided)
///   - Positive Price and non-negative ReorderLevel
///   - AvailableStock strictly sums non-expired batches (ExpiryDate > UtcNow &amp;&amp; QuantityRemaining > 0)
/// </summary>
public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<ProductResponseDto> Items, int TotalCount)> GetAllAsync(ProductQueryDto query)
    {
        var now = DateTime.UtcNow;
        var q = _db.Products.AsNoTracking().AsQueryable();

        if (!query.IncludeInactive)
            q = q.Where(p => p.IsActive);

        if (query.CategoryId.HasValue)
            q = q.Where(p => p.CategoryId == query.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(term)
                          || p.SKU.ToLower().Contains(term)
                          || (p.Barcode != null && p.Barcode.ToLower().Contains(term)));
        }

        // Project with non-expired stock calculation so StockStatus filtering & pagination happen in SQL
        var projected = q.Select(p => new
        {
            Product = p,
            CategoryName = p.Category.Name,
            AvailableStock = p.StockBatches
                .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                .Sum(b => (int?)b.QuantityRemaining) ?? 0
        });

        if (!string.IsNullOrWhiteSpace(query.StockStatus))
        {
            switch (query.StockStatus.Trim().ToLower())
            {
                case "out_of_stock":
                    projected = projected.Where(x => x.AvailableStock == 0);
                    break;
                case "low_stock":
                    projected = projected.Where(x => x.AvailableStock > 0 && x.AvailableStock <= x.Product.ReorderLevel);
                    break;
                case "in_stock":
                    projected = projected.Where(x => x.AvailableStock > x.Product.ReorderLevel);
                    break;
            }
        }

        var total = await projected.CountAsync();

        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var rows = await projected
            .OrderBy(x => x.Product.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = rows.Select(x => MapToDto(x.Product, x.CategoryName, x.AvailableStock));
        return (items, total);
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var now = DateTime.UtcNow;
        var row = await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new
            {
                Product = p,
                CategoryName = p.Category.Name,
                AvailableStock = p.StockBatches
                    .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                    .Sum(b => (int?)b.QuantityRemaining) ?? 0
            })
            .FirstOrDefaultAsync();

        return row is null ? null : MapToDto(row.Product, row.CategoryName, row.AvailableStock);
    }

    public async Task<ProductResponseDto?> GetByBarcodeAsync(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode)) return null;

        var now = DateTime.UtcNow;
        var normalized = barcode.Trim().ToLower();

        var row = await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive && p.Barcode != null && p.Barcode.ToLower() == normalized)
            .Select(p => new
            {
                Product = p,
                CategoryName = p.Category.Name,
                AvailableStock = p.StockBatches
                    .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                    .Sum(b => (int?)b.QuantityRemaining) ?? 0
            })
            .FirstOrDefaultAsync();

        return row is null ? null : MapToDto(row.Product, row.CategoryName, row.AvailableStock);
    }

    public async Task<IEnumerable<ProductResponseDto>> SearchAsync(string q)
    {
        var now = DateTime.UtcNow;
        var query = _db.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term)
                                  || p.SKU.ToLower().Contains(term)
                                  || (p.Barcode != null && p.Barcode.ToLower().Contains(term)));
        }

        var rows = await query
            .OrderBy(p => p.Name)
            .Take(20)
            .Select(p => new
            {
                Product = p,
                CategoryName = p.Category.Name,
                AvailableStock = p.StockBatches
                    .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                    .Sum(b => (int?)b.QuantityRemaining) ?? 0
            })
            .ToListAsync();

        return rows.Select(x => MapToDto(x.Product, x.CategoryName, x.AvailableStock));
    }

    public async Task<IEnumerable<ProductResponseDto>> GetLowStockAsync()
    {
        var now = DateTime.UtcNow;
        var rows = await _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => new
            {
                Product = p,
                CategoryName = p.Category.Name,
                AvailableStock = p.StockBatches
                    .Where(b => b.ExpiryDate > now && b.QuantityRemaining > 0)
                    .Sum(b => (int?)b.QuantityRemaining) ?? 0
            })
            .Where(x => x.AvailableStock <= x.Product.ReorderLevel)
            .OrderBy(x => x.AvailableStock)
            .ToListAsync();

        return rows.Select(x => MapToDto(x.Product, x.CategoryName, x.AvailableStock));
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        var sku = dto.SKU.Trim();
        var barcode = string.IsNullOrWhiteSpace(dto.Barcode) ? null : dto.Barcode.Trim();

        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than 0.");

        if (dto.ReorderLevel < 0)
            throw new ArgumentException("ReorderLevel cannot be negative.");

        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            throw new KeyNotFoundException($"Category {dto.CategoryId} not found.");

        if (await _db.Products.AnyAsync(p => p.SKU.ToLower() == sku.ToLower()))
            throw new InvalidOperationException($"SKU '{sku}' already exists.");

        if (barcode is not null && await _db.Products.AnyAsync(p => p.Barcode != null && p.Barcode.ToLower() == barcode.ToLower()))
            throw new InvalidOperationException($"Barcode '{barcode}' already exists.");

        var product = new Product
        {
            Name         = dto.Name.Trim(),
            SKU          = sku,
            Barcode      = barcode,
            Price        = dto.Price,
            ImageUrl     = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim(),
            ReorderLevel = dto.ReorderLevel,
            CategoryId   = dto.CategoryId,
            IsActive     = true
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return (await GetByIdAsync(product.Id))!;
    }

    public async Task<ProductResponseDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;

        var sku = dto.SKU.Trim();
        var barcode = string.IsNullOrWhiteSpace(dto.Barcode) ? null : dto.Barcode.Trim();

        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than 0.");

        if (dto.ReorderLevel < 0)
            throw new ArgumentException("ReorderLevel cannot be negative.");

        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            throw new KeyNotFoundException($"Category {dto.CategoryId} not found.");

        if (await _db.Products.AnyAsync(p => p.SKU.ToLower() == sku.ToLower() && p.Id != id))
            throw new InvalidOperationException($"SKU '{sku}' already exists.");

        if (barcode is not null && await _db.Products.AnyAsync(p => p.Barcode != null && p.Barcode.ToLower() == barcode.ToLower() && p.Id != id))
            throw new InvalidOperationException($"Barcode '{barcode}' already exists.");

        product.Name         = dto.Name.Trim();
        product.SKU          = sku;
        product.Barcode      = barcode;
        product.Price        = dto.Price;
        product.ImageUrl     = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim();
        product.ReorderLevel = dto.ReorderLevel;
        product.CategoryId   = dto.CategoryId;

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return false;

        product.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    // ─── helpers ──────────────────────────────────────────────────────────────

    private static ProductResponseDto MapToDto(Product p, string categoryName, int availableStock)
    {
        var status = availableStock == 0
            ? "out_of_stock"
            : availableStock <= p.ReorderLevel
                ? "low_stock"
                : "in_stock";

        return new ProductResponseDto
        {
            Id             = p.Id,
            Name           = p.Name,
            SKU            = p.SKU,
            Barcode        = p.Barcode,
            Price          = p.Price,
            ImageUrl       = p.ImageUrl,
            ReorderLevel   = p.ReorderLevel,
            IsActive       = p.IsActive,
            CategoryId     = p.CategoryId,
            CategoryName   = categoryName,
            AvailableStock = availableStock,
            StockStatus    = status
        };
    }
}
