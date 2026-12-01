using System.Linq.Expressions;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = ctx.Set<T>();
    }

    public IQueryable<T> Query() => _set.AsQueryable();

    public async Task<List<T>> GetAllAsync() => await _set.ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    public async Task<T?> FindOneAsync(Expression<Func<T, bool>> filter) =>
        await _set.FirstOrDefaultAsync(filter);

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> filter) =>
        await _set.Where(filter).ToListAsync();

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public async Task<bool> SaveChangesAsync() => await _ctx.SaveChangesAsync() >= 0;
}
