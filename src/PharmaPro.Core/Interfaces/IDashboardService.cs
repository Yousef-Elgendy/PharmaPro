using PharmaPro.Core.DTOs.Dashboard;

namespace PharmaPro.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(int expiryDays);
    Task<DashboardAlertsDto> GetAlertsAsync(int expiryDays);
    Task<IEnumerable<SalesTrendPointDto>> GetSalesTrendAsync(int days);
    Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int days, int limit);
}
