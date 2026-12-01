namespace HongHaDSS.API.Domain.Entities;

/// <summary>Lớp cơ sở cho các bảng cần theo dõi thời điểm tạo/sửa (audit tối giản, thay thế BaseEntity Mongo).</summary>
public abstract class AuditableEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
