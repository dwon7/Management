using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Auth;
using HongHaDSS.API.Repositories;

namespace HongHaDSS.API.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRepository<RefreshToken> _refreshTokens;
    private readonly TokenService _tokenService;
    private readonly IConfiguration _config;

    public AuthService(IUserRepository users, IRepository<RefreshToken> refreshTokens, TokenService tokenService, IConfiguration config)
    {
        _users = users; _refreshTokens = refreshTokens; _tokenService = tokenService; _config = config;
    }

    public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByUsernameAsync(dto.Username);
        if (user == null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new InvalidOperationException("Sai tên đăng nhập hoặc mật khẩu");
        return await IssueTokensAsync(user);
    }

    public async Task<TokenResponseDto> RefreshAsync(string refreshToken)
    {
        var token = await _refreshTokens.FindOneAsync(t => t.Token == refreshToken);
        if (token == null || token.IsRevoked || token.ExpiresAt < DateTime.UtcNow)
            throw new InvalidOperationException("Refresh token không hợp lệ hoặc đã hết hạn");

        var user = await _users.GetByIdAsync(token.UserId);
        if (user == null) throw new InvalidOperationException("Người dùng không tồn tại");

        token.IsRevoked = true;
        _refreshTokens.Update(token);
        await _refreshTokens.SaveChangesAsync();

        return await IssueTokensAsync(user);
    }

    public async Task LogoutAsync(int userId)
    {
        var tokens = await _refreshTokens.FindAsync(t => t.UserId == userId && !t.IsRevoked);
        foreach (var t in tokens) t.IsRevoked = true;
        await _refreshTokens.SaveChangesAsync();
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto)
    {
        if (await _users.GetByUsernameAsync(dto.Username) != null)
            throw new InvalidOperationException("Tên đăng nhập đã tồn tại");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            FullName = dto.FullName,
            Phone = dto.Phone,
            Role = dto.Role,
            StudentId = dto.StudentId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        return new UserResponseDto
        {
            Id = user.Id, Username = user.Username, Email = user.Email, FullName = user.FullName,
            Phone = user.Phone, Role = user.Role, IsActive = user.IsActive, StudentId = user.StudentId
        };
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _users.GetByIdAsync(userId) ?? throw new InvalidOperationException("Người dùng không tồn tại");
        if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash))
            throw new InvalidOperationException("Mật khẩu cũ không đúng");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        _users.Update(user);
        await _users.SaveChangesAsync();
    }

    private async Task<TokenResponseDto> IssueTokensAsync(User user)
    {
        var access = _tokenService.GenerateAccessToken(user);
        var refresh = _tokenService.GenerateRefreshToken();
        var days = int.Parse(_config["Jwt:RefreshTokenDays"]!);

        await _refreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refresh,
            ExpiresAt = DateTime.UtcNow.AddDays(days)
        });
        await _refreshTokens.SaveChangesAsync();

        return new TokenResponseDto { AccessToken = access, RefreshToken = refresh };
    }
}
