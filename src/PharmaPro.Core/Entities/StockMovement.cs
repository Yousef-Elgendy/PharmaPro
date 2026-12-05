using PharmaPro.Core.Enums;

namespace PharmaPro.Core.Entities;

/// <summary>
/// Immutable audit log entry for every stock quantity change.
/// MovementType: StockIn (+), Sale (-), Adjustment (+/-), Void (+).
/// QuantityChange is ALWAYS positive; sign is implied by MovementType.
/// QuantityAfter = total QuantityRemaining across all batches for the product AFTER this movement.
/// Rows are NEVER deleted — this is an append-only audit trail.
/// </summary>
public class StockMovement
{
    public int Id { get; set; }
    public MovementType MovementType { get; set; }
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }

    /// <summary>Human-readable reference (e.g., "SALE-00042", "STOCKIN-00007", "ADJ: damaged stock").</summary>
    public string? Reference { get; set; }
    public DateTime MovedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int BatchId { get; set; }
    public StockBatch Batch { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
