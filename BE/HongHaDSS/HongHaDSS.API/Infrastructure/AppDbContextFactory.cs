using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HongHaDSS.API.Infrastructure;

/// <summary>Factory dùng riêng cho "dotnet ef migrations" (design-time) để không phải khởi động
/// toàn bộ Program.cs (vốn cần kết nối Redis/Hangfire lúc chạy thật).</summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var connStr = config.GetConnectionString("MySqlConnection")!;
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        // Dùng version cố định (MySQL 8.0) khi tạo migration để không cần kết nối DB thật lúc design-time.
        optionsBuilder.UseMySql(connStr, new MySqlServerVersion(new Version(8, 0, 36)));
        return new AppDbContext(optionsBuilder.Options);
    }
}
