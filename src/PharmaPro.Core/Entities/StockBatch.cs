namespace PharmaPro.Core.Entities;

/// <summary>
/// A physical batch of a product with its own expiry date and remaining quantity.
///
/// KEY DESIGN DECISIONS:
/// 1. QuantityRemaining is a materialized field updated transactionally on every sale
///    so we can query available stock in O(1) without summing movements.
/// 2. ExpiryDate is used for two rules:
///    - Expired batches (ExpiryDate &lt; NOW) cannot be sold.
///    - FEFO: batches are ordered by ExpiryDate ASC during sale deduction.
/// </summary>
public class StockBatch
{
    public int Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int QuantityReceived { get; set; }
    public int QuantityRemaining { get; set; }
    public decimal CostPrice { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public int StockInId { get; set; }
    public StockInTransaction StockIn { get; set; } = null!;

    // Navigation
    public ICollection<SaleItemBatch> SaleItemBatches { get; set; } = new List<SaleItemBatch>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<StockInItem> StockInItems { get; set; } = new List<StockInItem>();

    /// <summary>Computed: true when this batch has passed its expiry date.</summary>
    public bool IsExpired => ExpiryDate.Date < DateTime.UtcNow.Date;

    /// <summary>Computed: true when no units remain in this batch.</summary>
    public bool IsExhausted => QuantityRemaining <= 0;

    /// <summary>Returns true if this batch can be used to fulfill a sale.</summary>
    public bool IsAvailableForSale => !IsExpired && !IsExhausted;
}
