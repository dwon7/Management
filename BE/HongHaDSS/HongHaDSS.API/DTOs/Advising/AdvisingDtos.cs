using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.DTOs.Advising;

public class AdvisingSessionCreateDto
{
    public int StudentId { get; set; }
    public DateTime SessionDate { get; set; }
    public string Content { get; set; } = null!;
    public string? ActionPlan { get; set; }
}

public class AdvisingSessionUpdateDto
{
    public DateTime SessionDate { get; set; }
    public string Content { get; set; } = null!;
    public string? ActionPlan { get; set; }
    public AdvisingStatus Status { get; set; }
}

public class AdvisingSessionDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string? StudentName { get; set; }
    public int AdvisorUserId { get; set; }
    public string? AdvisorName { get; set; }
    public DateTime SessionDate { get; set; }
    public string Content { get; set; } = null!;
    public string? ActionPlan { get; set; }
    public AdvisingStatus Status { get; set; }
}
