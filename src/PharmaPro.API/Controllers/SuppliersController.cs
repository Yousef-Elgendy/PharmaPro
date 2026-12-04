using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.Supplier;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/suppliers")]
[Authorize]
[Produces("application/json")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _suppliers;

    public SuppliersController(ISupplierService suppliers)
    {
        _suppliers = suppliers;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SupplierResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] SupplierQueryDto query)
    {
        var (items, total) = await _suppliers.GetAllAsync(query);
        return Ok(new ApiResponse<IEnumerable<SupplierResponseDto>>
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
    [ProducesResponseType(typeof(ApiResponse<SupplierResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _suppliers.GetByIdAsync(id);
        if (item is null) return NotFound(ApiResponse.Fail($"Supplier {id} not found."));
        return Ok(ApiResponse<SupplierResponseDto>.Ok(item));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<SupplierResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateSupplierDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var created = await _suppliers.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                ApiResponse<SupplierResponseDto>.Ok(created, "Supplier created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<SupplierResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var updated = await _suppliers.UpdateAsync(id, dto);
            if (updated is null) return NotFound(ApiResponse.Fail($"Supplier {id} not found."));
            return Ok(ApiResponse<SupplierResponseDto>.Ok(updated, "Supplier updated."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Deactivate(int id)
    {
        var ok = await _suppliers.DeactivateAsync(id);
        if (!ok) return NotFound(ApiResponse.Fail($"Supplier {id} not found."));
        return Ok(ApiResponse.Ok("Supplier deactivated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var ok = await _suppliers.DeleteAsync(id);
            if (!ok) return NotFound(ApiResponse.Fail($"Supplier {id} not found."));
            return Ok(ApiResponse.Ok("Supplier deleted."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }
}
