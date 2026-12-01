using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Advising;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services;

/// <summary>Ghi nhận hoạt động tư vấn giữa Cố vấn học tập và Sinh viên - bổ trợ "con người" cho DSS.</summary>
public interface IAdvisingService
{
    Task<AdvisingSessionDto> CreateAsync(AdvisingSessionCreateDto dto, int advisorUserId);
    Task<bool> UpdateAsync(int id, AdvisingSessionUpdateDto dto);
    Task<List<AdvisingSessionDto>> GetByStudentAsync(int studentId);
    Task<List<AdvisingSessionDto>> GetByAdvisorAsync(int advisorUserId);
}

public class AdvisingService : IAdvisingService
{
    private readonly AppDbContext _ctx;
    public AdvisingService(AppDbContext ctx) => _ctx = ctx;

    private static AdvisingSessionDto ToDto(AdvisingSession s) => new()
    {
        Id = s.Id, StudentId = s.StudentId, StudentName = s.Student?.FullName, AdvisorUserId = s.AdvisorUserId,
        AdvisorName = s.Advisor?.FullName, SessionDate = s.SessionDate, Content = s.Content, ActionPlan = s.ActionPlan, Status = s.Status
    };

    public async Task<AdvisingSessionDto> CreateAsync(AdvisingSessionCreateDto dto, int advisorUserId)
    {
        var entity = new AdvisingSession
        {
            StudentId = dto.StudentId, AdvisorUserId = advisorUserId, SessionDate = dto.SessionDate,
            Content = dto.Content, ActionPlan = dto.ActionPlan
        };
        _ctx.AdvisingSessions.Add(entity);
        await _ctx.SaveChangesAsync();
        var saved = await _ctx.AdvisingSessions.Include(s => s.Student).Include(s => s.Advisor).FirstAsync(s => s.Id == entity.Id);
        return ToDto(saved);
    }

    public async Task<bool> UpdateAsync(int id, AdvisingSessionUpdateDto dto)
    {
        var entity = await _ctx.AdvisingSessions.FindAsync(id);
        if (entity == null) return false;
        entity.SessionDate = dto.SessionDate; entity.Content = dto.Content; entity.ActionPlan = dto.ActionPlan;
        entity.Status = dto.Status; entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<List<AdvisingSessionDto>> GetByStudentAsync(int studentId) =>
        await _ctx.AdvisingSessions.Include(s => s.Student).Include(s => s.Advisor)
            .Where(s => s.StudentId == studentId).OrderByDescending(s => s.SessionDate)
            .Select(s => ToDto(s)).ToListAsync();

    public async Task<List<AdvisingSessionDto>> GetByAdvisorAsync(int advisorUserId) =>
        await _ctx.AdvisingSessions.Include(s => s.Student).Include(s => s.Advisor)
            .Where(s => s.AdvisorUserId == advisorUserId).OrderByDescending(s => s.SessionDate)
            .Select(s => ToDto(s)).ToListAsync();
}
