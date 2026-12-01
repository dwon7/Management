using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.DTOs.Student;

public class StudentCreateDto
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
    public int? ClassRoomId { get; set; }
}

public class StudentUpdateDto : StudentCreateDto
{
    public StudentStatus Status { get; set; }
}

public class StudentResponseDto
{
    public int Id { get; set; }
    public string StudentCode { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int CohortYear { get; set; }
    public StudentStatus Status { get; set; }
    public int MajorId { get; set; }
    public string MajorName { get; set; } = null!;
    public int? ClassRoomId { get; set; }
    public string? ClassRoomName { get; set; }
}

/// <summary>Hồ sơ chi tiết sinh viên kèm tóm tắt học tập - dùng cho trang 360 độ phục vụ cố vấn.</summary>
public class StudentDetailDto : StudentResponseDto
{
    public decimal CumulativeGpa4 { get; set; }
    public int AccumulatedCredits { get; set; }
    public int FailedCoursesCount { get; set; }
    public RiskLevel? LatestRiskLevel { get; set; }
    public decimal? LatestRiskScore { get; set; }
}
