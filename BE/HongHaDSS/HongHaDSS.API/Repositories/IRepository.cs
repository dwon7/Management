using System.Linq.Expressions;

namespace HongHaDSS.API.Repositories;

/// <summary>Repository CRUD chung dựa trên EF Core (thay cho Repository Mongo của bản LibrarySystem).</summary>
public interface IRepository<T> where T : class
{
    IQueryable<T> Query();                                  // dùng khi cần Include/Where phức tạp ở Service
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T?> FindOneAsync(Expression<Func<T, bool>> filter);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> filter);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<bool> SaveChangesAsync();
}
