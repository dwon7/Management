using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Infrastructure;

/// <summary>
/// Seed dữ liệu demo riêng cho app mobile EduForecast (SV &lt;-&gt; CVHT), tách biệt hoàn toàn khỏi
/// dữ liệu demo của hệ thống web HongHaDSS (DbSeeder): ngành "CNTT (K62)", 2 lớp K62A/K62B,
/// 20 môn + CTĐT khớp FE/EduForecast/lib/services/mock_curriculum.dart, 70 sinh viên (1 nhân
/// vật chính SV621001 có bảng điểm cố định theo docs/business-rules.md mục 3.1 + 69 sinh viên
/// sinh thủ tục với 3 "chân dung" học lực khác nhau). Mức nguy cơ KHÔNG gán cứng — được
/// MobileRiskEngine tính lại từ điểm số thật mỗi lần gọi API.
/// </summary>
public class MobileDemoSeeder
{
    private readonly AppDbContext _ctx;
    public MobileDemoSeeder(AppDbContext ctx) => _ctx = ctx;

    private const string MobileAcademicYear = "K62";
    private const string MajorCode = "7480201-K62";

    public async Task SeedAsync()
    {
        if (await _ctx.Majors.AnyAsync(m => m.Code == MajorCode)) return; // đã seed

        await SeedNotificationTemplatesAsync();

        var faculty = await _ctx.Faculties.FirstOrDefaultAsync(f => f.Code == "CNTT");
        if (faculty == null)
        {
            faculty = new Faculty { Code = "CNTT", Name = "Khoa Công nghệ thông tin" };
            _ctx.Faculties.Add(faculty);
            await _ctx.SaveChangesAsync();
        }

        var major = new Major { Code = MajorCode, Name = "Công nghệ Thông tin", FacultyId = faculty.Id, TotalCreditsRequired = 130, TotalSemesters = 8 };
        _ctx.Majors.Add(major);
        await _ctx.SaveChangesAsync();

        var courses = await SeedCurriculumAsync(major.Id);
        var semesters = await SeedSemestersAsync();

        var advisor = new User
        {
            Username = "GV001",
            Email = "binhtv@abc.edu.vn",
            FullName = "TS. Trần Văn Bình",
            Phone = "0901234567",
            Role = UserRole.Advisor,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123")
        };
        _ctx.Users.Add(advisor);
        await _ctx.SaveChangesAsync();

        var classA = new ClassRoom { Code = "K62A-CNTT", Name = "CNTT K62A", MajorId = major.Id, CohortYear = 2022, AdvisorUserId = advisor.Id };
        var classB = new ClassRoom { Code = "K62B-CNTT", Name = "CNTT K62B", MajorId = major.Id, CohortYear = 2022, AdvisorUserId = advisor.Id };
        _ctx.ClassRooms.AddRange(classA, classB);
        await _ctx.SaveChangesAsync();

        var offeringCache = new Dictionary<(int CourseId, int SemesterNumber), CourseOffering>();

        // ---- Nhân vật chính SV621001 — số liệu cố định theo business-rules.md mục 3.1 ----
        var studentA = await CreateStudentAsync("SV621001", "Nguyễn Văn A", major.Id, classA.Id, "123");
        var transcriptA = new (string Code, decimal Grade, int Semester)[]
        {
            ("PHI1001", 3.0m, 1), ("ENG1001", 3.0m, 1), ("INT1000", 2.0m, 1), ("MAT1001", 3.0m, 1), ("INT1001", 0.0m, 1),
            ("PHY1001", 2.0m, 2), ("PSY1001", 3.0m, 2), ("MAT1002", 0.0m, 2), ("ENG1002", 0.0m, 2),
            ("MAN1001", 3.0m, 3), ("INT1003", 0.0m, 3),
            ("INT2002", 0.0m, 4), ("INT2001", 0.0m, 4),
        };
        foreach (var (code, grade, sem) in transcriptA)
            await AddGradeAsync(studentA, courses[code], semesters[sem], grade, offeringCache);
        await _ctx.SaveChangesAsync();

        // ---- 69 sinh viên còn lại: sinh thủ tục, 3 "chân dung" học lực ----
        var archetypes = new List<string>();
        for (var i = 0; i < 7; i++) archetypes.Add("RED");
        for (var i = 0; i < 16; i++) archetypes.Add("YELLOW");
        for (var i = 0; i < 46; i++) archetypes.Add("GREEN");
        Shuffle(archetypes, new Random(621001));

        var scheduledCourses = courses.Values.Where(c => _curriculumSemesterOf.ContainsKey(c.Code) && _curriculumSemesterOf[c.Code] <= 5)
            .OrderBy(c => _curriculumSemesterOf[c.Code]).ToList();

        for (var i = 0; i < archetypes.Count; i++)
        {
            var seq = i + 2; // SV621002..SV621070
            var code = $"SV6210{seq:D2}";
            var isClassA = i % 2 == 0; // xen kẽ đều 2 lớp
            var classRoomId = isClassA ? classA.Id : classB.Id;
            var student = await CreateStudentAsync(code, RandomName(new Random(seq * 97)), major.Id, classRoomId, "123");

            var rng = new Random(500000 + seq);
            var archetype = archetypes[i];
            foreach (var course in scheduledCourses)
            {
                var semesterNumber = _curriculumSemesterOf[course.Code];
                var takeProbability = archetype switch { "RED" => 0.75, "YELLOW" => 0.85, _ => 0.95 };
                if (rng.NextDouble() > takeProbability) continue; // chưa học tới môn này (chậm tiến độ)

                var grade = SampleGrade(archetype, rng);
                await AddGradeAsync(student, course, semesters[semesterNumber], grade, offeringCache);
            }
        }
        await _ctx.SaveChangesAsync();
    }

    // ---------------- Helpers ----------------

    private readonly Dictionary<string, int> _curriculumSemesterOf = new();

    private async Task<Dictionary<string, Course>> SeedCurriculumAsync(int majorId)
    {
        // (Code, Name, Credits, FrameworkSemester, Prerequisites[])
        var spec = new (string Code, string Name, int Credits, int Semester, string[] Prereq)[]
        {
            ("MAT1001", "Toán cao cấp 1", 3, 1, Array.Empty<string>()),
            ("MAT1002", "Toán cao cấp 2", 3, 2, new[] { "MAT1001" }),
            ("MAT2001", "Xác suất thống kê", 3, 3, new[] { "MAT1002" }),
            ("INT1000", "Nhập môn công nghệ thông tin", 3, 1, Array.Empty<string>()),
            ("INT1001", "Lập trình C", 3, 1, new[] { "INT1000" }),
            ("INT1002", "Lập trình hướng đối tượng", 3, 2, new[] { "INT1001" }),
            ("INT1003", "Cấu trúc dữ liệu và giải thuật", 3, 3, new[] { "INT1001" }),
            ("INT1004", "Cơ sở dữ liệu", 3, 3, new[] { "INT1000" }),
            ("INT2001", "Mạng máy tính", 3, 4, new[] { "INT1003" }),
            ("INT2002", "Hệ điều hành", 3, 4, new[] { "INT1003" }),
            ("INT2003", "Lập trình web", 3, 5, new[] { "INT1004" }),
            ("INT3001", "Trí tuệ nhân tạo", 3, 6, new[] { "INT1003" }),
            ("INT3002", "Đồ án cơ sở", 4, 6, new[] { "INT2001", "INT2002" }),
            ("ENG1001", "Tiếng Anh 1", 3, 1, Array.Empty<string>()),
            ("ENG1002", "Tiếng Anh 2", 3, 2, new[] { "ENG1001" }),
            ("PHY1001", "Vật lý đại cương", 3, 2, Array.Empty<string>()),
            ("PHI1001", "Triết học Mác - Lênin", 2, 1, Array.Empty<string>()),
            ("PSY1001", "Tâm lý học đại cương", 3, 2, Array.Empty<string>()),
            ("SOF1001", "Kỹ năng mềm", 2, 5, Array.Empty<string>()),
            ("MAN1001", "Kinh tế đại cương", 3, 3, Array.Empty<string>()),
        };

        var courses = new Dictionary<string, Course>();
        foreach (var s in spec)
        {
            var course = new Course { Code = s.Code, Name = s.Name, Credits = s.Credits, CourseType = CourseType.Required };
            courses[s.Code] = course;
            _curriculumSemesterOf[s.Code] = s.Semester;
        }
        _ctx.Courses.AddRange(courses.Values);
        await _ctx.SaveChangesAsync();

        foreach (var s in spec)
            foreach (var pre in s.Prereq)
                _ctx.CoursePrerequisites.Add(new CoursePrerequisite { CourseId = courses[s.Code].Id, PrerequisiteCourseId = courses[pre].Id });
        await _ctx.SaveChangesAsync();

        foreach (var s in spec)
            _ctx.CurriculumItems.Add(new CurriculumItem { MajorId = majorId, CourseId = courses[s.Code].Id, RecommendedSemesterNumber = s.Semester, IsRequired = true });
        await _ctx.SaveChangesAsync();

        return courses;
    }

    private async Task<Dictionary<int, Semester>> SeedSemestersAsync()
    {
        var baseDate = new DateTime(2022, 9, 1);
        var result = new Dictionary<int, Semester>();
        for (var n = 1; n <= 5; n++)
        {
            var semester = new Semester
            {
                Name = $"Học kỳ {n} (K62)",
                AcademicYear = MobileAcademicYear,
                SemesterNumber = n,
                StartDate = baseDate.AddMonths((n - 1) * 5),
                EndDate = baseDate.AddMonths((n - 1) * 5 + 4),
                Status = n < 5 ? SemesterStatus.Closed : SemesterStatus.InProgress
            };
            _ctx.Semesters.Add(semester);
            result[n] = semester;
        }
        await _ctx.SaveChangesAsync();
        return result;
    }

    private async Task SeedNotificationTemplatesAsync()
    {
        if (await _ctx.NotificationTemplates.AnyAsync()) return;
        _ctx.NotificationTemplates.AddRange(
            new NotificationTemplate
            {
                Code = "TPL001",
                Title = "Thông báo mời họp Cố vấn học tập khẩn cấp",
                Content = "Sinh viên được thông báo: Bạn đang thuộc nhóm nguy cơ học tập cao. " +
                          "Vui lòng liên hệ Cố vấn học tập trong tuần này để trao đổi kế hoạch học tập."
            },
            new NotificationTemplate
            {
                Code = "TPL002",
                Title = "Cảnh báo nguy cơ thôi học",
                Content = "Sinh viên được cảnh báo: Chỉ số học tập hiện tại của bạn đã chạm ngưỡng " +
                          "xét nguy cơ thôi học. Hãy gặp Cố vấn học tập ngay để được tư vấn lộ trình."
            });
        await _ctx.SaveChangesAsync();
    }

    private async Task<Student> CreateStudentAsync(string code, string fullName, int majorId, int classRoomId, string password)
    {
        var student = new Student
        {
            StudentCode = code,
            FullName = fullName,
            DateOfBirth = new DateTime(2004, 1, 1),
            Gender = Gender.Other,
            Email = $"{code.ToLower()}@sv.abc.edu.vn",
            AdmissionDate = new DateTime(2022, 9, 1),
            CohortYear = 2022,
            MajorId = majorId,
            ClassRoomId = classRoomId,
            Status = StudentStatus.Studying
        };
        _ctx.Students.Add(student);
        await _ctx.SaveChangesAsync();

        _ctx.Users.Add(new User
        {
            Username = code,
            Email = student.Email!,
            FullName = fullName,
            Role = UserRole.Student,
            StudentId = student.Id,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        });
        await _ctx.SaveChangesAsync();
        return student;
    }

    private async Task AddGradeAsync(Student student, Course course, Semester semester, decimal grade4,
        Dictionary<(int, int), CourseOffering> offeringCache)
    {
        var key = (course.Id, semester.SemesterNumber);
        if (!offeringCache.TryGetValue(key, out var offering))
        {
            offering = new CourseOffering { CourseId = course.Id, SemesterId = semester.Id, MaxStudents = 200, LecturerName = "GV. " + course.Name };
            _ctx.CourseOfferings.Add(offering);
            await _ctx.SaveChangesAsync();
            offeringCache[key] = offering;
        }

        var enrollment = new Enrollment { StudentId = student.Id, CourseOfferingId = offering.Id, AttemptNumber = 1, Status = EnrollmentStatus.Completed };
        _ctx.Enrollments.Add(enrollment);
        await _ctx.SaveChangesAsync();

        var (letter, total10) = Grade4ToDisplay(grade4);
        _ctx.GradeRecords.Add(new GradeRecord
        {
            EnrollmentId = enrollment.Id,
            StudentId = student.Id,
            CourseId = course.Id,
            SemesterId = semester.Id,
            AttendanceScore = total10,
            MidtermScore = total10,
            FinalScore = total10,
            TotalScore10 = total10,
            GradePoint4 = grade4,
            GradeLetter = letter,
            IsPassed = grade4 >= 1.0m
        });

        // Sinh thêm 1 bản ghi điểm danh LMS (display-only, không ảnh hưởng phân loại nguy cơ).
        var presentChance = grade4 >= 2.0m ? 0.95 : grade4 >= 1.0m ? 0.8 : 0.55;
        var rnd = new Random(student.Id * 31 + course.Id * 7 + semester.Id);
        _ctx.AttendanceRecords.Add(new Attendance
        {
            StudentId = student.Id,
            CourseOfferingId = offering.Id,
            SessionDate = semester.StartDate.AddDays(10),
            Status = rnd.NextDouble() < presentChance ? AttendanceStatus.Present : AttendanceStatus.Absent
        });
    }

    private static (string letter, decimal total10) Grade4ToDisplay(decimal grade4) => grade4 switch
    {
        >= 4.0m => ("A", 9.0m),
        >= 3.5m => ("B+", 8.2m),
        >= 3.0m => ("B", 7.5m),
        >= 2.5m => ("C+", 6.7m),
        >= 2.0m => ("C", 6.0m),
        >= 1.5m => ("D+", 5.2m),
        >= 1.0m => ("D", 4.5m),
        _ => ("F", 3.0m)
    };

    private static decimal SampleGrade(string archetype, Random rng)
    {
        var failChance = archetype switch { "RED" => 0.35, "YELLOW" => 0.10, _ => 0.03 };
        if (rng.NextDouble() < failChance) return 0.0m;

        decimal[] pool = archetype switch
        {
            "RED" => new[] { 1.0m, 1.5m, 2.0m },
            "YELLOW" => new[] { 2.0m, 2.5m, 3.0m },
            _ => new[] { 3.0m, 3.5m, 4.0m }
        };
        return pool[rng.Next(pool.Length)];
    }

    private static string RandomName(Random random)
    {
        string[] surnames = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Đặng", "Bùi" };
        string[] middles = { "Văn", "Thị", "Hữu", "Minh", "Quang", "Thu", "Ngọc", "Thanh" };
        string[] givens = { "An", "Bình", "Chi", "Dũng", "Đức", "Giang", "Hà", "Hùng", "Khanh", "Lan", "Linh", "Mai", "Nam", "Nhi", "Phúc", "Quân", "Sơn", "Thảo", "Trang", "Tuấn" };
        return $"{surnames[random.Next(surnames.Length)]} {middles[random.Next(middles.Length)]} {givens[random.Next(givens.Length)]}";
    }

    private static void Shuffle<T>(IList<T> list, Random rng)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
