using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Mobile;

namespace HongHaDSS.API.Services.Mobile;

/// <summary>
/// RoadmapEngine server-side — PHẢI khớp FE/EduForecast/lib/core/engines/roadmap_engine.dart
/// và docs/business-rules.md mục 2. P1 = môn nợ (F) đang chặn môn chưa học; P2 = môn đúng
/// khung đào tạo đã đủ tiên quyết; P3 = môn nợ không chặn ai (học lại giảm nợ). Khống chế
/// tổng tín chỉ gợi ý theo mức rủi ro (Đỏ ≤15 / Vàng ≤18 / Xanh ≤22), lấp theo thứ tự ưu tiên.
/// </summary>
public static class MobileRoadmapEngine
{
    private static readonly Dictionary<MobileRiskLevel, int> CreditCaps = new()
    {
        [MobileRiskLevel.Red] = 15,
        [MobileRiskLevel.Yellow] = 18,
        [MobileRiskLevel.Green] = 22,
    };

    private static bool IsFailed(MobileTranscriptEntryDto e) => e.Grade < 1.0m;

    public static List<MobileCourseSuggestionDto> Recommend(
        List<MobileTranscriptEntryDto> transcript,
        List<MobileCurriculumCourseDto> curriculum,
        MobileRiskLevel riskLevel)
    {
        var taken = new Dictionary<string, MobileTranscriptEntryDto>();
        foreach (var e in transcript) taken[e.CourseId] = e; // lần học gần nhất thắng (khớp ghi đè Dictionary của Dart)

        var p1 = new List<MobileCourseSuggestionDto>();
        var p2 = new List<MobileCourseSuggestionDto>();
        var p3 = new List<MobileCourseSuggestionDto>();

        foreach (var course in curriculum)
        {
            taken.TryGetValue(course.CourseId, out var entry);
            if (entry != null && !IsFailed(entry)) continue; // đã qua, không gợi ý lại

            if (entry != null && IsFailed(entry))
            {
                var retakeable = course.Prerequisites.All(p => taken.TryGetValue(p, out var pe) && !IsFailed(pe));
                if (!retakeable) continue; // chính tiên quyết của môn này còn nợ -> locked, không gợi ý ngay

                if (BlocksUntaken(course.CourseId, curriculum, taken))
                    p1.Add(Suggest(course, 1, "Môn nợ chặn môn tiên quyết — bắt buộc học lại để mở khóa"));
                else
                    p3.Add(Suggest(course, 3, "Học lại để giảm tín chỉ nợ, nâng CPA"));
                continue;
            }

            var prerequisitesPassed = course.Prerequisites.All(p => taken.TryGetValue(p, out var pe) && !IsFailed(pe));
            if (!prerequisitesPassed) continue;
            if (course.FrameworkSemester <= 5)
                p2.Add(Suggest(course, 2, "Môn bắt buộc đúng khung đào tạo"));
        }

        var cap = CreditCaps[riskLevel];
        var result = new List<MobileCourseSuggestionDto>();
        var total = 0;
        foreach (var s in p1.Concat(p2).Concat(p3))
        {
            if (total + s.Credits > cap) continue; // bỏ qua môn làm vượt trần, thử tiếp môn sau
            result.Add(s);
            total += s.Credits;
        }
        return result;
    }

    private static bool BlocksUntaken(string courseId, List<MobileCurriculumCourseDto> curriculum, Dictionary<string, MobileTranscriptEntryDto> taken) =>
        curriculum.Any(c => c.Prerequisites.Contains(courseId) && !taken.ContainsKey(c.CourseId));

    private static MobileCourseSuggestionDto Suggest(MobileCurriculumCourseDto c, int priority, string reason) => new()
    {
        CourseId = c.CourseId,
        CourseName = c.CourseName,
        Credits = c.Credits,
        PriorityLevel = priority,
        Reason = reason
    };

    /// <summary>Trạng thái từng môn cho tab "Cây môn học tiên quyết": passed/failed/available/locked.</summary>
    public static List<MobilePrerequisiteNodeDto> PrerequisiteTree(
        List<MobileTranscriptEntryDto> transcript,
        List<MobileCurriculumCourseDto> curriculum)
    {
        var taken = new Dictionary<string, MobileTranscriptEntryDto>();
        foreach (var e in transcript) taken[e.CourseId] = e;

        var result = new List<MobilePrerequisiteNodeDto>();
        foreach (var course in curriculum)
        {
            taken.TryGetValue(course.CourseId, out var entry);
            string status;
            if (entry == null)
            {
                var unlocked = course.Prerequisites.All(p => taken.TryGetValue(p, out var pe) && !IsFailed(pe));
                status = unlocked ? "available" : "locked";
            }
            else
            {
                status = IsFailed(entry) ? "failed" : "passed";
            }
            result.Add(new MobilePrerequisiteNodeDto { Course = course, Status = status });
        }
        return result;
    }
}
