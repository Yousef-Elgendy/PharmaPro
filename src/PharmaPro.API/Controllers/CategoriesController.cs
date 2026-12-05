using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.Core.DTOs.Category;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categories;

    public CategoriesController(ICategoryService categories)
    {
        _categories = categories;
    }

    /// <summary>List categories (active by default; optional search &amp; includeInactive).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] CategoryQueryDto query)
    {
        var items = await _categories.GetAllAsync(query);
        return Ok(ApiResponse<IEnumerable<CategoryResponseDto>>.Ok(items));
    }

    /// <summary>Get a single category by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _categories.GetByIdAsync(id);
        if (item is null) return NotFound(ApiResponse.Fail($"Category {id} not found."));
        return Ok(ApiResponse<CategoryResponseDto>.Ok(item));
    }

    /// <summary>Create a new category (Admin or StockManager).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var created = await _categories.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                ApiResponse<CategoryResponseDto>.Ok(created, "Category created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    /// <summary>Update an existing category (Admin or StockManager).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var updated = await _categories.UpdateAsync(id, dto);
            if (updated is null) return NotFound(ApiResponse.Fail($"Category {id} not found."));
            return Ok(ApiResponse<CategoryResponseDto>.Ok(updated, "Category updated."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    /// <summary>Soft-deactivate a category (IsActive = false).</summary>
    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Deactivate(int id)
    {
        var ok = await _categories.DeactivateAsync(id);
        if (!ok) return NotFound(ApiResponse.Fail($"Category {id} not found."));
        return Ok(ApiResponse.Ok("Category deactivated."));
    }

    /// <summary>Delete a category only if it has no linked products.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var ok = await _categories.DeleteAsync(id);
            if (!ok) return NotFound(ApiResponse.Fail($"Category {id} not found."));
            return Ok(ApiResponse.Ok("Category deleted."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }
}
