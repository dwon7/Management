using HongHaDSS.API.DTOs.Risk;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.Risk;

/// <summary>
/// Cho phép Admin/phòng Đào tạo chỉnh "model base" của DSS (trọng số từng nhân tố, ngưỡng phân loại
/// mức nguy cơ) mà không cần sửa code hay build lại hệ thống - đáp ứng yêu cầu "đánh giá, cải tiến hệ
/// thống thông tin" của đề cương môn học.
/// </summary>
public interface IRiskConfigService
{
    Task<List<RiskFactorConfigDto>> GetFactorsAsync();
    Task<bool> UpdateFactorAsync(int id, RiskFactorConfigUpdateDto dto);
    Task<List<RiskLevelThresholdDto>> GetThresholdsAsync();
    Task<bool> UpdateThresholdAsync(int id, RiskLevelThresholdUpdateDto dto);
}

public class RiskConfigService : IRiskConfigService
{
    private readonly AppDbContext _ctx;
    public RiskConfigService(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<RiskFactorConfigDto>> GetFactorsAsync() =>
        await _ctx.RiskFactorConfigs.OrderBy(x => x.Id)
            .Select(x => new RiskFactorConfigDto { Id = x.Id, FactorCode = x.FactorCode, FactorName = x.FactorName, Weight = x.Weight, IsActive = x.IsActive, Description = x.Description })
            .ToListAsync();

    public async Task<bool> UpdateFactorAsync(int id, RiskFactorConfigUpdateDto dto)
    {
        var entity = await _ctx.RiskFactorConfigs.FindAsync(id);
        if (entity == null) return false;
        entity.Weight = dto.Weight; entity.IsActive = dto.IsActive; entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<List<RiskLevelThresholdDto>> GetThresholdsAsync() =>
        await _ctx.RiskLevelThresholds.OrderBy(x => x.MinScore)
            .Select(x => new RiskLevelThresholdDto { Id = x.Id, RiskLevel = x.RiskLevel, MinScore = x.MinScore, MaxScore = x.MaxScore, Label = x.Label, ColorCode = x.ColorCode, SuggestedAction = x.SuggestedAction })
            .ToListAsync();

    public async Task<bool> UpdateThresholdAsync(int id, RiskLevelThresholdUpdateDto dto)
    {
        var entity = await _ctx.RiskLevelThresholds.FindAsync(id);
        if (entity == null) return false;
        entity.MinScore = dto.MinScore; entity.MaxScore = dto.MaxScore; entity.Label = dto.Label;
        entity.ColorCode = dto.ColorCode; entity.SuggestedAction = dto.SuggestedAction; entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync();
        return true;
    }
}
