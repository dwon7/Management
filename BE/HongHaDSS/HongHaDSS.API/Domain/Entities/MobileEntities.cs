using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Domain.Entities;

/// <summary>
/// Hồ sơ lộ trình sinh viên gửi lên cho Cố vấn học tập duyệt (ứng dụng mobile EduForecast).
/// Tương ứng RoadmapSubmission trong docs/api-contracts.md (endpoint 7-11) của FE.
/// </summary>
public class RoadmapSubmission : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public RoadmapSubmissionStatus Status { get; set; } = RoadmapSubmissionStatus.Submitted;
    public string? RejectNote { get; set; }

    public ICollection<RoadmapSubmissionCourse> Courses { get; set; } = new List<RoadmapSubmissionCourse>();
}

/// <summary>Môn sinh viên tick chọn trong 1 lần gửi lộ trình.</summary>
public class RoadmapSubmissionCourse
{
    public int RoadmapSubmissionId { get; set; }
    public RoadmapSubmission RoadmapSubmission { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}

/// <summary>Lịch hẹn tư vấn SV đặt với CVHT (mobile EduForecast) — confirmed ngay, không qua duyệt.</summary>
public class Appointment : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int AdvisorUserId { get; set; }
    public User Advisor { get; set; } = null!;
    public DateTime Date { get; set; }
    public string Slot { get; set; } = null!;
    public string? Note { get; set; }
}

/// <summary>Mẫu nội dung thông báo hàng loạt CVHT gửi sinh viên (A4).</summary>
public class NotificationTemplate : AuditableEntity
{
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
}
