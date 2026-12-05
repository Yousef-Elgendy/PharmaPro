using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.API.Extensions;
using PharmaPro.Core.DTOs.Batch;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/batches")]
[Authorize]
[Produces("application/json")]
public class BatchesController : ControllerBase
{
    private readonly IBatchService _batches;

    public BatchesController(IBatchService batches)
    {
        _batches = batches;
    }

    /// <summary>
    /// List batches sorted by ExpiryDate ASC (FEFO). Filterable by productId and status (active|near_expiry|expired|depleted).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BatchResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] BatchQueryDto query)
    {
        var (items, total) = await _batches.GetBatchesAsync(query);
        return Ok(new ApiResponse<IEnumerable<BatchResponseDto>>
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

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<BatchResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _batches.GetByIdAsync(id);
        if (item is null) return NotFound(ApiResponse.Fail($"Batch {id} not found."));
        return Ok(ApiResponse<BatchResponseDto>.Ok(item));
    }

    /// <summary>
    /// Adjust batch quantity (positive or negative) with a mandatory reason. Logged in StockMovements.
    /// </summary>
    [HttpPost("{id:int}/adjust")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<BatchResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Adjust(int id, [FromBody] AdjustBatchDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var updated = await _batches.AdjustAsync(id, dto, User.GetUserId());
            if (updated is null) return NotFound(ApiResponse.Fail($"Batch {id} not found."));
            return Ok(ApiResponse<BatchResponseDto>.Ok(updated, "Batch adjusted successfully."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
    }
}
