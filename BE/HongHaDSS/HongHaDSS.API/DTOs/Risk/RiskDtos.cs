using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.DTOs.Risk;

public class RiskFactorConfigDto
{
    public int Id { get; set; }
    public string FactorCode { get; set; } = null!;
    public string FactorName { get; set; } = null!;
    public decimal Weight { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
}

public class RiskFactorConfigUpdateDto
{
    public decimal Weight { get; set; }
    public bool IsActive { get; set; }
}

public class RiskLevelThresholdDto
{
    public int Id { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public decimal MinScore { get; set; }
    public decimal MaxScore { get; set; }
    public string Label { get; set; } = null!;
    public string ColorCode { get; set; } = null!;
    public string SuggestedAction { get; set; } = null!;
}

public class RiskLevelThresholdUpdateDto
{
    public decimal MinScore { get; set; }
    public decimal MaxScore { get; set; }
    public string Label { get; set; } = null!;
    public string ColorCode { get; set; } = null!;
    public string SuggestedAction { get; set; } = null!;
}

public class RunRiskAssessmentRequestDto
{
    public int? StudentId { get; set; }   // null = chạy cho toàn bộ sinh viên đang học
    public int SemesterId { get; set; }
}

public class RiskAssessmentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string? StudentCode { get; set; }
    public string? StudentName { get; set; }
    public int SemesterId { get; set; }
    public DateTime AssessmentDate { get; set; }

    public decimal GpaFactorScore { get; set; }
    public decimal CreditProgressFactorScore { get; set; }
    public decimal AttendanceFactorScore { get; set; }
    public decimal DisciplinaryFactorScore { get; set; }
    public decimal FinanceFactorScore { get; set; }

    public decimal TotalRiskScore { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public string Recommendation { get; set; } = null!;
    public AssessmentSource GeneratedBy { get; set; }
}

/// <summary>Dòng tổng hợp cho dashboard: số sinh viên theo từng mức nguy cơ.</summary>
public class RiskDistributionItemDto
{
    public RiskLevel RiskLevel { get; set; }
    public int StudentCount { get; set; }
}
