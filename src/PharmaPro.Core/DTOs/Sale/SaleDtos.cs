using System.ComponentModel.DataAnnotations;
using PharmaPro.Core.Enums;

namespace PharmaPro.Core.DTOs.Sale;

public class CreateSaleDto
{
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [Range(0, double.MaxValue, ErrorMessage = "DiscountAmount cannot be negative.")]
    public decimal DiscountAmount { get; set; } = 0;

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required, MinLength(1, ErrorMessage = "A sale must contain at least one item.")]
    public List<CreateSaleItemDto> Items { get; set; } = new();
}

public class CreateSaleItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }
}

public class VoidSaleDto
{
    [Required, MaxLength(500)]
    public string VoidReason { get; set; } = string.Empty;
}

public class SaleResponseDto
{
    public int Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime SaleDate { get; set; }

    public int CashierId { get; set; }
    public string CashierName { get; set; } = string.Empty;

    public DateTime? VoidedAt { get; set; }
    public int? VoidedByUserId { get; set; }
    public string? VoidedByName { get; set; }
    public string? VoidReason { get; set; }

    public List<SaleItemResponseDto> Items { get; set; } = new();
}

public class SaleItemResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
    public List<SaleItemBatchResponseDto> Batches { get; set; } = new();
}

public class SaleItemBatchResponseDto
{
    public int BatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public int QuantityTaken { get; set; }
}

public class SaleQueryDto
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Status { get; set; } // Completed | Voided
    public int? CashierId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
