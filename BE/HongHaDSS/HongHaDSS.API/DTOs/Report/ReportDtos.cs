using HongHaDSS.API.DTOs.Risk;

namespace HongHaDSS.API.DTOs.Report;

/// <summary>Tổng hợp cho trang Dashboard dành cho Admin/Cố vấn - thể hiện khía cạnh "phân tích dữ liệu" của đề tài.</summary>
public class DashboardSummaryDto
{
    public int TotalStudents { get; set; }
    public int TotalStudying { get; set; }
    public int TotalWarning { get; set; }
    public int TotalSuspended { get; set; }
    public int TotalGraduated { get; set; }
    public List<RiskDistributionItemDto> RiskDistribution { get; set; } = new();
    public List<MajorRiskStatDto> RiskByMajor { get; set; } = new();
    public int PendingStudyPathRecommendations { get; set; }
    public int UpcomingAdvisingSessions { get; set; }
}

public class MajorRiskStatDto
{
    public int MajorId { get; set; }
    public string MajorName { get; set; } = null!;
    public int LowCount { get; set; }
    public int MediumCount { get; set; }
    public int HighCount { get; set; }
    public int CriticalCount { get; set; }
}
