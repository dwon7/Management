using HongHaDSS.API.Domain.Entities;

namespace HongHaDSS.API.Repositories;

public interface IStudyPathRepository
{
    Task<List<StudyPathRecommendation>> GetPendingByStudentAsync(int studentId);
    Task RemovePendingAsync(int studentId, int targetSemesterId);
    Task AddRangeAsync(IEnumerable<StudyPathRecommendation> items);
    Task<StudyPathRecommendation?> GetByIdAsync(int id);
    Task<bool> SaveChangesAsync();
}
