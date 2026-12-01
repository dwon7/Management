using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Common;
using HongHaDSS.API.DTOs.Student;
using HongHaDSS.API.Infrastructure;
using HongHaDSS.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services;

public interface IStudentService
{
    Task<PagedResult<StudentResponseDto>> SearchAsync(string? keyword, int? majorId, string? status, int page, int pageSize);
    Task<StudentDetailDto?> GetDetailAsync(int id);
    Task<StudentResponseDto> CreateAsync(StudentCreateDto dto);
    Task<bool> UpdateAsync(int id, StudentUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly AppDbContext _ctx;
    public StudentService(IStudentRepository repo, AppDbContext ctx) { _repo = repo; _ctx = ctx; }

    private static StudentResponseDto ToDto(Student s) => new()
    {
        Id = s.Id, StudentCode = s.StudentCode, FullName = s.FullName, DateOfBirth = s.DateOfBirth,
        Gender = s.Gender, Email = s.Email, Phone = s.Phone, CohortYear = s.CohortYear, Status = s.Status,
        MajorId = s.MajorId, MajorName = s.Major?.Name ?? "", ClassRoomId = s.ClassRoomId, ClassRoomName = s.ClassRoom?.Name
    };

    public async Task<PagedResult<StudentResponseDto>> SearchAsync(string? keyword, int? majorId, string? status, int page, int pageSize)
    {
        var (items, total) = await _repo.SearchAsync(keyword, majorId, status, page, pageSize);
        return new PagedResult<StudentResponseDto> { Items = items.Select(ToDto).ToList(), Total = total, Page = page, PageSize = pageSize };
    }

    public async Task<StudentDetailDto?> GetDetailAsync(int id)
    {
        var s = await _repo.GetWithDetailsAsync(id);
        if (s == null) return null;

        var grades = await _ctx.GradeRecords.Where(g => g.StudentId == id).ToListAsync();
        var totalCredits = await _ctx.GradeRecords.Where(g => g.StudentId == id && g.IsPassed)
            .Join(_ctx.Courses, g => g.CourseId, c => c.Id, (g, c) => c.Credits).SumAsync();
        decimal cumulativeGpa = 0;
        if (grades.Count > 0)
        {
            var weighted = await (from g in _ctx.GradeRecords
                                   join c in _ctx.Courses on g.CourseId equals c.Id
                                   where g.StudentId == id
                                   select new { g.GradePoint4, c.Credits }).ToListAsync();
            var totalAttempted = weighted.Sum(x => x.Credits);
            cumulativeGpa = totalAttempted == 0 ? 0 : Math.Round(weighted.Sum(x => x.GradePoint4 * x.Credits) / totalAttempted, 2);
        }
        var failedCount = grades.Count(g => !g.IsPassed);

        var latestRisk = await _ctx.RiskAssessments.Where(r => r.StudentId == id)
            .OrderByDescending(r => r.AssessmentDate).FirstOrDefaultAsync();

        var dto = ToDto(s);
        return new StudentDetailDto
        {
            Id = dto.Id, StudentCode = dto.StudentCode, FullName = dto.FullName, DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender, Email = dto.Email, Phone = dto.Phone, CohortYear = dto.CohortYear, Status = dto.Status,
            MajorId = dto.MajorId, MajorName = dto.MajorName, ClassRoomId = dto.ClassRoomId, ClassRoomName = dto.ClassRoomName,
            CumulativeGpa4 = cumulativeGpa, AccumulatedCredits = totalCredits, FailedCoursesCount = failedCount,
            LatestRiskLevel = latestRisk?.RiskLevel, LatestRiskScore = latestRisk?.TotalRiskScore
        };
    }

    public async Task<StudentResponseDto> CreateAsync(StudentCreateDto dto)
    {
        var entity = new Student
        {
            StudentCode = dto.StudentCode, FullName = dto.FullName, DateOfBirth = dto.DateOfBirth, Gender = dto.Gender,
            Email = dto.Email, Phone = dto.Phone, AdmissionDate = dto.AdmissionDate, CohortYear = dto.CohortYear,
            MajorId = dto.MajorId, ClassRoomId = dto.ClassRoomId
        };
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        var created = await _repo.GetWithDetailsAsync(entity.Id);
        return ToDto(created!);
    }

    public async Task<bool> UpdateAsync(int id, StudentUpdateDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        entity.StudentCode = dto.StudentCode; entity.FullName = dto.FullName; entity.DateOfBirth = dto.DateOfBirth;
        entity.Gender = dto.Gender; entity.Email = dto.Email; entity.Phone = dto.Phone; entity.AdmissionDate = dto.AdmissionDate;
        entity.CohortYear = dto.CohortYear; entity.MajorId = dto.MajorId; entity.ClassRoomId = dto.ClassRoomId;
        entity.Status = dto.Status; entity.UpdatedAt = DateTime.UtcNow;
        _repo.Update(entity);
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        _repo.Remove(entity);
        return await _repo.SaveChangesAsync();
    }
}
