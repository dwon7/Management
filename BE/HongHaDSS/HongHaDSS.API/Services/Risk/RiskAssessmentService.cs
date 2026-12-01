using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Risk;
using HongHaDSS.API.Infrastructure;
using HongHaDSS.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.Risk;

/// <summary>
/// "Model base" của hệ hỗ trợ quyết định: tính điểm nguy cơ học tập (0-100) cho từng sinh viên dựa trên
/// 5 nhân tố có thể cấu hình trọng số (RiskFactorConfig): học lực (GPA), tiến độ tích lũy tín chỉ,
/// chuyên cần, kỷ luật, tài chính (học phí). Đây là thành phần cốt lõi phục vụ đề tài "dự báo nguy cơ
/// học tập" - kết quả được lưu vào RiskAssessment để Cố vấn học tập/Phòng Đào tạo tra cứu, đồng thời
/// làm đầu vào cho Study Path Engine (đề xuất lộ trình học).
/// </summary>
public class RiskAssessmentService : IRiskAssessmentService
{
    private readonly AppDbContext _ctx;
    private readonly IRiskRepository _riskRepo;
    private readonly IStudentRepository _studentRepo;

    public RiskAssessmentService(AppDbContext ctx, IRiskRepository riskRepo, IStudentRepository studentRepo)
    {
        _ctx = ctx; _riskRepo = riskRepo; _studentRepo = studentRepo;
    }

    public async Task<List<RiskAssessmentDto>> RunAsync(int? studentId, int semesterId, bool manual = false)
    {
        var students = studentId.HasValue
            ? (await _studentRepo.FindOneAsync(s => s.Id == studentId.Value)) is { } s ? new List<Student> { s } : new List<Student>()
            : await _studentRepo.GetActiveStudentsAsync();

        var factors = await _riskRepo.GetActiveFactorsAsync();
        var thresholds = await _riskRepo.GetThresholdsAsync();
        var results = new List<RiskAssessmentDto>();

        foreach (var student in students)
        {
            var dto = await AssessOneAsync(student, semesterId, factors, thresholds, manual);
            results.Add(dto);
        }

        await _ctx.SaveChangesAsync();
        return results;
    }

    private async Task<RiskAssessmentDto> AssessOneAsync(Student student, int semesterId, List<RiskFactorConfig> factors, List<RiskLevelThreshold> thresholds, bool manual)
    {
        // ---- 1. Thu thập dữ liệu thô ----
        var gradesUpToSemester = await _ctx.GradeRecords
            .Where(g => g.StudentId == student.Id)
            .Join(_ctx.Semesters, g => g.SemesterId, sem => sem.Id, (g, sem) => new { g, sem })
            .ToListAsync();

        var currentSemester = await _ctx.Semesters.FindAsync(semesterId);
        var semesterGrades = gradesUpToSemester.Where(x => x.g.SemesterId == semesterId).Select(x => x.g).ToList();

        decimal cumulativeGpa = ComputeGpa(gradesUpToSemester.Select(x => x.g).ToList());
        decimal semesterGpa = ComputeGpa(semesterGrades);
        var gpaUsed = semesterGrades.Count > 0 ? semesterGpa * 0.6m + cumulativeGpa * 0.4m : cumulativeGpa;

        var attemptedCreditsInSemester = await (from g in _ctx.GradeRecords
                                                  join c in _ctx.Courses on g.CourseId equals c.Id
                                                  where g.StudentId == student.Id && g.SemesterId == semesterId
                                                  select c.Credits).SumAsync();
        var failedCreditsInSemester = await (from g in _ctx.GradeRecords
                                              join c in _ctx.Courses on g.CourseId equals c.Id
                                              where g.StudentId == student.Id && g.SemesterId == semesterId && !g.IsPassed
                                              select c.Credits).SumAsync();

        var major = await _ctx.Majors.FindAsync(student.MajorId);
        var elapsedSemesters = Math.Max(1, (await _ctx.GradeRecords.Where(g => g.StudentId == student.Id).Select(g => g.SemesterId).Distinct().CountAsync()));
        var expectedCredits = major != null && major.TotalSemesters > 0
            ? (decimal)major.TotalCreditsRequired * elapsedSemesters / major.TotalSemesters
            : 0;
        var accumulatedCredits = await (from g in _ctx.GradeRecords
                                         join c in _ctx.Courses on g.CourseId equals c.Id
                                         where g.StudentId == student.Id && g.IsPassed
                                         select c.Credits).SumAsync();

        var attendanceRecords = await _ctx.AttendanceRecords
            .Include(a => a.CourseOffering)
            .Where(a => a.StudentId == student.Id && a.CourseOffering.SemesterId == semesterId)
            .ToListAsync();

        var disciplinaryRecords = await _ctx.DisciplinaryRecords
            .Where(d => d.StudentId == student.Id && d.RecordDate >= DateTime.UtcNow.AddMonths(-12))
            .ToListAsync();

        var tuition = await _ctx.Tuitions.FirstOrDefaultAsync(t => t.StudentId == student.Id && t.SemesterId == semesterId);

        // ---- 2. Quy đổi mỗi nhân tố về điểm rủi ro 0-100 (càng cao càng nguy hiểm) ----
        var gpaRisk = Clamp((2.5m - gpaUsed) / 2.5m * 100m);

        var failRatio = attemptedCreditsInSemester == 0 ? 0 : (decimal)failedCreditsInSemester / attemptedCreditsInSemester;
        var creditDebtRatio = expectedCredits <= 0 ? 0 : Clamp((expectedCredits - accumulatedCredits) / expectedCredits * 100m) / 100m;
        var creditRisk = Clamp(failRatio * 70m + creditDebtRatio * 30m);

        var totalSessions = attendanceRecords.Count;
        var absentSessions = attendanceRecords.Count(a => a.Status == AttendanceStatus.Absent);
        var attendanceRisk = totalSessions == 0 ? 0 : Clamp((decimal)absentSessions / totalSessions * 100m);

        var disciplinaryPoints = disciplinaryRecords.Sum(d => d.Severity switch
        {
            DisciplinarySeverity.Minor => 10m,
            DisciplinarySeverity.Moderate => 30m,
            DisciplinarySeverity.Serious => 60m,
            _ => 0m
        });
        var disciplinaryRisk = Clamp(disciplinaryPoints);

        decimal financeRisk = 0;
        if (tuition != null && tuition.AmountDue > 0)
        {
            var overdueRatio = Clamp((tuition.AmountDue - tuition.AmountPaid) / tuition.AmountDue * 100m);
            financeRisk = tuition.Status == TuitionStatus.Overdue ? Clamp(overdueRatio + 20m) : overdueRatio;
        }

        // ---- 3. Tổng hợp theo trọng số cấu hình (RiskFactorConfig) ----
        decimal Weight(string code) => factors.FirstOrDefault(f => f.FactorCode == code)?.Weight ?? 0;
        var totalWeight = factors.Sum(f => f.Weight);
        if (totalWeight <= 0) totalWeight = 100;

        var totalScore = Clamp(
            (gpaRisk * Weight("GPA") +
             creditRisk * Weight("CREDIT_PROGRESS") +
             attendanceRisk * Weight("ATTENDANCE") +
             disciplinaryRisk * Weight("DISCIPLINARY") +
             financeRisk * Weight("FINANCE")) / totalWeight);

        var level = ClassifyLevel(totalScore, thresholds);
        var threshold = thresholds.FirstOrDefault(t => t.RiskLevel == level);
        var recommendation = BuildRecommendation(level, threshold, gpaRisk, creditRisk, attendanceRisk, disciplinaryRisk, financeRisk);

        // ---- 4. Lưu kết quả (upsert theo student + semester) ----
        var existing = await _ctx.RiskAssessments.FirstOrDefaultAsync(r => r.StudentId == student.Id && r.SemesterId == semesterId);
        var assessment = existing ?? new RiskAssessment { StudentId = student.Id, SemesterId = semesterId };
        assessment.AssessmentDate = DateTime.UtcNow;
        assessment.GpaFactorScore = gpaRisk;
        assessment.CreditProgressFactorScore = creditRisk;
        assessment.AttendanceFactorScore = attendanceRisk;
        assessment.DisciplinaryFactorScore = disciplinaryRisk;
        assessment.FinanceFactorScore = financeRisk;
        assessment.TotalRiskScore = totalScore;
        assessment.RiskLevel = level;
        assessment.Recommendation = recommendation;
        assessment.GeneratedBy = manual ? AssessmentSource.Manual : AssessmentSource.System;
        if (existing == null) await _ctx.RiskAssessments.AddAsync(assessment);
        else assessment.UpdatedAt = DateTime.UtcNow;

        // Tự động cập nhật trạng thái học vụ nếu đang ở mức nguy cơ cao và chưa bị xử lý trước đó
        if ((level == RiskLevel.High || level == RiskLevel.Critical) && student.Status == StudentStatus.Studying)
        {
            student.Status = StudentStatus.Warning;
            _ctx.Students.Update(student);
        }

        return new RiskAssessmentDto
        {
            Id = assessment.Id, StudentId = student.Id, StudentCode = student.StudentCode, StudentName = student.FullName,
            SemesterId = semesterId, AssessmentDate = assessment.AssessmentDate,
            GpaFactorScore = gpaRisk, CreditProgressFactorScore = creditRisk, AttendanceFactorScore = attendanceRisk,
            DisciplinaryFactorScore = disciplinaryRisk, FinanceFactorScore = financeRisk,
            TotalRiskScore = totalScore, RiskLevel = level, Recommendation = recommendation, GeneratedBy = assessment.GeneratedBy
        };
    }

    private static decimal ComputeGpa(List<GradeRecord> grades)
    {
        if (grades.Count == 0) return 2.5m; // chưa có dữ liệu -> coi như trung bình, không thiên lệch nguy cơ
        return Math.Round(grades.Average(g => g.GradePoint4), 2);
    }

    private static decimal Clamp(decimal value) => Math.Max(0, Math.Min(100, value));

    private static RiskLevel ClassifyLevel(decimal score, List<RiskLevelThreshold> thresholds)
    {
        var match = thresholds.FirstOrDefault(t => score >= t.MinScore && score <= t.MaxScore);
        if (match != null) return match.RiskLevel;
        // fallback nếu admin chưa cấu hình đủ ngưỡng
        return score switch { < 25 => RiskLevel.Low, < 50 => RiskLevel.Medium, < 75 => RiskLevel.High, _ => RiskLevel.Critical };
    }

    private static string BuildRecommendation(RiskLevel level, RiskLevelThreshold? threshold, decimal gpa, decimal credit, decimal attendance, decimal discipline, decimal finance)
    {
        var factorsRanked = new[]
        {
            ("học lực (GPA)", gpa), ("tiến độ tích lũy tín chỉ", credit), ("chuyên cần", attendance),
            ("kỷ luật", discipline), ("tài chính/học phí", finance)
        }.OrderByDescending(x => x.Item2).Take(2).Where(x => x.Item2 > 0).Select(x => x.Item1).ToList();

        var factorText = factorsRanked.Count > 0 ? $" Nguyên nhân chính: {string.Join(", ", factorsRanked)}." : "";
        var action = threshold?.SuggestedAction ?? "Theo dõi thêm trong học kỳ tới.";
        return $"Mức nguy cơ: {threshold?.Label ?? level.ToString()}.{factorText} Đề xuất: {action}";
    }

    public async Task<RiskAssessmentDto?> GetLatestAsync(int studentId)
    {
        var a = await _ctx.RiskAssessments.Include(x => x.Student)
            .Where(x => x.StudentId == studentId).OrderByDescending(x => x.AssessmentDate).FirstOrDefaultAsync();
        return a == null ? null : MapToDto(a);
    }

    public async Task<List<RiskAssessmentDto>> GetBySemesterAsync(int semesterId) =>
        (await _riskRepo.GetBySemesterAsync(semesterId)).Select(MapToDto).ToList();

    public async Task<List<RiskDistributionItemDto>> GetDistributionAsync(int? semesterId)
    {
        var query = _ctx.RiskAssessments.AsQueryable();
        if (semesterId.HasValue) query = query.Where(r => r.SemesterId == semesterId.Value);
        else
        {
            // lấy đánh giá gần nhất của mỗi sinh viên nếu không chỉ định học kỳ
            var latestDates = await _ctx.RiskAssessments.GroupBy(r => r.StudentId)
                .Select(g => new { StudentId = g.Key, MaxDate = g.Max(r => r.AssessmentDate) }).ToListAsync();
            var ids = new List<int>();
            foreach (var d in latestDates)
            {
                var a = await _ctx.RiskAssessments.FirstOrDefaultAsync(r => r.StudentId == d.StudentId && r.AssessmentDate == d.MaxDate);
                if (a != null) ids.Add(a.Id);
            }
            query = _ctx.RiskAssessments.Where(r => ids.Contains(r.Id));
        }

        var grouped = await query.GroupBy(r => r.RiskLevel)
            .Select(g => new RiskDistributionItemDto { RiskLevel = g.Key, StudentCount = g.Count() })
            .ToListAsync();

        foreach (var level in Enum.GetValues<RiskLevel>())
            if (!grouped.Any(g => g.RiskLevel == level))
                grouped.Add(new RiskDistributionItemDto { RiskLevel = level, StudentCount = 0 });

        return grouped.OrderBy(g => g.RiskLevel).ToList();
    }

    private static RiskAssessmentDto MapToDto(RiskAssessment a) => new()
    {
        Id = a.Id, StudentId = a.StudentId, StudentCode = a.Student?.StudentCode, StudentName = a.Student?.FullName,
        SemesterId = a.SemesterId, AssessmentDate = a.AssessmentDate,
        GpaFactorScore = a.GpaFactorScore, CreditProgressFactorScore = a.CreditProgressFactorScore,
        AttendanceFactorScore = a.AttendanceFactorScore, DisciplinaryFactorScore = a.DisciplinaryFactorScore,
        FinanceFactorScore = a.FinanceFactorScore, TotalRiskScore = a.TotalRiskScore, RiskLevel = a.RiskLevel,
        Recommendation = a.Recommendation, GeneratedBy = a.GeneratedBy
    };
}
