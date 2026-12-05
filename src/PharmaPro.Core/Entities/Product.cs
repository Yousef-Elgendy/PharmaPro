namespace PharmaPro.Core.Entities;

/// <summary>
/// Medicine master record. SKU is globally unique.
/// Price is a snapshot; SaleItem.UnitPrice captures the price at time of sale.
/// IsActive=false is a soft-delete — products are never hard-deleted because they appear in historical sales.
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Stock Keeping Unit — unique identifier for internal tracking.</summary>
    public string SKU { get; set; } = string.Empty;

    /// <summary>Barcode (EAN/UPC). Optional but unique when present.</summary>
    public string? Barcode { get; set; }

    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }

    /// <summary>
    /// When QuantityRemaining across all non-expired batches drops to or below this value,
    /// the product appears in low-stock alerts.
    /// </summary>
    public int ReorderLevel { get; set; } = 10;
    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    // Navigation
    public ICollection<StockBatch> StockBatches { get; set; } = new List<StockBatch>();
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<StockInItem> StockInItems { get; set; } = new List<StockInItem>();
}
