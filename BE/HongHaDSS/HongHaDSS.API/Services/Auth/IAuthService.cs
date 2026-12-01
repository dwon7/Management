using HongHaDSS.API.DTOs.Auth;

namespace HongHaDSS.API.Services.Auth;

public interface IAuthService
{
    Task<TokenResponseDto> LoginAsync(LoginDto dto);
    Task<TokenResponseDto> RefreshAsync(string refreshToken);
    Task LogoutAsync(int userId);
    Task<UserResponseDto> CreateUserAsync(CreateUserDto dto);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
}
