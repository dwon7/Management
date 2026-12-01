using HongHaDSS.API.Domain.Entities;

namespace HongHaDSS.API.Repositories;

public interface IRiskRepository
{
    Task<List<RiskFactorConfig>> GetActiveFactorsAsync();
    Task<List<RiskLevelThreshold>> GetThresholdsAsync();
    Task<RiskAssessment?> GetLatestForStudentAsync(int studentId);
    Task<List<RiskAssessment>> GetBySemesterAsync(int semesterId);
    Task AddAssessmentAsync(RiskAssessment assessment);
    Task<bool> SaveChangesAsync();
}
