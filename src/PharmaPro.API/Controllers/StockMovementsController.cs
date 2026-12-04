using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.Core.DTOs.Batch;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/stock-movements")]
[Authorize(Roles = "Admin,StockManager")]
[Produces("application/json")]
public class StockMovementsController : ControllerBase
{
    private readonly IBatchService _batches;

    public StockMovementsController(IBatchService batches)
    {
        _batches = batches;
    }

    /// <summary>
    /// Read-only, paginated stock movement audit log.
    /// Filterable by productId, batchId, movementType (StockIn|Sale|Adjustment|Void), userId, and date range.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockMovementResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] StockMovementQueryDto query)
    {
        var (items, total) = await _batches.GetMovementsAsync(query);
        return Ok(new ApiResponse<IEnumerable<StockMovementResponseDto>>
        {
            Success    = true,
            Data       = items,
            Message    = "Success",
            Pagination = new PaginationMeta
            {
                Page       = Math.Max(1, query.Page),
                PageSize   = Math.Clamp(query.PageSize, 1, 100),
                TotalCount = total
            }
        });
    }
}
