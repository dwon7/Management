using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.DTOs.StudyPath;

public class GenerateStudyPathRequestDto
{
    public int StudentId { get; set; }
    public int TargetSemesterId { get; set; }
    public int? MaxCredits { get; set; } // nếu null, engine tự quyết theo mức nguy cơ
}

public class StudyPathRecommendationDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int TargetSemesterId { get; set; }
    public int CourseId { get; set; }
    public string? CourseCode { get; set; }
    public string? CourseName { get; set; }
    public int Credits { get; set; }
    public int Priority { get; set; }
    public RecommendationType RecommendationType { get; set; }
    public string Reason { get; set; } = null!;
    public RecommendationStatus Status { get; set; }
}

public class UpdateRecommendationStatusDto
{
    public RecommendationStatus Status { get; set; }
}
