using PharmaPro.Core.DTOs.Auth;

namespace PharmaPro.Core.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
    Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);
}
