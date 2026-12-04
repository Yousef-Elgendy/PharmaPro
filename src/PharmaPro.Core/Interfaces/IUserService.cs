using PharmaPro.Core.DTOs.Common;
using PharmaPro.Core.DTOs.User;

namespace PharmaPro.Core.Interfaces;

public interface IUserService
{
    Task<(IEnumerable<UserResponseDto> Items, int TotalCount)> GetUsersAsync(UserQueryDto query);
    Task<UserResponseDto?> GetByIdAsync(int id);
    Task<UserResponseDto> CreateAsync(CreateUserDto dto);
    Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto);
    Task<bool> ChangeRoleAsync(int id, ChangeUserRoleDto dto);
    Task<bool> DeactivateAsync(int id);
    Task<bool> ResetPasswordAsync(int id, ResetPasswordDto dto);
}
