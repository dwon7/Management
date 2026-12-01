using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.Academic;

public interface IEnrollmentService
{
    Task<EnrollmentDto> EnrollAsync(EnrollmentCreateDto dto);
    Task<List<EnrollmentDto>> GetByStudentAsync(int studentId);
    Task<GradeRecordDto> UpsertGradeAsync(GradeUpsertDto dto);
    Task<List<GradeRecordDto>> GetGradesByStudentAsync(int studentId);
}

/// <summary>
/// Quản lý đăng ký học phần và nhập/điểm hoá kết quả học tập.
/// Áp dụng thang điểm 10 -> hệ số 4 theo cách quy đổi tín chỉ phổ biến tại các trường đại học Việt Nam
/// (tương tự Thông tư 17/2021/TT-BGDĐT): >=8.5 A(4.0), 8.0-8.4 B+(3.5), 7.0-7.9 B(3.0), 6.5-6.9 C+(2.5),
/// 5.5-6.4 C(2.0), 5.0-5.4 D+(1.5), 4.0-4.9 D(1.0), dưới 4.0 F(0.0, không đạt).
/// </summary>
public class EnrollmentService : IEnrollmentService
{
    private readonly AppDbContext _ctx;
    public EnrollmentService(AppDbContext ctx) => _ctx = ctx;

    public async Task<EnrollmentDto> EnrollAsync(EnrollmentCreateDto dto)
    {
        var attemptNumber = 1 + await _ctx.Enrollments.CountAsync(e =>
            e.StudentId == dto.StudentId && e.CourseOfferingId == dto.CourseOfferingId);

        var entity = new Enrollment
        {
            StudentId = dto.StudentId,
            CourseOfferingId = dto.CourseOfferingId,
            AttemptNumber = attemptNumber
        };
        _ctx.Enrollments.Add(entity);
        await _ctx.SaveChangesAsync();

        var offering = await _ctx.CourseOfferings.Include(o => o.Course).FirstAsync(o => o.Id == dto.CourseOfferingId);
        return new EnrollmentDto { Id = entity.Id, StudentId = entity.StudentId, CourseOfferingId = entity.CourseOfferingId, CourseName = offering.Course.Name, Status = entity.Status, AttemptNumber = entity.AttemptNumber };
    }

    public async Task<List<EnrollmentDto>> GetByStudentAsync(int studentId) =>
        await _ctx.Enrollments.Include(e => e.CourseOffering).ThenInclude(o => o.Course).Include(e => e.Student)
            .Where(e => e.StudentId == studentId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id, StudentId = e.StudentId, StudentCode = e.Student.StudentCode,
                CourseOfferingId = e.CourseOfferingId, CourseName = e.CourseOffering.Course.Name,
                Status = e.Status, AttemptNumber = e.AttemptNumber
            }).ToListAsync();

    public async Task<GradeRecordDto> UpsertGradeAsync(GradeUpsertDto dto)
    {
        var enrollment = await _ctx.Enrollments
            .Include(e => e.CourseOffering).ThenInclude(o => o.Course)
            .Include(e => e.GradeRecord)
            .FirstOrDefaultAsync(e => e.Id == dto.EnrollmentId)
            ?? throw new InvalidOperationException("Không tìm thấy lượt đăng ký học phần");

        var total10 = Math.Round(dto.AttendanceScore * 0.1m + dto.MidtermScore * 0.3m + dto.FinalScore * 0.6m, 2);
        var (letter, point4) = ConvertScale(total10);
        var isPassed = total10 >= 4.0m;

        var grade = enrollment.GradeRecord ?? new GradeRecord
        {
            EnrollmentId = enrollment.Id,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseOffering.CourseId,
            SemesterId = enrollment.CourseOffering.SemesterId
        };
        grade.AttendanceScore = dto.AttendanceScore;
        grade.MidtermScore = dto.MidtermScore;
        grade.FinalScore = dto.FinalScore;
        grade.TotalScore10 = total10;
        grade.GradePoint4 = point4;
        grade.GradeLetter = letter;
        grade.IsPassed = isPassed;
        grade.UpdatedAt = DateTime.UtcNow;

        if (enrollment.GradeRecord == null) _ctx.GradeRecords.Add(grade);
        enrollment.Status = EnrollmentStatus.Completed;

        await _ctx.SaveChangesAsync();

        return new GradeRecordDto
        {
            Id = grade.Id, StudentId = grade.StudentId, CourseId = grade.CourseId,
            CourseName = enrollment.CourseOffering.Course.Name, Credits = enrollment.CourseOffering.Course.Credits,
            SemesterId = grade.SemesterId, AttendanceScore = grade.AttendanceScore, MidtermScore = grade.MidtermScore,
            FinalScore = grade.FinalScore, TotalScore10 = grade.TotalScore10, GradePoint4 = grade.GradePoint4,
            GradeLetter = grade.GradeLetter, IsPassed = grade.IsPassed
        };
    }

    public async Task<List<GradeRecordDto>> GetGradesByStudentAsync(int studentId) =>
        await _ctx.GradeRecords.Include(g => g.Course)
            .Where(g => g.StudentId == studentId)
            .OrderBy(g => g.SemesterId)
            .Select(g => new GradeRecordDto
            {
                Id = g.Id, StudentId = g.StudentId, CourseId = g.CourseId, CourseName = g.Course.Name,
                Credits = g.Course.Credits, SemesterId = g.SemesterId, AttendanceScore = g.AttendanceScore,
                MidtermScore = g.MidtermScore, FinalScore = g.FinalScore, TotalScore10 = g.TotalScore10,
                GradePoint4 = g.GradePoint4, GradeLetter = g.GradeLetter, IsPassed = g.IsPassed
            }).ToListAsync();

    public static (string letter, decimal point4) ConvertScale(decimal total10) => total10 switch
    {
        >= 8.5m => ("A", 4.0m),
        >= 8.0m => ("B+", 3.5m),
        >= 7.0m => ("B", 3.0m),
        >= 6.5m => ("C+", 2.5m),
        >= 5.5m => ("C", 2.0m),
        >= 5.0m => ("D+", 1.5m),
        >= 4.0m => ("D", 1.0m),
        _ => ("F", 0.0m)
    };
}
