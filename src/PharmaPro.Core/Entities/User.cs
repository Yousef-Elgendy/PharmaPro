using PharmaPro.Core.Enums;

namespace PharmaPro.Core.Entities;

/// <summary>
/// Application user. Role is stored as a simple enum string (not Identity roles table)
/// to keep the schema simple while still enforcing role-based access in the API.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<StockInTransaction> StockInTransactions { get; set; } = new List<StockInTransaction>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
