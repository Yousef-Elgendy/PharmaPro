namespace PharmaPro.Core.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalActiveProducts { get; set; }
    public int TotalAvailableUnits { get; set; }
    public decimal EstimatedStockValue { get; set; }
    public int LowStockCount { get; set; }
    public int NearExpiryCount { get; set; }
    public int ExpiredWithStockCount { get; set; }
    public int TodaySalesCount { get; set; }
    public decimal TodayRevenue { get; set; }
    public int TotalCompletedSalesCount { get; set; }
    public decimal TotalCompletedRevenue { get; set; }
}

public class DashboardAlertsDto
{
    public List<LowStockAlertItemDto> LowStockProducts { get; set; } = new();
    public List<NearExpiryAlertItemDto> NearExpiryBatches { get; set; } = new();
}

public class LowStockAlertItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int AvailableStock { get; set; }
    public int ReorderLevel { get; set; }
}

public class NearExpiryAlertItemDto
{
    public int BatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public int DaysRemaining { get; set; }
    public int QuantityRemaining { get; set; }
}

public class SalesTrendPointDto
{
    public string Date { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public decimal Revenue { get; set; }
}

public class TopProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}
