using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Domain.Entities;

/// <summary>Khoa/Viện.</summary>
public class Faculty : AuditableEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public ICollection<Major> Majors { get; set; } = new List<Major>();
}

/// <summary>Ngành đào tạo.</summary>
public class Major : AuditableEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int FacultyId { get; set; }
    public Faculty Faculty { get; set; } = null!;
    public int TotalCreditsRequired { get; set; } = 120;
    public int TotalSemesters { get; set; } = 8;

    public ICollection<CurriculumItem> CurriculumItems { get; set; } = new List<CurriculumItem>();
    public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
    public ICollection<Student> Students { get; set; } = new List<Student>();
}

/// <summary>Lớp sinh hoạt (lớp hành chính), có cố vấn học tập phụ trách.</summary>
public class ClassRoom : AuditableEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int MajorId { get; set; }
    public Major Major { get; set; } = null!;
    public int CohortYear { get; set; }           // Khóa nhập học, ví dụ 2023
    public int? AdvisorUserId { get; set; }        // Cố vấn học tập (User.Role = Advisor)
    public User? Advisor { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}

/// <summary>Môn học trong danh mục chung.</summary>
public class Course : AuditableEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Credits { get; set; }
    public CourseType CourseType { get; set; } = CourseType.Required;
    public int? FacultyId { get; set; }
    public Faculty? Faculty { get; set; }

    public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>(); // môn này cần những môn nào trước
    public ICollection<CurriculumItem> CurriculumItems { get; set; } = new List<CurriculumItem>();
    public ICollection<CourseOffering> Offerings { get; set; } = new List<CourseOffering>();
}

/// <summary>Quan hệ môn tiên quyết: CourseId cần học trước PrerequisiteCourseId.</summary>
public class CoursePrerequisite
{
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int PrerequisiteCourseId { get; set; }
    public Course PrerequisiteCourse { get; set; } = null!;
}

/// <summary>Chương trình đào tạo: môn học nào thuộc ngành nào, dự kiến học ở kỳ thứ mấy.</summary>
public class CurriculumItem : AuditableEntity
{
    public int MajorId { get; set; }
    public Major Major { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int RecommendedSemesterNumber { get; set; } // 1..TotalSemesters của ngành
    public bool IsRequired { get; set; } = true;
}

/// <summary>Học kỳ.</summary>
public class Semester : AuditableEntity
{
    public string Name { get; set; } = null!;      // VD: "Học kỳ 1"
    public string AcademicYear { get; set; } = null!; // VD: "2025-2026"
    public int SemesterNumber { get; set; }         // 1, 2, 3 (hè)
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SemesterStatus Status { get; set; } = SemesterStatus.Planning;

    public ICollection<CourseOffering> Offerings { get; set; } = new List<CourseOffering>();
}

/// <summary>Lớp học phần mở trong một học kỳ cho một môn học.</summary>
public class CourseOffering : AuditableEntity
{
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;
    public string? LecturerName { get; set; }
    public int MaxStudents { get; set; } = 80;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
}
