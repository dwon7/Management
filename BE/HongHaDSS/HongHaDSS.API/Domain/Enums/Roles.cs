namespace HongHaDSS.API.Domain.Enums;

/// <summary>Hằng chuỗi vai trò dùng cho [Authorize(Roles = ...)] (khớp với UserRole.ToString()).</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Advisor = "Advisor";
    public const string Student = "Student";
    public const string AdminOrAdvisor = Admin + "," + Advisor;
    public const string All = Admin + "," + Advisor + "," + Student;
}
