namespace PharmaPro.Core.Entities;

/// <summary>
/// Junction/allocation record linking a SaleItem to the exact StockBatch(es)
/// consumed under FEFO rules, enabling accurate batch traceability and sale void restoration.
/// </summary>
public class SaleItemBatch
{
    public int Id { get; set; }
    public int QuantityTaken { get; set; }

    public int SaleItemId { get; set; }
    public SaleItem SaleItem { get; set; } = null!;

    public int BatchId { get; set; }
    public StockBatch Batch { get; set; } = null!;
}
