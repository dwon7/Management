using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Repositories;

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<Student?> GetWithDetailsAsync(int id) =>
        await _set
            .Include(s => s.Major)
            .Include(s => s.ClassRoom)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<(List<Student> items, long total)> SearchAsync(string? keyword, int? majorId, string? status, int page, int pageSize)
    {
        var q = _set.Include(s => s.Major).Include(s => s.ClassRoom).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(s => s.FullName.Contains(keyword) || s.StudentCode.Contains(keyword));
        if (majorId.HasValue)
            q = q.Where(s => s.MajorId == majorId.Value);
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<StudentStatus>(status, true, out var st))
            q = q.Where(s => s.Status == st);

        var total = await q.LongCountAsync();
        var items = await q.OrderBy(s => s.StudentCode)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return (items, total);
    }

    public async Task<List<Student>> GetActiveStudentsAsync() =>
        await _set.Where(s => s.Status == StudentStatus.Studying || s.Status == StudentStatus.Warning).ToListAsync();
}
