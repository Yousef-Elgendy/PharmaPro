using System.ComponentModel.DataAnnotations;

namespace PharmaPro.Core.DTOs.Batch;

public class BatchResponseDto
{
    public int Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int QuantityReceived { get; set; }
    public int QuantityRemaining { get; set; }
    public decimal CostPrice { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime ReceivedAt { get; set; }

    /// <summary>active | near_expiry | expired | depleted</summary>
    public string Status { get; set; } = string.Empty;
    public int DaysUntilExpiry { get; set; }
}

public class BatchQueryDto
{
    public int? ProductId { get; set; }
    /// <summary>active | near_expiry | expired | depleted</summary>
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class AdjustBatchDto
{
    [Required]
    public int QuantityDelta { get; set; }

    [Required, MaxLength(180)]
    public string Reason { get; set; } = string.Empty;
}

public class StockMovementResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public int BatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }
    public string? Reference { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime MovedAt { get; set; }
}

public class StockMovementQueryDto
{
    public int? ProductId { get; set; }
    public int? BatchId { get; set; }
    public string? MovementType { get; set; }
    public int? UserId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
