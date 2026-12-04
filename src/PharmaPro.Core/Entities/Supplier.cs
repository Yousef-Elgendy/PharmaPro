namespace PharmaPro.Core.Entities;

/// <summary>
/// A pharma company or distributor that supplies medicines.
/// Soft-deleted via IsActive to preserve history of past stock-ins.
/// </summary>
public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<StockInTransaction> StockInTransactions { get; set; } = new List<StockInTransaction>();
    public ICollection<StockBatch> StockBatches { get; set; } = new List<StockBatch>();
}
