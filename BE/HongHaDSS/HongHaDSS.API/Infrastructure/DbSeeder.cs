using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.Services.Academic;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Infrastructure;

/// <summary>
/// Khởi tạo dữ liệu mẫu cho Đại học Hồng Hà: cơ cấu đào tạo (Khoa/Ngành/Lớp/Môn/CTĐT), học kỳ,
/// tài khoản demo (Admin/Cố vấn/Sinh viên) và 6 sinh viên với hồ sơ học tập khác nhau (giỏi, trung
/// bình, yếu có nguy cơ cao, thiếu điểm danh, vi phạm kỷ luật, sinh viên mới...) để sau khi chạy
/// Risk Engine sẽ cho ra đủ 4 mức nguy cơ (Low/Medium/High/Critical) phục vụ demo đề tài.
/// </summary>
public class DbSeeder
{
    private readonly AppDbContext _ctx;
    public DbSeeder(AppDbContext ctx) => _ctx = ctx;

    public async Task SeedAsync()
    {
        await _ctx.Database.MigrateAsync();

        await SeedRiskConfigAsync();
        if (await _ctx.Faculties.AnyAsync()) return; // đã có dữ liệu mẫu, không seed lại

        // ---------- 1. Khoa / Ngành / Lớp ----------
        var khoaCNTT = new Faculty { Code = "CNTT", Name = "Khoa Công nghệ thông tin" };
        var khoaQTKD = new Faculty { Code = "QTKD", Name = "Khoa Quản trị kinh doanh" };
        _ctx.Faculties.AddRange(khoaCNTT, khoaQTKD);
        await _ctx.SaveChangesAsync();

        var nganhCNTT = new Major { Code = "7480201", Name = "Công nghệ thông tin", FacultyId = khoaCNTT.Id, TotalCreditsRequired = 130, TotalSemesters = 8 };
        _ctx.Majors.Add(nganhCNTT);
        await _ctx.SaveChangesAsync();

        var lop = new ClassRoom { Code = "CNTT-K17.01", Name = "CNTT K17.01", MajorId = nganhCNTT.Id, CohortYear = 2024 };
        _ctx.ClassRooms.Add(lop);
        await _ctx.SaveChangesAsync();

        // ---------- 2. Môn học + môn tiên quyết ----------
        var c001 = new Course { Code = "C001", Name = "Nhập môn lập trình", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c009 = new Course { Code = "C009", Name = "Triết học Mác-Lênin", Credits = 3, CourseType = CourseType.Required };
        var c010 = new Course { Code = "C010", Name = "Giáo dục thể chất 1", Credits = 1, CourseType = CourseType.Required };
        var c002 = new Course { Code = "C002", Name = "Cấu trúc dữ liệu và giải thuật", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c003 = new Course { Code = "C003", Name = "Cơ sở dữ liệu", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c004 = new Course { Code = "C004", Name = "Lập trình hướng đối tượng", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c005 = new Course { Code = "C005", Name = "Mạng máy tính", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c006 = new Course { Code = "C006", Name = "Phân tích thiết kế hệ thống", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c007 = new Course { Code = "C007", Name = "Quản trị hệ thống thông tin", Credits = 3, CourseType = CourseType.Required, FacultyId = khoaCNTT.Id };
        var c008 = new Course { Code = "C008", Name = "Anh văn chuyên ngành CNTT", Credits = 2, CourseType = CourseType.Elective, FacultyId = khoaCNTT.Id };
        _ctx.Courses.AddRange(c001, c009, c010, c002, c003, c004, c005, c006, c007, c008);
        await _ctx.SaveChangesAsync();

        _ctx.CoursePrerequisites.AddRange(
            new CoursePrerequisite { CourseId = c002.Id, PrerequisiteCourseId = c001.Id },
            new CoursePrerequisite { CourseId = c003.Id, PrerequisiteCourseId = c001.Id },
            new CoursePrerequisite { CourseId = c004.Id, PrerequisiteCourseId = c001.Id },
            new CoursePrerequisite { CourseId = c006.Id, PrerequisiteCourseId = c003.Id },
            new CoursePrerequisite { CourseId = c007.Id, PrerequisiteCourseId = c006.Id }
        );
        await _ctx.SaveChangesAsync();

        // ---------- 3. Chương trình đào tạo (CTĐT) ngành CNTT ----------
        var curriculum = new (Course Course, int Semester, bool Required)[]
        {
            (c001, 1, true), (c009, 1, true), (c010, 1, true),
            (c002, 2, true), (c003, 2, true), (c004, 2, true),
            (c005, 3, true), (c006, 3, true), (c008, 3, false),
            (c007, 4, true)
        };
        foreach (var (course, sem, required) in curriculum)
            _ctx.CurriculumItems.Add(new CurriculumItem { MajorId = nganhCNTT.Id, CourseId = course.Id, RecommendedSemesterNumber = sem, IsRequired = required });
        await _ctx.SaveChangesAsync();

        // ---------- 4. Học kỳ ----------
        var hk1 = new Semester { Name = "Học kỳ 1", AcademicYear = "2024-2025", SemesterNumber = 1, StartDate = new DateTime(2024, 9, 1), EndDate = new DateTime(2025, 1, 15), Status = SemesterStatus.Closed };
        var hk2 = new Semester { Name = "Học kỳ 2", AcademicYear = "2024-2025", SemesterNumber = 2, StartDate = new DateTime(2025, 2, 1), EndDate = new DateTime(2025, 6, 15), Status = SemesterStatus.Closed };
        var hk3 = new Semester { Name = "Học kỳ 1", AcademicYear = "2025-2026", SemesterNumber = 1, StartDate = new DateTime(2025, 9, 1), EndDate = new DateTime(2026, 1, 15), Status = SemesterStatus.InProgress };
        _ctx.Semesters.AddRange(hk1, hk2, hk3);
        await _ctx.SaveChangesAsync();

        // ---------- 5. Lớp học phần (CourseOffering) ----------
        async Task<CourseOffering> Offer(Course c, Semester s)
        {
            var o = new CourseOffering { CourseId = c.Id, SemesterId = s.Id, LecturerName = "GV. " + c.Name, MaxStudents = 60 };
            _ctx.CourseOfferings.Add(o);
            await _ctx.SaveChangesAsync();
            return o;
        }

        var offHk1 = new[] { await Offer(c001, hk1), await Offer(c009, hk1), await Offer(c010, hk1) };
        var offHk2 = new[] { await Offer(c002, hk2), await Offer(c003, hk2), await Offer(c004, hk2) };
        var offHk3 = new[] { await Offer(c005, hk3), await Offer(c006, hk3) };

        // ---------- 6. Tài khoản Admin + Cố vấn học tập ----------
        var admin = new User { Username = "admin", Email = "admin@honghau.edu.vn", FullName = "Quản trị hệ thống", Role = UserRole.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123") };
        var advisor = new User { Username = "advisor1", Email = "advisor1@honghau.edu.vn", FullName = "ThS. Nguyễn Thị Cố Vấn", Role = UserRole.Advisor, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Advisor@123") };
        _ctx.Users.AddRange(admin, advisor);
        await _ctx.SaveChangesAsync();
        lop.AdvisorUserId = advisor.Id;
        await _ctx.SaveChangesAsync();

        // ---------- 7. Sinh viên với hồ sơ học tập khác nhau ----------
        var profiles = new List<StudentProfile>
        {
            new("SV2024001", "Nguyễn Văn An",   new[] {9.0m, 8.5m, 9.0m}, new[] {8.5m, 9.0m, 8.0m}, 0.02m, 1.0m, false),
            new("SV2024002", "Trần Thị Bình",   new[] {7.0m, 6.5m, 7.5m}, new[] {6.0m, 6.5m, 7.0m}, 0.10m, 0.8m, false),
            new("SV2024003", "Lê Văn Cường",    new[] {3.5m, 4.0m, 3.0m}, new[] {3.5m, 4.5m, 3.0m}, 0.35m, 0.2m, false),
            new("SV2024004", "Phạm Thị Dung",   new[] {7.5m, 3.5m, 8.0m}, new[] {7.0m, 6.5m, 7.5m}, 0.12m, 0.6m, false),
            new("SV2024005", "Hoàng Văn Em",    new[] {5.5m, 6.0m, 5.0m}, new[] {5.5m, 6.0m, 5.5m}, 0.30m, 0.5m, true),
            new("SV2024006", "Vũ Thị Phương",   new[] {8.5m, 8.0m, 8.5m}, null,                     0.05m, 1.0m, false),
        };

        foreach (var p in profiles)
        {
            var student = new Student
            {
                StudentCode = p.Code, FullName = p.Name, DateOfBirth = new DateTime(2006, 5, 10),
                Gender = Gender.Other, Email = $"{p.Code.ToLower()}@sv.honghau.edu.vn",
                AdmissionDate = hk1.StartDate, CohortYear = 2024, MajorId = nganhCNTT.Id, ClassRoomId = lop.Id,
                Status = StudentStatus.Studying
            };
            _ctx.Students.Add(student);
            await _ctx.SaveChangesAsync();

            // Tài khoản đăng nhập cho sinh viên (demo tự tra cứu kết quả/nguy cơ của bản thân)
            _ctx.Users.Add(new User
            {
                Username = p.Code.ToLower(), Email = student.Email!, FullName = p.Name, Role = UserRole.Student,
                StudentId = student.Id, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123")
            });

            await SeedGradesAsync(student, offHk1, p.Hk1);
            if (p.Hk2 != null) await SeedGradesAsync(student, offHk2, p.Hk2);

            // Điểm danh ở học kỳ hiện tại (HK3) trên lớp học phần "Mạng máy tính"
            var rnd = new Random(student.Id * 17);
            for (var i = 1; i <= 20; i++)
            {
                var isAbsent = (decimal)rnd.NextDouble() < p.AbsenceRate;
                _ctx.AttendanceRecords.Add(new Attendance
                {
                    StudentId = student.Id, CourseOfferingId = offHk3[0].Id,
                    SessionDate = hk3.StartDate.AddDays(i * 3),
                    Status = isAbsent ? AttendanceStatus.Absent : AttendanceStatus.Present
                });
            }

            // Học phí học kỳ hiện tại
            const decimal amountDue = 6_000_000m;
            var amountPaid = amountDue * p.TuitionRatio;
            _ctx.Tuitions.Add(new Tuition
            {
                StudentId = student.Id, SemesterId = hk3.Id, AmountDue = amountDue, AmountPaid = amountPaid,
                DueDate = hk3.StartDate.AddDays(30),
                Status = amountPaid >= amountDue ? TuitionStatus.Paid
                       : amountPaid <= 0 ? TuitionStatus.Overdue
                       : TuitionStatus.PartiallyPaid
            });

            if (p.Disciplinary)
            {
                _ctx.DisciplinaryRecords.Add(new DisciplinaryRecord
                {
                    StudentId = student.Id, RecordDate = DateTime.UtcNow.AddMonths(-2),
                    ViolationType = "Gây mất trật tự trong giờ học",
                    Description = "Bị lập biên bản do gây mất trật tự, ảnh hưởng tới lớp học phần.",
                    Severity = DisciplinarySeverity.Serious
                });
            }

            await _ctx.SaveChangesAsync();
        }
    }

    private async Task SeedGradesAsync(Student student, CourseOffering[] offerings, decimal[] scores)
    {
        for (var i = 0; i < offerings.Length; i++)
        {
            var enrollment = new Enrollment { StudentId = student.Id, CourseOfferingId = offerings[i].Id, AttemptNumber = 1, Status = EnrollmentStatus.Completed };
            _ctx.Enrollments.Add(enrollment);
            await _ctx.SaveChangesAsync();

            var total10 = scores[i];
            var (letter, point4) = EnrollmentService.ConvertScale(total10);
            _ctx.GradeRecords.Add(new GradeRecord
            {
                EnrollmentId = enrollment.Id, StudentId = student.Id, CourseId = offerings[i].CourseId, SemesterId = offerings[i].SemesterId,
                AttendanceScore = total10, MidtermScore = total10, FinalScore = total10,
                TotalScore10 = total10, GradePoint4 = point4, GradeLetter = letter, IsPassed = total10 >= 4.0m
            });
        }
        await _ctx.SaveChangesAsync();
    }

    private async Task SeedRiskConfigAsync()
    {
        if (!await _ctx.RiskFactorConfigs.AnyAsync())
        {
            _ctx.RiskFactorConfigs.AddRange(
                new RiskFactorConfig { FactorCode = "GPA", FactorName = "Học lực (GPA)", Weight = 35, IsActive = true, Description = "Điểm trung bình học kỳ và tích lũy (thang 4)." },
                new RiskFactorConfig { FactorCode = "CREDIT_PROGRESS", FactorName = "Tiến độ tích lũy tín chỉ", Weight = 25, IsActive = true, Description = "Tỷ lệ môn trượt trong kỳ và mức chậm tiến độ so với chương trình đào tạo." },
                new RiskFactorConfig { FactorCode = "ATTENDANCE", FactorName = "Chuyên cần", Weight = 15, IsActive = true, Description = "Tỷ lệ vắng mặt các buổi học trong học kỳ." },
                new RiskFactorConfig { FactorCode = "DISCIPLINARY", FactorName = "Kỷ luật", Weight = 10, IsActive = true, Description = "Số lượng và mức độ vi phạm quy chế trong 12 tháng gần nhất." },
                new RiskFactorConfig { FactorCode = "FINANCE", FactorName = "Tài chính/học phí", Weight = 15, IsActive = true, Description = "Tỷ lệ học phí còn nợ/quá hạn trong học kỳ." }
            );
        }

        if (!await _ctx.RiskLevelThresholds.AnyAsync())
        {
            _ctx.RiskLevelThresholds.AddRange(
                new RiskLevelThreshold { RiskLevel = RiskLevel.Low, MinScore = 0, MaxScore = 25, Label = "An toàn", ColorCode = "#22c55e", SuggestedAction = "Tiếp tục duy trì kết quả học tập, không cần can thiệp đặc biệt." },
                new RiskLevelThreshold { RiskLevel = RiskLevel.Medium, MinScore = 25, MaxScore = 50, Label = "Cần theo dõi", ColorCode = "#eab308", SuggestedAction = "Cố vấn học tập trao đổi định kỳ, nhắc nhở cải thiện chuyên cần/học lực." },
                new RiskLevelThreshold { RiskLevel = RiskLevel.High, MinScore = 50, MaxScore = 75, Label = "Nguy cơ cao", ColorCode = "#f97316", SuggestedAction = "Lên lịch tư vấn trực tiếp, đề xuất lộ trình học giảm tải và học lại môn trượt." },
                new RiskLevelThreshold { RiskLevel = RiskLevel.Critical, MinScore = 75, MaxScore = 100, Label = "Nguy cơ rất cao", ColorCode = "#ef4444", SuggestedAction = "Cảnh báo học vụ chính thức, mời phụ huynh/sinh viên làm việc với Phòng Đào tạo." }
            );
        }

        await _ctx.SaveChangesAsync();
    }

    private sealed record StudentProfile(string Code, string Name, decimal[] Hk1, decimal[]? Hk2, decimal AbsenceRate, decimal TuitionRatio, bool Disciplinary);
}
