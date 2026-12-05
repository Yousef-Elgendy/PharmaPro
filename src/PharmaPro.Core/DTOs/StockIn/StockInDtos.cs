using System.ComponentModel.DataAnnotations;

namespace PharmaPro.Core.DTOs.StockIn;

public class CreateStockInDto
{
    [Required]
    public int SupplierId { get; set; }

    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required, MinLength(1, ErrorMessage = "At least one batch line item is required.")]
    public List<CreateStockInItemDto> Items { get; set; } = new();
}

public class CreateStockInItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required, MaxLength(100)]
    public string BatchNumber { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiryDate { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "UnitCost must be greater than 0.")]
    public decimal UnitCost { get; set; }
}

public class StockInResponseDto
{
    public int Id { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public DateTime TransactionDate { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int RecordedByUserId { get; set; }
    public string RecordedByName { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public List<StockInItemResponseDto> Items { get; set; } = new();
}

public class StockInItemResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public int BatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}

public class StockInQueryDto
{
    public int? SupplierId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
