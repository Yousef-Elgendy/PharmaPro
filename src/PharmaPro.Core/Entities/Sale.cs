using PharmaPro.Core.Enums;

namespace PharmaPro.Core.Entities;

/// <summary>
/// POS sale header. SaleNumber is auto-generated (e.g., "SALE-20261130-00001").
/// The entire sale (header + items + batch allocations + stock deductions + movement logs)
/// is committed in a single database transaction.
/// </summary>
public class Sale
{
    public int Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
    public SaleStatus Status { get; set; } = SaleStatus.Completed;
    public string? Notes { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    public int ClerkUserId { get; set; }
    public User Clerk { get; set; } = null!;

    // Void metadata (populated only when Status == Voided)
    public DateTime? VoidedAt { get; set; }
    public int? VoidedByUserId { get; set; }
    public User? VoidedBy { get; set; }
    public string? VoidReason { get; set; }

    // Navigation
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
