using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.Dashboard;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Admin,StockManager,SalesClerk")]
[Produces("application/json")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    /// <summary>
    /// Operational and financial KPI summary. Voided sales are excluded from all sales figures.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<DashboardSummaryDto>), 200)]
    public async Task<IActionResult> GetSummary([FromQuery] int expiryDays = 30)
    {
        var summary = await _dashboard.GetSummaryAsync(expiryDays);
        return Ok(ApiResponse<DashboardSummaryDto>.Ok(summary));
    }

    /// <summary>
    /// Actionable low-stock products and near-expiry batches.
    /// </summary>
    [HttpGet("alerts")]
    [ProducesResponseType(typeof(ApiResponse<DashboardAlertsDto>), 200)]
    public async Task<IActionResult> GetAlerts([FromQuery] int expiryDays = 30)
    {
        var alerts = await _dashboard.GetAlertsAsync(expiryDays);
        return Ok(ApiResponse<DashboardAlertsDto>.Ok(alerts));
    }

    /// <summary>
    /// Daily completed sales count and revenue for the last N days (zero-filled; excludes Voided sales).
    /// </summary>
    [HttpGet("sales-trend")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SalesTrendPointDto>>), 200)]
    public async Task<IActionResult> GetSalesTrend([FromQuery] int days = 7)
    {
        var trend = await _dashboard.GetSalesTrendAsync(days);
        return Ok(ApiResponse<IEnumerable<SalesTrendPointDto>>.Ok(trend));
    }

    /// <summary>
    /// Top-selling products by quantity sold and revenue from completed sales.
    /// </summary>
    [HttpGet("top-products")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TopProductDto>>), 200)]
    public async Task<IActionResult> GetTopProducts([FromQuery] int days = 30, [FromQuery] int limit = 5)
    {
        var top = await _dashboard.GetTopProductsAsync(days, limit);
        return Ok(ApiResponse<IEnumerable<TopProductDto>>.Ok(top));
    }
}
