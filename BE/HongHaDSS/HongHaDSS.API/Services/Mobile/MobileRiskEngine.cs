using HongHaDSS.API.Domain.Enums;

namespace HongHaDSS.API.Services.Mobile;

/// <summary>
/// Cổng ra server-side của tập luật phân loại nguy cơ app mobile EduForecast.
/// PHẢI khớp tuyệt đối FE/EduForecast/lib/core/engines/risk_engine.dart và
/// FE/EduForecast/docs/business-rules.md mục 1 — đây là nguồn sự thật nghiệp vụ,
/// server chỉ "dọn" sang chạy trên dữ liệu thật thay vì mock.
/// </summary>
public static class MobileRiskEngine
{
    public const decimal RedCpaThreshold = 1.50m;
    public const decimal GreenCpaThreshold = 2.00m;
    public const int RedDebtThreshold = 15;
    public const int RedWarningCount = 2;

    public static MobileRiskLevel Calculate(decimal cpa, int debtCredits, int warningCount, bool failedPrerequisite, bool onTrack)
    {
        if (cpa < RedCpaThreshold || debtCredits > RedDebtThreshold || warningCount >= RedWarningCount)
            return MobileRiskLevel.Red;
        if (cpa < GreenCpaThreshold || failedPrerequisite || !onTrack)
            return MobileRiskLevel.Yellow;
        return MobileRiskLevel.Green;
    }

    /// <summary>Số kỳ liên tiếp gần nhất (tính từ cuối chuỗi) có CPA tích lũy &lt; 2.00.</summary>
    public static int WarningCountFromHistory(List<decimal> cpaHistory)
    {
        var count = 0;
        for (var i = cpaHistory.Count - 1; i >= 0; i--)
        {
            if (cpaHistory[i] < GreenCpaThreshold) count++;
            else break;
        }
        return count;
    }

    /// <summary>Tỷ lệ tối thiểu số tín chỉ ĐÚNG KHUNG (các kỳ đã hoàn thành) phải tích lũy được để coi là đúng tiến độ.</summary>
    public const decimal OnTrackCompletionRatio = 0.8m;

    /// <summary>
    /// Đạt chuẩn tiến độ nếu đã tích lũy &gt;= 80% tổng số tín chỉ đúng khung của các kỳ ĐÃ HOÀN THÀNH
    /// (kỳ hiện tại chưa tính vì còn đang học dở). expectedCredits tính động từ CTĐT thật (CurriculumItem),
    /// không hard-code "60 TC" để không phụ thuộc vào quy mô khung chương trình demo đang dùng.
    /// </summary>
    public static bool IsOnTrack(int passedCredits, int expectedCredits) =>
        expectedCredits <= 0 || passedCredits >= expectedCredits * OnTrackCompletionRatio;

    public static string ToWireString(MobileRiskLevel level) => level switch
    {
        MobileRiskLevel.Red => "RED",
        MobileRiskLevel.Yellow => "YELLOW",
        _ => "GREEN"
    };
}
