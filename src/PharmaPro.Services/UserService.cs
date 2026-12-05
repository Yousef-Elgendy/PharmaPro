using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.User;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

/// <summary>
/// User management service — Admin-only operations.
/// Soft-delete pattern: users are deactivated (IsActive=false), never hard-deleted,
/// because they are referenced by historical sales and stock movements.
/// </summary>
public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<UserResponseDto> Items, int TotalCount)> GetUsersAsync(UserQueryDto query)
    {
        var q = _db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.ToLower();
            q = q.Where(u => u.FullName.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
            q = q.Where(u => u.Role.ToString() == query.Role);

        if (query.IsActive.HasValue)
            q = q.Where(u => u.IsActive == query.IsActive.Value);

        var total = await q.CountAsync();

        var items = await q
            .OrderBy(u => u.FullName)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(u => ToDto(u))
            .ToListAsync();

        return (items, total);
    }

    public async Task<UserResponseDto?> GetByIdAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        // Uniqueness check: email must not already exist (active or inactive)
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email.ToLower()))
            throw new InvalidOperationException($"Email '{dto.Email}' is already registered.");

        var user = new User
        {
            FullName     = dto.FullName.Trim(),
            Email        = dto.Email.Trim().ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role         = dto.Role,
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return ToDto(user);
    }

    public async Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return null;

        // Check email uniqueness — allow same user to keep their current email
        var emailTaken = await _db.Users
            .AnyAsync(u => u.Email == dto.Email.ToLower() && u.Id != id);
        if (emailTaken)
            throw new InvalidOperationException($"Email '{dto.Email}' is already in use.");

        user.FullName = dto.FullName.Trim();
        user.Email    = dto.Email.Trim().ToLower();
        await _db.SaveChangesAsync();
        return ToDto(user);
    }

    public async Task<bool> ChangeRoleAsync(int id, ChangeUserRoleDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;

        user.Role = dto.Role;
        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Soft-delete — sets IsActive=false. The user record is preserved for audit purposes.
    /// </summary>
    public async Task<bool> DeactivateAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;

        user.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ResetPasswordAsync(int id, ResetPasswordDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _db.SaveChangesAsync();
        return true;
    }

    // ─── mapping ──────────────────────────────────────────────────────────────

    private static UserResponseDto ToDto(User u) => new()
    {
        Id        = u.Id,
        FullName  = u.FullName,
        Email     = u.Email,
        Role      = u.Role.ToString(),
        IsActive  = u.IsActive,
        CreatedAt = u.CreatedAt
    };
}
