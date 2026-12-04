using System.ComponentModel.DataAnnotations;
using PharmaPro.Core.Enums;

namespace PharmaPro.Core.DTOs.User;

public class CreateUserDto
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }
}

public class UpdateUserDto
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;
}

public class ChangeUserRoleDto
{
    [Required]
    public UserRole Role { get; set; }
}

public class ResetPasswordDto
{
    [Required, MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;
}

public class UserResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserQueryDto
{
    public string? Search { get; set; }     // filter by name or email
    public string? Role { get; set; }       // filter by role string
    public bool? IsActive { get; set; }     // filter by status
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
