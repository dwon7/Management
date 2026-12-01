using HongHaDSS.API.Infrastructure;
using HongHaDSS.API.Services.Risk;
using HongHaDSS.API.Services.StudyPath;
using HongHaDSS.API.DTOs.StudyPath;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.BackgroundJobs;

/// <summary>
/// Job chạy định kỳ (qua Hangfire, lưu trữ trên MySQL - thay cho Hangfire.Mongo của bản LibrarySystem):
/// tự động chấm lại điểm nguy cơ học tập cho toàn bộ sinh viên đang học ở học kỳ hiện tại, sau đó sinh
/// đề xuất lộ trình học cho các sinh viên thuộc nhóm nguy cơ cao/rất cao để Cố vấn học tập xử lý trước.
/// Thể hiện khía cạnh "cài đặt và bảo trì hệ thống" (tác vụ nền tự động) của đề cương môn học.
/// </summary>
public class RiskScanJob
{
    private readonly AppDbContext _ctx;
    private readonly IRiskAssessmentService _riskService;
    private readonly IStudyPathService _studyPathService;
    private readonly ILogger<RiskScanJob> _logger;

    public RiskScanJob(AppDbContext ctx, IRiskAssessmentService riskService, IStudyPathService studyPathService, ILogger<RiskScanJob> logger)
    {
        _ctx = ctx; _riskService = riskService; _studyPathService = studyPathService; _logger = logger;
    }

    public async Task RunDailyScanAsync()
    {
        var currentSemester = await _ctx.Semesters
            .Where(s => s.Status == Domain.Enums.SemesterStatus.InProgress)
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync();

        if (currentSemester == null)
        {
            _logger.LogWarning("RiskScanJob: không có học kỳ nào đang diễn ra (Status=InProgress), bỏ qua lần chạy này.");
            return;
        }

        _logger.LogInformation("RiskScanJob: bắt đầu tính điểm nguy cơ cho học kỳ {SemesterId}", currentSemester.Id);
        var results = await _riskService.RunAsync(studentId: null, semesterId: currentSemester.Id, manual: false);
        _logger.LogInformation("RiskScanJob: đã đánh giá {Count} sinh viên", results.Count);

        var highRiskStudentIds = results
            .Where(r => r.RiskLevel is Domain.Enums.RiskLevel.High or Domain.Enums.RiskLevel.Critical)
            .Select(r => r.StudentId)
            .ToList();

        foreach (var studentId in highRiskStudentIds)
        {
            try
            {
                await _studyPathService.GenerateAsync(new GenerateStudyPathRequestDto
                {
                    StudentId = studentId,
                    TargetSemesterId = currentSemester.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RiskScanJob: lỗi khi sinh đề xuất lộ trình cho sinh viên {StudentId}", studentId);
            }
        }

        _logger.LogInformation("RiskScanJob: hoàn tất, {Count} sinh viên nguy cơ cao/rất cao được sinh đề xuất lộ trình học.", highRiskStudentIds.Count);
    }
}
