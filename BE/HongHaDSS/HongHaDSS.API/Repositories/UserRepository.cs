using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<User?> GetByUsernameAsync(string username) =>
        await _set.FirstOrDefaultAsync(x => x.Username == username);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _set.FirstOrDefaultAsync(x => x.Email == email);
}
