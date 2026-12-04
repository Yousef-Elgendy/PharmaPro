using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PharmaPro.Core.DTOs.Auth;
using PharmaPro.Core.Interfaces;
using PharmaPro.Core.Settings;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

/// <summary>
/// Handles login (BCrypt verify) and JWT generation.
///
/// JWT claims included:
///   - sub / NameIdentifier  → User.Id
///   - email                 → User.Email
///   - name                  → User.FullName
///   - role                  → User.Role enum string ("Admin" | "SalesClerk" | "StockManager")
///
/// The secret key is resolved once in Program.cs and injected via IOptions&lt;JwtSettings&gt;,
/// guaranteeing that the same key is used for both signing and validation.
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtSettings _jwt;

    public AuthService(AppDbContext db, IOptions<JwtSettings> jwtOptions)
    {
        _db  = db;
        _jwt = jwtOptions.Value;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower() && u.IsActive);

        if (user is null) return null;

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);
        var token     = GenerateToken(user.Id, user.Email, user.FullName, user.Role.ToString(), expiresAt);

        return new LoginResponseDto
        {
            Token     = token,
            ExpiresAt = expiresAt,
            UserId    = user.Id,
            Email     = user.Email,
            FullName  = user.FullName,
            Role      = user.Role.ToString()
        };
    }

    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return false;

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _db.SaveChangesAsync();
        return true;
    }

    // ─── private helpers ──────────────────────────────────────────────────────

    private string GenerateToken(int userId, string email, string fullName, string role, DateTime expiresAt)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Name,  fullName),
            new Claim(ClaimTypes.NameIdentifier,     userId.ToString()),
            new Claim(ClaimTypes.Role,               role),
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer:             _jwt.Issuer,
            audience:           _jwt.Audience,
            claims:             claims,
            expires:            expiresAt,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
