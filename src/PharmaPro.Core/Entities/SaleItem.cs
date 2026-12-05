namespace PharmaPro.Core.Entities;

/// <summary>
/// One product line within a sale.
/// UnitPrice is a snapshot of Product.Price at time of sale — protects historical data integrity.
/// SubTotal = Quantity * UnitPrice.
/// Exact FEFO batch deductions are recorded in BatchAllocations (SaleItemBatch).
/// </summary>
public class SaleItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }

    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Navigation: exact batches consumed in FEFO order for this line
    public ICollection<SaleItemBatch> BatchAllocations { get; set; } = new List<SaleItemBatch>();
}
