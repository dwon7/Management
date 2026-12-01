using HongHaDSS.API.Domain.Entities;

namespace HongHaDSS.API.Repositories;

public interface IStudentRepository : IRepository<Student>
{
    Task<Student?> GetWithDetailsAsync(int id);
    Task<(List<Student> items, long total)> SearchAsync(string? keyword, int? majorId, string? status, int page, int pageSize);
    Task<List<Student>> GetActiveStudentsAsync();
}
