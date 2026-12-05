using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.Product;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    /// <summary>
    /// Paginated list of products. Supports search (Name/SKU/Barcode), categoryId, stockStatus (in_stock|low_stock|out_of_stock).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] ProductQueryDto query)
    {
        var (items, total) = await _products.GetAllAsync(query);
        return Ok(new ApiResponse<IEnumerable<ProductResponseDto>>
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

    /// <summary>Get a single product by ID with non-expired available stock.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _products.GetByIdAsync(id);
        if (item is null) return NotFound(ApiResponse.Fail($"Product {id} not found."));
        return Ok(ApiResponse<ProductResponseDto>.Ok(item));
    }

    /// <summary>Lookup an active product by barcode for quick POS scanning.</summary>
    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var item = await _products.GetByBarcodeAsync(barcode);
        if (item is null) return NotFound(ApiResponse.Fail($"Product with barcode '{barcode}' not found."));
        return Ok(ApiResponse<ProductResponseDto>.Ok(item));
    }

    /// <summary>Quick typeahead search by name, SKU, or barcode (max 20 results).</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
    public async Task<IActionResult> Search([FromQuery] string q = "")
    {
        var items = await _products.SearchAsync(q);
        return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.Ok(items));
    }

    /// <summary>List active products whose non-expired stock is at or below ReorderLevel.</summary>
    [HttpGet("low-stock")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), 200)]
    public async Task<IActionResult> GetLowStock()
    {
        var items = await _products.GetLowStockAsync();
        return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.Ok(items));
    }

    /// <summary>Create a new product (Admin or StockManager). Enforces unique SKU and Barcode.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var created = await _products.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                ApiResponse<ProductResponseDto>.Ok(created, "Product created successfully."));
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
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    /// <summary>Update an existing product (Admin or StockManager).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var updated = await _products.UpdateAsync(id, dto);
            if (updated is null) return NotFound(ApiResponse.Fail($"Product {id} not found."));
            return Ok(ApiResponse<ProductResponseDto>.Ok(updated, "Product updated."));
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
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    /// <summary>Soft-deactivate a product (IsActive = false).</summary>
    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin,StockManager")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Deactivate(int id)
    {
        var ok = await _products.DeactivateAsync(id);
        if (!ok) return NotFound(ApiResponse.Fail($"Product {id} not found."));
        return Ok(ApiResponse.Ok("Product deactivated."));
    }
}
