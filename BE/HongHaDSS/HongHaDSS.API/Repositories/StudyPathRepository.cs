using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Repositories;

public class StudyPathRepository : IStudyPathRepository
{
    private readonly AppDbContext _ctx;
    public StudyPathRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<StudyPathRecommendation>> GetPendingByStudentAsync(int studentId) =>
        await _ctx.StudyPathRecommendations
            .Include(x => x.Course)
            .Where(x => x.StudentId == studentId && x.Status == RecommendationStatus.Pending)
            .OrderBy(x => x.Priority)
            .ToListAsync();

    public async Task RemovePendingAsync(int studentId, int targetSemesterId)
    {
        var old = await _ctx.StudyPathRecommendations
            .Where(x => x.StudentId == studentId && x.TargetSemesterId == targetSemesterId && x.Status == RecommendationStatus.Pending)
            .ToListAsync();
        _ctx.StudyPathRecommendations.RemoveRange(old);
    }

    public async Task AddRangeAsync(IEnumerable<StudyPathRecommendation> items) =>
        await _ctx.StudyPathRecommendations.AddRangeAsync(items);

    public async Task<StudyPathRecommendation?> GetByIdAsync(int id) =>
        await _ctx.StudyPathRecommendations.Include(x => x.Course).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> SaveChangesAsync() => await _ctx.SaveChangesAsync() >= 0;
}
