using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Domain.Entities;

/// <summary>Thông báo gửi tới người dùng (cảnh báo nguy cơ, lịch tư vấn, học phí...).</summary>
public class Notification : AuditableEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public NotificationType Type { get; set; } = NotificationType.General;
    public bool IsRead { get; set; }
}

/// <summary>Nhật ký thao tác hệ thống - phục vụ yêu cầu "đánh giá, cải tiến hệ thống thông tin" (audit/trace).</summary>
public class AuditLog
{
    public long Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = null!;     // Create/Update/Delete/RunRiskEngine...
    public string EntityName { get; set; } = null!;
    public string? EntityId { get; set; }
    public string? Detail { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
