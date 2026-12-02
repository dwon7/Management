using HongHaDSS.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Infrastructure;

/// <summary>
/// DbContext EF Core cho MySQL (thay thế MongoDbContext của bản LibrarySystem).
/// Toàn bộ dữ liệu được lưu dạng quan hệ (chuẩn hoá) để phục vụ việc phân tích,
/// truy vấn thống kê và chạy mô hình tính điểm nguy cơ học tập.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Faculty> Faculties => Set<Faculty>();
    public DbSet<Major> Majors => Set<Major>();
    public DbSet<ClassRoom> ClassRooms => Set<ClassRoom>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CoursePrerequisite> CoursePrerequisites => Set<CoursePrerequisite>();
    public DbSet<CurriculumItem> CurriculumItems => Set<CurriculumItem>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<CourseOffering> CourseOfferings => Set<CourseOffering>();

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<GradeRecord> GradeRecords => Set<GradeRecord>();
    public DbSet<Attendance> AttendanceRecords => Set<Attendance>();
    public DbSet<Tuition> Tuitions => Set<Tuition>();
    public DbSet<DisciplinaryRecord> DisciplinaryRecords => Set<DisciplinaryRecord>();

    public DbSet<RiskFactorConfig> RiskFactorConfigs => Set<RiskFactorConfig>();
    public DbSet<RiskLevelThreshold> RiskLevelThresholds => Set<RiskLevelThreshold>();
    public DbSet<RiskAssessment> RiskAssessments => Set<RiskAssessment>();
    public DbSet<StudyPathRecommendation> StudyPathRecommendations => Set<StudyPathRecommendation>();
    public DbSet<AdvisingSession> AdvisingSessions => Set<AdvisingSession>();

    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // ---- App mobile EduForecast (SV <-> CVHT) ----
    public DbSet<RoadmapSubmission> RoadmapSubmissions => Set<RoadmapSubmission>();
    public DbSet<RoadmapSubmissionCourse> RoadmapSubmissionCourses => Set<RoadmapSubmissionCourse>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ---------- Identity ----------
        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithOne(x => x.User)
                .HasForeignKey<User>(x => x.StudentId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<RefreshToken>(e =>
        {
            e.HasOne(x => x.User).WithMany(x => x.RefreshTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.Token);
        });

        // ---------- Cấu trúc đào tạo ----------
        b.Entity<Faculty>(e => e.HasIndex(x => x.Code).IsUnique());

        b.Entity<Major>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.HasOne(x => x.Faculty).WithMany(x => x.Majors).HasForeignKey(x => x.FacultyId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<ClassRoom>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.HasOne(x => x.Major).WithMany(x => x.ClassRooms).HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Advisor).WithMany().HasForeignKey(x => x.AdvisorUserId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<Course>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.CourseType).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Faculty).WithMany().HasForeignKey(x => x.FacultyId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<CoursePrerequisite>(e =>
        {
            e.HasKey(x => new { x.CourseId, x.PrerequisiteCourseId });
            e.HasOne(x => x.Course).WithMany(x => x.Prerequisites).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.PrerequisiteCourse).WithMany().HasForeignKey(x => x.PrerequisiteCourseId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<CurriculumItem>(e =>
        {
            e.HasIndex(x => new { x.MajorId, x.CourseId }).IsUnique();
            e.HasOne(x => x.Major).WithMany(x => x.CurriculumItems).HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course).WithMany(x => x.CurriculumItems).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Semester>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => new { x.AcademicYear, x.SemesterNumber }).IsUnique();
        });

        b.Entity<CourseOffering>(e =>
        {
            e.HasOne(x => x.Course).WithMany(x => x.Offerings).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Semester).WithMany(x => x.Offerings).HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Sinh viên & kết quả học tập ----------
        b.Entity<Student>(e =>
        {
            e.HasIndex(x => x.StudentCode).IsUnique();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Gender).HasConversion<string>().HasMaxLength(10);
            e.HasOne(x => x.Major).WithMany(x => x.Students).HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ClassRoom).WithMany(x => x.Students).HasForeignKey(x => x.ClassRoomId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<Enrollment>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => new { x.StudentId, x.CourseOfferingId, x.AttemptNumber }).IsUnique();
            e.HasOne(x => x.Student).WithMany(x => x.Enrollments).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.CourseOffering).WithMany(x => x.Enrollments).HasForeignKey(x => x.CourseOfferingId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<GradeRecord>(e =>
        {
            e.Property(x => x.AttendanceScore).HasPrecision(5, 2);
            e.Property(x => x.MidtermScore).HasPrecision(5, 2);
            e.Property(x => x.FinalScore).HasPrecision(5, 2);
            e.Property(x => x.TotalScore10).HasPrecision(5, 2);
            e.Property(x => x.GradePoint4).HasPrecision(4, 2);
            e.HasIndex(x => x.EnrollmentId).IsUnique();
            e.HasOne(x => x.Enrollment).WithOne(x => x.GradeRecord).HasForeignKey<GradeRecord>(x => x.EnrollmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Student).WithMany(x => x.GradeRecords).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Semester).WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Attendance>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithMany(x => x.AttendanceRecords).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.CourseOffering).WithMany(x => x.AttendanceRecords).HasForeignKey(x => x.CourseOfferingId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Tuition>(e =>
        {
            e.Property(x => x.AmountDue).HasPrecision(14, 2);
            e.Property(x => x.AmountPaid).HasPrecision(14, 2);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithMany(x => x.Tuitions).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Semester).WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<DisciplinaryRecord>(e =>
        {
            e.Property(x => x.Severity).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithMany(x => x.DisciplinaryRecords).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Hệ hỗ trợ quyết định (DSS) ----------
        b.Entity<RiskFactorConfig>(e =>
        {
            e.HasIndex(x => x.FactorCode).IsUnique();
            e.Property(x => x.Weight).HasPrecision(5, 2);
        });

        b.Entity<RiskLevelThreshold>(e =>
        {
            e.Property(x => x.RiskLevel).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.MinScore).HasPrecision(5, 2);
            e.Property(x => x.MaxScore).HasPrecision(5, 2);
            e.HasIndex(x => x.RiskLevel).IsUnique();
        });

        b.Entity<RiskAssessment>(e =>
        {
            e.Property(x => x.RiskLevel).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.GeneratedBy).HasConversion<string>().HasMaxLength(20);
            foreach (var p in new[] { "GpaFactorScore", "CreditProgressFactorScore", "AttendanceFactorScore", "DisciplinaryFactorScore", "FinanceFactorScore", "TotalRiskScore" })
                e.Property<decimal>(p).HasPrecision(6, 2);
            e.HasIndex(x => new { x.StudentId, x.SemesterId });
            e.HasOne(x => x.Student).WithMany(x => x.RiskAssessments).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Semester).WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<StudyPathRecommendation>(e =>
        {
            e.Property(x => x.RecommendationType).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithMany(x => x.StudyPathRecommendations).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.TargetSemester).WithMany().HasForeignKey(x => x.TargetSemesterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ReviewedBy).WithMany().HasForeignKey(x => x.ReviewedByUserId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<AdvisingSession>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithMany(x => x.AdvisingSessions).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Advisor).WithMany().HasForeignKey(x => x.AdvisorUserId).OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Hệ thống ----------
        b.Entity<Notification>(e =>
        {
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<AuditLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Timestamp);
        });

        // ---- App mobile EduForecast ----
        b.Entity<RoadmapSubmission>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<RoadmapSubmissionCourse>(e =>
        {
            e.HasKey(x => new { x.RoadmapSubmissionId, x.CourseId });
            e.HasOne(x => x.RoadmapSubmission).WithMany(x => x.Courses).HasForeignKey(x => x.RoadmapSubmissionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Appointment>(e =>
        {
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Advisor).WithMany().HasForeignKey(x => x.AdvisorUserId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<NotificationTemplate>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
        });
    }
}
