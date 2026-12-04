using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.User;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

/// <summary>
/// User management — Admin only.
/// Role string in [Authorize] must match what is stored in ClaimTypes.Role inside the JWT.
/// Our UserRole enum serializes as: "Admin", "SalesClerk", "StockManager".
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    /// <summary>
    /// List/search users with optional filters: search (name/email), role, isActive, page, pageSize.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] UserQueryDto query)
    {
        var (items, total) = await _users.GetUsersAsync(query);
        return Ok(new ApiResponse<IEnumerable<UserResponseDto>>
        {
            Success    = true,
            Data       = items,
            Message    = "Success",
            Pagination = new PaginationMeta
            {
                Page       = query.Page,
                PageSize   = query.PageSize,
                TotalCount = total
            }
        });
    }

    /// <summary>Get a single user by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return NotFound(ApiResponse.Fail($"User {id} not found."));
        return Ok(ApiResponse<UserResponseDto>.Ok(user));
    }

    /// <summary>Create a new user (Admin, SalesClerk, or StockManager).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var user = await _users.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id },
                ApiResponse<UserResponseDto>.Ok(user, "User created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    /// <summary>Update a user's name and email.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        try
        {
            var user = await _users.UpdateAsync(id, dto);
            if (user is null) return NotFound(ApiResponse.Fail($"User {id} not found."));
            return Ok(ApiResponse<UserResponseDto>.Ok(user, "User updated."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail(ex.Message));
        }
    }

    /// <summary>Change a user's role (Admin only).</summary>
    [HttpPut("{id:int}/role")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] ChangeUserRoleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var ok = await _users.ChangeRoleAsync(id, dto);
        if (!ok) return NotFound(ApiResponse.Fail($"User {id} not found."));
        return Ok(ApiResponse.Ok($"Role updated to {dto.Role}."));
    }

    /// <summary>Soft-deactivate a user (IsActive=false). Does not delete the record.</summary>
    [HttpPatch("{id:int}/deactivate")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Deactivate(int id)
    {
        var ok = await _users.DeactivateAsync(id);
        if (!ok) return NotFound(ApiResponse.Fail($"User {id} not found."));
        return Ok(ApiResponse.Ok("User deactivated."));
    }

    /// <summary>Admin resets another user's password (without needing the old password).</summary>
    [HttpPut("{id:int}/password")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var ok = await _users.ResetPasswordAsync(id, dto);
        if (!ok) return NotFound(ApiResponse.Fail($"User {id} not found."));
        return Ok(ApiResponse.Ok("Password reset successfully."));
    }
}
