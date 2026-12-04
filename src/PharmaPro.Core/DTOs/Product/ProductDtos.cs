using System.ComponentModel.DataAnnotations;

namespace PharmaPro.Core.DTOs.Product;

public class CreateProductDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Barcode { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "ReorderLevel cannot be negative.")]
    public int ReorderLevel { get; set; } = 10;

    [Required]
    public int CategoryId { get; set; }
}

public class UpdateProductDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Barcode { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "ReorderLevel cannot be negative.")]
    public int ReorderLevel { get; set; } = 10;

    [Required]
    public int CategoryId { get; set; }
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsActive { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Total remaining quantity across non-expired batches only.</summary>
    public int AvailableStock { get; set; }

    /// <summary>in_stock | low_stock | out_of_stock</summary>
    public string StockStatus { get; set; } = string.Empty;
}

public class ProductQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? StockStatus { get; set; } // in_stock, low_stock, out_of_stock
    public bool IncludeInactive { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
