namespace PharmaPro.Core.Entities;

/// <summary>
/// Header record for a stock receiving event (a delivery from a supplier).
/// One transaction may contain multiple line items (StockInItem), each for a different product/batch.
/// </summary>
public class StockInTransaction
{
    public int Id { get; set; }

    /// <summary>e.g., purchase order number or delivery note number.</summary>
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public int RecordedByUserId { get; set; }
    public User RecordedBy { get; set; } = null!;

    // Navigation
    public ICollection<StockInItem> Items { get; set; } = new List<StockInItem>();
}
