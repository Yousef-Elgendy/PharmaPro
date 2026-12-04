namespace PharmaPro.Core.Entities;

/// <summary>
/// Product classification (e.g., Antibiotics, Painkillers, Vitamins).
/// Name is unique — enforced at DB level via unique index.
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
