namespace HongHaDSS.API.Domain.Enums;

/// <summary>Vai trò người dùng trong hệ thống.</summary>
public enum UserRole
{
    Admin = 0,      // Quản trị hệ thống (phòng CTSV / phòng Đào tạo)
    Advisor = 1,    // Cố vấn học tập
    Student = 2     // Sinh viên
}

public enum Gender
{
    Male = 0,
    Female = 1,
    Other = 2
}

/// <summary>Trạng thái học vụ của sinh viên.</summary>
public enum StudentStatus
{
    Studying = 0,   // Đang học
    Warning = 1,    // Đang bị cảnh báo học vụ
    Suspended = 2,  // Bị buộc tạm dừng học / đình chỉ
    Dropped = 3,    // Đã thôi học / bỏ học
    Graduated = 4   // Đã tốt nghiệp
}

public enum CourseType
{
    Required = 0,   // Bắt buộc
    Elective = 1    // Tự chọn
}

public enum SemesterStatus
{
    Planning = 0,
    InProgress = 1,
    Closed = 2
}

public enum EnrollmentStatus
{
    Registered = 0,
    Cancelled = 1,
    Completed = 2
}

public enum AttendanceStatus
{
    Present = 0,
    Absent = 1,
    Late = 2,
    Excused = 3
}

public enum TuitionStatus
{
    Unpaid = 0,
    PartiallyPaid = 1,
    Paid = 2,
    Overdue = 3
}

public enum DisciplinarySeverity
{
    Minor = 0,      // Nhắc nhở
    Moderate = 1,   // Khiển trách
    Serious = 2     // Cảnh cáo / đình chỉ
}

/// <summary>Mức độ nguy cơ học tập do hệ thống DSS tính toán.</summary>
public enum RiskLevel
{
    Low = 0,        // An toàn
    Medium = 1,     // Cần theo dõi
    High = 2,       // Nguy cơ cao
    Critical = 3    // Nguy cơ rất cao / cảnh báo học vụ
}

public enum AssessmentSource
{
    System = 0,     // Hệ thống tự tính (batch job)
    Manual = 1      // Cố vấn/Admin chạy tay
}

public enum RecommendationType
{
    Retake = 0,         // Học lại môn đã trượt/điểm thấp
    NewCourse = 1,       // Học môn mới theo đúng tiến độ CTĐT
    Elective = 2,        // Môn tự chọn để bù tín chỉ
    ReduceLoad = 3        // Đề xuất giảm tải tín chỉ do nguy cơ cao
}

public enum RecommendationStatus
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2
}

public enum AdvisingStatus
{
    Scheduled = 0,
    Completed = 1,
    Cancelled = 2
}

public enum NotificationType
{
    RiskWarning = 0,
    StudyPathSuggestion = 1,
    AdvisingSchedule = 2,
    Tuition = 3,
    General = 4
}

/// <summary>Mức độ nguy cơ học tập theo thang Đỏ/Vàng/Xanh dùng cho app mobile EduForecast
/// (docs/business-rules.md của FE) — khác thang Low/Medium/High/Critical của Risk Engine web.</summary>
public enum MobileRiskLevel
{
    Red = 0,
    Yellow = 1,
    Green = 2
}

public enum RoadmapSubmissionStatus
{
    Submitted = 0,
    Approved = 1,
    Rejected = 2
}
