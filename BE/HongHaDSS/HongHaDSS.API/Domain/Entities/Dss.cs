using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Domain.Entities;

/// <summary>
/// Bảng cấu hình trọng số của mô hình chấm điểm nguy cơ (Model base của DSS).
/// Admin có thể chỉnh trọng số (%) của từng nhân tố mà KHÔNG cần sửa code -> thể hiện khả năng
/// "cải tiến hệ thống thông tin" theo yêu cầu môn học.
/// </summary>
public class RiskFactorConfig : AuditableEntity
{
    public string FactorCode { get; set; } = null!;  // GPA, CREDIT_PROGRESS, ATTENDANCE, DISCIPLINARY, FINANCE
    public string FactorName { get; set; } = null!;
    public decimal Weight { get; set; }               // % trọng số, tổng các factor Active phải = 100
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

/// <summary>Ngưỡng phân loại mức độ nguy cơ dựa trên tổng điểm 0-100 (cũng có thể chỉnh được).</summary>
public class RiskLevelThreshold : AuditableEntity
{
    public RiskLevel RiskLevel { get; set; }
    public decimal MinScore { get; set; }
    public decimal MaxScore { get; set; }
    public string Label { get; set; } = null!;       // "An toàn", "Cần theo dõi", "Nguy cơ cao", "Nguy cơ rất cao"
    public string ColorCode { get; set; } = "#22c55e";
    public string SuggestedAction { get; set; } = null!;
}

/// <summary>
/// Kết quả đánh giá nguy cơ học tập của một sinh viên tại một học kỳ - đầu ra chính của DSS.
/// Lưu lại điểm từng nhân tố để giải trình "vì sao" hệ thống đưa ra khuyến nghị (yếu tố minh bạch của DSS).
/// </summary>
public class RiskAssessment : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;
    public DateTime AssessmentDate { get; set; } = DateTime.UtcNow;

    public decimal GpaFactorScore { get; set; }
    public decimal CreditProgressFactorScore { get; set; }
    public decimal AttendanceFactorScore { get; set; }
    public decimal DisciplinaryFactorScore { get; set; }
    public decimal FinanceFactorScore { get; set; }

    public decimal TotalRiskScore { get; set; }       // 0-100, càng cao càng nguy hiểm
    public RiskLevel RiskLevel { get; set; }
    public string Recommendation { get; set; } = null!; // diễn giải tự động cho cố vấn
    public AssessmentSource GeneratedBy { get; set; } = AssessmentSource.System;
}

/// <summary>
/// Đề xuất lộ trình học (môn nên học/học lại ở kỳ tiếp theo) - đầu ra thứ hai của DSS.
/// Sinh ra từ Study Path Engine dựa trên CTĐT, môn tiên quyết, kết quả học tập và mức độ nguy cơ.
/// </summary>
public class StudyPathRecommendation : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int TargetSemesterId { get; set; }          // kỳ học dự kiến áp dụng đề xuất
    public Semester TargetSemester { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int Priority { get; set; }                   // 1 = ưu tiên cao nhất
    public RecommendationType RecommendationType { get; set; }
    public string Reason { get; set; } = null!;
    public RecommendationStatus Status { get; set; } = RecommendationStatus.Pending;
    public int? ReviewedByUserId { get; set; }           // cố vấn duyệt
    public User? ReviewedBy { get; set; }
}

/// <summary>Buổi tư vấn học tập giữa cố vấn và sinh viên (ghi nhận hoạt động tư vấn con người, bổ trợ cho DSS).</summary>
public class AdvisingSession : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int AdvisorUserId { get; set; }
    public User Advisor { get; set; } = null!;
    public DateTime SessionDate { get; set; }
    public string Content { get; set; } = null!;
    public string? ActionPlan { get; set; }
    public AdvisingStatus Status { get; set; } = AdvisingStatus.Scheduled;
}
