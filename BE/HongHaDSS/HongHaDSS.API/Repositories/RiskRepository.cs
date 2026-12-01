using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Repositories;

public class RiskRepository : IRiskRepository
{
    private readonly AppDbContext _ctx;
    public RiskRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<RiskFactorConfig>> GetActiveFactorsAsync() =>
        await _ctx.RiskFactorConfigs.Where(x => x.IsActive).ToListAsync();

    public async Task<List<RiskLevelThreshold>> GetThresholdsAsync() =>
        await _ctx.RiskLevelThresholds.OrderBy(x => x.MinScore).ToListAsync();

    public async Task<RiskAssessment?> GetLatestForStudentAsync(int studentId) =>
        await _ctx.RiskAssessments
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.AssessmentDate)
            .FirstOrDefaultAsync();

    public async Task<List<RiskAssessment>> GetBySemesterAsync(int semesterId) =>
        await _ctx.RiskAssessments
            .Include(x => x.Student)
            .Where(x => x.SemesterId == semesterId)
            .ToListAsync();

    public async Task AddAssessmentAsync(RiskAssessment assessment) =>
        await _ctx.RiskAssessments.AddAsync(assessment);

    public async Task<bool> SaveChangesAsync() => await _ctx.SaveChangesAsync() >= 0;
}
