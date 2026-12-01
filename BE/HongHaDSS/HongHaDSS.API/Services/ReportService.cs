using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Report;
using HongHaDSS.API.DTOs.Risk;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services;

/// <summary>Tổng hợp số liệu phục vụ Dashboard - thể hiện khía cạnh "phân tích dữ liệu trong hệ thống
/// thông tin quản lý" của đề cương môn học.</summary>
public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardAsync();
}

public class ReportService : IReportService
{
    private readonly AppDbContext _ctx;
    public ReportService(AppDbContext ctx) => _ctx = ctx;

    public async Task<DashboardSummaryDto> GetDashboardAsync()
    {
        var statusCounts = await _ctx.Students.GroupBy(s => s.Status)
            .Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
        int Count(StudentStatus st) => statusCounts.FirstOrDefault(x => x.Key == st)?.Count ?? 0;

        // Đánh giá nguy cơ gần nhất của mỗi sinh viên
        var latestDates = await _ctx.RiskAssessments.GroupBy(r => r.StudentId)
            .Select(g => new { StudentId = g.Key, MaxDate = g.Max(r => r.AssessmentDate) }).ToListAsync();

        var latestAssessments = new List<(int StudentId, int MajorId, string MajorName, RiskLevel Level)>();
        foreach (var d in latestDates)
        {
            var a = await _ctx.RiskAssessments.Include(r => r.Student).ThenInclude(s => s.Major)
                .FirstOrDefaultAsync(r => r.StudentId == d.StudentId && r.AssessmentDate == d.MaxDate);
            if (a?.Student != null)
                latestAssessments.Add((a.StudentId, a.Student.MajorId, a.Student.Major.Name, a.RiskLevel));
        }

        var riskDistribution = Enum.GetValues<RiskLevel>()
            .Select(level => new RiskDistributionItemDto { RiskLevel = level, StudentCount = latestAssessments.Count(x => x.Level == level) })
            .ToList();

        var riskByMajor = latestAssessments.GroupBy(x => new { x.MajorId, x.MajorName })
            .Select(g => new MajorRiskStatDto
            {
                MajorId = g.Key.MajorId, MajorName = g.Key.MajorName,
                LowCount = g.Count(x => x.Level == RiskLevel.Low),
                MediumCount = g.Count(x => x.Level == RiskLevel.Medium),
                HighCount = g.Count(x => x.Level == RiskLevel.High),
                CriticalCount = g.Count(x => x.Level == RiskLevel.Critical)
            }).ToList();

        return new DashboardSummaryDto
        {
            TotalStudents = await _ctx.Students.CountAsync(),
            TotalStudying = Count(StudentStatus.Studying),
            TotalWarning = Count(StudentStatus.Warning),
            TotalSuspended = Count(StudentStatus.Suspended),
            TotalGraduated = Count(StudentStatus.Graduated),
            RiskDistribution = riskDistribution,
            RiskByMajor = riskByMajor,
            PendingStudyPathRecommendations = await _ctx.StudyPathRecommendations.CountAsync(r => r.Status == RecommendationStatus.Pending),
            UpcomingAdvisingSessions = await _ctx.AdvisingSessions.CountAsync(s => s.Status == AdvisingStatus.Scheduled && s.SessionDate >= DateTime.UtcNow)
        };
    }
}
