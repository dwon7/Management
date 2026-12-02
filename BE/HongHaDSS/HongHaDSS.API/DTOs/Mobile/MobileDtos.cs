namespace HongHaDSS.API.DTOs.Mobile;

// ============================================================================
// DTO cho app mobile EduForecast (Flutter) — khớp 1:1 hợp đồng API
// FE/EduForecast/docs/api-contracts.md. Mỗi DTO map trực tiếp sang 1 model
// Dart tương ứng (xem FE/EduForecast/lib/models/*.dart).
// ============================================================================

public class MobileLoginRequest
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}

/// <summary>role: "STUDENT" | "ADVISOR"; userId: StudentCode hoặc Username (opaque string, FE không cần biết PK nội bộ).</summary>
public class MobileLoginResponse
{
    public string Role { get; set; } = null!;
    public string UserId { get; set; } = null!;
}

/// <summary>riskLevel: "RED"|"YELLOW"|"GREEN". advisedStatus: "NONE"|"ADVISED"|"APPROVED".</summary>
public class MobileStudentDto
{
    public string StudentId { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string ClassName { get; set; } = null!;
    public string Major { get; set; } = null!;
    public decimal Cpa { get; set; }
    public decimal GpaLastSemester { get; set; }
    public int DebtCredits { get; set; }
    public int AccumulatedCredits { get; set; }
    public string RiskLevel { get; set; } = null!;
    public bool IsRegistrationLocked { get; set; }
    public string AdvisedStatus { get; set; } = "NONE";
    public decimal LmsAttendanceRate { get; set; }
}

public class MobileStudentAlertDto
{
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
}

/// <summary>Endpoint 2 — GET /students/{id}/summary.</summary>
public class MobileStudentSummaryResponse
{
    public MobileStudentDto Student { get; set; } = null!;
    public List<MobileStudentAlertDto> Alerts { get; set; } = new();
}

/// <summary>Endpoint 3 — môn kỳ hiện tại cho What-if (tính client-side).</summary>
public class MobileSimCourseDto
{
    public string CourseId { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public bool IsRetake { get; set; }
    public decimal OldGrade { get; set; }
}

/// <summary>Endpoint 4 — gợi ý lộ trình (RoadmapEngine server-side).</summary>
public class MobileCourseSuggestionDto
{
    public string CourseId { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public int PriorityLevel { get; set; }
    public string Reason { get; set; } = null!;
}

public class MobileCurriculumCourseDto
{
    public string CourseId { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public int FrameworkSemester { get; set; }
    public List<string> Prerequisites { get; set; } = new();
}

/// <summary>Endpoint 5 — status: "passed"|"failed"|"available"|"locked".</summary>
public class MobilePrerequisiteNodeDto
{
    public MobileCurriculumCourseDto Course { get; set; } = null!;
    public string Status { get; set; } = null!;
}

public class MobileTranscriptEntryDto
{
    public string CourseId { get; set; } = null!;
    public int Credits { get; set; }
    public decimal Grade { get; set; }
    public int Semester { get; set; }
}

/// <summary>status: "submitted"|"approved"|"rejected".</summary>
public class MobileRoadmapSubmissionDto
{
    public string SubmissionId { get; set; } = null!;
    public string StudentId { get; set; } = null!;
    public List<string> SelectedCourseIds { get; set; } = new();
    public string Status { get; set; } = null!;
    public string RejectNote { get; set; } = "";
    public string StudentName { get; set; } = "";
}

/// <summary>Endpoint 6/13 — bảng điểm + lịch sử CPA + submission hiện tại.</summary>
public class MobileStudentDetailDto
{
    public MobileStudentDto Student { get; set; } = null!;
    public List<decimal> CpaHistory { get; set; } = new();
    public int WarningCount { get; set; }
    public List<MobileTranscriptEntryDto> Transcript { get; set; } = new();
    public MobileRoadmapSubmissionDto? Submission { get; set; }
}

public class MobileSubmitRoadmapRequest
{
    public List<string> CourseIds { get; set; } = new();
}

public class MobileRejectRequest
{
    public string Note { get; set; } = null!;
}

/// <summary>Endpoint 14 — 5 trục Radar, score 0-100 (cao = rủi ro).</summary>
public class MobileRiskFactorDto
{
    public string Key { get; set; } = null!;
    public string Label { get; set; } = null!;
    public int Score { get; set; }
    public bool IsTrigger { get; set; }
}

public class MobileCreateAppointmentRequest
{
    public string StudentId { get; set; } = null!;
    public DateTime Date { get; set; }
    public string Slot { get; set; } = null!;
    public string Note { get; set; } = "";
}

public class MobileAppointmentDto
{
    public string AppointmentId { get; set; } = null!;
    public string StudentId { get; set; } = null!;
    public string StudentName { get; set; } = null!;
    public string AdvisorId { get; set; } = null!;
    public DateTime Date { get; set; }
    public string Slot { get; set; } = null!;
    public string Note { get; set; } = "";
}

public class MobileNotificationItemDto
{
    public string Id { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}

/// <summary>audience: "RED"|"NO_ROADMAP".</summary>
public class MobileSendBulkNotificationRequest
{
    public string Audience { get; set; } = null!;
    public List<string> Channels { get; set; } = new();
    public string TemplateId { get; set; } = null!;
    public string Content { get; set; } = null!;
}

public class MobileSendLogEntryDto
{
    public string StudentId { get; set; } = null!;
    public string StudentName { get; set; } = null!;
    public List<string> Channels { get; set; } = new();
}

public class MobileSendBulkResultDto
{
    public int RecipientCount { get; set; }
    public List<MobileSendLogEntryDto> Log { get; set; } = new();
}

public class MobileNotificationTemplateDto
{
    public string TemplateId { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
}
