using HongHaDSS.API.DTOs.StudyPath;

namespace HongHaDSS.API.Services.StudyPath;

public interface IStudyPathService
{
    /// <summary>Sinh đề xuất lộ trình học cho 1 sinh viên ở 1 học kỳ mục tiêu.</summary>
    Task<List<StudyPathRecommendationDto>> GenerateAsync(GenerateStudyPathRequestDto dto);
    Task<List<StudyPathRecommendationDto>> GetPendingAsync(int studentId);
    Task<bool> UpdateStatusAsync(int id, Domain.Enums.RecommendationStatus status, int reviewerUserId);
}
