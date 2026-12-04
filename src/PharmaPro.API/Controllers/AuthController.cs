using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPro.API.Extensions;
using PharmaPro.Core.DTOs.Auth;
using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.Interfaces;

namespace PharmaPro.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    /// <summary>
    /// Login with email and password. Returns a JWT access token.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 401)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var result = await _auth.LoginAsync(dto);
        if (result is null)
            return Unauthorized(ApiResponse.Fail("Invalid email or password."));

        return Ok(ApiResponse<LoginResponseDto>.Ok(result, "Login successful."));
    }

    /// <summary>
    /// Returns the currently authenticated user's profile from the JWT claims.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public IActionResult Me()
    {
        var profile = new
        {
            UserId   = User.GetUserId(),
            Email    = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                    ?? User.FindFirst("email")?.Value,
            FullName = User.FindFirst("name")?.Value,
            Role     = User.GetRole()
        };
        return Ok(ApiResponse<object>.Ok(profile));
    }

    /// <summary>
    /// Change the authenticated user's own password.
    /// </summary>
    [HttpPut("change-password")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var success = await _auth.ChangePasswordAsync(User.GetUserId(), dto);
        if (!success)
            return BadRequest(ApiResponse.Fail("Current password is incorrect."));

        return Ok(ApiResponse.Ok("Password changed successfully."));
    }
}
