using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Domain.Entities;

/// <summary>Hồ sơ sinh viên.</summary>
public class Student : AuditableEntity
{
    public string StudentCode { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime AdmissionDate { get; set; }
    public int CohortYear { get; set; }

    public int MajorId { get; set; }
    public Major Major { get; set; } = null!;
    public int? ClassRoomId { get; set; }
    public ClassRoom? ClassRoom { get; set; }

    public StudentStatus Status { get; set; } = StudentStatus.Studying;

    public User? User { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
    public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
    public ICollection<Tuition> Tuitions { get; set; } = new List<Tuition>();
    public ICollection<DisciplinaryRecord> DisciplinaryRecords { get; set; } = new List<DisciplinaryRecord>();
    public ICollection<RiskAssessment> RiskAssessments { get; set; } = new List<RiskAssessment>();
    public ICollection<StudyPathRecommendation> StudyPathRecommendations { get; set; } = new List<StudyPathRecommendation>();
    public ICollection<AdvisingSession> AdvisingSessions { get; set; } = new List<AdvisingSession>();
}

/// <summary>Đăng ký học phần của sinh viên trong một lớp học phần.</summary>
public class Enrollment : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseOfferingId { get; set; }
    public CourseOffering CourseOffering { get; set; } = null!;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Registered;
    public int AttemptNumber { get; set; } = 1; // lần học thứ mấy (học lại tăng dần)

    public GradeRecord? GradeRecord { get; set; }
}

/// <summary>Kết quả học tập của một lượt học (gắn 1-1 với Enrollment).</summary>
public class GradeRecord : AuditableEntity
{
    public int EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;

    public decimal AttendanceScore { get; set; }  // điểm chuyên cần (thang 10)
    public decimal MidtermScore { get; set; }      // điểm giữa kỳ (thang 10)
    public decimal FinalScore { get; set; }         // điểm cuối kỳ (thang 10)
    public decimal TotalScore10 { get; set; }       // điểm tổng kết thang 10
    public decimal GradePoint4 { get; set; }        // điểm tổng kết thang 4
    public string GradeLetter { get; set; } = null!; // A, B+, B, C+, C, D+, D, F
    public bool IsPassed { get; set; }
}

/// <summary>Điểm danh theo buổi học của từng lớp học phần.</summary>
public class Attendance : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseOfferingId { get; set; }
    public CourseOffering CourseOffering { get; set; } = null!;
    public DateTime SessionDate { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
}

/// <summary>Học phí theo từng học kỳ.</summary>
public class Tuition : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime DueDate { get; set; }
    public TuitionStatus Status { get; set; } = TuitionStatus.Unpaid;
}

/// <summary>Vi phạm kỷ luật / quy chế.</summary>
public class DisciplinaryRecord : AuditableEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public DateTime RecordDate { get; set; }
    public string ViolationType { get; set; } = null!;
    public string? Description { get; set; }
    public DisciplinarySeverity Severity { get; set; } = DisciplinarySeverity.Minor;
}
