using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.Domain.Enums;
using HongHaDSS.API.DTOs.Mobile;
using HongHaDSS.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.Mobile;

public class MobileAppService : IMobileAppService
{
    private readonly AppDbContext _ctx;
    public MobileAppService(AppDbContext ctx) => _ctx = ctx;

    private const string MobileAcademicYear = "K62"; // định danh 5 học kỳ seed riêng cho app mobile

    // ===================== #1 Auth =====================

    public async Task<MobileLoginResponse> LoginAsync(string username, string password)
    {
        var user = await _ctx.Users.Include(u => u.Student)
            .FirstOrDefaultAsync(u => u.Username == username);
        if (user == null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new InvalidOperationException("Sai tài khoản hoặc mật khẩu");

        var role = user.Role == UserRole.Student ? "STUDENT" : "ADVISOR";
        var userId = user.Role == UserRole.Student ? (user.Student?.StudentCode ?? user.Username) : user.Username;
        return new MobileLoginResponse { Role = role, UserId = userId };
    }

    // ===================== #2 Student summary =====================

    public async Task<MobileStudentSummaryResponse> GetStudentSummaryAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var profile = await ComputeProfileAsync(student);
        return new MobileStudentSummaryResponse
        {
            Student = await ToStudentDtoAsync(student, profile),
            Alerts = await BuildAlertsAsync(student, profile)
        };
    }

    // ===================== #3 Current-term courses (cho What-if, FE tính client) =====================

    public async Task<List<MobileSimCourseDto>> GetCurrentCoursesAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var profile = await ComputeProfileAsync(student);
        var curriculum = await GetCurriculumAsync(student.MajorId);
        var taken = profile.Transcript.ToDictionary(t => t.CourseId);

        // Môn SV dự kiến đăng ký kỳ tới = đúng danh sách RoadmapEngine gợi ý (P1 học lại ưu tiên trước).
        var suggestions = MobileRoadmapEngine.Recommend(profile.Transcript, curriculum, profile.RiskLevel);
        return suggestions.Select(s =>
        {
            taken.TryGetValue(s.CourseId, out var old);
            return new MobileSimCourseDto
            {
                CourseId = s.CourseId,
                CourseName = s.CourseName,
                Credits = s.Credits,
                IsRetake = old != null,
                OldGrade = old?.Grade ?? 0m
            };
        }).ToList();
    }

    // ===================== #4 Roadmap gợi ý =====================

    public async Task<List<MobileCourseSuggestionDto>> GetRecommendedCoursesAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var profile = await ComputeProfileAsync(student);
        var curriculum = await GetCurriculumAsync(student.MajorId);
        return MobileRoadmapEngine.Recommend(profile.Transcript, curriculum, profile.RiskLevel);
    }

    // ===================== #5 Cây môn tiên quyết =====================

    public async Task<List<MobilePrerequisiteNodeDto>> GetPrerequisiteTreeAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var profile = await ComputeProfileAsync(student);
        var curriculum = await GetCurriculumAsync(student.MajorId);
        return MobileRoadmapEngine.PrerequisiteTree(profile.Transcript, curriculum);
    }

    // ===================== #6 / #13 Chi tiết + bảng điểm =====================

    public async Task<MobileStudentDetailDto> GetTranscriptHistoryAsync(string studentId) =>
        await GetStudentDetailAsync(studentId);

    public async Task<MobileStudentDetailDto> GetStudentDetailAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var profile = await ComputeProfileAsync(student);
        var submission = await GetMySubmissionAsync(studentId);

        return new MobileStudentDetailDto
        {
            Student = await ToStudentDtoAsync(student, profile),
            CpaHistory = profile.CpaHistory,
            WarningCount = profile.WarningCount,
            Transcript = profile.Transcript,
            Submission = submission
        };
    }

    // ===================== #7/#8 Gửi lộ trình =====================

    public async Task<MobileRoadmapSubmissionDto> SubmitRoadmapAsync(string studentId, List<string> courseIds)
    {
        var student = await FindStudentAsync(studentId);
        var courses = await _ctx.Courses.Where(c => courseIds.Contains(c.Code)).ToListAsync();

        // 1 SV chỉ có 1 lộ trình đang hoạt động — gửi lại sẽ thay thế cái cũ (khớp hành vi mock).
        var old = await _ctx.RoadmapSubmissions.Where(s => s.StudentId == student.Id).ToListAsync();
        _ctx.RoadmapSubmissions.RemoveRange(old);

        var submission = new RoadmapSubmission
        {
            StudentId = student.Id,
            Status = RoadmapSubmissionStatus.Submitted,
            Courses = courses.Select(c => new RoadmapSubmissionCourse { CourseId = c.Id }).ToList()
        };
        _ctx.RoadmapSubmissions.Add(submission);
        await _ctx.SaveChangesAsync();

        return ToSubmissionDto(submission, student, courses);
    }

    public async Task<MobileRoadmapSubmissionDto?> GetMySubmissionAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var submission = await _ctx.RoadmapSubmissions
            .Include(s => s.Courses).ThenInclude(c => c.Course)
            .Include(s => s.Student)
            .Where(s => s.StudentId == student.Id)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync();
        return submission == null ? null : ToSubmissionDto(submission, submission.Student, submission.Courses.Select(c => c.Course).ToList());
    }

    public async Task<List<MobileRoadmapSubmissionDto>> GetPendingSubmissionsAsync(string advisorId)
    {
        var advisorUserId = await ResolveAdvisorUserIdAsync(advisorId);
        var classIds = await _ctx.ClassRooms.Where(c => c.AdvisorUserId == advisorUserId).Select(c => c.Id).ToListAsync();

        var pending = await _ctx.RoadmapSubmissions
            .Include(s => s.Courses).ThenInclude(c => c.Course)
            .Include(s => s.Student)
            .Where(s => s.Status == RoadmapSubmissionStatus.Submitted && classIds.Contains(s.Student.ClassRoomId ?? -1))
            .ToListAsync();

        return pending.Select(s => ToSubmissionDto(s, s.Student, s.Courses.Select(c => c.Course).ToList())).ToList();
    }

    public async Task ApproveSubmissionAsync(string submissionId)
    {
        var submission = await FindSubmissionAsync(submissionId);
        submission.Status = RoadmapSubmissionStatus.Approved;
        submission.UpdatedAt = DateTime.UtcNow;
        await NotifyStudentAsync(submission.StudentId,
            "Lộ trình đã được phê duyệt",
            "Cố vấn học tập đã phê duyệt lộ trình của bạn. Tính năng đăng ký môn học đã được mở khóa.",
            NotificationType.StudyPathSuggestion);
        await _ctx.SaveChangesAsync();
    }

    public async Task RejectSubmissionAsync(string submissionId, string note)
    {
        var submission = await FindSubmissionAsync(submissionId);
        submission.Status = RoadmapSubmissionStatus.Rejected;
        submission.RejectNote = note;
        submission.UpdatedAt = DateTime.UtcNow;
        await NotifyStudentAsync(submission.StudentId,
            "Lộ trình cần điều chỉnh",
            $"Cố vấn học tập yêu cầu sửa lộ trình. Ghi chú: {note}",
            NotificationType.StudyPathSuggestion);
        await _ctx.SaveChangesAsync();
    }

    // ===================== #12 Danh sách SV theo lớp =====================

    public async Task<List<MobileStudentDto>> GetStudentsByClassAsync(string classId)
    {
        var query = _ctx.Students.Include(s => s.ClassRoom).Include(s => s.Major)
            .Where(s => s.ClassRoom != null && s.ClassRoom.Code.StartsWith("K62"));
        // Phạm vi app mobile: chỉ 2 lớp seed riêng cho EduForecast (K62A-CNTT / K62B-CNTT),
        // KHÔNG lẫn dữ liệu của hệ thống web HongHaDSS (ClassRoom khác tiền tố).
        if (classId != "ALL")
            query = query.Where(s => s.ClassRoom!.Name == classId);

        var students = await query.ToListAsync();
        var result = new List<MobileStudentDto>();
        foreach (var s in students)
        {
            var profile = await ComputeProfileAsync(s);
            result.Add(await ToStudentDtoAsync(s, profile));
        }
        return result;
    }

    // ===================== #14 Risk factors (Radar 5 trục) =====================

    public async Task<List<MobileRiskFactorDto>> GetRiskFactorsAsync(string studentId)
    {
        var student = await FindStudentAsync(studentId);
        var profile = await ComputeProfileAsync(student);

        var cpaScore = profile.Cpa < 1.5m ? 90 : profile.Cpa < 2.0m ? 60 : 20;
        var debtScore = Math.Min(100, profile.DebtCredits * 100 / 20);
        var warningScore = Math.Min(100, profile.WarningCount * 25);
        var progressScore = Math.Max(0, 100 - 100 * profile.PassedCredits / Math.Max(1, profile.ExpectedCredits));
        var lmsScore = (int)Math.Round(100 - profile.LmsAttendanceRate);

        return new List<MobileRiskFactorDto>
        {
            new() { Key = "cpa", Label = "CPA tích lũy", Score = cpaScore, IsTrigger = profile.Cpa < 1.5m },
            new() { Key = "debt", Label = "Tín chỉ nợ", Score = debtScore, IsTrigger = profile.DebtCredits > 15 },
            new() { Key = "warning", Label = "Cảnh báo liên tiếp", Score = warningScore, IsTrigger = profile.WarningCount >= 2 },
            new() { Key = "progress", Label = "Tiến độ tích lũy", Score = progressScore, IsTrigger = !profile.OnTrack },
            new() { Key = "lms", Label = "Chuyên cần LMS", Score = lmsScore, IsTrigger = false },
        };
    }

    // ===================== #15/#16 Lịch hẹn =====================

    public async Task<MobileAppointmentDto> CreateAppointmentAsync(string studentId, DateTime date, string slot, string note)
    {
        var student = await _ctx.Students.Include(s => s.ClassRoom).FirstOrDefaultAsync(s => s.StudentCode == studentId)
            ?? throw new InvalidOperationException($"Không tìm thấy sinh viên {studentId}");
        var advisorUserId = student.ClassRoom?.AdvisorUserId
            ?? throw new InvalidOperationException("Lớp của sinh viên chưa có cố vấn học tập phụ trách");
        var advisor = await _ctx.Users.FindAsync(advisorUserId) ?? throw new InvalidOperationException("Không tìm thấy cố vấn học tập");

        var appointment = new Appointment
        {
            StudentId = student.Id,
            AdvisorUserId = advisorUserId,
            Date = date,
            Slot = slot,
            Note = note
        };
        _ctx.Appointments.Add(appointment);

        var dateText = $"{date.Day}/{date.Month}/{date.Year}";
        await NotifyStudentAsync(student.Id, "Lịch hẹn đã được xác nhận",
            $"Lịch tư vấn với {advisor.FullName} ngày {dateText}, khung giờ {slot}.", NotificationType.AdvisingSchedule);
        await NotifyUserAsync(advisor.Id, "Lịch hẹn mới",
            $"Sinh viên {student.FullName} đặt lịch tư vấn ngày {dateText}, khung giờ {slot}.", NotificationType.AdvisingSchedule);

        await _ctx.SaveChangesAsync();

        return new MobileAppointmentDto
        {
            AppointmentId = $"APT{appointment.Id:D4}",
            StudentId = student.StudentCode,
            StudentName = student.FullName,
            AdvisorId = advisor.Username,
            Date = appointment.Date,
            Slot = appointment.Slot,
            Note = appointment.Note ?? ""
        };
    }

    public async Task<List<MobileAppointmentDto>> GetPendingAppointmentsAsync(string advisorId)
    {
        var advisorUserId = await ResolveAdvisorUserIdAsync(advisorId);
        var advisor = await _ctx.Users.FindAsync(advisorUserId);
        var appointments = await _ctx.Appointments.Include(a => a.Student)
            .Where(a => a.AdvisorUserId == advisorUserId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();

        return appointments.Select(a => new MobileAppointmentDto
        {
            AppointmentId = $"APT{a.Id:D4}",
            StudentId = a.Student.StudentCode,
            StudentName = a.Student.FullName,
            AdvisorId = advisor!.Username,
            Date = a.Date,
            Slot = a.Slot,
            Note = a.Note ?? ""
        }).ToList();
    }

    // ===================== #20/#21 Báo cáo tổng hợp gửi Nhà trường =====================

    public async Task<MobileRoadmapAggregateDto> GetRoadmapAggregateAsync(string advisorId)
    {
        var advisorUserId = await ResolveAdvisorUserIdAsync(advisorId);
        var classes = await _ctx.ClassRooms.Where(c => c.AdvisorUserId == advisorUserId).ToListAsync();
        var classIds = classes.Select(c => c.Id).ToList();
        var scope = await _ctx.Students.Where(s => s.ClassRoomId != null && classIds.Contains(s.ClassRoomId.Value))
            .Include(s => s.ClassRoom).ToListAsync();

        var statusCounts = new Dictionary<string, int> { ["submitted"] = 0, ["approved"] = 0, ["rejected"] = 0, ["notSubmitted"] = 0 };
        var riskCounts = new Dictionary<string, int> { ["red"] = 0, ["yellow"] = 0, ["green"] = 0 };
        var demand = new Dictionary<string, (Course Course, int Total, Dictionary<int, int> ByPriority, Dictionary<string, int> ByRisk, Dictionary<string, int> ByClass)>();
        var totalCredit = 0;

        foreach (var s in scope)
        {
            var profile = await ComputeProfileAsync(s);
            var riskKey = RiskKey(profile.RiskLevel);
            riskCounts[riskKey]++;

            var submission = await _ctx.RoadmapSubmissions.Include(x => x.Courses).ThenInclude(c => c.Course)
                .Where(x => x.StudentId == s.Id).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
            if (submission == null) { statusCounts["notSubmitted"]++; continue; }

            var statusKey = submission.Status switch
            {
                RoadmapSubmissionStatus.Approved => "approved",
                RoadmapSubmissionStatus.Rejected => "rejected",
                _ => "submitted"
            };
            statusCounts[statusKey]++;

            var curriculum = await GetCurriculumAsync(s.MajorId);
            var recommendation = MobileRoadmapEngine.Recommend(profile.Transcript, curriculum, profile.RiskLevel);
            var priorityByCourse = recommendation.ToDictionary(r => r.CourseId, r => r.PriorityLevel);

            foreach (var sc in submission.Courses)
            {
                var course = sc.Course;
                var priority = priorityByCourse.GetValueOrDefault(course.Code, 2);
                if (!demand.TryGetValue(course.Code, out var acc))
                {
                    acc = (course, 0, new Dictionary<int, int>(), new Dictionary<string, int>(), new Dictionary<string, int>());
                    demand[course.Code] = acc;
                }
                acc.Total++;
                acc.ByPriority[priority] = acc.ByPriority.GetValueOrDefault(priority) + 1;
                acc.ByRisk[riskKey] = acc.ByRisk.GetValueOrDefault(riskKey) + 1;
                var className = s.ClassRoom?.Name ?? "";
                acc.ByClass[className] = acc.ByClass.GetValueOrDefault(className) + 1;
                demand[course.Code] = acc;
                totalCredit += course.Credits;
            }
        }

        var courseDemand = demand.Values
            .Select(a => new MobileCourseDemandDto
            {
                CourseId = a.Course.Code,
                CourseName = a.Course.Name,
                Credits = a.Course.Credits,
                TotalDemand = a.Total,
                ByPriority = a.ByPriority,
                ByRisk = a.ByRisk,
                ByClass = a.ByClass
            })
            .OrderByDescending(d => d.TotalDemand)
            .ToList();

        var term = await _ctx.Semesters.Where(x => x.AcademicYear == MobileAcademicYear)
            .OrderByDescending(x => x.SemesterNumber).FirstOrDefaultAsync();

        return new MobileRoadmapAggregateDto
        {
            ReportId = $"RPT-{advisorId}-{term?.Id ?? 0}",
            AdvisorId = advisorId,
            ClassIds = classes.Select(c => c.Name).ToList(),
            TermId = term?.Id.ToString() ?? "",
            TermName = term?.Name ?? "",
            GeneratedAt = DateTime.UtcNow,
            TotalStudents = scope.Count,
            RoadmapStatus = statusCounts,
            RiskDistribution = riskCounts,
            TotalCreditDemand = totalCredit,
            CourseDemand = courseDemand
        };
    }

    public async Task<MobileAggregateSendResultDto> SubmitRoadmapAggregateAsync(string advisorId, MobileSubmitAggregateRequest request)
    {
        // Server tự dựng lại báo cáo từ dữ liệu thật, không tin số liệu client gửi lên.
        var aggregate = await GetRoadmapAggregateAsync(advisorId);
        return new MobileAggregateSendResultDto
        {
            ReportId = aggregate.ReportId,
            SentAt = DateTime.UtcNow,
            CourseCount = aggregate.CourseDemand.Count,
            TotalDemand = aggregate.CourseDemand.Sum(c => c.TotalDemand)
        };
    }

    // ===================== #17/#18/#19 Thông báo =====================

    public async Task<MobileSendBulkResultDto> SendBulkNotificationAsync(MobileSendBulkNotificationRequest request)
    {
        var template = await _ctx.NotificationTemplates.FirstOrDefaultAsync(t => t.Code == request.TemplateId)
            ?? await _ctx.NotificationTemplates.FirstAsync();

        List<Student> recipients;
        if (request.Audience == "RED")
        {
            var all = await _ctx.Students.ToListAsync();
            recipients = new List<Student>();
            foreach (var s in all)
            {
                var profile = await ComputeProfileAsync(s);
                if (profile.RiskLevel == MobileRiskLevel.Red) recipients.Add(s);
            }
        }
        else // NO_ROADMAP
        {
            var submittedStudentIds = await _ctx.RoadmapSubmissions.Select(x => x.StudentId).Distinct().ToListAsync();
            recipients = await _ctx.Students.Where(s => !submittedStudentIds.Contains(s.Id)).ToListAsync();
        }

        var log = new List<MobileSendLogEntryDto>();
        foreach (var s in recipients)
        {
            await NotifyStudentAsync(s.Id, template.Title, request.Content, NotificationType.RiskWarning);
            log.Add(new MobileSendLogEntryDto { StudentId = s.StudentCode, StudentName = s.FullName, Channels = request.Channels });
        }
        await _ctx.SaveChangesAsync();

        return new MobileSendBulkResultDto { RecipientCount = recipients.Count, Log = log };
    }

    public async Task<List<MobileNotificationItemDto>> GetNotificationsAsync(string userId)
    {
        var user = await ResolveUserAsync(userId);
        var items = await _ctx.Notifications.Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAt).ToListAsync();
        return items.Select(n => new MobileNotificationItemDto
        {
            Id = $"NTF{n.Id:D4}",
            UserId = userId,
            Title = n.Title,
            Body = n.Content,
            CreatedAt = n.CreatedAt,
            IsRead = n.IsRead
        }).ToList();
    }

    public async Task MarkNotificationReadAsync(string notificationId)
    {
        var id = ParseWireId(notificationId, "NTF");
        var notification = await _ctx.Notifications.FindAsync(id);
        if (notification == null) return;
        notification.IsRead = true;
        await _ctx.SaveChangesAsync();
    }

    // ===================== Helpers =====================

    private async Task<Student> FindStudentAsync(string studentId) =>
        await _ctx.Students.FirstOrDefaultAsync(s => s.StudentCode == studentId)
        ?? throw new InvalidOperationException($"Không tìm thấy sinh viên {studentId}");

    private async Task<int> ResolveAdvisorUserIdAsync(string advisorId)
    {
        var user = await _ctx.Users.FirstOrDefaultAsync(u => u.Username == advisorId && u.Role == UserRole.Advisor)
            ?? throw new InvalidOperationException($"Không tìm thấy cố vấn học tập {advisorId}");
        return user.Id;
    }

    /// <summary>userId phía FE dùng chung cho cả SV (StudentCode) lẫn CVHT (Username).</summary>
    private async Task<User> ResolveUserAsync(string userId)
    {
        var student = await _ctx.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.StudentCode == userId);
        if (student?.User != null) return student.User;
        return await _ctx.Users.FirstOrDefaultAsync(u => u.Username == userId)
            ?? throw new InvalidOperationException($"Không tìm thấy người dùng {userId}");
    }

    private async Task<RoadmapSubmission> FindSubmissionAsync(string submissionId)
    {
        var id = ParseWireId(submissionId, "SUB");
        return await _ctx.RoadmapSubmissions.FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new InvalidOperationException("Không tìm thấy yêu cầu lộ trình");
    }

    private static int ParseWireId(string wireId, string prefix)
    {
        var numeric = wireId.StartsWith(prefix) ? wireId[prefix.Length..] : wireId;
        return int.TryParse(numeric, out var id) ? id : throw new InvalidOperationException($"Mã không hợp lệ: {wireId}");
    }

    private async Task NotifyStudentAsync(int studentId, string title, string body, NotificationType type)
    {
        var user = await _ctx.Users.FirstOrDefaultAsync(u => u.StudentId == studentId);
        if (user == null) return;
        await NotifyUserAsync(user.Id, title, body, type);
    }

    private async Task NotifyUserAsync(int userId, string title, string body, NotificationType type)
    {
        _ctx.Notifications.Add(new Notification { UserId = userId, Title = title, Content = body, Type = type });
        await Task.CompletedTask;
    }

    private static string RiskKey(MobileRiskLevel level) => level switch
    {
        MobileRiskLevel.Red => "red",
        MobileRiskLevel.Yellow => "yellow",
        _ => "green"
    };

    private async Task<List<MobileCurriculumCourseDto>> GetCurriculumAsync(int majorId)
    {
        var items = await _ctx.CurriculumItems
            .Include(c => c.Course).ThenInclude(c => c.Prerequisites)
            .Where(c => c.MajorId == majorId)
            .OrderBy(c => c.RecommendedSemesterNumber)
            .ToListAsync();

        // Cần map PrerequisiteCourseId (int) -> Code (string) cho toàn bộ Course liên quan.
        var allCourseIds = items.SelectMany(i => new[] { i.CourseId }.Concat(i.Course.Prerequisites.Select(p => p.PrerequisiteCourseId))).Distinct().ToList();
        var codeById = await _ctx.Courses.Where(c => allCourseIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Code);

        return items.Select(i => new MobileCurriculumCourseDto
        {
            CourseId = i.Course.Code,
            CourseName = i.Course.Name,
            Credits = i.Course.Credits,
            FrameworkSemester = i.RecommendedSemesterNumber,
            Prerequisites = i.Course.Prerequisites.Select(p => codeById.GetValueOrDefault(p.PrerequisiteCourseId, "")).Where(c => c != "").ToList()
        }).ToList();
    }

    /// <summary>Hồ sơ học tập đã tính toán đầy đủ theo RiskEngine (business-rules.md mục 1).</summary>
    private class StudentProfile
    {
        public decimal Cpa { get; set; }
        public decimal GpaLastSemester { get; set; }
        public int DebtCredits { get; set; }
        public int AccumulatedCredits { get; set; }
        public int PassedCredits { get; set; }
        public List<decimal> CpaHistory { get; set; } = new();
        public int WarningCount { get; set; }
        public bool FailedPrerequisite { get; set; }
        public bool OnTrack { get; set; }
        public MobileRiskLevel RiskLevel { get; set; }
        public List<MobileTranscriptEntryDto> Transcript { get; set; } = new();
        public decimal LmsAttendanceRate { get; set; }
        public int CurrentSemesterNumber { get; set; }
        public int ExpectedCredits { get; set; }
    }

    private async Task<StudentProfile> ComputeProfileAsync(Student student)
    {
        var records = await _ctx.GradeRecords
            .Include(g => g.Course).ThenInclude(c => c.Prerequisites)
            .Include(g => g.Semester)
            .Where(g => g.StudentId == student.Id && g.Semester.AcademicYear == MobileAcademicYear)
            .OrderBy(g => g.Semester.SemesterNumber)
            .ToListAsync();

        // Lần học gần nhất của mỗi môn thắng (khớp hành vi overwrite Dictionary của FE).
        var byCourseCode = new Dictionary<string, MobileTranscriptEntryDto>();
        foreach (var r in records)
            byCourseCode[r.Course.Code] = new MobileTranscriptEntryDto
            {
                CourseId = r.Course.Code,
                Credits = r.Course.Credits,
                Grade = r.GradePoint4,
                Semester = r.Semester.SemesterNumber
            };
        var transcript = byCourseCode.Values.OrderBy(t => t.Semester).ToList();

        var currentSemesterNumber = await _ctx.Semesters.Where(s => s.AcademicYear == MobileAcademicYear).CountAsync();
        if (currentSemesterNumber == 0) currentSemesterNumber = 1;

        var cpaHistory = new List<decimal>();
        for (var sem = 1; sem <= currentSemesterNumber; sem++)
        {
            var upTo = transcript.Where(t => t.Semester <= sem).ToList();
            var credits = upTo.Sum(t => t.Credits);
            cpaHistory.Add(credits == 0 ? 0m : Math.Round(upTo.Sum(t => t.Grade * t.Credits) / credits, 2));
        }

        var cpa = cpaHistory.Count > 0 ? cpaHistory[^1] : 0m;
        var debtCredits = transcript.Where(t => t.Grade < 1.0m).Sum(t => t.Credits);
        var accumulatedCredits = transcript.Sum(t => t.Credits);
        var passedCredits = transcript.Where(t => t.Grade >= 1.0m).Sum(t => t.Credits);
        var warningCount = MobileRiskEngine.WarningCountFromHistory(cpaHistory);

        // Tổng TC "đúng khung" của các kỳ ĐÃ HOÀN THÀNH (kỳ hiện tại đang học dở, chưa tính) - cơ sở xét tiến độ.
        var completedSemesters = Math.Max(0, currentSemesterNumber - 1);
        var curriculumForOnTrack = await GetCurriculumAsync(student.MajorId);
        var expectedCredits = curriculumForOnTrack.Where(c => c.FrameworkSemester <= completedSemesters).Sum(c => c.Credits);
        var onTrack = MobileRiskEngine.IsOnTrack(passedCredits, expectedCredits);

        // failedPrerequisite: trượt (F) ít nhất 1 môn đang là tiên quyết của môn khác trong CTĐT.
        var prerequisiteCourseIds = await _ctx.CoursePrerequisites
            .Where(p => p.Course.CurriculumItems.Any(ci => ci.MajorId == student.MajorId))
            .Select(p => p.PrerequisiteCourseId).Distinct().ToListAsync();
        var prerequisiteCodes = await _ctx.Courses.Where(c => prerequisiteCourseIds.Contains(c.Id)).Select(c => c.Code).ToListAsync();
        var failedPrerequisite = transcript.Any(t => t.Grade < 1.0m && prerequisiteCodes.Contains(t.CourseId));

        var riskLevel = MobileRiskEngine.Calculate(cpa, debtCredits, warningCount, failedPrerequisite, onTrack);

        var lastSemesterWithData = transcript.Count == 0 ? 0 : transcript.Max(t => t.Semester);
        var lastSemesterEntries = transcript.Where(t => t.Semester == lastSemesterWithData).ToList();
        var lastSemesterCredits = lastSemesterEntries.Sum(t => t.Credits);
        var gpaLastSemester = lastSemesterCredits == 0 ? cpa : Math.Round(lastSemesterEntries.Sum(t => t.Grade * t.Credits) / lastSemesterCredits, 2);

        var attendanceTotal = await _ctx.AttendanceRecords.CountAsync(a => a.StudentId == student.Id);
        var attendancePresent = await _ctx.AttendanceRecords.CountAsync(a => a.StudentId == student.Id && a.Status == AttendanceStatus.Present);
        var lmsRate = attendanceTotal == 0 ? 100m : Math.Round(attendancePresent * 100m / attendanceTotal, 2);

        return new StudentProfile
        {
            Cpa = cpa,
            GpaLastSemester = gpaLastSemester,
            DebtCredits = debtCredits,
            AccumulatedCredits = accumulatedCredits,
            PassedCredits = passedCredits,
            CpaHistory = cpaHistory,
            WarningCount = warningCount,
            FailedPrerequisite = failedPrerequisite,
            OnTrack = onTrack,
            RiskLevel = riskLevel,
            Transcript = transcript,
            LmsAttendanceRate = lmsRate,
            CurrentSemesterNumber = currentSemesterNumber,
            ExpectedCredits = expectedCredits
        };
    }

    private async Task<MobileStudentDto> ToStudentDtoAsync(Student student, StudentProfile profile)
    {
        await _ctx.Entry(student).Reference(s => s.ClassRoom).LoadAsync();
        await _ctx.Entry(student).Reference(s => s.Major).LoadAsync();
        await _ctx.Entry(student).Reference(s => s.User).LoadAsync();

        var advisedStatus = "NONE";
        var hasApproved = await _ctx.RoadmapSubmissions.AnyAsync(s => s.StudentId == student.Id && s.Status == RoadmapSubmissionStatus.Approved);
        if (hasApproved)
        {
            advisedStatus = "APPROVED";
        }
        else
        {
            var hasAppointment = await _ctx.Appointments.AnyAsync(a => a.StudentId == student.Id);
            var hasAdvisingNotification = student.User != null && await _ctx.Notifications.AnyAsync(n =>
                n.UserId == student.User.Id && (n.Type == NotificationType.RiskWarning || n.Type == NotificationType.AdvisingSchedule));
            if (hasAppointment || hasAdvisingNotification) advisedStatus = "ADVISED";
        }

        return new MobileStudentDto
        {
            StudentId = student.StudentCode,
            FullName = student.FullName,
            ClassName = student.ClassRoom?.Name ?? "",
            Major = student.Major?.Name ?? "",
            Cpa = profile.Cpa,
            GpaLastSemester = profile.GpaLastSemester,
            DebtCredits = profile.DebtCredits,
            AccumulatedCredits = profile.AccumulatedCredits,
            RiskLevel = MobileRiskEngine.ToWireString(profile.RiskLevel),
            IsRegistrationLocked = profile.RiskLevel == MobileRiskLevel.Red,
            AdvisedStatus = advisedStatus,
            LmsAttendanceRate = profile.LmsAttendanceRate
        };
    }

    private async Task<List<MobileStudentAlertDto>> BuildAlertsAsync(Student student, StudentProfile profile)
    {
        var alerts = new List<MobileStudentAlertDto>();
        var curriculum = await GetCurriculumAsync(student.MajorId);
        var taken = profile.Transcript.ToDictionary(t => t.CourseId);

        foreach (var course in curriculum)
        {
            if (!taken.TryGetValue(course.CourseId, out var entry) || entry.Grade >= 1.0m) continue;
            var blocksSomething = curriculum.Any(c => c.Prerequisites.Contains(course.CourseId) && !taken.ContainsKey(c.CourseId));
            if (blocksSomething)
            {
                alerts.Add(new MobileStudentAlertDto
                {
                    Title = "Nợ môn tiên quyết",
                    Message = $"Bạn đang nợ môn {course.CourseName} (môn tiên quyết). Hãy đăng ký học lại " +
                              "ở học kỳ tới để không bị nghẽn tiến độ các môn sau."
                });
                break; // 1 cảnh báo đại diện là đủ, giữ Alert Card gọn
            }
        }

        if (profile.DebtCredits > 15)
        {
            alerts.Add(new MobileStudentAlertDto
            {
                Title = "Vượt ngưỡng tín chỉ nợ",
                Message = $"Bạn đang nợ {profile.DebtCredits} tín chỉ (ngưỡng cảnh báo: 15). Tính năng tự đăng ký " +
                          "môn học tạm khóa cho đến khi CVHT phê duyệt lộ trình."
            });
        }

        return alerts;
    }

    private static MobileRoadmapSubmissionDto ToSubmissionDto(RoadmapSubmission submission, Student student, List<Course> courses) => new()
    {
        SubmissionId = $"SUB{submission.Id:D4}",
        StudentId = student.StudentCode,
        SelectedCourseIds = courses.Select(c => c.Code).ToList(),
        Status = submission.Status switch
        {
            RoadmapSubmissionStatus.Approved => "approved",
            RoadmapSubmissionStatus.Rejected => "rejected",
            _ => "submitted"
        },
        RejectNote = submission.RejectNote ?? "",
        StudentName = student.FullName
    };
}
