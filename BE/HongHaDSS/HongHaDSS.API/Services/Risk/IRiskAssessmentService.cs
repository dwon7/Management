using HongHaDSS.API.DTOs.Risk;

namespace HongHaDSS.API.Services.Risk;

public interface IRiskAssessmentService
{
    /// <summary>Chạy mô hình chấm điểm nguy cơ cho 1 sinh viên hoặc toàn bộ sinh viên đang học, tại 1 học kỳ.</summary>
    Task<List<RiskAssessmentDto>> RunAsync(int? studentId, int semesterId, bool manual = false);

    Task<RiskAssessmentDto?> GetLatestAsync(int studentId);
    Task<List<RiskAssessmentDto>> GetBySemesterAsync(int semesterId);
    Task<List<RiskDistributionItemDto>> GetDistributionAsync(int? semesterId);
}
