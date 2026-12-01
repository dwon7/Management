using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.StudyPath;
using HongHaDSS.API.Infrastructure;
using HongHaDSS.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.StudyPath;

/// <summary>
/// "Study Path Engine" - thành phần thứ hai của hệ hỗ trợ quyết định: dựa trên chương trình đào tạo
/// (CurriculumItem), quan hệ môn tiên quyết (CoursePrerequisite), kết quả học tập hiện có và mức độ
/// nguy cơ học tập (RiskAssessment) để đề xuất môn học/học lại cho học kỳ tiếp theo, đồng thời đề xuất
/// mức tải tín chỉ phù hợp (giảm tải nếu sinh viên đang ở mức nguy cơ cao).
/// </summary>
public class StudyPathService : IStudyPathService
{
    private readonly AppDbContext _ctx;
    private readonly IStudyPathRepository _repo;

    public StudyPathService(AppDbContext ctx, IStudyPathRepository repo) { _ctx = ctx; _repo = repo; }

    public async Task<List<StudyPathRecommendationDto>> GenerateAsync(GenerateStudyPathRequestDto dto)
    {
        var student = await _ctx.Students.FindAsync(dto.StudentId) ?? throw new InvalidOperationException("Không tìm thấy sinh viên");

        var latestRisk = await _ctx.RiskAssessments.Where(r => r.StudentId == dto.StudentId)
            .OrderByDescending(r => r.AssessmentDate).FirstOrDefaultAsync();

        var maxCredits = dto.MaxCredits ?? latestRisk?.RiskLevel switch
        {
            RiskLevel.Critical => 12,
            RiskLevel.High => 16,
            RiskLevel.Medium => 18,
            _ => 20
        };

        var curriculum = await _ctx.CurriculumItems
            .Include(c => c.Course).ThenInclude(c => c.Prerequisites)
            .Where(c => c.MajorId == student.MajorId)
            .OrderBy(c => c.RecommendedSemesterNumber)
            .ToListAsync();

        var grades = await _ctx.GradeRecords.Where(g => g.StudentId == dto.StudentId).ToListAsync();
        var passedCourseIds = grades.Where(g => g.IsPassed).Select(g => g.CourseId).ToHashSet();
        // Môn trượt mà chưa có lượt học sau đó đạt
        var failedCourseIds = grades.Where(g => !g.IsPassed).Select(g => g.CourseId).Except(passedCourseIds).ToHashSet();

        var recommendations = new List<StudyPathRecommendation>();
        var usedCredits = 0;

        // 1) Ưu tiên cao nhất: học lại các môn đã trượt
        foreach (var courseId in failedCourseIds)
        {
            var item = curriculum.FirstOrDefault(c => c.CourseId == courseId);
            var course = item?.Course ?? await _ctx.Courses.FindAsync(courseId);
            if (course == null) continue;
            if (usedCredits + course.Credits > maxCredits) continue;

            recommendations.Add(new StudyPathRecommendation
            {
                StudentId = dto.StudentId,
                TargetSemesterId = dto.TargetSemesterId,
                CourseId = courseId,
                Priority = 1,
                RecommendationType = RecommendationType.Retake,
                Reason = $"Sinh viên chưa đạt môn {course.Name} (cần học lại để tích lũy đủ tín chỉ tốt nghiệp).",
                Status = RecommendationStatus.Pending
            });
            usedCredits += course.Credits;
        }

        // 2) Môn mới theo đúng tiến độ CTĐT, chỉ khi đã hoàn thành đủ môn tiên quyết
        var remainingItems = curriculum
            .Where(c => !passedCourseIds.Contains(c.CourseId) && !failedCourseIds.Contains(c.CourseId))
            .OrderBy(c => c.RecommendedSemesterNumber);

        foreach (var item in remainingItems)
        {
            if (usedCredits >= maxCredits) break;
            var prereqIds = item.Course.Prerequisites.Select(p => p.PrerequisiteCourseId).ToList();
            var prereqSatisfied = prereqIds.Count == 0 || prereqIds.All(passedCourseIds.Contains);
            if (!prereqSatisfied) continue;
            if (usedCredits + item.Course.Credits > maxCredits) continue;

            recommendations.Add(new StudyPathRecommendation
            {
                StudentId = dto.StudentId,
                TargetSemesterId = dto.TargetSemesterId,
                CourseId = item.CourseId,
                Priority = 2 + item.RecommendedSemesterNumber,
                RecommendationType = item.IsRequired ? RecommendationType.NewCourse : RecommendationType.Elective,
                Reason = prereqIds.Count == 0
                    ? $"Môn {item.Course.Name} thuộc chương trình đào tạo, dự kiến học ở kỳ thứ {item.RecommendedSemesterNumber}, không yêu cầu môn tiên quyết."
                    : $"Môn {item.Course.Name} đã đủ điều kiện tiên quyết, phù hợp để đăng ký theo đúng tiến độ.",
                Status = RecommendationStatus.Pending
            });
            usedCredits += item.Course.Credits;
        }

        // 3) Nếu nguy cơ cao/rất cao mà tải vẫn vượt ngưỡng an toàn -> thêm khuyến nghị giảm tải riêng
        if (latestRisk is { RiskLevel: RiskLevel.High or RiskLevel.Critical } && usedCredits > 0)
        {
            recommendations.Insert(0, new StudyPathRecommendation
            {
                StudentId = dto.StudentId,
                TargetSemesterId = dto.TargetSemesterId,
                CourseId = recommendations[0].CourseId, // gắn tạm vào môn ưu tiên đầu để có khóa ngoại hợp lệ
                Priority = 0,
                RecommendationType = RecommendationType.ReduceLoad,
                Reason = $"Sinh viên đang ở mức nguy cơ {(latestRisk.RiskLevel == RiskLevel.Critical ? "rất cao" : "cao")} " +
                         $"(điểm {latestRisk.TotalRiskScore}/100) - khuyến nghị đăng ký tối đa {maxCredits} tín chỉ trong học kỳ tới và tăng cường gặp cố vấn học tập.",
                Status = RecommendationStatus.Pending
            });
        }

        await _repo.RemovePendingAsync(dto.StudentId, dto.TargetSemesterId);
        await _repo.AddRangeAsync(recommendations);
        await _repo.SaveChangesAsync();

        return await GetPendingAsync(dto.StudentId);
    }

    public async Task<List<StudyPathRecommendationDto>> GetPendingAsync(int studentId) =>
        (await _repo.GetPendingByStudentAsync(studentId)).Select(ToDto).ToList();

    public async Task<bool> UpdateStatusAsync(int id, RecommendationStatus status, int reviewerUserId)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        entity.Status = status;
        entity.ReviewedByUserId = reviewerUserId;
        entity.UpdatedAt = DateTime.UtcNow;
        return await _repo.SaveChangesAsync();
    }

    private static StudyPathRecommendationDto ToDto(StudyPathRecommendation r) => new()
    {
        Id = r.Id, StudentId = r.StudentId, TargetSemesterId = r.TargetSemesterId, CourseId = r.CourseId,
        CourseCode = r.Course?.Code, CourseName = r.Course?.Name, Credits = r.Course?.Credits ?? 0,
        Priority = r.Priority, RecommendationType = r.RecommendationType, Reason = r.Reason, Status = r.Status
    };
}
