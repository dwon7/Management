using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services;

public interface INotificationService
{
    Task NotifyAsync(int userId, string title, string content, NotificationType type);
    Task<List<Notification>> GetByUserAsync(int userId);
    Task<bool> MarkReadAsync(int id);
}

public class NotificationService : INotificationService
{
    private readonly AppDbContext _ctx;
    public NotificationService(AppDbContext ctx) => _ctx = ctx;

    public async Task NotifyAsync(int userId, string title, string content, NotificationType type)
    {
        _ctx.Notifications.Add(new Notification { UserId = userId, Title = title, Content = content, Type = type });
        await _ctx.SaveChangesAsync();
    }

    public async Task<List<Notification>> GetByUserAsync(int userId) =>
        await _ctx.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();

    public async Task<bool> MarkReadAsync(int id)
    {
        var n = await _ctx.Notifications.FindAsync(id);
        if (n == null) return false;
        n.IsRead = true;
        await _ctx.SaveChangesAsync();
        return true;
    }
}
