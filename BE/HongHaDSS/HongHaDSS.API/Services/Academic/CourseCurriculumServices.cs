using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.Infrastructure;
using HongHaDSS.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.Academic;

// ---------------- Course (Môn học + môn tiên quyết) ----------------
public interface ICourseService
{
    Task<List<CourseDto>> GetAllAsync();
    Task<CourseDto?> GetByIdAsync(int id);
    Task<CourseDto> CreateAsync(CourseCreateDto dto);
    Task<bool> UpdateAsync(int id, CourseCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class CourseService : ICourseService
{
    private readonly AppDbContext _ctx;
    public CourseService(AppDbContext ctx) => _ctx = ctx;

    private static CourseDto ToDto(Course c) => new()
    {
        Id = c.Id, Code = c.Code, Name = c.Name, Credits = c.Credits, CourseType = c.CourseType,
        FacultyId = c.FacultyId, PrerequisiteCourseIds = c.Prerequisites.Select(p => p.PrerequisiteCourseId).ToList()
    };

    public async Task<List<CourseDto>> GetAllAsync() =>
        await _ctx.Courses.Include(c => c.Prerequisites).Select(c => ToDto(c)).ToListAsync();

    public async Task<CourseDto?> GetByIdAsync(int id)
    {
        var c = await _ctx.Courses.Include(x => x.Prerequisites).FirstOrDefaultAsync(x => x.Id == id);
        return c == null ? null : ToDto(c);
    }

    public async Task<CourseDto> CreateAsync(CourseCreateDto dto)
    {
        var entity = new Course { Code = dto.Code, Name = dto.Name, Credits = dto.Credits, CourseType = dto.CourseType, FacultyId = dto.FacultyId };
        _ctx.Courses.Add(entity);
        await _ctx.SaveChangesAsync();

        foreach (var preId in dto.PrerequisiteCourseIds.Distinct())
            _ctx.CoursePrerequisites.Add(new CoursePrerequisite { CourseId = entity.Id, PrerequisiteCourseId = preId });
        await _ctx.SaveChangesAsync();

        return new CourseDto { Id = entity.Id, Code = entity.Code, Name = entity.Name, Credits = entity.Credits, CourseType = entity.CourseType, FacultyId = entity.FacultyId, PrerequisiteCourseIds = dto.PrerequisiteCourseIds };
    }

    public async Task<bool> UpdateAsync(int id, CourseCreateDto dto)
    {
        var entity = await _ctx.Courses.Include(x => x.Prerequisites).FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        entity.Code = dto.Code; entity.Name = dto.Name; entity.Credits = dto.Credits;
        entity.CourseType = dto.CourseType; entity.FacultyId = dto.FacultyId; entity.UpdatedAt = DateTime.UtcNow;

        _ctx.CoursePrerequisites.RemoveRange(entity.Prerequisites);
        foreach (var preId in dto.PrerequisiteCourseIds.Distinct())
            _ctx.CoursePrerequisites.Add(new CoursePrerequisite { CourseId = entity.Id, PrerequisiteCourseId = preId });

        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _ctx.Courses.FindAsync(id);
        if (entity == null) return false;
        _ctx.Courses.Remove(entity);
        await _ctx.SaveChangesAsync();
        return true;
    }
}

// ---------------- CurriculumItem (Chương trình đào tạo theo ngành) ----------------
public interface ICurriculumService
{
    Task<List<CurriculumItemDto>> GetByMajorAsync(int majorId);
    Task<CurriculumItemDto> CreateAsync(CurriculumItemCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class CurriculumService : ICurriculumService
{
    private readonly AppDbContext _ctx;
    public CurriculumService(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<CurriculumItemDto>> GetByMajorAsync(int majorId) =>
        await _ctx.CurriculumItems.Include(x => x.Course)
            .Where(x => x.MajorId == majorId)
            .OrderBy(x => x.RecommendedSemesterNumber)
            .Select(x => new CurriculumItemDto
            {
                Id = x.Id, MajorId = x.MajorId, CourseId = x.CourseId,
                CourseCode = x.Course.Code, CourseName = x.Course.Name, Credits = x.Course.Credits,
                RecommendedSemesterNumber = x.RecommendedSemesterNumber, IsRequired = x.IsRequired
            }).ToListAsync();

    public async Task<CurriculumItemDto> CreateAsync(CurriculumItemCreateDto dto)
    {
        var entity = new CurriculumItem
        {
            MajorId = dto.MajorId, CourseId = dto.CourseId,
            RecommendedSemesterNumber = dto.RecommendedSemesterNumber, IsRequired = dto.IsRequired
        };
        _ctx.CurriculumItems.Add(entity);
        await _ctx.SaveChangesAsync();
        var course = await _ctx.Courses.FindAsync(dto.CourseId);
        return new CurriculumItemDto
        {
            Id = entity.Id, MajorId = entity.MajorId, CourseId = entity.CourseId,
            CourseCode = course?.Code, CourseName = course?.Name, Credits = course?.Credits ?? 0,
            RecommendedSemesterNumber = entity.RecommendedSemesterNumber, IsRequired = entity.IsRequired
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _ctx.CurriculumItems.FindAsync(id);
        if (entity == null) return false;
        _ctx.CurriculumItems.Remove(entity);
        await _ctx.SaveChangesAsync();
        return true;
    }
}

// ---------------- Semester (Học kỳ) ----------------
public interface ISemesterService
{
    Task<List<SemesterDto>> GetAllAsync();
    Task<SemesterDto> CreateAsync(SemesterDto dto);
    Task<bool> UpdateAsync(int id, SemesterDto dto);
}

public class SemesterService : ISemesterService
{
    private readonly IRepository<Semester> _repo;
    public SemesterService(IRepository<Semester> repo) => _repo = repo;

    private static SemesterDto ToDto(Semester s) => new()
    {
        Id = s.Id, Name = s.Name, AcademicYear = s.AcademicYear, SemesterNumber = s.SemesterNumber,
        StartDate = s.StartDate, EndDate = s.EndDate, Status = s.Status
    };

    public async Task<List<SemesterDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).OrderByDescending(s => s.StartDate).Select(ToDto).ToList();

    public async Task<SemesterDto> CreateAsync(SemesterDto dto)
    {
        var entity = new Semester
        {
            Name = dto.Name, AcademicYear = dto.AcademicYear, SemesterNumber = dto.SemesterNumber,
            StartDate = dto.StartDate, EndDate = dto.EndDate, Status = dto.Status
        };
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, SemesterDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        entity.Name = dto.Name; entity.AcademicYear = dto.AcademicYear; entity.SemesterNumber = dto.SemesterNumber;
        entity.StartDate = dto.StartDate; entity.EndDate = dto.EndDate; entity.Status = dto.Status; entity.UpdatedAt = DateTime.UtcNow;
        _repo.Update(entity);
        return await _repo.SaveChangesAsync();
    }
}

// ---------------- CourseOffering (Lớp học phần) ----------------
public interface ICourseOfferingService
{
    Task<List<CourseOfferingDto>> GetBySemesterAsync(int semesterId);
    Task<CourseOfferingDto> CreateAsync(int courseId, int semesterId, string? lecturerName, int maxStudents);
}

public class CourseOfferingService : ICourseOfferingService
{
    private readonly AppDbContext _ctx;
    public CourseOfferingService(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<CourseOfferingDto>> GetBySemesterAsync(int semesterId) =>
        await _ctx.CourseOfferings.Include(o => o.Course).Include(o => o.Enrollments)
            .Where(o => o.SemesterId == semesterId)
            .Select(o => new CourseOfferingDto
            {
                Id = o.Id, CourseId = o.CourseId, CourseCode = o.Course.Code, CourseName = o.Course.Name,
                SemesterId = o.SemesterId, LecturerName = o.LecturerName, MaxStudents = o.MaxStudents,
                EnrolledCount = o.Enrollments.Count
            }).ToListAsync();

    public async Task<CourseOfferingDto> CreateAsync(int courseId, int semesterId, string? lecturerName, int maxStudents)
    {
        var entity = new CourseOffering { CourseId = courseId, SemesterId = semesterId, LecturerName = lecturerName, MaxStudents = maxStudents };
        _ctx.CourseOfferings.Add(entity);
        await _ctx.SaveChangesAsync();
        var course = await _ctx.Courses.FindAsync(courseId);
        return new CourseOfferingDto { Id = entity.Id, CourseId = courseId, CourseCode = course?.Code, CourseName = course?.Name, SemesterId = semesterId, LecturerName = lecturerName, MaxStudents = maxStudents, EnrolledCount = 0 };
    }
}
