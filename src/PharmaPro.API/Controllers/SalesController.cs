using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.API.Extensions;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.Sale;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize(Roles = "Admin,SalesClerk")]
[Produces("application/json")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _sales;

    public SalesController(ISaleService sales)
    {
        _sales = sales;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SaleResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] SaleQueryDto query)
    {
        var (items, total) = await _sales.GetAllAsync(query);
        return Ok(new ApiResponse<IEnumerable<SaleResponseDto>>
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
    [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var sale = await _sales.GetByIdAsync(id);
        if (sale is null) return NotFound(ApiResponse.Fail($"Sale {id} not found."));
        return Ok(ApiResponse<SaleResponseDto>.Ok(sale));
    }

    /// <summary>
    /// Create a POS sale with atomic FEFO stock deduction and movement logging.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Create([FromBody] CreateSaleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var created = await _sales.CreateAsync(dto, User.GetUserId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                ApiResponse<SaleResponseDto>.Ok(created, "Sale completed successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse.Fail(ex.Message));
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

    /// <summary>
    /// Void a completed sale (Admin only). Restores exact batch quantities and logs VoidReturn movements.
    /// </summary>
    [HttpPost("{id:int}/void")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<SaleResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Void(int id, [FromBody] VoidSaleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var voided = await _sales.VoidAsync(id, dto, User.GetUserId());
            if (voided is null) return NotFound(ApiResponse.Fail($"Sale {id} not found."));
            return Ok(ApiResponse<SaleResponseDto>.Ok(voided, "Sale voided and stock restored."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }
}
