using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using HongHaDSS.API.BackgroundJobs;
using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Infrastructure;
using HongHaDSS.API.Mappings;
using HongHaDSS.API.Middlewares;
using HongHaDSS.API.Repositories;
using HongHaDSS.API.Services;
using HongHaDSS.API.Services.Academic;
using HongHaDSS.API.Services.Auth;
using HongHaDSS.API.Services.Mobile;
using HongHaDSS.API.Services.Risk;
using HongHaDSS.API.Services.StudyPath;
using HongHaDSS.API.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serilog ----------
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/honghadss-.log", rollingInterval: Serilog.RollingInterval.Day));

// 1. MySQL (EF Core - thay cho MongoDbContext của bản LibrarySystem)
var mysqlConn = builder.Configuration.GetConnectionString("MySqlConnection")!;
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(mysqlConn, ServerVersion.AutoDetect(mysqlConn)));

// 2. Redis (cache phụ trợ, giữ nguyên như bản gốc)
var redisConn = builder.Configuration["Redis:ConnectionString"]!;
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConn));
builder.Services.AddSingleton<RedisCacheService>();

// 3. Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IRiskRepository, RiskRepository>();
builder.Services.AddScoped<IStudyPathRepository, StudyPathRepository>();

// 4. Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IFacultyService, FacultyService>();
builder.Services.AddScoped<IMajorService, MajorService>();
builder.Services.AddScoped<IClassRoomService, ClassRoomService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICurriculumService, CurriculumService>();
builder.Services.AddScoped<ISemesterService, SemesterService>();
builder.Services.AddScoped<ICourseOfferingService, CourseOfferingService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<ITuitionService, TuitionService>();
builder.Services.AddScoped<IDisciplinaryService, DisciplinaryService>();
builder.Services.AddScoped<IRiskAssessmentService, RiskAssessmentService>();
builder.Services.AddScoped<IRiskConfigService, RiskConfigService>();
builder.Services.AddScoped<IStudyPathService, StudyPathService>();
builder.Services.AddScoped<IAdvisingService, AdvisingService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<DbSeeder>();
builder.Services.AddScoped<RiskScanJob>();

// 4b. App mobile EduForecast (SV <-> CVHT) - xem Services/Mobile, docs FE/EduForecast/docs/api-contracts.md
builder.Services.AddScoped<IMobileAppService, MobileAppService>();
builder.Services.AddScoped<MobileDemoSeeder>();

// 5. AutoMapper + FluentValidation
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidator>();

// 6. JWT Authentication
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!))
        };
    });
builder.Services.AddAuthorization();

// 7. Hangfire (Background Job với MySQL storage - thay cho Hangfire.Mongo của bản gốc)
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseStorage(new Hangfire.MySql.MySqlStorage(mysqlConn, new Hangfire.MySql.MySqlStorageOptions
    {
        TablesPrefix = "hangfire_"
    })));
builder.Services.AddHangfireServer();

// 8. Controllers + Swagger + CORS + HealthChecks
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Hệ thống dự báo nguy cơ học tập & tư vấn lộ trình - Đại học Hồng Hà", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization", Type = SecuritySchemeType.ApiKey, Scheme = "Bearer", BearerFormat = "JWT", In = ParameterLocation.Header,
        Description = "Nhập: Bearer {token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
});
builder.Services.AddCors(o => o.AddPolicy("AllowFE", p =>
    // Dev-only: cho phép mọi origin để app mobile Flutter (web/debug) gọi được API không cần cấu hình cổng.
    p.SetIsOriginAllowed(_ => true).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddHealthChecks()
    .AddMySql(mysqlConn, name: "mysql")
    .AddRedis(redisConn, name: "redis");

var app = builder.Build();

// Seed dữ liệu + migrate khi khởi động
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
    await seeder.SeedAsync();

    var mobileSeeder = scope.ServiceProvider.GetRequiredService<MobileDemoSeeder>();
    await mobileSeeder.SeedAsync();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowFE");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.UseHangfireDashboard("/hangfire");

// Đăng ký job quét nguy cơ học tập chạy hằng ngày (giờ UTC) - xem BackgroundJobs/RiskScanJob.cs
RecurringJob.AddOrUpdate<RiskScanJob>("daily-risk-scan", job => job.RunDailyScanAsync(), Cron.Daily);

app.Run();
