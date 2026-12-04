namespace PharmaPro.Core.Entities;

/// <summary>
/// One line in a stock-in transaction: a specific product received with a batch number.
/// Creating a StockInItem either creates a new StockBatch or increases QuantityRemaining
/// on an existing batch with the same BatchNumber + ProductId.
/// </summary>
public class StockInItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public decimal CostPrice { get; set; }

    public int StockInId { get; set; }
    public StockInTransaction StockIn { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int BatchId { get; set; }
    public StockBatch Batch { get; set; } = null!;
}
