using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.API.Extensions;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.StockIn;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/stock-ins")]
[Authorize(Roles = "Admin,StockManager")]
[Produces("application/json")]
public class StockInsController : ControllerBase
{
    private readonly IStockInService _stockIns;

    public StockInsController(IStockInService stockIns)
    {
        _stockIns = stockIns;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockInResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] StockInQueryDto query)
    {
        var (items, total) = await _stockIns.GetAllAsync(query);
        return Ok(new ApiResponse<IEnumerable<StockInResponseDto>>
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
    [ProducesResponseType(typeof(ApiResponse<StockInResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _stockIns.GetByIdAsync(id);
        if (item is null) return NotFound(ApiResponse.Fail($"Stock-In {id} not found."));
        return Ok(ApiResponse<StockInResponseDto>.Ok(item));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<StockInResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Create([FromBody] CreateStockInDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var created = await _stockIns.CreateAsync(dto, User.GetUserId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                ApiResponse<StockInResponseDto>.Ok(created, "Stock-in recorded successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse.Fail(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
    }
}
