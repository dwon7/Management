namespace HongHaDSS.API.DTOs.Mobile;

/// <summary>Dòng nhu cầu 1 môn trong báo cáo tổng hợp A5.</summary>
public class MobileCourseDemandDto
{
    public string CourseId { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public int TotalDemand { get; set; }
    public Dictionary<int, int> ByPriority { get; set; } = new();
    public Dictionary<string, int> ByRisk { get; set; } = new();
    public Dictionary<string, int> ByClass { get; set; } = new();
}

/// <summary>Endpoint 20 — báo cáo tổng hợp lộ trình CVHT gửi Nhà trường (aggregate-only, không PII).</summary>
public class MobileRoadmapAggregateDto
{
    public string ReportId { get; set; } = null!;
    public string AdvisorId { get; set; } = null!;
    public List<string> ClassIds { get; set; } = new();
    public string TermId { get; set; } = null!;
    public string TermName { get; set; } = null!;
    public DateTime GeneratedAt { get; set; }
    public int TotalStudents { get; set; }
    public Dictionary<string, int> RoadmapStatus { get; set; } = new();
    public Dictionary<string, int> RiskDistribution { get; set; } = new();
    public int TotalCreditDemand { get; set; }
    public List<MobileCourseDemandDto> CourseDemand { get; set; } = new();
}

public class MobileSubmitAggregateRequest
{
    public string ReportId { get; set; } = null!;
    public string TermId { get; set; } = null!;
    public List<string> ClassIds { get; set; } = new();
}

public class MobileAggregateSendResultDto
{
    public string ReportId { get; set; } = null!;
    public DateTime SentAt { get; set; }
    public int CourseCount { get; set; }
    public int TotalDemand { get; set; }
}
