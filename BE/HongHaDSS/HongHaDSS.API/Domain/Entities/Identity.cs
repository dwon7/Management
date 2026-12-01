using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Domain.Entities;

/// <summary>Tài khoản đăng nhập hệ thống (Admin phòng Đào tạo/CTSV, Cố vấn học tập, Sinh viên).</summary>
public class User : AuditableEntity
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public UserRole Role { get; set; } = UserRole.Student;
    public bool IsActive { get; set; } = true;

    // Nếu Role = Student thì liên kết 1-1 tới hồ sơ sinh viên
    public int? StudentId { get; set; }
    public Student? Student { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public class RefreshToken : AuditableEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
}
