using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.DTOs.Academic;

public class FacultyDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public class MajorDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int FacultyId { get; set; }
    public string? FacultyName { get; set; }
    public int TotalCreditsRequired { get; set; }
    public int TotalSemesters { get; set; }
}

public class ClassRoomDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int MajorId { get; set; }
    public int CohortYear { get; set; }
    public int? AdvisorUserId { get; set; }
    public string? AdvisorName { get; set; }
}

public class CourseDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Credits { get; set; }
    public CourseType CourseType { get; set; }
    public int? FacultyId { get; set; }
    public List<int> PrerequisiteCourseIds { get; set; } = new();
}

public class CourseCreateDto
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Credits { get; set; }
    public CourseType CourseType { get; set; } = CourseType.Required;
    public int? FacultyId { get; set; }
    public List<int> PrerequisiteCourseIds { get; set; } = new();
}

public class CurriculumItemDto
{
    public int Id { get; set; }
    public int MajorId { get; set; }
    public int CourseId { get; set; }
    public string? CourseCode { get; set; }
    public string? CourseName { get; set; }
    public int Credits { get; set; }
    public int RecommendedSemesterNumber { get; set; }
    public bool IsRequired { get; set; }
}

public class CurriculumItemCreateDto
{
    public int MajorId { get; set; }
    public int CourseId { get; set; }
    public int RecommendedSemesterNumber { get; set; }
    public bool IsRequired { get; set; } = true;
}

public class SemesterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string AcademicYear { get; set; } = null!;
    public int SemesterNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SemesterStatus Status { get; set; }
}

public class CourseOfferingDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string? CourseCode { get; set; }
    public string? CourseName { get; set; }
    public int SemesterId { get; set; }
    public string? LecturerName { get; set; }
    public int MaxStudents { get; set; }
    public int EnrolledCount { get; set; }
}

public class EnrollmentCreateDto
{
    public int StudentId { get; set; }
    public int CourseOfferingId { get; set; }
}

public class EnrollmentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string? StudentCode { get; set; }
    public int CourseOfferingId { get; set; }
    public string? CourseName { get; set; }
    public EnrollmentStatus Status { get; set; }
    public int AttemptNumber { get; set; }
}

public class GradeUpsertDto
{
    public int EnrollmentId { get; set; }
    public decimal AttendanceScore { get; set; }
    public decimal MidtermScore { get; set; }
    public decimal FinalScore { get; set; }
}

public class GradeRecordDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string? CourseName { get; set; }
    public int Credits { get; set; }
    public int SemesterId { get; set; }
    public decimal AttendanceScore { get; set; }
    public decimal MidtermScore { get; set; }
    public decimal FinalScore { get; set; }
    public decimal TotalScore10 { get; set; }
    public decimal GradePoint4 { get; set; }
    public string GradeLetter { get; set; } = null!;
    public bool IsPassed { get; set; }
}

public class AttendanceCreateDto
{
    public int StudentId { get; set; }
    public int CourseOfferingId { get; set; }
    public DateTime SessionDate { get; set; }
    public AttendanceStatus Status { get; set; }
}

public class AttendanceDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseOfferingId { get; set; }
    public DateTime SessionDate { get; set; }
    public AttendanceStatus Status { get; set; }
}

public class TuitionCreateDto
{
    public int StudentId { get; set; }
    public int SemesterId { get; set; }
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime DueDate { get; set; }
}

public class TuitionDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SemesterId { get; set; }
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime DueDate { get; set; }
    public TuitionStatus Status { get; set; }
}

public class DisciplinaryCreateDto
{
    public int StudentId { get; set; }
    public DateTime RecordDate { get; set; }
    public string ViolationType { get; set; } = null!;
    public string? Description { get; set; }
    public DisciplinarySeverity Severity { get; set; }
}

public class DisciplinaryRecordDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateTime RecordDate { get; set; }
    public string ViolationType { get; set; } = null!;
    public string? Description { get; set; }
    public DisciplinarySeverity Severity { get; set; }
}
